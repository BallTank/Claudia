using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class WhaleManager : MonoBehaviour
{
    [Header("Basic Stat")] [Space(1)]
    // 기본 정보
    public float HP;
    public float excitHP;
    public float Damage;
    public float fishSpeed;
    
    // 진행 상황
    private int _progress = 0;
    private float _progressTime = 0;

    [Space(8)]
    [Header("State Time")] [Space(1)]
    // 상황별 시간
    public float N_IdleTime;
    public float N_ObjectTime;
    public float N_SpecialTime;
    public float Ex_IdleTime;
    public float Ex_ObjectTime;
    public float Ex_SpecialTime;

    // 지금 사용중인 기준
    private float _IdleTime;
    private float _ObjectTime;
    private float _SpecialTime;
    
    [Space(8)]
    [Header("Dialogue")] [Space(1)]
    // 대사
    public EventCommand Dialogues;
    public float speakingTime;

    private float _lastSpeak;
    private bool _isSpeak;
    private bool _isEx;
    
    [Space(8)]
    [Header("Use Objects")] [Space(1)]
    public GameObject _damagedFx;
    public GameObject _createFx;
    public GameObject _FishFx;
    public GameObject[] AttackObject; // 0은 가불공격
    private Vector2[] _SpawnPos;

    private Animator _anim;
    private EventManager _EM;

    [Space(8)]
    [Header("Sound")] [Space(1)]
    public AK.Wwise.Event AttackEvent = new AK.Wwise.Event(); // 공격
    public AK.Wwise.Event WaterEvent = new AK.Wwise.Event(); // 오브젝트
    public AK.Wwise.Event DamageEvent = new AK.Wwise.Event(); // 오브젝트


    private void Start()
    {
        _anim = GetComponent<Animator>();
        _EM = EventManager.Instance;
        // 오브젝트 스폰 포지션 설정
        _SpawnPos = new Vector2[transform.GetChild(1).childCount];
        for (int i = 0; i < transform.GetChild(1).childCount; i++)
        { _SpawnPos[i] = transform.GetChild(1).GetChild(i).position; }
        _IdleTime = N_IdleTime;
        _ObjectTime = N_ObjectTime;
        _SpecialTime = N_SpecialTime;
    }
    private void Update()
    {
        if (_lastSpeak >= speakingTime) { _lastSpeak = 0; _EM.EventExit(); }

        BossProgress();

    }
    private void FixedUpdate()
    {
        if (_isSpeak) { _lastSpeak += Time.deltaTime; }
        
        // progress
        _progressTime += Time.deltaTime;
    }


    void BossProgress()
    {
        switch (_progress)
        {
            // IDLE
            case 0:
                if (_progressTime >= _IdleTime) {  _progressTime = 0;_progress++; }
                break;
            // OBJ
            case 1:
                if (_progressTime >= _ObjectTime)
                {
                    _anim.SetBool("_isAttack", true);
                    _progressTime = 0;
                    _progress++;
                }
                break;
            // IDLE
            case 2:
                if (_progressTime >= _IdleTime) { _progressTime = 0; _progress++; }
                break;
            // SPECIAL
            case 3:
                if (_progressTime >= _SpecialTime)
                {
                    _anim.SetBool("_isSpecial", true);
                    _progressTime = 0;
                    _progress = 0;
                }
                break;
            // DEAD
            case 4:
                break;
        }
    }

    public void SpawnAttackObject()
    {
        _anim.SetBool("_isAttack", false);
        var obj = Instantiate<GameObject>(AttackObject[Random.Range(1, AttackObject.Length)], _SpawnPos[Random.Range(1, _SpawnPos.Length)], transform.rotation);
        Instantiate<GameObject>(_createFx, obj.transform.position, transform.rotation);
    }
    public void SpecialAttackObject()
    {
        _anim.SetBool("_isSpecial", false);
        var fish = Instantiate<GameObject>(AttackObject[0], _SpawnPos[0], transform.rotation);
        Instantiate<GameObject>(_FishFx, _SpawnPos[0]+Vector2.up*0.5f, transform.rotation);
        Destroy(fish, 10f);
        fish.GetComponent<Rigidbody2D>().AddForce(Vector2.left * fishSpeed);
    }

    public void AnimDamageExit() { _anim.SetBool("_isDamage", false); }
    public void AnimExExit() { _anim.SetBool("_isEx", false); }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Lightning")
        {
            // 데미지를 입고 오브젝트 콜라이더 삭제
            HP -= Damage;
            // 체력이 0이하면 죽음
            if (HP <= 0) { _progress = 4; _anim.SetTrigger("_isDead"); GetComponent<BoxCollider2D>().enabled = false; this.enabled = false; }

            // 흥분상태가 아닐때
            if (!_isEx)
            {
                // 피가 적으면 흥분상태로 변경, 시간 재설정
                if (HP <= excitHP)
                {
                    // 흥분대사
                    if (!_EM.isEventing) { _EM.ShowEvent(Dialogues, true); _isSpeak = true; }
                    _isEx = true;
                    _anim.SetBool("_isEx", true);
                    _IdleTime = Ex_IdleTime;
                    _ObjectTime = Ex_ObjectTime;
                    _SpecialTime = Ex_SpecialTime;
                }
            }

            var fx = Instantiate(_damagedFx, collision.transform.position, transform.rotation);
            Destroy(fx, 3);
            _anim.SetBool("_isDamage", true);
            Destroy(collision.transform.GetComponent<BoxCollider2D>());
        }
    }
    public void SoundAttack() { AttackEvent.Post(gameObject); }
    public void SoundWater() { WaterEvent.Post(gameObject); }
    public void SoundDamage() { DamageEvent.Post(gameObject); }
}
