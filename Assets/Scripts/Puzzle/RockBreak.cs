using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockBreak : MonoBehaviour
{
    private Animator _animator;
    private Rigidbody2D _rigid;

    public LayerMask groundLayer;
    private Transform[] _groundPoints;

    public GameObject Fx;
    private bool _isFx;

    private string _defaultTag;


    void Start()
    {
        _animator = transform.GetComponent<Animator>();
        _rigid = GetComponent<Rigidbody2D>();

        if (transform.childCount == 0 || transform.GetChild(0).childCount == 0) { Debug.LogError("재세팅 필요 Gimmick_MoveRock_000 프리팹 참고. 오브젝트 이름 : " + name); }
        if (!Fx) { Debug.LogError("재세팅 필요 _fx 이펙트 넣기, 자식1 삭제. 오브젝트 이름 : " + name); }
        // 발바닥 탐색
        _groundPoints = new Transform[transform.GetChild(0).childCount];
        for (int i = 0; i < _groundPoints.Length; i++) { _groundPoints[i] = transform.GetChild(0).GetChild(i); }

        _defaultTag = tag.ToString();
    }

    void Update()
    {
        // 추락판정
        IsGrounded();

        // 구름이 태우거나, 속력이 없을때 크리쳐 false
        if (gameObject.layer == LayerMask.NameToLayer("Default")|| _rigid.velocity.y > -10) { tag = _defaultTag; }
        else{ tag = "Creature"; }




        //if (hit.transform)
        //{
        //    if (hit.transform.GetComponent<ObjectTrigger>()) { hit.transform.GetComponent<ObjectTrigger>().useEnumrator = true; _animator.SetBool("Active", false); }
        //    if (hit.transform.GetComponentInParent<MoleManager>()) { hit.transform.GetComponentInParent<MoleManager>().headSpin = true; _animator.SetBool("Active", false); }
        //    // if (hit.transform.GetComponent<PlayerFinal>()) { StartCoroutine(hit.transform.GetComponent<PlayerFinal>().TakeDamage()); }
        //}

    }


    private void IsGrounded()
    {
        foreach (Transform point in _groundPoints)
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(point.position, 0.2f, groundLayer);   //콜라이더 동그라미가

            for (int i = 0; i < colliders.Length; i++)
            {    
                // 자신도 아니면
                if (colliders[i].gameObject != gameObject)
                {
                    // 속력이 클때 부숨
                    if (_rigid.velocity.y < -10) { _animator.SetBool("Active", false); return; }
                    else if (!_isFx) { Instantiate(Fx, _groundPoints[1].position, _groundPoints[1].rotation); _isFx = true; }
                    return;
                }
            }
        }
        _isFx = false;
    }

    void FreezeRigid()
    {
        _rigid.velocity = Vector2.zero;
        _rigid.bodyType = RigidbodyType2D.Kinematic;
    }
    void UnFreezeRigid()
    {
        _rigid.bodyType = RigidbodyType2D.Dynamic;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "DeadZone") { _animator.SetBool("Active", false); }
    }
}
