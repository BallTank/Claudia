using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealItem : MonoBehaviour
{
    [Tooltip("풀피는 0")]
    public int healAmount;
    private PlayerManager _PM;
    public GameObject Fx_TextGet;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            if (!_PM) { _PM = collision.GetComponent<PlayerManager>(); }

            // 피를 1이라도 채울수있으면 획득
            if (_PM._maxHP >= _PM._currentHP + 1)
            {
                if(healAmount!= 0)
                {
                    _PM._currentHP += healAmount;
                    Destroy(GetComponent<BoxCollider2D>());
                    transform.GetComponent<Animator>().SetBool("Exit", true);
                }
                // 풀피 아이템이면
                else
                {
                    _PM._currentHP = _PM._maxHP;
                    Destroy(GetComponent<BoxCollider2D>());
                    transform.GetComponent<Animator>().SetBool("Exit", true);

                    // 플레이어 아이템 획득 애니메이션
                    _PM.isMovable = false;
                    _PM.isGet = true;
                    _PM.MyAnimator.SetFloat("speed", 0);
                    _PM.MyRigidbody2D.velocity = Vector2.zero;
                    _PM.MyAnimator.ResetTrigger("jump");
                    _PM.MyAnimator.SetTrigger("get");
                    Instantiate(Fx_TextGet, _PM.transform.position + Vector3.up * 3, transform.rotation);

                }

            }
        }
    }



    public void HeartExit()
    {
        Destroy(transform.parent.gameObject);
        if (!DialogueManager.Instance.Talking)
        {
            _PM.isMovable = true;
            _PM.isGet = false;
        }
        _PM.MyAnimator.ResetTrigger("get");
    }
}
