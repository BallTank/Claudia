using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeSpawner : MonoBehaviour
{
    [HideInInspector] public GameObject Bee;
    public float distance; // 거리
    public float beeSpeed; // 반대방향은 마이너스
    public float beeLife;  // 벌 생명
    public float frequency; // 생성 빈도

    private Transform _player;
    private float time;

    public List<Vector2> _childPos = new List<Vector2>();

    void Start()
    {
        _player = GameObject.Find("Player").transform;

        // 스폰 포인트 추가
        for (int i = 0; i < transform.childCount; i++)
        { _childPos.Add(transform.GetChild(i).position); }
    }

    private void FixedUpdate() { time += Time.deltaTime; }

    void Update()
    {
        // 범위 내에 들어오면 생성
        if (Vector2.Distance(_player.position, transform.position) <= distance)
        { if (time > frequency) { time = 0; Fire(Random.Range(0, 2)); } }
    }

    void Fire(int childNum)
    {
        var bee = (GameObject)Instantiate(Bee, _childPos[childNum], transform.rotation);
        bee.GetComponent<BeeManager>().speed = beeSpeed;
        Destroy(bee, beeLife);
    }

}
