using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ActiveType
{
    Signal = 0,
    Create,
    Rotate,
    Updown,
}
// 자식의 버튼이 다 눌렸으면 오브젝트생성 or 애니메이션 재생
public class ButtonPlatformManager : MonoBehaviour
{
    [Tooltip("실행 타입")]
    public ActiveType AType;
    [Tooltip("생성 or 작동 오브젝트 or 회전 애니메이터")]
    public List<GameObject> Objects;

    // Create : 오브젝트 생성
    // Rotate :오브젝트 회전
    // Updown :오브젝트 왕복
    [Tooltip("Create : 최대 생성 개수")]
    public int ObjCount;

    [Tooltip("최대 생명 or 높이 (0은 불멸)")]
    public float maxState; // 최대 회전 or 높이
    [Tooltip("이동속도")]
    public float powStat; // 왕복 회전 속도

    public GameObject _Fx;
    public bool _isFx;

    // All
    [HideInInspector]
    public bool[] _isPushed;
    [HideInInspector]
    public bool _allPushed;
    public AK.Wwise.Event SoundEvent = new AK.Wwise.Event();

    // Create & Signal
    [HideInInspector]
    public bool _isCreate;

    // rotate
    private List<Animator> _anims;


    void Start()
    {
        // 버튼 수 파악
        int count = 0;

        for (int i = 0; i < transform.childCount; i++)
        { if (transform.GetChild(i).GetComponent<ButtonPlatform>()) { count++; } }

        _isPushed = new bool[count];

        switch (AType)
        {
            case ActiveType.Create:  break;
            case ActiveType.Rotate:
                foreach (GameObject G in Objects) { _anims.Add(G.GetComponent<Animator>()); }
                break;
            case ActiveType.Updown:  break;
        }

    }
    
    void Update()
    {
        // 전부 눌렸는지 체크
        PushCheck();

        switch (AType)
        {
            case ActiveType.Signal: SignalType(); break;
            case ActiveType.Create: CreateType(); ObjectCount(); break;
            case ActiveType.Rotate: RotateType(); break;
            case ActiveType.Updown: UpdownType(); break;
        }

    }
    void PushCheck()
    {

        _allPushed = false;
        for (int i = 0; i < _isPushed.Length; i++)
        {
            if (!_isPushed[i]) return;
            if (i == _isPushed.Length - 1) { _allPushed = true; }
        }
    }

    void SignalType()
    {
        // 다 눌렸다면
        if (!_allPushed)
        {
            _isCreate = false;
        }
    }

        void CreateType()
    {
        // 다 눌렸다면
        if (_allPushed)
        {
            if (!_isCreate)
            {
                _isCreate = true;
                GameObject temp = Instantiate<GameObject>
                    (Objects[Random.Range(0, Objects.Count)],
                    transform.GetChild(transform.childCount - 1).position,
                    transform.rotation,
                    transform.GetChild(transform.childCount - 1));
                if (_Fx) { Instantiate<GameObject>(_Fx, temp.transform.position, transform.rotation); SoundEvent.Post(temp);}
                if (maxState != 0) { Destroy(temp, maxState); }


            }
        }
        // 눌리지 않았다면
        else { _isCreate = false; }
    }

    // 생성된 오브젝트가 일정 수를 넘었다면 제거
    void ObjectCount()
    {
        if (transform.GetChild(transform.childCount - 1).childCount > ObjCount)
        {
            Destroy(transform.GetChild(transform.childCount - 1).GetChild(0).gameObject);
        }
    }


    void RotateType()
    {
        foreach (Animator anim in _anims) { anim.SetBool("Pushed", _allPushed); }
    }

    void UpdownType()
    {
        // 누르면 올라감
        if (maxState > 0)
        {       
            // 다 눌렸다면 더 올라갈 수 있다면 올라감
            if (_allPushed) { foreach (GameObject G in Objects) { if (G.transform.localPosition.y < maxState) { G.transform.position += Vector3.up * powStat * Time.deltaTime; } else { SoundEvent.Stop(G); } } }
            // 눌리지 않았다면 0까지 내려감
            else { foreach (GameObject G in Objects) { if (G.transform.localPosition.y > 0) { G.transform.position += Vector3.down * powStat * Time.deltaTime; } } }
        }

        // 누르면 내려감
        else
        {
            // 다 눌렸다면 더 내려갈 수 있다면 내려감
            if (_allPushed) { foreach (GameObject G in Objects) { if (G.transform.localPosition.y > maxState) { G.transform.position += Vector3.down * powStat * Time.deltaTime; } else { SoundEvent.Stop(G); } } }
            // 눌리지 않았다면 0까지 올라감
            else { foreach (GameObject G in Objects) { if (G.transform.localPosition.y < 0) { G.transform.position += Vector3.up * powStat * Time.deltaTime; } } }
        }

        // 다 눌렸다면 위치에 이펙트
        if (_allPushed && !_isFx)
        {
            foreach (GameObject G in Objects)
            {
                if (_Fx) { Instantiate<GameObject>(_Fx, G.transform.GetChild(0).position, transform.rotation); _isFx = true; SoundEvent.Post(G);}
                
            }
        }
        else if(!_allPushed)
        {
            _isFx = false;
            foreach (GameObject G in Objects) { SoundEvent.Stop(G); }
        }

    }
}
