using System.Collections;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    public int health = 100;
    public int maxHealth = 100;
    public bool isDead = false;
    public bool isInvulnerable = false;
    public bool isHit = false;
    public bool isBackMove= false;

    [Header("Knock Back 조절하는 곳")]
    public float NoHitTime = 5f;  // 무적 시간
    public float knockBackTime = 0.5f;  // 밀려나는 시간
    public float xAixs = .3f;
    [Space(20)]


    //If it has, public GameObject deathEffect;

    private PlayerManager _animation;            
    private BoxCollider2D _collider;
    private int _directionX;
    private bool _facingRight;

    void Start()
    {
        health = maxHealth;

        _animation = GetComponent<PlayerManager>();
        _collider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        _animation.MyAnimator.SetBool("IsHit", isHit);
        _facingRight = GetComponent<PlayerManager>().FacingRight;
        _directionX = (_facingRight == true) ? -1 : 1;

        if (isInvulnerable) { GetComponentInChildren<SpriteRenderer>().color = new Color(1, 1, 1, 0.8f); }
        else { GetComponentInChildren<SpriteRenderer>().color = Color.white; }

        if (isBackMove) { knockBack(); }

    }
    public void AdjustableHealth(int amount)
    {
        //take damage
        if (amount < 0)
        {
            //taking damage
            // 무적이 아니면 데미지를 입음
            if (!isInvulnerable)
            {
                health = health + amount;
                // 죽음
                if (health <= 0)
                {
                    if (!isDead)
                    {
                        isDead = true;
                        Die();
                    }
                }
                // 안죽었으면
                else
                {
                    StartCoroutine("MujeockFunc");
                    StartCoroutine("KnockBackFunc");
                    StartCoroutine("KnockBackAnimFunc");
                    //TODO: Sound of Damage
                }
            }
            // 무적이면 데미지 없음
            else
            {

            }
        }

        //healing
        else if(amount > 0)
        {
            health = health + amount;
            //TODO: Sound and Effect of Healing;
        }

        if (health < 0) { health = 0; }
        if (health > maxHealth) { health = maxHealth; }

    }
    public void Die()
    {

    }

    // 뒤로 팅김
    private void knockBack()
    {
        transform.position += Vector3.right * Time.deltaTime * _directionX * xAixs/2;
    }

    // 무적 : 맞지 않는다
    private IEnumerator MujeockFunc()
    {
        // 무적인가? 네
        isInvulnerable = true;
        yield return new WaitForSeconds(NoHitTime);
        // 무적인가? 아뇨
        isInvulnerable = false;
    }

    // 넉백 : 뒤로 물러난다
    private IEnumerator KnockBackFunc()
    {
        isBackMove = true;
        yield return new WaitForSeconds(knockBackTime);
        isBackMove = false;

    }
    // 애니 : 뒤로 물러난다
    private IEnumerator KnockBackAnimFunc()
    {

        isHit = true;
         yield return new WaitForSeconds(0.00001f);
        isHit = false;
    }

    //private IEnumerator Invulnerable()
    //{
    //    isInvulnerable = true;
    //    _animation.animator.SetBool("IsHit", true);
    //    knockBack();

    //    transform.Translate(xAixs * (int)_directionX, 0, 0);
    //    yield return new WaitForSeconds(knockBackTime);

    //    //yield return new WaitForSeconds(knockBackTime * 10);

    //    isInvulnerable = false;
    //    _animation.animator.SetBool("IsHit", false);
    //}
}
