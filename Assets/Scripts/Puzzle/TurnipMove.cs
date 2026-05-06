using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnipMove : MonoBehaviour
{
    public float jump;
    public float speed;
    private bool isRight;

    private Animator _animator;
    private float _breakTime;
    public bool isBreak;
    private bool _isBukkit;

    private GameObject _spawner;
    private float _spawnerY;

    private SoundObject _SO;

    void Start()
    {
        _SO = GetComponent<SoundObject>();
        _SO.AniSound();
        _spawner = GameObject.Find("Gimmick_TurnipSpawner(Clone)");
        _spawnerY = _spawner.transform.position.y;
        _animator = transform.GetComponent<Animator>();
        isRight = (Random.RandomRange(0, 2) == 1) ? true : false;
        GetComponent<Rigidbody2D>().velocity = new Vector2(GetComponent<Rigidbody2D>().velocity.x, jump);
    }


    void Update()
    {
        
        Break();

        if (isBreak) { StartCoroutine("RespawnTimer"); }
        else { AutoMove(); }
    }

    void AutoMove()
    {
        if (isRight) { transform.position += Vector3.right * Time.deltaTime * speed; }
        else { transform.position += Vector3.left * Time.deltaTime * speed; }
    }

    private void Break()
    {
        // 추락판정
        //Debug.DrawRay(transform.GetChild(0).position, -Vector3.up, Color.green, 0.5f);
        int layerMask = (-1) - ((1 << LayerMask.NameToLayer("UI")) | (1 << LayerMask.NameToLayer("Cloud")));
        RaycastHit2D hit = Physics2D.Raycast(transform.GetChild(0).position, -Vector3.up, 0.5f, layerMask);

        // 스포너보다 아래있으면 제거
        if (transform.position.y < _spawnerY - 0.1f) { isBreak = true; }
        // 충돌이 없을 때 초를 세고
        // 충돌이 생기면 초가 1이상일때 부수고
        // 초를 0으로 초기화
        if (!hit) { _breakTime += Time.deltaTime; }
        else { if (_breakTime >= 1) { isBreak = true; } _breakTime = 0; }

    }
    public void AnimBreak()
    {
        Destroy(gameObject);
    }

    IEnumerator RespawnTimer()
    {

        // time 전 : Through , 애니메이터 Brack 상태변환 
        if (_animator) { _animator.SetBool("Active", false); }
        transform.tag = "Through";
        // time 후 : Moveble , 애니메이터 Respawn 상태변환 , 리스폰 포지션으로 이동
        yield return new WaitForSeconds(1f);
        // 재생성 안할거면 파괴
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Ground") { isBreak = true; }
        else if (collision.GetComponent<TurnipBurkit>()&& !_isBukkit)
        {
            Destroy(gameObject);
            collision.GetComponent<TurnipBurkit>()._turnipCount++;
            collision.GetComponent<SoundObject>().AniSound();
            _isBukkit = true;
            Destroy(gameObject);
        }

    }
}
