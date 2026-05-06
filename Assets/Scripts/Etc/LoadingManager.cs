using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 게임 전체에 지워지지 않는 스크립트
// 오브젝트 이름은 반드시 "LoadingManager"
// 얘한테 애니메이터 있음

public class LoadingManager : MonoBehaviour
{
    public int SceneNum; // 씬 넘버 예약

    public static LoadingManager Instance;


    private float _time;
    private Animator _anim;
    private SpriteRenderer _sprite;
    private bool _isSetting; // 로딩 애니메이션 세팅

    private void Awake()
    {
        Application.targetFrameRate = 60;
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);


        _sprite = GetComponent<SpriteRenderer>();
        _anim = GetComponent<Animator>();
    }



    void Update()
    {

        // 로드씬이면
        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            Time.timeScale = 1;
            _time += Time.deltaTime;
            if (_time >= 3) { SceneManager.LoadScene(SceneNum); }

            // 세팅을 안했다면
            if (!_isSetting)
            {
                // 씬 로드
                _isSetting = true;
                _sprite.enabled = true;
                _anim.SetInteger("Num", Random.Range(1, 5));
            }

        }
        else
        {
            _isSetting = false;
            _sprite.enabled = false;
            _anim.SetInteger("Num", 0);
            _time = 0;
        }

    }



}
