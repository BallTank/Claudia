using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderManager : MonoBehaviour
{
    Transform _player;
    LineRenderer _line;
    Animator _anim;
    Vector2 _upPos;
    Vector2 _downPos;

    public float distance;
    public float moveSpeed;

    private float _time;
    private bool _isAttack;
    private bool _isDown = true; 
    private bool _isOnes; // 위에서 한번 내려갔는지 체크

    private bool _isShock;

    public AK.Wwise.Event AttackEvent = new AK.Wwise.Event();
    private bool _isSound;
    // Start is called before the first frame update
    void Start()
    {
        _player = PlayerManager.Instance.transform;
        _line = GetComponent<LineRenderer>();
        _anim = GetComponentInChildren<Animator>();

        _upPos = transform.GetChild(1).position;
        _downPos = transform.GetChild(2).position;
        Destroy(transform.GetChild(1).gameObject);
        Destroy(transform.GetChild(2).gameObject);

        _line.SetPosition(0, _upPos);
        _line.SetPosition(1, _upPos);
    }

    void Update()
    {
        // 플레이어가 가까우면 움직임
        if (Vector2.Distance(_upPos, _player.transform.position) <= distance) { _isAttack = true; }
        if (_isAttack&&!_isShock) { Move(); }

        // 애니메이션 세팅
        SetAnim();

    }

    void Move()
    {
        _line.SetPosition(1, transform.position);
        transform.position = Vector3.Slerp(_upPos, _downPos, _time);

        if (_isDown)
        {
            if (!_isSound) { AttackEvent.Post(gameObject); _isSound = true; }
            _time -= Time.deltaTime;
            if (Vector2.Distance(transform.position, _upPos) <= 0.5f) { if (!_isOnes) { _isDown = false; } else { _isAttack = false;_isOnes = false; } }

        }
        else
        {
            _isSound = false;
               _time += Time.deltaTime * moveSpeed;
            if (Vector2.Distance(transform.position, _downPos) <= 0.5f) { _isDown = true; _isOnes = true; }
        }
    }

    void SetAnim()
    {
        _anim.SetBool("isDown", _isDown);
        _anim.SetBool("isAttack", _isAttack);
        _anim.SetBool("isShock", _isShock);
    }


    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Lightning") { _isShock = true; transform.tag = "Untagged"; }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.tag == "Lightning") { _isShock = false; }
    }
}
