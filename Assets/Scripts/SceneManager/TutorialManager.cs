using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TutorialManager : MonoBehaviour
{
    // 튜토리얼 기본 정보
    public bool _isPlayerTuto;
    public string[] tutorialText; // count == MaxProgress
    public int TutoProgress;
    private Text _TutoUIText;
    private Animator _FadeIn;
    private Dialogue _TutoDial;
    private Transform _Player;

    // player
    private GameObject _TutoObject; // 버튼 세트
    private Transform _TutoBox; // 버튼을 누르는 박스
    private ButtonPlatformManager _TutoButton; // 버튼
    private Transform _TutoGift; // 버튼을 누르는 박스

    private float _dieTime;
    private float _platyTime;

    // cloud
    private CloudManager _CM;
    private DialogueManager _DM;
    private Transform _trashCan;
    private Transform _trash;
    private Animator _playerAnim;

    // BGM
    private GameObject OrizinBGM;
    private GameObject PartyBGM;

    // sound
    public AK.Wwise.Event Window = new AK.Wwise.Event(); // 창문깨는소리 // 플레이어에선 유리 깨는 소리
    public AK.Wwise.Event NextProgress = new AK.Wwise.Event(); // 단계 넘어가는 소리


    void Start()
    {
        if (_isPlayerTuto) { PlayerStart(); }
        else { CloudStart(); }

    }

    void PlayerStart()
    {
        _Player = PlayerManager.Instance.transform;
        _DM = GameObject.Find("UIDialogue").GetComponentInChildren<DialogueManager>();
        _TutoDial = GameObject.Find("UIDialogue").GetComponentInChildren<Dialogue>();
        _TutoUIText = GameObject.Find("TutoUI").GetComponentInChildren<Text>();
        _FadeIn = GameObject.Find("UI_FadeIn").GetComponent<Animator>();
        // 배경음
        OrizinBGM = GameObject.Find("BGM").transform.GetChild(0).gameObject;
        PartyBGM = GameObject.Find("BGM").transform.GetChild(1).gameObject;

    }
    void CloudStart()
    {
        TutoProgress = 6;

        // 기본 탐색
        _Player = PlayerManager.Instance.transform;
        _CM = GameObject.Find("Cloud").GetComponent<CloudManager>();
        _DM = GameObject.Find("UIDialogue").GetComponentInChildren<DialogueManager>();
        _TutoUIText = GameObject.Find("TutoUI").GetComponentInChildren<Text>();
        _TutoDial = GetComponentInChildren<Dialogue>();
        _FadeIn = GameObject.Find("UI_FadeIn").GetComponent<Animator>();
        _playerAnim = transform.GetChild(1).GetComponent<Animator>();
        // 쓰레기 치우기
        _trashCan = GameObject.Find("TrashCan").transform;
        _trash = _trashCan.GetChild(1);

        // 플레이어 숨기기 (주디, 구름, 그림자, 파티클)
        _Player.GetComponent<PlayerManager>().isMovable = false;
        _Player.GetComponent<SpriteRenderer>().enabled = false;
        _Player.GetChild(_Player.childCount - 1).gameObject.SetActive(false);
        _Player.GetChild(_Player.childCount - 2).gameObject.SetActive(false);
        _CM.gameObject.SetActive(false);

    }

    void Update()
    {
        
        if (_isPlayerTuto) { PlayerTuto(); }
        else { CloudTuto(); }
        
    }

    void PlayerTuto()
    {
        _TutoUIText.text = tutorialText[TutoProgress];
        switch (TutoProgress)
        {
            case 0: // 를 눌러 나무 할아버지에게 이동
                if (_TutoDial.transform.localScale != Vector3.one) { TutoProgress++; NextProgress.Post(gameObject); }
                break;
            case 1: // 를 눌러 나무 할아버지와 대화

                if (_TutoDial.transform.localScale == Vector3.one) { TutoProgress--; }
                if (!_TutoObject)
                {
                    if (GameObject.Find("TutorialObject(Clone)"))
                    {
                        _TutoObject = GameObject.Find("TutorialObject(Clone)");
                        _TutoBox = _TutoObject.transform.Find("TutoBox");
                        _TutoButton = _TutoObject.GetComponentInChildren<ButtonPlatformManager>();
                    }
                }
                else { TutoProgress++; NextProgress.Post(gameObject); }
                break;
            case 2: // 를 눌러 상자로 이동
                if (Vector2.Distance(_TutoBox.position, _Player.position) < 4f)
                {
                    TutoProgress++; NextProgress.Post(gameObject);
                }
                break;
            case 3: // 를 눌러 상자 위로 점프
                if (_Player.position.x< _TutoBox.position.x)
                {
                    TutoProgress++; NextProgress.Post(gameObject);
                }
                break;
            case 4: // 를 눌러 상자의 반대편에서 상자를 밀어 버튼 위에 올리기
                    //if (_TutoButton.transform.GetChild(0).GetComponent<ButtonPlatform>()._isPush ||
                    //    _TutoButton.transform.GetChild(1).GetComponent<ButtonPlatform>()._isPush)
                if (_TutoButton.transform.GetChild(0).GetComponent<ButtonPlatform>()._isPush && !_TutoButton.transform.GetChild(0).GetComponent<ButtonPlatform>()._isPlayerPush ||
                _TutoButton.transform.GetChild(1).GetComponent<ButtonPlatform>()._isPush && !_TutoButton.transform.GetChild(1).GetComponent<ButtonPlatform>()._isPlayerPush)
                {
                    TutoProgress++; NextProgress.Post(gameObject);
                }
                break;
            case 5: // 버튼 위에 서있기
                    //if (!_TutoButton.transform.GetChild(0).GetComponent<ButtonPlatform>()._isPush &&
                    //    !_TutoButton.transform.GetChild(1).GetComponent<ButtonPlatform>()._isPush)
                if (!_TutoButton.transform.GetChild(0).GetComponent<ButtonPlatform>()._isPush &&
                 !_TutoButton.transform.GetChild(1).GetComponent<ButtonPlatform>()._isPush)
                {
                    TutoProgress--;
                    return;
                }
                if (_TutoButton._allPushed) { TutoProgress++; NextProgress.Post(gameObject); }
                break;
            case 6: // 대화 진행       
                if (_TutoButton) { Destroy(_TutoButton); }
                if (_DM.Talking) { TutoProgress++; }
                break;
            case 7: // 대화가 끝나면
                if (!_DM.Talking) { TutoProgress++; }
                break;
            case 8: // 씬 전환 
                OrizinBGM.SetActive(false);
                PartyBGM.SetActive(true);
                _FadeIn.SetBool("isClear", false); 
                if (_platyTime >= 1f)
                {
                    GameObject.Find("LoadingManager").GetComponent<LoadingManager>().SceneNum = 5;
                    AkSoundEngine.StopAll();
                    SceneManager.LoadScene(2);
                }
                break;
        }

    }
    void CloudTuto()
    {
        if (TutoProgress < 6) { _TutoUIText.transform.parent.gameObject.SetActive(true); _TutoUIText.text = tutorialText[TutoProgress]; }
        else { _TutoUIText.transform.parent.gameObject.SetActive(false); GetComponent<Animator>().SetInteger("Progress", TutoProgress); }

        switch (TutoProgress)
        {
            case 0: // 운반 스킬을 획득하세요
                if (_CM.getSkill[2]) { TutoProgress++; NextProgress.Post(gameObject); }
                break;
            case 1: // 마우스 왼쪽 버튼을 꾹 눌러 클라우디를 움직이세요
                if (_CM.CState == CloudState.MOVE) { TutoProgress++; NextProgress.Post(gameObject); }
                break;
            case 2: // 마우스 휠 버튼을 돌려 스킬을 변경하세요.	
                if (_CM.CSkill == CloudSkill.BOX) { TutoProgress++; NextProgress.Post(gameObject); }
                break;
            case 3: // 마우스 오른쪽 버튼을 꾹 눌러 스킬을 사용하세요.
                if (_CM.CSkill != CloudSkill.BOX) { TutoProgress--; }
                if (_CM.CState == CloudState.BOX) { TutoProgress++; NextProgress.Post(gameObject); }
                break;
            case 4: // 쓰레기를 쓰레기통에 넣으세요
                Collider2D[] colliders = Physics2D.OverlapCircleAll(_trashCan.position + Vector3.up, 0.2f);
                // 콜라이더에 닿은 물체의 부모가 trash(class)면 제거
                for (int i = 0; i < colliders.Length; i++)
                {
                    if (colliders[i].transform.parent == _trash)
                    { Destroy(colliders[i].gameObject); }
                }
                // 자식이 전부 없어졌다면 ++ (파티클 제외)
                if (_trash.childCount == 1) { TutoProgress++; NextProgress.Post(gameObject); }

                break;
            case 5: // 모험을 떠나 봅시다
                if (_platyTime >= 2) { _FadeIn.SetBool("isClear", false); }
                if (_platyTime >= 3)
                {
                    // 스킬 진행 저장
                    //_CM.GP.SkillProgress = _CM.getSkill;
                    GameObject.Find("LoadingManager").GetComponent<LoadingManager>().SceneNum = 3;
                    AkSoundEngine.StopAll();
                    SceneManager.LoadScene(2);
                }
                break;
            case 6: // Start : 구름이 창문 깨고 들어옴
                break;
            case 7: // 강제대화 끝나면++
                // 주디 깨어남
                _playerAnim.SetBool("Awake", true);
                if (!_DM.Talking) { _DM.priorityDialogue = _TutoDial; return;}
                else { TutoProgress++; return; }
            case 8: // 강제대화 끝나면 ++ 
                _Player.GetComponent<PlayerManager>().isMovable = false;
                if (!_DM.Talking)
                {
                    _FadeIn.SetBool("isClear", false);
                    TutoProgress++;
                }
                break;
            case 9: // 주디 활성화
                
                break;
            case 10: // 0으로
                TutoProgress = 0;
                break;
        }

    }

    public void AnimEvent()
    {
        if(TutoProgress==6)
        {
            // 창문 파편 튐 ++
            Window.Post(gameObject);
            _trash.gameObject.SetActive(true);
            for (int i = 0; i < _trash.childCount-1; i++)
            {
                _trash.GetChild(i).GetComponent<Rigidbody2D>().AddForce
                   (new Vector2(Random.Range(-300, 300), Random.Range(-300, 300)));
            }
            TutoProgress++;
        }
        if(TutoProgress==9)
        {
            _CM.gameObject.SetActive(true);
            _Player.GetChild(_Player.childCount - 1).gameObject.SetActive(true);
            _Player.GetChild(_Player.childCount - 2).gameObject.SetActive(true);
            _Player.GetComponent<SpriteRenderer>().enabled = true;
            _Player.GetComponent<PlayerManager>().isMovable = true;
            _FadeIn.SetBool("isClear", true);
            TutoProgress++;
        }
    }

    private void FixedUpdate()
    {
        if (_isPlayerTuto)
        {
            // 주디 피가 다 닳으면 씬전환
            if (TutoProgress == 8) { _platyTime += Time.deltaTime; }
        }
        else
        {
            if (TutoProgress == 5) // 5 프로그레스때 씬전환 카운트
            {
                _platyTime += Time.deltaTime;
            }
        }
    }


}
