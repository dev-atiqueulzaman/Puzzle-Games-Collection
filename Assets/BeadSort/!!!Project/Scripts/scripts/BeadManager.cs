using System.Collections;
using game.scripts;
using MoreMountains.NiceVibrations;
using UnityEngine;

public class BeadManager : MonoBehaviour
{
    public bool InRightBowl;
    public string BeadColor;
    public GameObject pos;
    public float speed;
    public bool IsMagnet, IsReached;
    Rigidbody rb;
    GameObject detector;
    SignalGuard _signalGuardScript;
    GameObject pipe;
    PipeMechanics _pipeMechanicsScript;
    GameObject controlegm;
    GameDirector controlegmScript;
    Vector3 posReturn;
    bool Isout, isreturn;
    float timer;
    AudioSource adi;
    private Material newcolor;
    private Material exitingcolor;

    // Start is called before the first frame update
    void Start()
    {
        MeshRenderer mycustommesh;
        gameObject.TryGetComponent(out mycustommesh);
        exitingcolor = mycustommesh.material;
        gameObject.TryGetComponent(out rb);
        detector = GameObject.FindGameObjectWithTag("detector");
        detector.TryGetComponent(out _signalGuardScript);
        pipe = GameObject.FindGameObjectWithTag("pipe");
        pipe.TryGetComponent(out _pipeMechanicsScript);
        controlegm = GameObject.FindGameObjectWithTag("controlegame");
        controlegm.TryGetComponent(out controlegmScript);
        gameObject.TryGetComponent(out adi);
    }
  
    void Update()
    {
        if (IsMagnet)
        {
            transform.position = Vector3.MoveTowards(transform.position, pos.transform.position, speed * Time.deltaTime);
            if (Vector3.Distance(transform.position, pos.transform.position) <= .2f && !IsReached)
            {
                IsReached = true;
                _signalGuardScript.addToPipelist(gameObject);
                speed = 15f;
            }
        }
        if (Isout && !IsMagnet)
        {
            if (timer > 1)
            {
                transform.position = Vector3.MoveTowards(transform.position, posReturn, 50 * Time.deltaTime);

                if (Vector3.Distance(transform.position, posReturn) <= .05f)
                {
                    rb.isKinematic = false;
                    Isout = false;
                    timer = 0f;
                }
            }
            else
            {
                timer += Time.fixedDeltaTime;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("returncollider") && !Isout)
        {
            posReturn = controlegmScript.RetunBalls(BeadColor);
            posReturn.y -= 4f;
            rb.isKinematic = true;
            Isout = true;
            PlaySoundEffect();
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        collision.gameObject.TryGetComponent(out SpecifyCollider actualcollider);
        if (collision.gameObject.CompareTag("colliderofbowl") && actualcollider.colliderColor == BeadColor && !InRightBowl)
        {
            InRightBowl = true;
            actualcollider.IncreasePercentage();
            PlaySoundEffect();
            if (global::DataSaver.IsVibrationOn())
                MMVibrationManager.Haptic(HapticTypes.MediumImpact, false, true, this);
        }
        if (collision.gameObject.CompareTag("base"))
        {
            PlaySoundEffect();
        }
    }

    private void OnTriggerStay(Collider other)
    {

        if (other.gameObject.CompareTag("detector") && !IsMagnet && _pipeMechanicsScript.isPress && !InRightBowl && _signalGuardScript.DetectorColor == BeadColor)
        {
            if (pos == null)
                pos = _signalGuardScript.GetPosition();
            IsMagnet = true;
            rb.isKinematic = true;
            Isout = false;
            timer = 0f;

        }
    }

    private void OnTriggerExit(Collider other)
    {
        other.gameObject.TryGetComponent(out SpecifyCollider mycolllider);

        if (other.gameObject.CompareTag("detector") && IsMagnet && !IsReached && !InRightBowl)
        {
            IsMagnet = false;

            rb.isKinematic = false;
            PlaySoundEffect();
            StartCoroutine(SetNullWhenExit());
        }
        if (other.gameObject.CompareTag("colliderofbowl") && mycolllider.colliderColor == BeadColor && InRightBowl)
        {
            InRightBowl = false;

            mycolllider.DecreasePercentage();
        }
    }

    private void PlaySoundEffect()
    {
        if (adi != null && DataSaver.IsSoundOn())
        {
            adi.Play();
        }
    }

    IEnumerator SetNullWhenExit()
    {
        yield return new WaitForSeconds(1.5f);
        if (!IsMagnet && pos != null)
        {
            _signalGuardScript.AddPosition(pos);
            pos = null;
        }
    }
}
