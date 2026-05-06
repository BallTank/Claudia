using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeManager : MonoBehaviour
{
    public GameObject Fx;
    private GameObject _Fx;

    public float speed;
    public float jump;
    public bool isRight;

    public float timeTurn;
    private float _time;

    private bool _isGround;
    private bool _isJump;

    private Animator _anim;
    private bool _animDown;

    private void Start()
    {
        _anim = GetComponentInChildren<Animator>();

        // flip
        if (0 > speed)
        {
            Vector3 theScale = transform.GetChild(0).localScale;
            theScale.x *= -1;
            transform.GetChild(0).localScale = theScale;
        }
    }
    private void FixedUpdate()
    {
        _time += Time.deltaTime;
    }
    void Update()
    {
        // 바닥 : 레이캐스트
        SetGround();

        // 자동점프 : 땅에 닿은 상태에서만 점프를 허용한다.
        // 자동이동 : 점프했을때만 이동을 허용한다.
        if (_isGround) { AutoJump(); _animDown = false; _time = 0; if (!_Fx) { CreateFx(); } }
        else { AutoMove(); }


        // 애니메이션 : 파라미터 설정
        SetAnimation();
    }

    void SetGround()
    {
        int layerMask = (-1) - ((1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("UI")));
        RaycastHit2D hit = Physics2D.Raycast(transform.GetChild(0).position, -Vector3.up, 0.5f, layerMask);

        if (hit && hit.transform.gameObject.layer == 8 ||
            hit && hit.transform.gameObject.layer == 13) { _isGround = true; _isJump = false; }
    }

    void AutoMove()
    {
        if (isRight) { transform.position += Vector3.right * Time.deltaTime * speed; }
        else { transform.position += Vector3.left * Time.deltaTime * speed; }
    }

    void AutoJump() { if (!_isJump) { GetComponent<Rigidbody2D>().velocity = new Vector2(GetComponent<Rigidbody2D>().velocity.x, jump); _isJump = true; _isGround = false;  } }

    void SetAnimation()
    {
        if (_time >= timeTurn) { _animDown = true; }

        _anim.SetBool("Down", _animDown);
    }

    void CreateFx() { _Fx = Instantiate<GameObject>(Fx, transform.position, transform.rotation); }

    private void OnTriggerEnter2D(Collider2D col)
    {
        // if (col.tag == "Lightning") { _shock = true; }
    }
}
