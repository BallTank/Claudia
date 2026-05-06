using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RecannonManager : MonoBehaviour
{
    public GameObject Bullet;
    public GameObject FxPop;
    public int bulletSpeed;

    // Gauge
    public float gaugeMax; // 최대 게이지
    public float gaugeSpeed; // 자동 차지 속도
    public float gaugeCharge; // 쓰레기 개당 게이지
    private float _gaugeCurrent; // 현재 게이지

    // color
    public Color defalutColor;
    public Color MaxColor;

    private ButtonPlatformManager _BPM;
    private Animator _anim;
    private Image _UI;
    private GameObject _AttackUI;

    private float _timer;
    private int Progress;
    // 0: 정면 대기
    // 1: 장전 대기
    // 2: 발사

    void Start()
    {
        _timer = 0;
        _BPM = GetComponent<ButtonPlatformManager>();
        _anim = GetComponent<Animator>();
        _UI = transform.GetChild(transform.childCount - 2).GetChild(1).GetComponent<Image>();
        if (_UI.name != "Fill") { Debug.LogError("차는 UI 이미지가 아닙니다."); }
        _AttackUI = transform.GetChild(transform.childCount - 1).gameObject;
    }

    private void FixedUpdate()
    {
        if (_timer < 1) { _timer += Time.deltaTime; }
        if (gaugeMax >= _gaugeCurrent) _gaugeCurrent += Time.deltaTime * gaugeSpeed;
    }

    void Update()
    {
        // Draw Gauge
        _UI.fillAmount = _gaugeCurrent / gaugeMax;
        if(_gaugeCurrent >= gaugeMax) { _UI.color = MaxColor; _AttackUI.SetActive(true); }
        else { _UI.color = defalutColor; _AttackUI.SetActive(false); }

        switch (Progress)
        {
            case 0: // 정면 대기
                if (_timer >= 1) { Progress++; _anim.SetInteger("Progress", Progress); }
                break;
            case 1: // 장전 대기
                LoadState();
                if (_BPM._allPushed && !_BPM._isCreate && _gaugeCurrent >= gaugeMax) { _BPM._isCreate = true; Progress++; _anim.SetInteger("Progress", Progress); }
                break;
            case 2: // 발사
                _gaugeCurrent = 0;
                break;
        }
    }

    void LoadState()
    {
        // 쓰레기를 담으면 게이지증가, 쓰레기 제거
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position + Vector3.up, 0.2f);
        {
            for(int i=0; i<colliders.Length;i++)
            {
                if(colliders[i].tag=="CloudMovable"|| colliders[i].tag == "Movable")
                {
                    _gaugeCurrent += gaugeCharge;
                    Destroy(colliders[i].gameObject);
                }
            }
        }
    }

    public void AnimFire()
    {
        var _bullet = Instantiate(Bullet, transform.position, transform.rotation);
        Instantiate(FxPop, _bullet.transform.position, transform.rotation);
        _bullet.GetComponent<Rigidbody2D>().AddForce(Vector2.right * bulletSpeed * 100);
        Destroy(_bullet, 5f);
        _gaugeCurrent = 0;
        _timer = 0;
        Progress = 0; _anim.SetInteger("Progress", Progress);
    }
}
