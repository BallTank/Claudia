using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ObjectSpawner : MonoBehaviour
{
    public GameObject MaskObject;

    // 기본 변수
    public GameObject Object; // 스폰 할 오브젝트
    public float frequency;   // 스폰 빈도

    public float actDiatance = 20;   // 스폰 허용 범위 (플레이어)

    // 자식이 없을때
    public float distance;    // 범위
    public bool isHorizon;    // 가로 여부

    // 스폰 위치
    private List<Vector2> _spawnPos = new List<Vector2>();
    private float _time;
    private Transform _player;

    public GameObject _Fx;

    void Start()
    {
        _player = PlayerManager.Instance.transform;
        // 자식이 없으면 랜덤범위 : 범위가 0이면 디버그 출력
        if (transform.childCount == 0) { if(distance == 0) { Debug.LogError(gameObject.name + "랜덤 범위를 넣으세요"); } }
        
        // 자식이 있으면 랜덤 자식의 자식위치 : 자식 위치를 담음
        else { for (int i = 0; i < transform.childCount; i++) { _spawnPos.Add(transform.GetChild(i).position); } }
    }

    private void FixedUpdate() { if(Vector2.Distance(_player.position,transform.position)<=actDiatance) _time += Time.deltaTime; }

    void Update()
    {
        if(_time>=frequency)
        {
            _time = 0;

            // 랜덤범위
            if (transform.childCount == 0)
            {
                if (isHorizon) { Debug.DrawLine(new Vector3(transform.position.x - distance, transform.position.y, transform.position.z), new Vector3(transform.position.x + distance, transform.position.y, transform.position.z),Color.cyan); }
                else { Debug.DrawLine(new Vector3(transform.position.x, transform.position.y - distance, transform.position.z), new Vector3(transform.position.x, transform.position.y + distance, transform.position.z), Color.cyan); }
                // 가로가 아니면 세로
                float xy = Random.RandomRange(-distance, distance);
                if (isHorizon)
                {
                    // 마스크 오브젝트의 근처에 지정되면 생성하지 않고 다시 지정
                    if (MaskObject && Vector2.Distance(MaskObject.transform.position, new Vector2(transform.position.x + xy, transform.position.y)) < 1.5f) { _time = frequency; }
                    else
                    {
                        Instantiate<GameObject>(Object, new Vector3(transform.position.x + xy, transform.position.y, transform.position.z), transform.rotation);
                        if(_Fx)
                            Instantiate<GameObject>(_Fx, new Vector3(transform.position.x + xy, transform.position.y, transform.position.z), transform.rotation);
                    }
                }
                else
                {
                    Instantiate<GameObject>(Object, new Vector3(transform.position.x, transform.position.y + xy, transform.position.z), transform.rotation);
                    if (_Fx)
                        Instantiate<GameObject>(_Fx, new Vector3(transform.position.x, transform.position.y + xy, transform.position.z), transform.rotation);}
            }
            // 자식위치
            else
            {
                int rand = Random.Range(0, _spawnPos.Count);
                Instantiate<GameObject>(Object, _spawnPos[rand],transform.rotation);
            }
        }
    }
}
