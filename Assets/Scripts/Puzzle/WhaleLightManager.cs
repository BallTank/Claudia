using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhaleLightManager : MonoBehaviour
{
    // Sign 스폰
    public bool isSpawner;

    [Header("True")]
    public LayerMask platformLayer;
    
    public GameObject Sign; // 스폰 할 오브젝트
    public float frequency;   // 스폰 빈도
    public float distance;    // 범위

    [Space(8)]
    [Header("False")]
    // Light
    public float MaxHP;
    public float RainPow;
    private float _time;
    

    private void FixedUpdate() { _time += Time.deltaTime; }

    void Update()
    {
        if (isSpawner) { SpawnerFinc(); }
    }

    void SpawnerFinc()
    {
        if (_time >= frequency)
        {
            _time = 0;

            // 가로 랜덤            Vector2 objPos = new Vector2(transform.position.x + Random.Range(-distance, distance), transform.position.y);
            // 플레이어 위치에
            Vector2 objPos = PlayerManager.Instance.transform.position;

            RaycastHit2D hit = Physics2D.Raycast(objPos, Vector3.down, 999, platformLayer);

            if (hit) { Instantiate<GameObject>(Sign, hit.point, transform.rotation,transform); }
            else { _time = frequency; }
        }
    }

    public void FireDown() { transform.position -= Vector3.up * 0.5f; }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isSpawner)
        {
            if (collision.tag == "Rain")
            {
                MaxHP -= RainPow;
                if (MaxHP <= 0) { GetComponent<Animator>().SetBool("Dead", true); }
            }
        }
    }


}
