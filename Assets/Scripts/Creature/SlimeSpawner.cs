using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeSpawner : MonoBehaviour
{

    public GameObject Slime;
    public float maskDistance; // 거리보다 작은값
    public float distance; // 거리
    public float SlimeSpeed; // 반대방향은 마이너스
    public float SlimeLife;  // 벌 생명
    public float frequency; // 생성 빈도

    private Transform _player;
    private float time;

    public List<Vector2> _childPos = new List<Vector2>();
    public AK.Wwise.Event SoundEvent = new AK.Wwise.Event();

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
        if (Vector2.Distance(_player.position, transform.position) <= distance
            && Vector2.Distance(_player.position, transform.position) >= maskDistance)
        {
            if (time > frequency) { time = 0; Fire(Random.Range(0, transform.childCount)); }
        }
    }

    void Fire(int childNum)
    {
        var slime = (GameObject)Instantiate(Slime, _childPos[childNum], transform.rotation);
        slime.GetComponent<SlimeManager>().speed = SlimeSpeed;
        Destroy(slime, SlimeLife);
        SoundEvent.Post(slime);
    }

}
