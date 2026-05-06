using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum EventType
{
    Blank        = 0,
    Object          ,
    Resources       ,
    Position        ,
    Sentence        ,
    Wait            ,
    Create          ,
    Destroy         ,
    Animator        ,
    Jukebox         ,
    View
}

public class EventManager : MonoBehaviour
{
    private static EventManager instance;
    public static EventManager Instance
    {
        get
        {
            if (instance == null) { instance = GameObject.FindObjectOfType<EventManager>(); }
            return instance;
        }
    }

    // 사전 설정
    public float TextSpeed = 0.05f; // 텍스트 속도

    public Vector3 MarkScale; // 대화가능 표시 스케일
    public Color MarkColor;   // 대화가능 표시 색상

    // 매니저 세팅
    [HideInInspector]
    public EventCommand priorityEvent; // 우선순위 다이얼로그
    [HideInInspector]
    public EventCommand _selectEvent;   // 선택된 다이얼로그

    // 준비 오브젝트
    private GameObject DigUI; // 대화 UI
    private Text dig_size;    // 대사 사이즈재는 컴포넌트
    private Text dig_text;    // 대사 뿌리는 컴포넌트

    private GameObject _BGM; // 배경음 모음 오브젝트
    private Animator _MovieCut; // 대화 시작시 무비컷
    private CameraLookAt _cameraLook; // 대화 시작시 무비컷
    private SoundObject _SO; // 사운드
    private PlayerManager _PF; // 플레이어

    // 출력 상태
    [TextArea(1, 2)]
    public List<string> EventCommandList;
    private List<EventType> EventTypeList;
    public int count; // 현재 뿌리고있는 이벤트 순서
    public EventType EType; // 현재 이벤트

    public bool isEventing = false; // 이벤트중인가
    public bool Mousing = false; // 대사 출력중인가
    public bool _OneSentence = false; // 대사 출력했는가
    private bool Waiting = false; // 시간 대기중인가
    private bool _isSimple; // 입력 필요 없는 대사인가
    private bool _isDestroyEvent; // 지워야되는 이벤트인가

    private GameObject EventObject;
    private Vector2 EventPosition;
    private float EventTime;

    void Start()
    {
        _BGM = GameObject.Find("BGM");
        _MovieCut = GameObject.Find("UI_HUD").GetComponent<Animator>();
        _cameraLook = CameraLookAt.Instance;

        // 대사 UI
        DigUI = transform.GetChild(transform.childCount - 1).gameObject;
        dig_size = DigUI.transform.GetChild(0).GetComponentInChildren<Text>();
        dig_text = DigUI.transform.GetChild(1).GetComponentInChildren<Text>();

        _PF = PlayerManager.Instance.GetComponent<PlayerManager>();
        _SO = GetComponent<SoundObject>();

        // 초기화
        count = 0;
        dig_text.text = "";
        dig_size.text = "";
        EventCommandList = new List<string>();
        EventTypeList = new List<EventType>();
    }

