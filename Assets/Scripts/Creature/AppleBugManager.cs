using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppleBugManager : MonoBehaviour
{
    Animator _anim;
    Vector2 _startPos;
    Vector2 _endPos;

    bool _down = true;
    float _time = 0;

    [HideInInspector]
    public bool isShock;

    public float StunTime = 2;
    public float moveSpeed = 1f;

    void Start()
    {
        _anim = GetComponentInChildren<Animator>();

        _startPos = transform.GetChild(1).position;
        _endPos = transform.GetChild(2).position;
        Destroy(transform.GetChild(1).gameObject);
        Destroy(transform.GetChild(2).gameObject);
        
    }

    private void FixedUpdate() { if (isShock) { _time += Time.deltaTime; } }

    void Update()
    {
        // setAnim()
        _anim.SetBool("Shock", isShock);
        GetComponent<BoxCollider2D>().enabled = !isShock;

        // 전기 받지 않았다면 움직임
        if (!isShock) { Move(); }

        // 받았다면 초세기
        else { if (_time >= StunTime) { isShock = false; _time = 0; } }
    }

    void Move()
    {
        if (_down)
        {
            transform.position += -Vector3.up * moveSpeed * Time.deltaTime;
            if (Vector2.Distance(transform.position, moveSpeed > 0 ? _startPos : _endPos) <= 0.5f) { _down = false; }
        }
        else
        {
            transform.position += Vector3.up * moveSpeed * Time.deltaTime;
            if (Vector2.Distance(transform.position, moveSpeed > 0 ? _endPos : _startPos) <= 0.5f) { _down = true ; }
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Lightning") { isShock = true;  }
    }
}
