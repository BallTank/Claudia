using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TutorialPlayer : MonoBehaviour
{
    public string[] tutorialText; // count == MaxProgress
    public int TutoProgress;

    private Transform _Player;
    private EventManager _EM;
    private Dialogue _TutoDial;
    private Text _TutoUIText;
    private Animator _FadeIn;

    public AK.Wwise.Event NextProgress = new AK.Wwise.Event(); // 단계 넘어가는 소리

    // player
    private GameObject _TutoObject; // 버튼 세트
    private Transform _TutoBox; // 버튼을 누르는 박스
    private ButtonPlatformManager _TutoButton; // 버튼
    private float _time;

    void Start()
    {
        _Player = PlayerManager.Instance.transform;
        _EM = GameObject.Find("UIEvent").GetComponentInChildren<EventManager>();
        _TutoDial = GameObject.Find("UIDialogue").GetComponentInChildren<Dialogue>();
        _TutoUIText = GameObject.Find("TutoUI").GetComponentInChildren<Text>();
        _FadeIn = GameObject.Find("UI_FadeIn").GetComponent<Animator>();
    }

    void Update()
    {
        // 출력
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
                if (_Player.position.x < _TutoBox.position.x)
                {
                    TutoProgress++; NextProgress.Post(gameObject);
                }
                break;
            case 4: // 를 눌러 상자의 반대편에서 상자를 밀어 버튼 위에 올리기
                if (_TutoButton.transform.GetChild(0).GetComponent<ButtonPlatform>()._isPush && !_TutoButton.transform.GetChild(0).GetComponent<ButtonPlatform>()._isPlayerPush ||
                _TutoButton.transform.GetChild(1).GetComponent<ButtonPlatform>()._isPush && !_TutoButton.transform.GetChild(1).GetComponent<ButtonPlatform>()._isPlayerPush)
                {
                    TutoProgress++; NextProgress.Post(gameObject);
                }
                break;
            case 5: // 버튼 위에 서있기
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
                if (_EM.isEventing) { TutoProgress++; }
                break;
            case 7: // 대화가 끝나면
                if (!_EM.isEventing) { TutoProgress++; }
                break;
            case 8: // 씬 전환 
                _FadeIn.SetBool("isClear", false);
                if (_time >= 1f)
                {
                    GameObject.Find("LoadingManager").GetComponent<LoadingManager>().SceneNum = 5;
                    AkSoundEngine.StopAll();
                    SceneManager.LoadScene(2);
                }
                break;
        }

    }
    private void FixedUpdate()
    {
        if (TutoProgress == 8) { _time += Time.deltaTime; }
    }
}
