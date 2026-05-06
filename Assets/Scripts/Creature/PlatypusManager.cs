using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatypusManager : MonoBehaviour
{
    Animator _anim;
    Vector2 _startPos;
    Vector2 _endPos;
    GameObject _player;
    BoxCollider2D _boxCol;

    bool _flip;
    bool _left = true;

    public float JumpForce = 17f;
    public float moveSpeed = 4f;
    public float sturnTime = 4f;
    private float _sturnTime = 0f;
    [HideInInspector]
    public bool isStepped; // 밟혔는가? 플레이어에서
    [HideInInspector]
    public bool isSturn; // 번개에 맞았는가?

    void Start()
    {
        _anim = GetComponentInChildren<Animator>();
        _player = PlayerManager.Instance.gameObject;
        _boxCol = GetComponent<BoxCollider2D>();
        _startPos = transform.GetChild(1).position;
        _endPos = transform.GetChild(2).position;
        Destroy(transform.GetChild(1).gameObject);
        Destroy(transform.GetChild(2).gameObject);
    }

    void Update()
    {
        // SetAnim
        _anim.SetBool("Hard", isStepped);

        // 공격 당하지 않았으면 이동
        if (!isStepped && !isSturn) { Move(); _boxCol.isTrigger = true; }
        else { _boxCol.isTrigger = false; }
    }

    private void FixedUpdate()
    {
        if (isSturn) { _sturnTime += Time.deltaTime; }
        if (_sturnTime >= sturnTime) { _anim.SetBool("Shock", false); _sturnTime = 0; }
    }
    void Move()
    {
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
    }

    void Flip()
    {
        _flip = !_flip;
        Vector3 theScale = transform.GetChild(0).localScale;
        theScale.x *= -1;
        transform.GetChild(0).localScale = theScale;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Lightning")
        {
            _anim.SetBool("Shock", true); isSturn = true;
        }
    }
}
