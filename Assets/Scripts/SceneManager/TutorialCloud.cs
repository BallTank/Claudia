using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TutorialCloud : MonoBehaviour
{
    // 튜토리얼 기본 정보
    public string[] tutorialText; // count == MaxProgress
    public int TutoProgress;
    private Text _TutoUIText;
    private Animator _FadeIn;
    private Dialogue _TutoDial;
    private Transform _Player;

    // cloud
    private CloudManager _CM;
    private DialogueManager _DM;
    private Transform _trashCan;
    private Transform _trash;
    private Animator _playerAnim;

    // sound
    public AK.Wwise.Event Window = new AK.Wwise.Event(); // 창문깨는소리 // 플레이어에선 유리 깨는 소리
    public AK.Wwise.Event NextProgress = new AK.Wwise.Event(); // 단계 넘어가는 소리


    void Start()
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

    // Update is called once per frame
    void Update()
    {
        
    }
}
