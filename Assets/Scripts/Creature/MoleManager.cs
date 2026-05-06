using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoleManager : MonoBehaviour
{
    Transform _player;
    Animator _anim;
    Vector2 _startPos;
    Vector2 _endPos;
    float _time;
    bool _flip;
    bool _move = true;
    bool _left = true;
    bool _shock;
    public bool headSpin;


    public float idleTime = 3f;
    public float moveSpeed = 1f;
    public float attackDistance = 5f;
    public int attackDamage = -1;  // must click the button "Reset" in Inspector

    // n초 Idle경과 하면
    // end 쪽으로 Move (Down 애니메이션 딜레이)
    //  end쪽에 도착하면 start쪽으로 move
    // 위에 주디가 있으면 Up
    // n초 경과하면 Down
    
    void Start()
    {
        _player = GameObject.Find("Player").transform;
        _anim = GetComponentInChildren<Animator>();

        _startPos = transform.GetChild(1).position;
        _endPos = transform.GetChild(2).position;
        Destroy(transform.GetChild(1).gameObject);
        Destroy(transform.GetChild(2).gameObject);
    }
    void FixedUpdate()
    {
        SetAnim();
        _time += Time.deltaTime;

        // 활동상태
        if (!_shock && !headSpin) { Activity(); }
        // 죽은 상태
        else { _anim.SetLayerWeight(0, 0); _anim.SetLayerWeight(1, 1); GetComponent<BoxCollider2D>().enabled = false; }
    }

    void Activity()
    {
        // Move
        if (_move && _time >= 1.7f)
        {
            // 이동중 무적
            GetComponent<BoxCollider2D>().enabled = false;

            // 이동
            if (_left)
            {
                if (_flip) { Flip(); }
                transform.position += -Vector3.right * moveSpeed * Time.deltaTime;
                if (Vector2.Distance(transform.position, _startPos) <= 0.5f) { _left = false; }
            }
            else
            {
                if (!_flip) { Flip(); }
                transform.position += Vector3.right * moveSpeed * Time.deltaTime;
                if (Vector2.Distance(transform.position, _endPos) <= 0.5f) { _left = true; }
            }
            // 주디가 오면 공격
            if (Vector2.Distance(transform.position, _player.position) <= attackDistance) { _time = 0; _move = false; }

        }
        // Idle (공격)
        else
        {
            // 공격중 맞을 수 있음
            GetComponent<BoxCollider2D>().enabled = true;

            // 시간이 다 되고 플레이어가 멀어지면 이동
            if (_time >= idleTime && Vector2.Distance(transform.position, _endPos) <= 0.5f) { _time = 0; _move = true; }
        }

    }

    void SetAnim()
    {
        _anim.SetBool("Move", _move);
        _anim.SetBool("Shock", _shock);
        _anim.SetBool("HeadSpin", headSpin);
    }

    void Flip()
    {
        _flip = !_flip;
        Vector3 theScale = transform.GetChild(0).localScale;
        theScale.x *= -1;
        transform.GetChild(0).localScale = theScale;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Lightning") {  _shock = true; }
    }
}
