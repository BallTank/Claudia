using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrokenPlatform : MonoBehaviour
{
    public GameObject Fx;
    private GameObject _OriginFx;
    private PlayerManager _player;

    public float stayTime;
    private float _stayTime;

    public float respawnTime;
    private float _respawnTime;

    private Animator _anim;
    private SpriteRenderer _sprite;
    private SpriteMask _mask;

    private int StateProgress;
    // 0 : Empty
    // 1 : Idle
    // 2 : Broken
    // 3 : Respawn
    // 4 : Alpha

    // 플레이어 반응 없으면 empty 
    // 플레이어 반응 있으면 idle, Fx
    // stayTime 지나면 Broken
    // respawnTime 지나면 FadeIn

    void Start()
    {
        AnimReset();
        _anim = GetComponent<Animator>();
        _player = PlayerManager.Instance.GetComponent<PlayerManager>();
        _OriginFx = _player.moveFx;
        _sprite = GetComponent<SpriteRenderer>();
        _mask = GetComponent<SpriteMask>();
    }

    private void FixedUpdate()
    {
        if (StateProgress == 1 && stayTime > 0) { _stayTime -= Time.deltaTime; }
        else if (StateProgress == 3 && stayTime > 0) { _respawnTime -= Time.deltaTime; }
    }

    void Update()
    {
        _mask.sprite = _sprite.sprite;
        if (transform.childCount == 1) { _player.moveFx = Fx; }
        else { _player.moveFx = _OriginFx; }

        switch (StateProgress)
        {
            // empty일때
            case 0: // IDLE check
                // 플레이어가 자식으로 들어오면 progress++
                if (transform.childCount == 1) { StateProgress++; }
                break;
            // idle일때
            case 1: // BROKEN check
                // 시간이 지나면 progress++
                if (_stayTime <= 0) { StateProgress++; }
                // 지나지 않았는데 플레이어가 떠나면 progress++
                else if (transform.childCount == 0) { StateProgress++; }
                break;
            // broken일때
            case 2: // RESPAWN check
                // 애니메이션에서 작동 (타이밍)
                break;
            // respawn일때
            case 3: // ALPHA check
                // 시간이 지나면 progress++
                if (_respawnTime <= 0) { StateProgress++; }
                break;
            // alpha일때
            case 4: // RESET
                break;
        }
        _anim.SetInteger("State", StateProgress);
    }

    public void AnimBroken()
    {
        // progress++
        StateProgress++;
    }

    public void AnimReset()
    {
        _stayTime = stayTime;
        _respawnTime = respawnTime;
        StateProgress = 0;
    }
}
