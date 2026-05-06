using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public abstract class Character : MonoBehaviour
{

    [SerializeField]
    protected float _moveSpeed;

    private bool facingRight;       //오른쪽을 보는지

    
    [SerializeField]
    private List<string> damageSources;

    public abstract bool IsDead { get; }


    public bool Attack { get; set; }


    public bool Teleport { get; set; }

    public bool TakingDamage { get; set; }


    public Animator MyAnimator { get; private set; }
    public bool FacingRight { get => facingRight; set => facingRight = value; }     //프로퍼티 : 오른쪽 보는지

    public virtual void Start()
    {
        FacingRight = true;         //오른쪽 보고 있다 참

        MyAnimator = GetComponent<Animator>();
    }

    public abstract IEnumerator TakeDamage();

    public abstract void Death();

    public void ChangeDirection()           //방향 바꾸기 함수
    {
        FacingRight = !FacingRight;        //참거짓값 무조건 반대로

        transform.localScale = new Vector3(transform.localScale.x * -1, 1, 1); //X 스케일 값 반전시키기
    }

    public virtual void AttackDamage()
    {

    }

    public virtual void OnTriggerEnter2D(Collider2D other)
    {
        //if (damageSources.Contains(other.tag))
        if (other.tag == "Creature"|| other.tag == "DeadZone")                //크리쳐랑 닿으면 
        {
            StartCoroutine(TakeDamage());           //TakeDamage 코루틴 시작
        }
    }

    public virtual void OnCollisionEnter2D(Collision2D other)
    {
        //푸시 파라미터 참으로 만들기
        //if (other.transform.tag == "Movable") { MyAnimator.SetBool("Push", true); }
    }

    public virtual void OnCollisionStay2D(Collision2D other)
    {
    }

    public virtual void OnCollisionExit2D(Collision2D other)
    {
        //푸시 파라미터 거짓으로 만들기
        //if (other.transform.tag == "Movable") { MyAnimator.SetBool("Push", false); }
    }
}
