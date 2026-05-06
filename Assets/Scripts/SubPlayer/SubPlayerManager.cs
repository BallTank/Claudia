using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum PlayerState
{
    IDLE = 0,   // IDLE
    MOVE,       // 이동
    JUMP,       // 점프
    FALL,       // 추락
    PUSH,       // 물건 밀기

    LIGH,       // 번개 (네글자가 수정하기 편함)
    CALL,       // 부르기
    GETT,       // 획득
    HITT,       // 피격
    DEAD        // 사망
}

public class SubPlayerManager : MonoBehaviour
{
    public SubPlayerData PD;
    public PlayerState PState;

    private Rigidbody2D _rigid;
    private SpriteRenderer _renderer;
    private Animator _anim;
    private Transform _groundCheck;

    // state
    [HideInInspector] public bool _movable = true;
    private bool _jumping;
    public bool _jumpable = true;
    public bool _isGround = true;
    public bool _isLandFx = false;
    private bool _flip = true; // true = R

    private float _inputMove;
    private float _inputJump;
    private float _moveSpeed;

    void Start()
    {
        _moveSpeed = PD.moveSpeed;
        _rigid = GetComponent<Rigidbody2D>();
        _renderer = GetComponentInChildren<SpriteRenderer>();
        _anim = GetComponentInChildren<Animator>();
        _groundCheck = transform.GetChild(1);
    }

    // 실제 움직임
    private void FixedUpdate()
    {
        // 착지 체크
        _isGround = Physics2D.OverlapCircle(_groundCheck.position, .1f, PD.GroundLayer);
        if (_isGround) { _jumpable = true; if (!_isLandFx) { Instantiate(PD.LandFX, _groundCheck.position, transform.rotation); _isLandFx = true; } }
        else { _isLandFx = false; }
        // 이동 점프
        if (_movable)
        {
            _inputMove = Input.GetAxis("Horizontal");

            // 이동, 밀기
            if (_inputMove != 0)
            {
                _flip = _inputMove > 0 ? true : false;
                if (Physics2D.Raycast(transform.position, Vector2.right * _inputMove, 0.27f, PD.MovableLayer))
                {
                    _moveSpeed = PD.pushSpeed;
                }
                else { _moveSpeed = PD.moveSpeed; }
            }
            else if (!Input.GetKeyDown(KeyCode.A) && !Input.GetKeyDown(KeyCode.D)) { _moveSpeed = PD.moveSpeed; }

            PlayerJump();
            _rigid.velocity = new Vector2(_inputMove * _moveSpeed, _rigid.velocity.y);
        }
        // 중력
        else { _rigid.velocity = new Vector2(0, _rigid.velocity.y); }
        // 상태 설정
        SetState();
        // 애니메이션 변경
        DrawAnim();
    }

    void Update()
    {

    }

    void PlayerJump()
    {
        // 점프 땅에 닿았을때 점프를 누르면
        if (_jumpable && _isGround && Input.GetAxis("Jump") > 0)
        {
            _jumping = true; _jumpable = false;
            _inputJump = PD.jumpMax;
            _rigid.velocity = Vector2.up * PD.jumpSpeed;
        }

        if (Input.GetAxis("Jump") > 0 && _jumping)
        {
            if (_inputJump > 0)
            {
                _rigid.velocity = Vector2.up * PD.jumpSpeed;
                _inputJump -= Time.deltaTime;
            }
        }
        else { _jumping = false; }

        if (Input.GetAxis("Jump") == 0) { _jumping = false; }
    }

    void CheckPush()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right * _inputMove, 1.5f, PD.MovableLayer);
        if (!hit) { PState = PlayerState.MOVE; }
    }

    void SetState()
    {
        // 이동, 밀기
        if (PState != PlayerState.JUMP)
        {
            if (_inputMove != 0)
            {
                PState = PlayerState.MOVE;
                RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right * _inputMove, 0.27f, PD.MovableLayer);
                if (hit) { PState = PlayerState.PUSH; }
                else { PState = PlayerState.MOVE; }
            }
            else if (!Input.GetKeyDown(KeyCode.A) && !Input.GetKeyDown(KeyCode.D)) { PState = PlayerState.IDLE; }
        }

        if (_jumping) { PState = PlayerState.JUMP; }

        if (PState == PlayerState.JUMP || PState == PlayerState.IDLE)
        {
            if (!_isGround && _rigid.velocity.y < 0) { PState = PlayerState.FALL; }
        }
    }


    void DrawAnim()
    {
        // 이미지 플립
        _renderer.flipX = !_flip;
        _anim.SetInteger("PState", (int)PState);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Creature")
        {
            PState = PlayerState.HITT;
        }
    }

}
