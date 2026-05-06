using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppleGrow : MonoBehaviour
{
    public bool isFake;
    public GameObject createObj;
    public Vector3 SpawnPos;
    private Transform growPos;

    private bool _grow;
    private bool _useEnumrator;
    private Animator _animator;

    private void Start()
    {
        growPos = GameObject.Find("growPos").transform;
        _animator = GetComponent<Animator>();
    }
    void Update()
    {
        if (_useEnumrator) { StartCoroutine("DropTimer"); }
    }


    IEnumerator DropTimer()
    {
        _animator.SetBool("Giveable", false);
        yield return new WaitForSeconds(0.2f);

        if (!_grow)
        {
            _grow = true;
            GameObject Obj = Instantiate(createObj);

            Obj.transform.position = transform.position + SpawnPos;

            // 가짜나무는 z가 음수면 주디를 바라보게 생성
            if (isFake && Obj.transform.position.x < GameObject.Find("Player").transform.position.x)
            {
                Vector3 theScale = Obj.transform.localScale;
                theScale.x *= -1;
                Obj.transform.localScale = theScale;
            }
        }

    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        // 설정한 오브젝트와 충돌
        if (Vector3.Distance(growPos.position, transform.position) <= 1.5f) { if (col.tag == "Rain") { _useEnumrator = true; } }

    }
}
