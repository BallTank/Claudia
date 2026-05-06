using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EarthwormManager : MonoBehaviour
{
    // n초 간격으로 오르내림
    public float frequency;
    public float downSpeed;
    public float upSpeed;

    Animator _anim;
    Vector2 _DownPos;
    Vector2 _upPos;

    private bool _isUp;
    private float _time;

    private void Start()
    {
        _anim = GetComponentInChildren<Animator>();

        _DownPos = transform.GetChild(1).position;
        _upPos = transform.GetChild(2).position;
        Destroy(transform.GetChild(1).gameObject);
        Destroy(transform.GetChild(2).gameObject);        
    }
    private void FixedUpdate()
    {
        _time += Time.deltaTime;
    }

    private void Update()
    {
        // 아래에 있는 상태면
        if (!_isUp)
        {
            // 위에 도달하지 않았다면 
            if (Vector2.Distance(_upPos, transform.position) >= 0.5f)
            {
                // 초를 세고 시간이 다 되면 오른다.
                if (_time >= frequency) { _anim.SetBool("Active", true); transform.position += Vector3.up * Time.deltaTime * upSpeed; }
            }
            // 도달하면 위에있는 상태
            else { _isUp = true; _time = 0; }
        }
        // 위에 있는 상태면 내려온다 아래에 도달했으면 아래있는 상태
        else
        {
            // 초를 세고 시간이 다 되면 내려간다.   
            _anim.SetBool("Active", false);
            if (_time >= 0.4f) { transform.position += Vector3.down * Time.deltaTime * downSpeed; }
            if (Vector2.Distance(_DownPos, transform.position) <= 0.5f) { _time = 0; _isUp = false; }
        }
    }
}
