using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class DialogueManager : MonoBehaviour
{
    private static DialogueManager instance;
    public static DialogueManager Instance
    {
        get
        {
            if (instance == null) { instance = GameObject.FindObjectOfType<DialogueManager>(); }
            return instance;
        }
    }

    // 사전 설정
    public float TextSpeed = 0.05f; // 텍스트 속도
    
    public Vector3 MarkScale; // 대화가능 표시 스케일
    public Color MarkColor;   // 대화가능 표시 색상

    // 매니저 세팅
    [HideInInspector]
    public Dialogue priorityDialogue; // 우선순위 다이얼로그
    [HideInInspector]
    public Dialogue _selectDialogue;   // 선택된 다이얼로그
    private Vector2 _dialoguePos;       // DigUI가 있어야하는 위치

    // 준비 오브젝트
    private GameObject DigUI; // 대화 UI
    private Text dig_size;    // 대사 사이즈재는 컴포넌트
    private Text dig_text;    // 대사 뿌리는 컴포넌트

    private Animator _MovieCut; // 대화 시작시 무비컷
    private SoundObject _SO; // 사운드
    private PlayerManager _PF; // 플레이어

    // 출력 상태
    [TextArea(1, 2)]
    public List<string> listSentences;
    public int count; // 현재 뿌리고있는 대화 순서
    public bool Talking = false; // 대화중 (다이얼로그 실행중)
    public bool Mousing = false; // 말하는 중 (한 캐릭터가 말하는중)
    public bool mouseSkip = false; // 말하는 중 스킵신호


    private void Start()
    {
        _MovieCut = GameObject.Find("UI_HUD").GetComponent<Animator>();
        DigUI = transform.GetChild(transform.childCount - 1).gameObject;
        dig_size = DigUI.transform.GetChild(0).GetComponentInChildren<Text>();
        dig_text = DigUI.transform.GetChild(1).GetComponentInChildren<Text>();
        _PF = PlayerManager.Instance.GetComponent<PlayerManager>();
        _SO = GetComponent<SoundObject>();
        count = 0;
        dig_text.text = "";
        listSentences = new List<string>();
    }

    // 뿌릴 대화를 담고 대화코루틴 실행
    public void ShowDialogue()
    {
        listSentences = new List<string>();
        Talking = true;
        // 플레이어 정지, 무비컷 활성화
        _PF.isMovable = false;
        _PF.MyAnimator.SetTrigger("idle");
        _MovieCut.SetBool("MoveCut", true);
        // UI 위치 설정
        _dialoguePos = _selectDialogue.Actor.transform.position + Vector3.up * 3;
        DigUI.transform.position = _dialoguePos;
        // UI 활성화, 초기화
        DigUI.SetActive(true);
        dig_text.text = "";

        // 출력할 정보를 한 문장씩 추가
        for (int i = 0; i < _selectDialogue.sentences.Length; i++)
        {
            listSentences.Add(_selectDialogue.sentences[i]);
        }
        
        StartCoroutine("OutDigFunc");
    }
    public void SimpleDialogue(string dialogue, Vector3 _pos)
    {
        listSentences = new List<string>();
        // UI 위치 설정
        _dialoguePos = _pos + Vector3.up * 3;
        DigUI.transform.position = _dialoguePos;
        // UI 활성화, 초기화
        DigUI.SetActive(true);
        dig_text.text = "";
        // 출력할 정보를 한 문장씩 추가
        listSentences.Add(dialogue);
        StartCoroutine("OutSimpleFunc");
    }
    public void SimpleDialogue(string dialogue)
    {
        listSentences = new List<string>();
        // UI 활성화, 초기화
        DigUI.SetActive(true);
        dig_text.text = "";
        // 출력할 정보를 한 문장씩 추가
        listSentences.Add(dialogue);
        StartCoroutine("OutSimpleFunc");

    }
    public void SimpleExit()
    {
        DigUI.SetActive(false);
        StopAllCoroutines();
    }
    // 한 문장 출력
    IEnumerator OutSimpleFunc()
    {
        //_PF.MyAnimator.ResetTrigger("idle");
        // 한 문장 말하는중
        Mousing = true;

        //한글자씩 출력
        for (int i = 0; i < listSentences[count].Length; i++)
        {
            dig_size.text = listSentences[count];
            dig_text.text += listSentences[count][i];
            yield return new WaitForSeconds(TextSpeed);
        }

        // 한 문장이 끝남 초기화
        mouseSkip = false;
        Mousing = false;
    }

    // 한 문장 출력
    IEnumerator OutDigFunc()
    {
        // 한 문장 말하는중
        Mousing = true;
        if(_selectDialogue.DropObject[count])
        {
            Instantiate<GameObject>(_selectDialogue.DropObject[count], _selectDialogue.DropPosition[count], transform.rotation);
            if (!_selectDialogue.nextDialogue) { Debug.LogError(_selectDialogue.name+" 에 nextDialogue 를 넣지 않으면 오브젝트가 계속 생성됩니다."); }
        }
        _selectDialogue.Actor.SetInteger("Acting", (int)_selectDialogue.sentencesActing[count]);

        //한글자씩 출력
        for (int i = 0; i < listSentences[count].Length; i++)
        {
            dig_size.text = listSentences[count];
            dig_text.text += listSentences[count][i];
            yield return new WaitForSeconds(TextSpeed);
        }

        // 한 문장이 끝남 초기화
        mouseSkip = false;
        Mousing = false;
    }

    void SoundControll()
    {
        if (Mousing) { _SO.AniSoundOn(); }
        else { _SO.AniSoundOff(); }
    }

    void Update()
    {
        // 말하고 있지 않으면
        if (!Talking)
        {
            // 우선순위가 있으면
            if(priorityDialogue)
            {
                _selectDialogue = priorityDialogue;
                ShowDialogue();
            }
            // 우선순위 없으면
            else
            {
                // Dialogue 탐색 그리기 입력
                FindDialogue();
                DrawDialogue();
                InputDialogue();
            }
        }

        // 소리
        SoundControll();

        // 스킵
        if (mouseSkip)
        {
            StopCoroutine("OutDigFunc");
            dig_text.text = listSentences[count];
            mouseSkip = false;
            Mousing = false;
        }

        // 대화중에 대화넘기기
        if (Talking)
        {
            // 말하는중 스킵기능
            if (Mousing) { if (Input.GetKeyDown(KeyCode.Space)) { mouseSkip = true; } }

            // 말이 끝나면 다음대사
            else
            {
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    count++;

                    dig_text.text = "";

                    // 마지막 대사때 스페이스를 누르면 종료
                    if (count >= listSentences.Count)
                    {
                        priorityDialogue = null;
                        _MovieCut.SetBool("MoveCut", false);
                        DigUI.SetActive(false);
                        StopAllCoroutines();
                        _PF.isMovable = true;
                        _PF._jumpDelay = 0.1f;
                        Talking = false;
                        //_selectDialogue.Actor.SetInteger("Acting", 1);

                        // 강제대화인데 다음대사가 없으면 제거
                        if (_selectDialogue.ForcedDialogue && !_selectDialogue.nextDialogue) { Destroy(_selectDialogue.gameObject); }

                        // 다음 대사가 있으면 정보를 넘김
                        if (_selectDialogue.nextDialogue)
                        {
                            _selectDialogue.ForcedDialogue = _selectDialogue.nextDialogue.ForcedDialogue;
                            _selectDialogue.Actor = _selectDialogue.nextDialogue.Actor;
                            _selectDialogue.sentences = _selectDialogue.nextDialogue.sentences;
                            _selectDialogue.sentencesActing = _selectDialogue.nextDialogue.sentencesActing;
                            _selectDialogue.DropObject = _selectDialogue.nextDialogue.DropObject;
                            _selectDialogue.nextDialogue = _selectDialogue.nextDialogue.nextDialogue;
                        }
                        count = 0;
                    }
                    else
                    {
                        StopAllCoroutines();
                        StartCoroutine("OutDigFunc");
                    }
                }
            }
        }
    }

    private void FindDialogue()
    {

        // 근처 다이얼로그들
        Dialogue _nearDialogue = null;
        float _nearDistance = 5f;

        for (int i = 0; i < transform.childCount - 1; i++)
        {
            if (Vector2.Distance(transform.GetChild(i).position, _PF.transform.position) < _nearDistance)
            {
                _nearDialogue = transform.GetChild(i).GetComponent<Dialogue>();
                _nearDistance = Vector2.Distance(transform.GetChild(i).position, _PF.transform.position);
            }
        }
        _selectDialogue = _nearDialogue;
        // 강제대화면 우선순위(priorityDialogue)에 넘김
        if (_selectDialogue && _selectDialogue.ForcedDialogue) { priorityDialogue = _selectDialogue; }
    }

    private void DrawDialogue()
    {

        for (int i = 0; i < transform.childCount - 1; i++)
        {
            transform.GetChild(i).GetComponent<SpriteRenderer>().color = Color.white;
            if (transform.GetChild(i).GetComponent<Dialogue>()!=_selectDialogue)
            {
                transform.GetChild(i).transform.localScale = Vector3.one;
            }
            else
            {
                _selectDialogue.transform.localScale = MarkScale;
            }

        }

    }
    private void InputDialogue()
    {

        if (_selectDialogue && Input.GetKeyDown(KeyCode.E))
        {
            _selectDialogue.GetComponent<SpriteRenderer>().color = MarkColor;
            ShowDialogue();
        }
    }
}
