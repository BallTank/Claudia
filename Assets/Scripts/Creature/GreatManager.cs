using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class GreatManager : MonoBehaviour
{
    private Dialogue dialogue;

    public float distance; // 유지거리
    public float minSpeed; // 속도  

    private bool _isEat;
    public float EatTime; // 주디를 씹는 시간
    private float _eatTime; // 주디를 씹는 시간

    public Vector2 startPos; // 시작지점
    private Vector2 _lowPos; // 시작지점 아래
    private float _time;

    private bool _isIdle;
    private bool _isShake;
    private float _speed;
    private DialogueManager _DM;
    private GameObject _player;
    private PlayerManager _PF;
    private GameObject _crown;


    // 카메라 셰이크
    public float ShakeDuration = 1f;            // 이벤트 재생시간 (IDLE)
    public float ShakeAmplitude = 1.2f;         // 진폭
    public float ShakeFrequency = 2.0f;         // 빈도

    private float ShakeElapsedTime = 0f;

    // Cinemachine Shake
    private CinemachineVirtualCamera _virtualCamera;
    private CinemachineBasicMultiChannelPerlin _virtualCameraNoise;
    
    
    void Start()
    {
        _DM = GameObject.Find("UIDialogue").GetComponent<DialogueManager>();
        _isIdle = true; ShakeElapsedTime = ShakeDuration;
        _player = GameObject.Find("Player");
        _PF = _player.GetComponent<PlayerManager>();
        _lowPos = startPos + Vector2.down * 10;
        transform.position = _lowPos; _crown = GameObject.Find("Crown(Clone)"); _speed = minSpeed;
        dialogue = GetComponentInChildren<Dialogue>();
        // 카메라 설정
        _virtualCamera = GameObject.Find("Fire").GetComponentInChildren<CinemachineVirtualCamera>();
        _virtualCameraNoise = _virtualCamera.GetCinemachineComponent<Cinemachine.CinemachineBasicMultiChannelPerlin>();

    }

    // Update is called once per frame
    void Update()
    {

        if (_isEat && _eatTime >= EatTime) { _isEat = false; }
        if (!_isShake && _isIdle) { CameraShake(); LowUp(); }
        else
        {
            // 왕관이 있으면 공격
            if (_crown) { if (!_isEat) GreatMove(); }
            // 없으면 대화
            else { if (!_isIdle) {  _DM.priorityDialogue = dialogue; } _isIdle = true; }
        }
    }

    private void FixedUpdate()
    {
        if (_isIdle) { ShakeElapsedTime -= Time.deltaTime; }
        if (_isEat) { _eatTime += Time.deltaTime; }
        else { _eatTime = 0; }
    }

    void LowUp()
    {
        _time += Time.deltaTime * 0.7f;
        transform.position = Vector3.Slerp(_lowPos, startPos, _time);
    }
    void CameraShake()
    {

        // 시네머신이 있으면 작동
        if (_virtualCamera != null && _virtualCameraNoise != null)
        {
            // 카메라 흔드는 중
            if (ShakeElapsedTime > 0)
            {
                // 시네머신 변수 설정
                _virtualCameraNoise.m_AmplitudeGain = ShakeAmplitude;
                _virtualCameraNoise.m_FrequencyGain = ShakeFrequency;
            }
            // 끝남
            else
            {
                _virtualCameraNoise.m_AmplitudeGain = 0f;
                ShakeElapsedTime = 0f;
                _isIdle = false;
                _isShake = true;
            }
        }
        else { Debug.LogError("!" + name + "! : 시네머신 오류"); }
    }
    void GreatMove()
    {
        // 속도 지정 : 플레이어가 너무 멀면 속도를 높힌다
        if (_player.transform.position.y - transform.position.y >= distance) { _speed += Time.deltaTime; }
        else { _speed = minSpeed; }

        // 이동
        transform.position += Vector3.up * Time.deltaTime * _speed;
    }
    
    private void OnTriggerStay2D(Collider2D col)
    {
        if (_crown && !_isEat && col.transform.tag == "Player")
        {
            _isEat = true;
            _PF.StartCoroutine(_PF.TakeDamage());
        }
    }
}
