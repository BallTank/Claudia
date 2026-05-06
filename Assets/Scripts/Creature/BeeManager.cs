using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeManager : MonoBehaviour
{
    [HideInInspector] public float speed;
    Animator _anim;
    bool _shock;

    void Start() { _anim = GetComponentInChildren<Animator>();

        // 오른쪽으로 가면 flip
        if (speed > 0)
        {
            Vector3 theScale = transform.localScale;
            theScale.x *= -1;
            transform.localScale = theScale;
        }
    }

    private void Update()
    {
        // 애니메이션 설정
        _anim.SetBool("Shock", _shock);

        // 죽지 않았으면 이동
        if (!_shock) { transform.position += Vector3.right * speed * Time.deltaTime; }
        // 죽었으면 공격불가
        else { transform.GetComponent<BoxCollider2D>().enabled = false; }
    }
    void AnimDead() { Destroy(gameObject); }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Lightning") { _shock = true; }
    }
}