    void Update()
    {
        // 이벤트가 진행되고 있지 않으면
        if (!isEventing)
        {
            // 우선순위가 있으면
            if (priorityEvent)
            {
                _selectEvent = priorityEvent;
                ShowEvent( _selectEvent,false);
            }
            // 우선순위 없으면
            else
            {
                // 이벤트 탐색 그리기 입력
                FindEvent();
                DrawEvent();
                InputEvent();
            }
        }

        // 이벤트 진행
        else
        {
            EType = EventTypeList[count];
            switch(EType)
            {
                case EventType.Blank    : break;
                case EventType.Object   : ObjectEvent(); break;
                case EventType.Resources: ResourcesEvent(); break;
                case EventType.Position : PositionEvent(); break;
                case EventType.Sentence : SentenceEvent(); break;
                case EventType.Wait     : WaitEvent(); break;
                case EventType.Create   : CreateEvent(); break;
                case EventType.Destroy  : DestroyEvent(); break;
                case EventType.Animator : AnimatorEvent(); break;
                case EventType.Jukebox  : JukeboxEvent(); break;
                case EventType.View     : ViewEvent(); break;
            }
        }
    }
    void ObjectEvent()
    {
        EventObject = GameObject.Find(EventCommandList[count]);
        NextCount();;
    }
    void ResourcesEvent()
    {
        EventObject = Resources.Load(EventCommandList[count]) as GameObject;
        NextCount();;
    }
    void PositionEvent()
    {
        float x = 0 ;
        float y = 0 ;
        Vector2 objectPos = Vector2.zero;
        
        string target = EventCommandList[count];
        string[] PosStr = new string[2];

        // 오브젝트 위치 사용
        if (target.StartsWith("O"))
        {
            objectPos = EventObject.transform.position;
            target = target.Substring(1);

        }

        // X Y 자르기
        PosStr = target.Split(',');

        x = float.Parse(PosStr[0]);
        y = float.Parse(PosStr[1]);

        // 이벤트 포스 변경
        EventPosition = objectPos + new Vector2(x, y);
        NextCount();;

    }
    void WaitEvent()
    {
        if (EventTime <= 0)
        {
            // 처음 세팅
            if(!Waiting)
            {
                Waiting = true;
                EventTime = float.Parse(EventCommandList[count]);
            }
            // 시간이 다 되면
            else
            {
                Waiting = false;
                EventTime = 0;
                NextCount();;
            }

        }
    }
    void CreateEvent() { Instantiate(EventObject, EventPosition, transform.rotation); NextCount();; }
    void DestroyEvent() { Destroy(EventObject); NextCount();; }

    void AnimatorEvent()
    {
        string[] Str = EventCommandList[count].Split(',');

        EventObject.GetComponent<Animator>().SetInteger(Str[0], int.Parse(Str[1]));

        NextCount();;
    }

    void JukeboxEvent()
    {
        for(int i=0; i<_BGM.transform.childCount;i++)
        {
            _BGM.transform.GetChild(i).gameObject.SetActive(false);
        }

        _BGM.transform.GetChild(int.Parse(EventCommandList[count])).gameObject.SetActive(true);
        NextCount(); ;
    }

    void ViewEvent()
    {
        string[] Str = EventCommandList[count].Split(',');

        _cameraLook._Follow = EventObject.transform;
        _cameraLook.CState = (CameraState)int.Parse(Str[0]);
        _cameraLook.timer = float.Parse(Str[1]);
    }

    private void FixedUpdate()
    {
        if (EventTime > 0) { EventTime -= Time.deltaTime; }
    }

    void SentenceEvent()
    {
        if (!_OneSentence) { StartCoroutine("OutDigFunc"); DigUI.transform.position = EventPosition; DigUI.SetActive(true); _OneSentence = true; }

        // 입력을 받음
        if (!_isSimple && Input.GetKeyDown(KeyCode.Space))
        {
            // 말하는 중이었으면 전부 출력
            if (Mousing)
            {
                StopCoroutine("OutDigFunc");
                dig_text.text = EventCommandList[count];
                dig_size.text = EventCommandList[count];
                Mousing = false;
            }

            // 말이 끝나면 다음 이벤트
            else
            {
                dig_text.text = ""; dig_size.text = "";
                NextCount();
            }
        }
    }

    void NextCount()
    {
        _OneSentence = false;

        // 다음이 있으면 계속
        if (count + 1 < EventCommandList.Count)
        {
            count++;
            // 다음 Sentence 전에 Wait이 있으면 UI 닫기
            if(DigUI.activeSelf)
            {
                for (int i = count; i < EventTypeList.Count; i++)
                {
                    if (EventTypeList[i] == EventType.Sentence) { return; }
                    if (EventTypeList[i] == EventType.Wait) { DigUI.SetActive(false); return; }
                }
            }
        }
        // 없으면 종료
        else
        {
            isEventing = false;
            DigUI.SetActive(false);
            priorityEvent = null;

            // 플레이어 재시작
            _PF.isMovable = true;
            _PF._jumpDelay = 0.2f;
            _MovieCut.SetBool("MoveCut", false);

            if (_isDestroyEvent) { Destroy(_selectEvent); _selectEvent = null; }
        }
    }

