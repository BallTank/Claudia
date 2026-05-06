using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubPlayerJump : MonoBehaviour
{

    public LayerMask GroundLayer;
    public bool _jumping;
    public bool _jumpable = true;
    public bool _isGround = true;


    public float jumpMax = 2;
    public float _jumpSpeed = 5;
    public float _moveSpeed = 5;
    public float _inputJump;

    public Rigidbody2D _rigid;
    public Transform _groundCheck;


    void Start()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _groundCheck = transform.GetChild(1);
    }
    void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");

        // KYH : 움직일 수 있는 상태면 이동 입력 가능, 이펙트 생성
         Move(horizontal);

    }

    void Update()
    {  
        // 착지 체크
        _isGround = Physics2D.OverlapCircle(_groundCheck.position, .1f, GroundLayer);
        if (_isGround) { _jumpable = true;}

        PlayerJump();
    }
    void PlayerJump()
    {
        // 점프 땅에 닿았을때 점프를 누르면
        if (_jumpable && _isGround && Input.GetAxis("Jump") > 0)
        {
            _jumping = true; _jumpable = false;
            _inputJump = jumpMax;
            _rigid.velocity = Vector2.up * _jumpSpeed;
        }

        if (Input.GetAxis("Jump") > 0 && _jumping)
        {
            if (_inputJump > 0)
            {
                _rigid.velocity = Vector2.up * _jumpSpeed;
                _inputJump -= Time.deltaTime;
            }
        }
        else { _jumping = false; }

        if (Input.GetAxis("Jump") == 0) { _jumping = false; }
    }
    void Move(float horizontal)
    {

        _rigid.velocity = new Vector2(horizontal * _moveSpeed , _rigid.velocity.y );

    }
}
