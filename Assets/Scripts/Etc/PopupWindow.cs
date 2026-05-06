using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopupWindow : MonoBehaviour
{
    private static PopupWindow instance;
    public static PopupWindow Instance
    {
        get
        {
            if (instance == null) { instance = GameObject.FindObjectOfType<PopupWindow>(); }
            return instance;
        }
    }

    public Vector3 MarkScale; // 확인가능 표시 스케일
    public Color MarkColor;   // 확인가능 표시 색상
    
    [HideInInspector]
    public GameObject _WindowUI; // 윈도우 UI

    private SpriteRenderer[] _Marks; // worldSpace
    private SpriteRenderer _selectMark; // 선택된 이미지
    private PlayerManager _PM;
    private Transform _player;

    private Font _font1;
    public Text text1;
    public Text text2;

    private void Awake()
    {
        if(text1)
        {
            _font1 = text1.font;
            _font1.RequestCharactersInTexture(text1.text, text1.fontSize, text1.fontStyle);
            _font1.RequestCharactersInTexture(text2.text, text2.fontSize, text2.fontStyle);
        }
    }

    private void Start()
    {
        // 출력 UI 설정
        _WindowUI = transform.GetChild(transform.childCount - 1).gameObject;
        _WindowUI.SetActive(false);

        // 마크 탐색
        _Marks = new SpriteRenderer[transform.childCount - 1];
        for (int i = 0; i < _Marks.Length; i++) { _Marks[i] = transform.GetChild(i).GetComponent<SpriteRenderer>(); }

        // 플레이어 탐색
        _PM = PlayerManager.Instance;
        _player = _PM.transform;
    }
    private void Update()
    {
        // 보고있지 않으면
        if(!_WindowUI.activeSelf)
        {
            // 탐색
            // 그리기
            // 입력 확인
            FindWindow();
            DrawMark();
            InputWindow();
        }
        else { if (Input.GetKeyDown(KeyCode.Escape)) { ExitButton(); } }
    }

    void FindWindow()
    {
        SpriteRenderer _nearMark = null;
        float _nearDistance = 5;

        for (int i = 0; i < _Marks.Length; i++)
        {
            if (Vector2.Distance(transform.GetChild(i).position, _player.position) < _nearDistance)
            {
                _nearMark = transform.GetChild(i).GetComponentInChildren<SpriteRenderer>();
                _nearDistance = Vector2.Distance(transform.GetChild(i).position, _player.position);
            }
        }
        _selectMark = _nearMark;
    }
    void DrawMark()
    {
        for (int i = 0; i < _Marks.Length; i++)
        {
            _Marks[i].color = Color.white;
            _Marks[i].transform.localScale = _Marks[i] != _selectMark ? Vector3.one : MarkScale;
        }
    }
    void InputWindow()
    {
        // 입력 받고 선택 된 UI가 있고 대화와 겹치지 않았으면 실행
        if (Input.GetKeyDown(KeyCode.E) && _selectMark && !DialogueManager.Instance._selectDialogue && !EventManager.Instance._selectEvent)
        {
            // 마크 색 변경
            _selectMark.color = MarkColor;
            // 윈도우 활성화 이미지 변경
            _WindowUI.transform.GetChild(_selectMark.transform.GetSiblingIndex()).gameObject.SetActive(true);
            // 윈도우 활성화
            _WindowUI.SetActive(true);
            _PM.isMovable = false;
        }
    }

    public void ExitButton()
    {
        _WindowUI.transform.GetChild(_selectMark.transform.GetSiblingIndex()).gameObject.SetActive(false);
        _PM.isMovable = true;
        _selectMark = null;
        _WindowUI.SetActive(false);
    }
}
