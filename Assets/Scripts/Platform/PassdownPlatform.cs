using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassdownPlatform : MonoBehaviour
{

    private PlatformEffector2D _Effector;
    // 1.25 이상 멀어지면 
    [HideInInspector]
    public bool _isDown;

    private Transform _player;

    void Start()
    {
        _player = PlayerManager.Instance.transform;
        _Effector = GetComponent<PlatformEffector2D>();
        _Effector.colliderMask =
            (1 << LayerMask.NameToLayer("Platform")) |
            (1 << LayerMask.NameToLayer("Player")) |
            (1 << LayerMask.NameToLayer("Cloud")) |
            (1 << LayerMask.NameToLayer("Movable")) |
            (1 << LayerMask.NameToLayer("CloudSkill"));
    }


    void Update()
    {
        if(_isDown)
        {
            _Effector.rotationalOffset = 180;
            if (Vector2.Distance(_player.position, transform.position) >= 1.25f)
            { _Effector.rotationalOffset = 0; _isDown = false; }
        }
    }
}
