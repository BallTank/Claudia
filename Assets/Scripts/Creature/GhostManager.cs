using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostManager : MonoBehaviour
{
    public float distance; // 유지거리
    public float speed; // 속도  

    private bool _isActive; // 발견되었는가
    public bool _isDead; // 죽었는가
    private float _time;
    private bool _flip;
    private Vector2 _startPos; // 시작지점
    private Camera _camera;
    private GameObject _player;

    // 왕커신은 위로 쭉 올라가면서 플레이어와 거리유지한다.
    // 잡졸은 왼쪽이나 오른쪽으로 이동한다

    void Start()
    {
        if (speed > 0) { Flip(); }
        _camera = GameObject.Find("Main Camera").GetComponent<Camera>();
        _player = GameObject.Find("Player");
        _startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        LittleMove();
    }

    void LittleMove()
    {
        Vector3 screenPoint = _camera.WorldToViewportPoint(transform.position);
        bool onScreen = screenPoint.z > 0 && screenPoint.x > 0 && screenPoint.x < 1 && screenPoint.y > 0 && screenPoint.y < 1;
        if (!_isActive && onScreen) { _isActive = true; }

        // 발견되면 활동
        if (_isActive)
        {
            // 발견 되었는데 잃어버리면 제거
            if (!onScreen) { Destroy(gameObject); }
            _time += Time.deltaTime * speed;
            float y = distance * Mathf.Sin(_time);
            transform.position = _startPos + new Vector2(_time, y);
        }

    }

    void Flip()
    {
        _flip = !_flip;
        Vector3 theScale = transform.GetChild(0).localScale;
        theScale.x *= -1;
        transform.GetChild(0).localScale = theScale;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Lightning") { _isDead = true; }
    }
}
