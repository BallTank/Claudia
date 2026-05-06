using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum PuzzleType
{
    TempThrough = 0,    // 임시통로 : Movable물체와 충돌했을때 애니메이션 재생,  Through 로 변경, N초 후에 Untagged (기린)
    BreakRespawn,       // 파괴 재생성 : 추락하고 닿았을때 부숴지고 time초 후에 vector(local)에서 재생성 !! 자신의 발바닥에있는 자식오브젝트를 0에 둬야됨 !! (돌)
    DropObject,         // 아이템 드랍 : tagInt에 맞는 반응이 오면 setVector에 Target생성 (나무,열매), z가 -면 플레이어를 바라본다
    ActiveFalse         // 등장퇴장 : setFloat 간격으로 자신의 콜라이더의 enabled를 true false

}
public class ObjectTrigger : MonoBehaviour
{
    public PuzzleType objectType;

    public GameObject setObject;
    public Vector3 setVector;
    public string setString;
    public float setFloat;
    public bool setBool;
    public int setInt;

    private Animator _animator;
    public bool useEnumrator;
    
    private bool _bool;      // DropObject = Drop        // ActiveFalse = enabled
    private float _float;    // BreakeObject = fallTime  // ActiveFalse = timer

    private void Start()
    {
        if (GetComponent<Animator>()) { _animator = transform.GetComponent<Animator>(); }

        switch (objectType)
        {
            case PuzzleType.TempThrough: break;
            case PuzzleType.BreakRespawn:
                setVector = transform.position;
                if (setObject) { setObject.transform.position = setVector; }
                break;
            case PuzzleType.DropObject: break;
        }
    }

   

    // IEnumerator는 Updata에서
    private void Update()
    {
        // IEnumerator 사용
        if (useEnumrator)
        {
            switch (objectType)
            {
                case PuzzleType.TempThrough: StartCoroutine("ThroughTimer"); break;
                case PuzzleType.BreakRespawn: StartCoroutine("RespawnTimer"); break;
                case PuzzleType.DropObject: StartCoroutine("DropTimer"); break;
            }
        }
        else
        {
            switch (objectType)
            {
                case PuzzleType.BreakRespawn:
                    // 추락판정
                    //Debug.DrawRay(transform.GetChild(0).position, -Vector3.up, Color.green, 0.5f);
                    int layerMask = (-1) - ((1 << LayerMask.NameToLayer("UI")) | (1 << LayerMask.NameToLayer("Cloud")));
                    RaycastHit2D hit = Physics2D.Raycast(transform.GetChild(0).position, -Vector3.up, 0.5f, layerMask);

                    // 충돌이 없을 때 초를 세고
                    // 충돌이 생기면 초가 1이상일때 부수고
                    // 초를 0으로 초기화
                    if (!hit) { _float += Time.deltaTime; }
                    else { if (_float >= 1) { useEnumrator = true; } _float = 0; }

                    if (hit.transform)
                    {
                        if (hit.transform.GetComponent<ObjectTrigger>()) { hit.transform.GetComponent<ObjectTrigger>().useEnumrator = true; useEnumrator = true; }
                        if (hit.transform.GetComponentInParent<MoleManager>()) { hit.transform.GetComponentInParent<MoleManager>().headSpin = true; }
                        if (hit.transform.GetComponent<PlayerStatus>()) { hit.transform.GetComponent<PlayerStatus>().AdjustableHealth(-1); }
                    }
                    break;
                case PuzzleType.ActiveFalse:
                    if (_animator) { _animator.SetBool("Active", _bool); }
                    if (_float>=setFloat)
                    {
                        _float = 0;
                        if (_bool) { transform.GetComponent<BoxCollider2D>().enabled = false; _bool = false; }
                        else { transform.GetComponent<BoxCollider2D>().enabled = true; _bool = true; }
                    }
                    break;
            }
        }
    }

    private void FixedUpdate()
    {
        switch (objectType)
        {
            case PuzzleType.ActiveFalse:
                // 초세기
                _float += Time.deltaTime;
                break;
        }
    }
    IEnumerator ThroughTimer()
    {
        if (_animator) { _animator.SetBool("Through", true); }
        GetComponent<BoxCollider2D>().enabled = false;
        yield return new WaitForSeconds(setFloat);
        if (_animator) { _animator.SetBool("Through", false); }
        GetComponent<BoxCollider2D>().enabled = true;
        useEnumrator = false;
    }

    IEnumerator RespawnTimer()
    {
        // time 전 : Through , 애니메이터 Brack 상태변환 
        if (_animator) {  _animator.SetBool("Active", false);}
        transform.tag = "Through";
        // time 후 : Moveble , 애니메이터 Respawn 상태변환 , 리스폰 포지션으로 이동
        yield return new WaitForSeconds(setFloat);
        // 재생성 할거면
        if(setBool)
        {
            // 생성 이펙트가 있으면
            if (setObject) { setObject.transform.GetComponent<Animator>().SetBool("enable", true); }
            transform.transform.position = setVector;
            if (_animator) { _animator.SetBool("Active", true); }
            transform.tag = "Movable";
            useEnumrator = false; _bool = false;
            yield return new WaitForSeconds(setFloat + 0.01f);
            if (setObject) { setObject.transform.GetComponent<Animator>().SetBool("enable", false); }
           
        }
        // 재생성 안할거면 파괴
        else
        {
            yield return new WaitForSeconds(setFloat + 1);
            Destroy(gameObject);
        }
    }

    IEnumerator DropTimer()
    {
        if (_animator) { _animator.SetBool("Giveable", false); }

        yield return new WaitForSeconds(0.2f);

        if (!_bool)
        {
            _bool = true;
            GameObject Obj = Instantiate(setObject);   

            // 로컬좌표 아니면 월드좌표
            if (setBool)
            {
                Obj.transform.position = transform.position + setVector;

                // z가 음수면 주디를 바라보게 생성
                if (setVector.z < 0 && Obj.transform.position.x < GameObject.Find("Player").transform.position.x)
                {
                    Vector3 theScale = Obj.transform.localScale;
                    theScale.x *= -1;
                    Obj.transform.localScale = theScale;
                }
            }
            else
            {
                Obj.transform.position = setVector;
            }
        }

    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        switch (objectType)
        {
            case PuzzleType.TempThrough:
                // 번개
                //if (col.tag == "Lightning") { useEnumrator = true; }
                break;
            case PuzzleType.BreakRespawn:
                break;
            case PuzzleType.DropObject:
                // 설정한 오브젝트와 충돌
                if (col.tag == setString) { useEnumrator = true; }
                break;
        }
    }

    private void OnCollisionEnter2D(Collision2D col)
    {

        switch (objectType)
        {
            case PuzzleType.TempThrough:
                break;
            case PuzzleType.BreakRespawn:
                break;
            case PuzzleType.DropObject:
                break;
        }
    }
}

