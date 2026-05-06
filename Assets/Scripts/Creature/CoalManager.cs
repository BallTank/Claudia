using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 불 붙은 상태 -> 램프로 이동
// 물 묻은 상태 -> 이동하지 않음
// 램프에 도달 -> 가드오브젝트 제거, 맵 밝아짐, 왕관 생성, 여왕 생성

public class CoalManager : MonoBehaviour
{
    // 비 맞은 상태인가
    private bool _isRain;

    // 성에 사용하는 아이인가
    public bool _isCastle;

    // 이동
    public GameObject Target; // 플레이어나 램프
    public float speed;
    private float _sign;
    
    // 애니메이션
    private Animator _anim;


    public void Start()
    {
        _anim = GetComponentInChildren<Animator>();

        // 성에 사용하는 아이면
        if (_isCastle) { _isRain = true;  }

        // 아니면 타겟은 플레이어
        else { Target = GameObject.Find("Player"); }
    }
    public void Update()
    {
        // 애니메이션
        _anim.SetBool("isRain", _isRain);

        // 방향 지정 : 한 쪽으로 가고있는데 목표물이 다른쪽에 있으면 방향을 튼다
        if (_sign > 0) { if (Target.transform.position.x < transform.position.x) { _sign -= Time.deltaTime; } else { _sign = 1; } }
        else if (_sign < 0) { if (transform.position.x < Target.transform.position.x) { _sign += Time.deltaTime; } else { _sign = -1; } }
        else { if (Target.transform.position.x <= transform.position.x) { _sign = -1; } else { _sign = 1; } }


        // 불 붙은 상태 : 타겟방향으로 이동
        if (!_isRain)
        {
            transform.position += Vector3.right * Time.deltaTime * speed * _sign;

            // 램프에 도달 : 불 생성
            if (_isCastle && Vector3.Distance(transform.position, Target.transform.position) <= 1.5f)
            { GameObject.Find("Fire").GetComponent<Animator>().SetBool("Start", true); Destroy(gameObject); }
        }

        if (_isCastle)
        {
            if (!_isRain) { GameObject.Find("UIDialogue").transform.GetChild(0).gameObject.SetActive(false); }
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        // 불 붙은 상태
        if(!_isRain)
        {
            // 비맞으면 물 묻은 상태
            if (col.tag == "Rain") { _isRain = true; }
            

        }
        // 물 묻은 상태 Todo 플레이어가 맞지 않도록 태그 변경
        else
        {
            // 번개맞으면 불 붙은 상태
            if (col.tag == "Lightning") { _isRain = false; }
        }
    }
}
