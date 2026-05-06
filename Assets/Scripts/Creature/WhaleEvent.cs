using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class WhaleEvent : MonoBehaviour
{
    
    private Transform _Boat;
    private float _x;
    private Transform _Whale;
    private WhaleManager _WhaleManager;
    private EventCommand _WhaleDialogue;
    private EventManager _EM;
    private Vector3 _bottomPos;
    private List<SpriteRenderer> _BossBG;

    private GameObject OrizinBGM;
    private GameObject BossBGM;
    private GameObject BossBGM_Fast;

    private bool BossOpening;
    private bool BossEnding;
    private bool BossFighting;
    private bool isBossBG;

    private bool Onetime;
    private bool ShakeTime = false;
    
    // Cinemachine Shake
    private CinemachineClearShot _virtualCS;
    public CinemachineVirtualCamera _originCamera;
    public CinemachineVirtualCamera _virtualCamera;

    // 보트 Fx
    public GameObject crashBoat;

    // Sound
    public AK.Wwise.Event UpEvent = new AK.Wwise.Event(); // 도주?
    public AK.Wwise.Event RunEvent = new AK.Wwise.Event(); // 도주?
    private bool isSound;

    // Start is called before the first frame update
    void Start()
    {
        _Boat = GameObject.Find("Gimmick_Boat").transform;
        _x = transform.Find("EventXPos").position.x;
        _Whale = transform.GetChild(0);
        _WhaleManager = _Whale.GetComponent<WhaleManager>();
        _WhaleDialogue = GetComponentInChildren<EventCommand>();
        _EM = GameObject.Find("UIEvent").GetComponent<EventManager>();
        _bottomPos = transform.position;
        

        _BossBG = new List<SpriteRenderer> { Camera.main.transform.GetChild(1).GetComponent<SpriteRenderer>() };
        for (int i = 0; i < _BossBG[0].transform.childCount; i++) { _BossBG.Add(_BossBG[0].transform.GetChild(i).GetComponent<SpriteRenderer>()); }

        // 배경음
        OrizinBGM = GameObject.Find("BGM").transform.GetChild(0).gameObject;
        BossBGM = GameObject.Find("BGM").transform.GetChild(2).gameObject;
        BossBGM_Fast = GameObject.Find("BGM").transform.GetChild(3).gameObject;

        // 카메라 탐색     
        _virtualCS = Camera.main.GetComponentInParent<CinemachineClearShot>();
    }

    void Update()
    {
        CameraShake();

        if (isBossBG) { BossBackGround(); }
        else { NormalBackGround(); }

        if (BossEnding) { EndingEvent(); }
        else if (BossFighting) { FightingEvent(); }
        else if (BossOpening) { OpeningEvent(); }
        else if (Mathf.Abs(_Boat.position.x - _x) <= 0.5f)
        {
            BossOpening = true;
            Instantiate(crashBoat, _Boat.position + Vector3.right * 3, transform.rotation);
        }
    }

    void OpeningEvent()
    {
        // Dialogue 실행
        if (!Onetime)
        {
            _Whale.GetComponent<Animator>().SetBool("_isOpening", true);
            OrizinBGM.SetActive(false);
            Onetime = true;
            _EM.priorityEvent = _WhaleDialogue;
            _Boat.GetComponentInChildren<CircleCollider2D>().enabled = false;
            _Boat.GetComponent<WatermillManager>().wheelPow = 0;
            return;
        }
        // 대화가 끝나면 카메라 셰이킹, 효과음 재생, 제로 포지션으로 서서히 올라옴
        if (!_EM.isEventing && !BossFighting)
        {
            if (!isSound) { UpEvent.Post(gameObject); isSound = true; }
            // 대포 활성화
            transform.GetChild(3).GetChild(0).gameObject.SetActive(true);
            transform.position += Vector3.up * Time.deltaTime * 3; ShakeTime = true;
        }
        // 제로 포지션에 도달했으면 보스테마브금으로 전환, Fighting = true;
        if (transform.position.y >= 0) { BossFighting = true; ShakeTime = false; _WhaleManager.enabled = true; BossBGM.SetActive(true); }

    }
    void FightingEvent()
    {
        isBossBG = true;
        if (_WhaleManager.HP <= _WhaleManager.excitHP) { BossBGM.SetActive(false); BossBGM_Fast.SetActive(true); }
        // HP가 0이하면 Ending = true;
        if (_WhaleManager.HP <= 0) { BossEnding = true; }
    }
    void EndingEvent()
    {
        isBossBG = false;
        // 배경음 정지 ,대화실행
        if (Onetime)
        {
            isSound = false;
            CameraLookAt.Instance._Follow = _Whale;
            Destroy(GameObject.Find("Whale_LightningSpawner(Clone)")); BossBGM_Fast.SetActive(false);
            Onetime = false;
            _EM.priorityEvent = _WhaleDialogue;

            _Boat.GetComponent<WatermillManager>().wheelPow = 0;
            _Boat.GetComponentInChildren<CircleCollider2D>().enabled = true;
            return;
        }
        // 대화가 끝나면 카메라 셰이킹, 가라앉음
        if (!_EM.isEventing && _Whale)
        {
            CameraLookAt.Instance._Follow = PlayerManager.Instance.transform; if (!isSound) { RunEvent.Post(gameObject); isSound = true; }
            ShakeTime = true; _Whale.position += Vector3.down * Time.deltaTime * 3; Destroy(_Whale.gameObject, 2);
        }
        if (!_Whale)
        {
            ShakeTime = false;
            // 기존 브금으로 변경
            OrizinBGM.SetActive(true);
        }
    }

    // 보스 배경
    void BossBackGround()
    {
        if (_BossBG[0].color.a < 255)
        {
            foreach (SpriteRenderer SR in _BossBG) { SR.color += Color.black * Time.deltaTime; }
        }


    }
    void NormalBackGround()
    {
        if (_BossBG[0].color.a > 0)
        {
            foreach (SpriteRenderer SR in _BossBG) { SR.color -= Color.black * Time.deltaTime; }
        }
    }

    void CameraShake()
    {

        // 시네머신이 있으면 작동
        if (_virtualCamera != null)
        {
            // 카메라 흔드는 중
            if (ShakeTime)
            {
                _originCamera.gameObject.SetActive(false);
                _virtualCamera.gameObject.SetActive(true);
            }
            // 끝남
            else
            {
                //_virtualCS.LiveChild = _originCamera;
                _virtualCamera.gameObject.SetActive(false);
                _originCamera.gameObject.SetActive(true);
            }
        }
        else { Debug.LogError("!" + name + "! : 시네머신 오류"); }
    }
}
