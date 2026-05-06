using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class CloudSkillItem : MonoBehaviour
{
    private CloudManager _CM;
    private Animator _Anim;
    private PlayerManager _Player;

    private GameObject _PopupUI;
    private Animator _PopupAnim;
    private bool _Active;
    private bool _isTime;
    private float _time;
    private int _count;

    private SoundObject _SO;

    public CloudSkill CSkill;
    public GameObject Fx_TextGet;

    private void Start()
    {
        _time = 1.2f;
        _SO = GetComponent<SoundObject>();
        _Player = PlayerManager.Instance.GetComponent<PlayerManager>();
        _CM = GameObject.Find("Cloud").GetComponent<CloudManager>();
        if (GetComponent<Animator>())
        {
            _Anim = GetComponent<Animator>();
            _Anim.SetInteger("SkillNum", (int)CSkill);
        }
        _PopupUI = GameObject.Find("UICanvas").transform.GetChild(2).gameObject;
        if (_PopupUI.name != "PopupSkill") { Debug.LogError("자식 순서가 바뀌었습니다."); }
        _PopupAnim = _PopupUI.transform.GetChild((int)CSkill).GetComponentInChildren<Animator>();
        if (CSkill == CloudSkill.RAIN) { _count = 2; }
        else { _count = 3; }
    }
    private void FixedUpdate()
    {
        if(_isTime)
        {
            _time -= Time.deltaTime;
            if (_time <= 0) { _Active = true; _PopupUI.SetActive(true); }
        }

    }
    private void Update()
    {
        if(_Active)
        {
            _PopupUI.transform.GetChild((int)CSkill).gameObject.SetActive(true);
            
            if (_count >= 0) { _PopupUI.transform.GetChild((int)CSkill).GetChild(_count).gameObject.SetActive(true); }
            else { Destroy(gameObject); }
            // 넘기기
            if (Input.GetKeyDown(KeyCode.Space))
            {
                _count--; 
                _PopupAnim.SetBool("Active", false);
            }
            if (!_PopupUI.activeSelf) { CloseButton(); Destroy(gameObject); }
        }
    }

    public void CloseButton()
    {
        for (int i = 0; i < System.Enum.GetValues(typeof(CloudSkill)).Length; i++) { _PopupUI.transform.GetChild(i).gameObject.SetActive(false); }
        _PopupUI.SetActive(false); _Player.isMovable = true; _isTime = false; _Active = false; _time = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            _SO.AniSound();
            // 플레이어 아이템 획득 애니메이션
            _Player.isMovable = false;
            _Player.isGet = true;
            _Player.MyAnimator.SetFloat("speed",0);
            _Player.MyRigidbody2D.velocity = Vector2.zero;
            _Player.MyAnimator.ResetTrigger("jump");
            _Player.MyAnimator.SetTrigger("get");
            Instantiate(Fx_TextGet, _Player.transform.position + Vector3.up * 3, transform.rotation);
            _isTime = true;
            Destroy(GetComponent<BoxCollider2D>());
            // 해당하는 스킬을 해금
            _CM.getSkill[(int)CSkill] = true;
            _Anim.SetBool("Exit", true);
        }

    }
}
