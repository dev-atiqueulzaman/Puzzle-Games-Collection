using UnityEngine;
using UnityEngine.EventSystems;

//For Device
//namespace game.scripts
//{
//    public class PipeMechanics : MonoBehaviour
//    {
//        public Vector2 pressPos, actualPos;
//        [SerializeField] private float speed = 0.01f;
//        [SerializeField] private float xMinClamp = -2f;
//        [SerializeField] private float xMaxClamp = 2f;
//        [SerializeField] private float zMinClamp = -4f;
//        [SerializeField] private float zMaxClamp = 4f;

//        private Rigidbody rb;
//        private Camera cam;
//        private Vector3 newPosition;
//        public bool isPress;
//        private GameObject detector;
//        private SignalGuard _signalGuardScript;
//        public bool GameRun;
//        private ParticleSystem particleSystemObject;
//        private AudioSource audioSource;
//        private MeshRenderer _meshRenderer;
//        private int touchId = -1;

//        // Start is called before the first frame update
//        void Start()
//        {
//            _meshRenderer = GetComponent<MeshRenderer>();
//            audioSource = gameObject.AddComponent<AudioSource>();
//            audioSource.playOnAwake = false;

//            GameRun = true;
//            detector = GameObject.FindGameObjectWithTag("detector");
//            if (detector != null)
//            {
//                _signalGuardScript = detector.GetComponent<SignalGuard>();
//            }

//            newPosition = transform.position;
//            cam = Camera.main;
//            rb = GetComponent<Rigidbody>();

//            GameObject pipeObject = GameObject.Find("Pipe");
//            if (pipeObject != null)
//            {
//                particleSystemObject = Instantiate(gameplaytomenu.Instance.airparticles);
//                particleSystemObject.transform.SetParent(pipeObject.transform, false);
//                particleSystemObject.gameObject.SetActive(false);
//            }
//        }

//        // Update is called once per frame
//        void Update()
//        {
//            if (!GameRun)
//                return;

//            HandleTouchInput();
//        }

//        private void FixedUpdate()
//        {
//            if (isPress)
//            {
//                rb.MovePosition(newPosition);
//            }
//        }

//        private void HandleTouchInput()
//        {
//            if (Input.touchCount > 0)
//            {
//                for (int i = 0; i < Input.touchCount; i++)
//                {
//                    Touch touch = Input.GetTouch(i);

//                    if (touch.phase == TouchPhase.Began)
//                    {
//                        if (touchId == -1) // If no touch is currently controlling the pipe
//                        {
//                            if (!EventSystem.current.IsPointerOverGameObject(touch.fingerId))
//                            {
//                                touchId = touch.fingerId;
//                                pressPos = touch.position;
//                                isPress = true;
//                                ToggleParticleSystem(true);
//                                PlayAudio(gameplaytomenu.Instance.airinhale);

//                                // Block UI interaction
//                                CustomInputModule.BlockInput = true;
//                            }
//                        }
//                    }
//                    else if (touch.fingerId == touchId) // If this touch is the controlling touch
//                    {
//                        if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
//                        {
//                            actualPos = touch.position;
//                            float xdiff = actualPos.x - pressPos.x;
//                            float ydiff = actualPos.y - pressPos.y;
//                            newPosition = new Vector3(xdiff * speed, transform.position.y, ydiff * speed);

//                            newPosition.x = Mathf.Clamp(newPosition.x + transform.position.x, xMinClamp, xMaxClamp);
//                            newPosition.z = Mathf.Clamp(newPosition.z + transform.position.z, zMinClamp, zMaxClamp);

//                            pressPos = touch.position;
//                        }
//                        else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
//                        {
//                            _signalGuardScript?.ResetBallsInPipes();
//                            isPress = false;
//                            ToggleParticleSystem(false);
//                            rb.velocity = Vector3.zero;
//                            PlayAudio(gameplaytomenu.Instance.airexhale);
//                            touchId = -1; // Reset touch ID

