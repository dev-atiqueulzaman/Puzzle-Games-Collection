
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using dotmob;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    public static event Action LevelCompleted;

    [SerializeField] private float _minXDistanceBetweenHolders;
    [SerializeField] private Camera _camera;
    [SerializeField] private Holder _holderPrefab;

    [SerializeField] private AudioClip _winClip;

    public GameMode GameMode { get; private set; } = GameMode.Easy;
    public Level Level { get; private set; }

    private readonly List<Holder> _holders = new List<Holder>();

    private readonly Stack<MoveData> _undoStack = new Stack<MoveData>();

    private bool _removeColorMode;

    public State CurrentState { get; private set; } = State.None;

    public bool HaveUndo => _undoStack.Count > 0;

    // Tubes taking part in a pour. Pours on different tubes can run at the same time, so a fast
    // player does not wait for one pour to finish before starting the next.
    private readonly HashSet<Holder> _busyHolders = new HashSet<Holder>();

    public bool IsTransfer => _busyHolders.Count > 0;

    private bool CanUseBooster => CurrentState == State.Playing && !IsTransfer;

    public const int UndoCost = 10;
    public const int HintCost = 25;
    public const int ExtraTubeCost = 100;
    public const int RemoveColorCost = 150;

    public int FreeUndosLeft { get; private set; } = 3;

    // Uses a booster from the shared wallet, else pays coins; if the player cannot afford it,
    // the Get More popup offers an ad, coins or a pack for one use
    private void PayThen(int cost, Action use, BoosterWallet.Type type)
    {
        if (BoosterWallet.TryUse(type))
        {
            use();
            return;
        }

        if (ResourceManager.Coins >= cost)
        {
            ResourceManager.Coins -= cost;
            use();
            return;
        }

        BoosterWallet.RequestMore(type, () =>
        {
            if (this != null && CanUseBooster && BoosterWallet.TryUse(type))
                use();
        });
    }

    
    private void Awake()
    {
        Instance = this;
        var loadGameData = dotmob.GameManager.LoadGameData;
        GameMode = loadGameData.GameMode;
        Level = loadGameData.Level;
        LoadLevel();
        CurrentState = State.Playing;
    }

    private void LoadLevel()
    {
        var list = PositionsForHolders(Level.map.Count, out var width).ToList();
        _camera.orthographicSize = 0.5f * width * Screen.height / Screen.width;

        var levelMap = Level.LiquidDataMap;
        for (var i = 0; i < levelMap.Count; i++)
        {
            var levelColumn = levelMap[i];
            var holder = Instantiate(_holderPrefab, list[i], Quaternion.identity);
            holder.Init(levelColumn);
            _holders.Add(holder);
        }
    }

    public void OnClickUndo()
    {
        if (CurrentState != State.Playing || _undoStack.Count <= 0)
            return;

        // Wait only if the move being undone is still pouring
        var last = _undoStack.Peek();
        if (_busyHolders.Contains(last.FromHolder) || _busyHolders.Contains(last.ToHolder))
            return;

        if (FreeUndosLeft > 0)
        {
            FreeUndosLeft--;
            UndoLastMove();
            return;
        }

        PayThen(UndoCost, UndoLastMove, BoosterWallet.Type.Undo);
    }

    private void UndoLastMove()
    {
        if (_undoStack.Count <= 0)
            return;

        var moveData = _undoStack.Pop();
        moveData.FromHolder.RestoreState(moveData.FromHolderState);
        moveData.ToHolder.RestoreState(moveData.ToHolderState);
    }

    private static List<LiquidData> SnapshotHolder(Holder holder)
    {
        return holder.Liquids.Select(l => new LiquidData { groupId = l.GroupId, value = l.Value }).ToList();
    }

    public void OnClickExtraTube()
    {
        if (!CanUseBooster)
            return;

        PayThen(ExtraTubeCost, AddExtraTube, BoosterWallet.Type.ExtraSlot);
    }

    private void AddExtraTube()
    {
        var positions = PositionsForHolders(_holders.Count + 1, out var width).ToList();
        _camera.orthographicSize = 0.5f * width * Screen.height / Screen.width;

        for (var i = 0; i < _holders.Count; i++)
        {
            var holder = _holders[i];
            holder.UpdateOriginalPoint(positions[i]);
            if (holder.IsPending)
                holder.ClearPending(); // deselect so it animates into its new slot instead of staying put
            else
                holder.MoveTo(positions[i], speed: 3);
        }

        var newHolder = Instantiate(_holderPrefab, positions[_holders.Count], Quaternion.identity);
        newHolder.Init(Enumerable.Empty<LiquidData>());
        _holders.Add(newHolder);
    }

    public void OnClickHint()
    {
        if (!CanUseBooster)
            return;

        var move = FindHintMove();
        if (move == null)
            return;

        PayThen(HintCost, () =>
        {
            StartCoroutine(PulseHolder(move.Value.from));
            StartCoroutine(PulseHolder(move.Value.to));
        }, BoosterWallet.Type.Hint);
    }

    private (Holder from, Holder to)? FindHintMove()
    {
        var sources = _holders.Where(h => h.Liquids.Any()).ToList();

        foreach (var from in sources)
        {
            foreach (var to in _holders)
            {
                if (to == from || to.TopLiquid == null)
                    continue;
                if (to.TopLiquid.GroupId == from.TopLiquid.GroupId && !to.IsFull)
                    return (from, to);
            }
        }

        foreach (var from in sources)
        {
            if (from.Liquids.Count() <= 1)
                continue;
            var to = _holders.FirstOrDefault(h => h != from && !h.Liquids.Any());
            if (to != null)
                return (from, to);
        }

        return null;
    }

    private IEnumerator PulseHolder(Holder holder)
    {
        var up = holder.OriginalPoint + Vector3.up * 0.6f;
        holder.MoveTo(up, speed: 8);
        yield return new WaitForSeconds(0.25f);
        holder.MoveTo(holder.OriginalPoint, speed: 8);
    }

    public void OnClickRemoveColorBooster()
    {
        if (!CanUseBooster)
            return;

        // Tapping the button again cancels; coins are taken only once a colour is picked
        _removeColorMode = !_removeColorMode;
    }

    private void RemoveColorFromBoard(int groupId)
    {
        foreach (var holder in _holders)
            holder.RemoveLiquidsOfGroup(groupId);

        CheckAndGameOver();
    }

    private void Update()
    {
        if (CurrentState != State.Playing)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            var collider = Physics2D.OverlapPoint(_camera.ScreenToWorldPoint(Input.mousePosition));
            if (collider != null)
            {
                var holder = collider.GetComponent<Holder>();

                if (holder != null)
                    OnClickHolder(holder);
            }
        }
    }

    // ReSharper disable Unity.PerformanceAnalysis
    private void OnClickHolder(Holder holder)
    {
        // A tube that is pouring or being poured into cannot be used until it settles
        if (_busyHolders.Contains(holder))
            return;

        if (_removeColorMode)
        {
            if (IsTransfer)
                return;

            _removeColorMode = false;
            if (holder.TopLiquid != null)
            {
                var groupId = holder.TopLiquid.GroupId;
                PayThen(RemoveColorCost, () => RemoveColorFromBoard(groupId), BoosterWallet.Type.Hammer);
            }
            return;
        }

        var pendingHolder = _holders.FirstOrDefault(h => h.IsPending);

        if (pendingHolder != null && pendingHolder != holder)
        {
            if (holder.TopLiquid == null ||
                (pendingHolder.TopLiquid.GroupId == holder.TopLiquid.GroupId && !holder.IsFull ))
            {
                var moveData = new MoveData
                {
                    FromHolder = pendingHolder,
                    ToHolder = holder,
                    FromHolderState = SnapshotHolder(pendingHolder),
                    ToHolderState = SnapshotHolder(holder)
                };
                _undoStack.Push(moveData);

                var source = pendingHolder;
                _busyHolders.Add(source);
                _busyHolders.Add(holder);
                StartCoroutine(SimpleCoroutine.CoroutineEnumerator(source.MoveAndTransferLiquid(holder, CheckAndGameOver), () =>
                {
                    _busyHolders.Remove(source);
                    _busyHolders.Remove(holder);
                }));
            }
            else
            {
                pendingHolder.ClearPending();
                holder.StartPending();
            }
        }
        else if (holder.Liquids.Any())
        {
            if (!holder.IsPending)
                holder.StartPending();
            else
            {
                holder.ClearPending();
            }
        }
    }



    private void CheckAndGameOver()
    {

    



        if (
            _holders.All(holder =>
        {
            var liquids = holder.Liquids.ToList();
            Debug.Log(_holders.Count);
            return liquids.Count == 0 || liquids.Count == 1;
        }) &&
        _holders.Where(holder => holder.Liquids.Any()).GroupBy(holder => holder.Liquids.First().GroupId)
            .All(holders => holders.Count() == 1))
        {
            //Debug.Log("Xong 1 chai");
            OverTheGame();
        }
    }

    private void OverTheGame()
    {
        if (CurrentState != State.Playing)
            return;

        PlayClipIfCan(_winClip);
        CurrentState = State.Over;

        ResourceManager.CompleteLevel(GameMode, Level.no);
        DailyQuests.ReportWin("water");
        WinFx.Confetti();
        LevelCompleted?.Invoke();
    }

    private void PlayClipIfCan(AudioClip clip, float volume = 0.35f)
    {
        if (!AudioManager.IsSoundEnable || clip == null)
            return;
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }

    public IEnumerable<Vector2> PositionsForHolders(int count, out float expectWidth)
    {
        expectWidth = 4 * _minXDistanceBetweenHolders;
        if (count <= 6)
        {
            var minPoint = transform.position - ((count - 1) / 2f) * _minXDistanceBetweenHolders * Vector3.right -
                           Vector3.up * 1f;

            expectWidth = Mathf.Max(count * _minXDistanceBetweenHolders, expectWidth);

            return Enumerable.Range(0, count)
                .Select(i => (Vector2) minPoint + i * _minXDistanceBetweenHolders * Vector2.right);
        }

        var aspect = (float) Screen.width / Screen.height;

        var maxCountInRow = Mathf.CeilToInt(count / 2f);

        if ((maxCountInRow + 1) * _minXDistanceBetweenHolders > expectWidth)
        {
            expectWidth = (maxCountInRow + 1) * _minXDistanceBetweenHolders;
        }

        var height = expectWidth / aspect;


        var list = new List<Vector2>();
        var topRowMinPoint = transform.position + Vector3.up * height / 6f -
                             ((maxCountInRow - 1) / 2f) * _minXDistanceBetweenHolders * Vector3.right - Vector3.up * 1f;
        list.AddRange(Enumerable.Range(0, maxCountInRow)
            .Select(i => (Vector2) topRowMinPoint + i * _minXDistanceBetweenHolders * Vector2.right));

        var lowRowMinPoint = transform.position - Vector3.up * height / 6f -
                             (((count - maxCountInRow) - 1) / 2f) * _minXDistanceBetweenHolders * Vector3.right -
                             Vector3.up * 1f;
        list.AddRange(Enumerable.Range(0, count - maxCountInRow)
            .Select(i => (Vector2) lowRowMinPoint + i * _minXDistanceBetweenHolders * Vector2.right));

        return list;
    }


    public enum State
    {
        None,
        Playing,
        Over
    }

    public struct MoveData
    {
        public Holder FromHolder { get; set; }
        public Holder ToHolder { get; set; }
        public List<LiquidData> FromHolderState { get; set; }
        public List<LiquidData> ToHolderState { get; set; }
    }
}

[Serializable]
public struct LevelGroup : IEnumerable<Level>
{
    public List<Level> levels;

    public IEnumerator<Level> GetEnumerator()
    {
        return levels?.GetEnumerator() ?? Enumerable.Empty<Level>().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

[Serializable]
public struct Level
{
    public int no;
    public List<LevelColumn> map;

    public List<IEnumerable<LiquidData>> LiquidDataMap => map.Select(GetLiquidDatas).ToList();

    public static IEnumerable<LiquidData> GetLiquidDatas(LevelColumn column)
    {
        var list = column.ToList();

        for (var j = 0; j < list.Count; j++)
        {
            var currentGroup = list[j];
            var count = 0;
            for (; j < list.Count; j++)
            {
                if (currentGroup == list[j])
                {
                    count++;
                }
                else
                {
                    j--;
                    break;
                }
            }

            yield return new LiquidData
            {
                groupId = currentGroup,
                value = count
            };
        }
    }
}

public struct LiquidData
{
    public int groupId;
    public float value;
}

[Serializable]
public struct LevelColumn : IEnumerable<int>
{
    public List<int> values;

    public IEnumerator<int> GetEnumerator()
    {
        return values?.GetEnumerator() ?? Enumerable.Empty<int>().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