    // 한 문장 출력
    IEnumerator OutDigFunc()
    {
        // 한 문장 말하는중
        Mousing = true;

        //한글자씩 출력
        for (int i = 0; i < EventCommandList[count].Length; i++)
        {
            dig_size.text = EventCommandList[count];
            dig_text.text += EventCommandList[count][i];
            yield return new WaitForSeconds(TextSpeed);
        }

        // 한 문장이 끝남 초기화
        Mousing = false;
    }

    public void ShowEvent(EventCommand useEvent,bool isSimple)
    {
        _isSimple = isSimple;
        EventCommandList = new List<string>();
        EventTypeList = new List<EventType>();
        isEventing = true;
        count = 0;

        if(!_isSimple)
        {
            // 플레이어 정지
            _PF.isMovable = false;
            _PF.MyAnimator.SetTrigger("idle");
            _MovieCut.SetBool("MoveCut", true);
        }

        // 명령어 정보를 한 문장씩 추가
        for (int i = 0; i < useEvent.CommandList.Length; i++)
        {
            EventCommandList.Add(useEvent.CommandList[i]);
            EventTypeList.Add(TranslateCommend(i));
        }
        // 다음 대사 있으면 적용
        if (useEvent.nextEvent)
        {
            useEvent.ForcedEvent = useEvent.nextEvent.ForcedEvent;
            useEvent.CommandList = useEvent.nextEvent.CommandList;
            useEvent.nextEvent = useEvent.nextEvent.nextEvent;
        }
        // 다음 대사 없는데 강제면 제거예약
        else
        {
            _isDestroyEvent = true;
        }

    }

    public void EventExit()
    {
        NextCount();
    }

    EventType TranslateCommend(int _count)
    {
        char TargetType;

        TargetType = EventCommandList[_count].ToCharArray()[0];
        EventCommandList[_count] = EventCommandList[_count].Substring(2);

        switch (TargetType)
        {
            case 'O': return EventType.Object   ;
            case 'R': return EventType.Resources;
            case 'P': return EventType.Position ;
            case 'S': return EventType.Sentence ;
            case 'W': return EventType.Wait     ;
            case 'C': return EventType.Create   ;
            case 'D': return EventType.Destroy  ; 
            case 'A': return EventType.Animator ;
            case 'J': return EventType.Jukebox  ;
            case 'V': return EventType.View     ;
        }

        return EventType.Blank;
    }

    void FindEvent()
    {
        // 근처 다이얼로그들
        EventCommand _nearEvent = null;
        float _nearDistance = 5f;

        for (int i = 0; i < transform.childCount - 1; i++)
        {
            if (Vector2.Distance(transform.GetChild(i).position, _PF.transform.position) < _nearDistance)
            {
                _nearEvent = transform.GetChild(i).GetComponent<EventCommand>();
                _nearDistance = Vector2.Distance(transform.GetChild(i).position, _PF.transform.position);
            }
        }
        _selectEvent = _nearEvent;
        // 강제대화면 우선순위(priorityEvent)에 넘김
        if (_nearEvent && _nearEvent.ForcedEvent) { priorityEvent = _nearEvent; }
    }

    void DrawEvent()
    {
        for (int i = 0; i < transform.childCount - 1; i++)
        {
            transform.GetChild(i).GetComponent<SpriteRenderer>().color = Color.white;
            if (transform.GetChild(i).GetComponent<EventCommand>() != _selectEvent)
            {
                transform.GetChild(i).transform.localScale = Vector3.one;
            }
            else
            {
                _selectEvent.transform.localScale = MarkScale;
            }
        }
    }

    void InputEvent()
    {
        if (_selectEvent && Input.GetKeyDown(KeyCode.E))
        {
            _selectEvent.GetComponent<SpriteRenderer>().color = MarkColor;
            ShowEvent(_selectEvent,false);
        }
    }
}