//                            // Unblock UI interaction
//                            CustomInputModule.BlockInput = false;
//                            UiSettelment.instance.TutorialStep3();
//                        }
//                    }
//                }
//            }
//        }

//        private void ToggleParticleSystem(bool isActive)
//        {
//            if (_meshRenderer.enabled)
//            {
//                particleSystemObject?.gameObject.SetActive(isActive);
//            }
//        }

//        private void PlayAudio(AudioClip clip)
//        {
//            if (clip != null)
//            {
//                audioSource.clip = clip;
//                audioSource.Play();
//            }
//        }
//    }
//}


//For Editor

namespace game.scripts
{
    public class PipeMechanics : MonoBehaviour
    {
        public Vector2 pressPos, actualPos;
        public float directionNormalized;
        [SerializeField]
        private float speed = 0.01f;
        Rigidbody rb;
        Camera cam;
        Vector3 newPosition;
        public bool isPress;
        GameObject detector;
        SignalGuard _signalGuardScript;
        public bool GameRun;
        ParticleSystem particleSystemObject;
        private AudioSource audioSource;
        private MeshRenderer _meshRenderer;

        // Start is called before the first frame update
        void Start()
        {
            gameObject.TryGetComponent(out _meshRenderer);
            gameObject.AddComponent<AudioSource>();
            gameObject.TryGetComponent(out audioSource);

            audioSource.playOnAwake = false;

            GameRun = true;
            detector = GameObject.FindGameObjectWithTag("detector");
            detector.TryGetComponent(out _signalGuardScript);
            newPosition = transform.position;
            cam = Camera.main;
            gameObject.TryGetComponent(out rb);
            GameObject pipeObject = GameObject.Find("Pipe");
            if (pipeObject != null)
                particleSystemObject = Instantiate(gameplaytomenu.Instance.airparticles);
            particleSystemObject.transform.SetParent(pipeObject.transform, false);
            particleSystemObject.gameObject.SetActive(false);
            this.gameObject.GetComponent<Rigidbody>().mass = 1;
        }

        // Update is called once per frame
        void Update()
        {
            if (!GameRun)
                return;

            if (Input.GetMouseButtonDown(0))
            {
                pressPos = Input.mousePosition;
                isPress = true;

                if (_meshRenderer.enabled == true)
                {
                    particleSystemObject.gameObject.SetActive(true);
                    audioSource.clip = gameplaytomenu.Instance.airinhale;
                    PlayPipeSound();
                }
                else
                    particleSystemObject.gameObject.SetActive(false);
            }

            if (Input.GetMouseButton(0))
            {
                actualPos = Input.mousePosition;
                float xdiff = actualPos.x - pressPos.x;
                float ydiff = actualPos.y - pressPos.y;
                newPosition = new Vector3(xdiff * speed, transform.position.y, ydiff * speed);

                newPosition.x += Mathf.Clamp(transform.position.x, -2f, 2f);
                newPosition.z += Mathf.Clamp(transform.position.z, -4f, 4f);

                pressPos = Input.mousePosition;
            }
            if (Input.GetMouseButtonUp(0))
            {
                _signalGuardScript.ResetBallsInPipes();
                isPress = false;
                particleSystemObject.gameObject.SetActive(false);
                rb.linearVelocity = Vector3.zero;
                if (_meshRenderer.enabled == true)
                {
                    audioSource.clip = gameplaytomenu.Instance.airexhale;
                    PlayPipeSound();
                }
                UiSettelment.instance.TutorialStep3();
            }
        }

        private void PlayPipeSound()
        {
            if (audioSource != null && DataSaver.IsSoundOn())
            {
                audioSource.Play();
            }
        }

        private void FixedUpdate()
        {
            if (Input.GetMouseButton(0))
            {
                rb.MovePosition(newPosition);
            }
        }
    }
}
