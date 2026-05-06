using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiwebManager : MonoBehaviour
{

    private GameObject _player;
    private PlayerManager _PF;
    private Animator _anim;

    private bool _isShock;

    [Range(0, 1)]
    public float slowSpeed;
    public float distance;

    void Start()
    {
        _anim = GetComponentInChildren<Animator>();
        _player = PlayerManager.Instance.gameObject;
        _PF = _player.GetComponent<PlayerManager>();
    }

    // Update is called once per frame
    void Update()
    {
        // 애니메이션
        _anim.SetBool("isShock", _isShock);

        // 가까울때만 수치 관여
        if (Vector2.Distance(transform.position, _player.transform.position) <= distance + 0.5f)
        {
            // 범위 내에 들어오면 느려짐
            if (Vector2.Distance(transform.position, _player.transform.position) <= distance) { _PF.slowPow = slowSpeed; }
            else { _PF.slowPow = 1; }
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Lightning") { _isShock = true;  }
    }
}
