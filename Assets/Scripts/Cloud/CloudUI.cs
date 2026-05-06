using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CloudUI : MonoBehaviour
{

    private float scroll = 0;

    public bool isPop;

    public float scrollTime;
    private float _time;

    private CloudManager _CM;
    private Animator _ani;
    private int _skillCount; // 스킬 개수

    // 좌측 상단 UI
    private Image CloudGauge;
    private Image CloudIcon;
    public Color[] gaugeColor;
    private Color[] _DrawingGaugeColor;
    public Sprite[] skillIcon;
    private Sprite[] _DrawingSkillIcon;

    // 구름을 따라다니는 UI
    public Sprite[] Icons; // 3은 자물쇠
    private Sprite _selectImg;
    private Sprite _defaultImg;
    public Color selectColor;
    public Color defaultColor;
    


    void Start()
    {
        _selectImg = transform.GetChild(0).GetComponent<Image>().sprite;
        _defaultImg = transform.GetChild(1).GetComponent<Image>().sprite;


        for (int i = 0; i < transform.childCount; i++)
        { transform.GetChild(i).GetChild(0).GetComponent<Image>().sprite = Icons[3]; }

        _time = scrollTime;
        _ani = GetComponent<Animator>();
        _ani.SetBool("Active", false);
        _CM = GameObject.Find("Cloud").GetComponent<CloudManager>();
        _skillCount = System.Enum.GetValues(typeof(CloudSkill)).Length-1;

        CloudGauge = GameObject.Find("CloudGauge").transform.GetChild(0).GetComponent<Image>();
        CloudIcon = GameObject.Find("CloudGauge").transform.GetChild(1).GetComponent<Image>();

        _DrawingSkillIcon = new Sprite[System.Enum.GetValues(typeof(CloudSkill)).Length];
        for (int i = 0; i < _DrawingSkillIcon.Length; i++)
        {
            _DrawingSkillIcon[i] = skillIcon[i + _DrawingSkillIcon.Length];
        }
        _DrawingGaugeColor = new Color[System.Enum.GetValues(typeof(CloudSkill)).Length];
        for (int i = 0; i < _DrawingGaugeColor.Length; i++)
        {
            _DrawingGaugeColor[i] = gaugeColor[i + _DrawingGaugeColor.Length];
            //Debug.Log(_DrawingGaugeColor[i].a +" ,"+gaugeColor[i + _DrawingGaugeColor.Length]);
        }

    }

    void Update()
    {
        InputScroll();
        ScrollTime();
        DrawImage();
        SettingGetSkills();
        DrawGauge();
    }

    void LateUpdate()
    {
        if (_time >= scrollTime) { _ani.SetBool("Active", false); isPop = false; }
        else { _ani.SetBool("Active", true); }

        _time += Time.deltaTime;
    }

    void InputScroll()
    {
        scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            if (!isPop) { isPop = true; }
            else
            {
                if (scroll > 0)
                {
                    if (_CM.CSkill != (CloudSkill)_skillCount) { _CM.CSkill++; }
                    else { _CM.CSkill = 0; }
                }
                else
                {
                    if (_CM.CSkill != 0) { _CM.CSkill--; }
                    else { _CM.CSkill = (CloudSkill)_skillCount; }
                }
            }
        }
    }

    void ScrollTime()
    {
        if (scroll != 0) { _time = 0; }

    }

    void DrawImage()
    {
        for(int i =0; i<transform.childCount;i++)
        {
            transform.GetChild(i).localScale = Vector3.one;
            transform.GetChild(i).GetComponent<Image>().sprite = _defaultImg;
            transform.GetChild(i).GetChild(0).GetComponent<Image>().color = defaultColor;

            if (transform.GetChild(i).name == _CM.CSkill.ToString())
            {
                // 선택 된 아이콘의 크기 이미지 변경
                transform.GetChild(i).localScale = Vector3.one + Vector3.right * 0.3f + Vector3.up * 0.3f;
                transform.GetChild(i).GetComponent<Image>().sprite = _selectImg;
                transform.GetChild(i).GetChild(0).GetComponent<Image>().color = selectColor;
            }
        }
    }

    void SettingGetSkills()
    {
        for (int i = 0; i < _CM.getSkill.Length; i++)
        {
            if (_CM.getSkill[i])
            {
                transform.GetChild(i).GetChild(0).GetComponent<Image>().sprite = Icons[i];
                _DrawingSkillIcon[i] = skillIcon[i];
                _DrawingGaugeColor[i] = gaugeColor[i];
            }
        }
    }

    void DrawGauge()
    {
        switch(_CM.CSkill)
        {
            case CloudSkill.LIGHT: CloudGauge.fillAmount = _CM.gaugeLight / 110 + 0.1f; CloudGauge.color = _DrawingGaugeColor[0]; CloudIcon.sprite = _DrawingSkillIcon[0]; break;
            case CloudSkill.RAIN: CloudGauge.fillAmount = _CM.gaugeRain / 110 + 0.1f; CloudGauge.color = _DrawingGaugeColor[1]; CloudIcon.sprite = _DrawingSkillIcon[1]; break;
            case CloudSkill.BOX: CloudGauge.fillAmount = _CM.gaugeBox / 110 + 0.1f; CloudGauge.color = _DrawingGaugeColor[2]; CloudIcon.sprite = _DrawingSkillIcon[2]; break;
        }
    }
    
}
