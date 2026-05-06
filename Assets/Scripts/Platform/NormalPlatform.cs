using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NormalPlatform : MonoBehaviour
{
    private PlatformEffector2D _Effector;

    void Start()
    {
        _Effector = GetComponent<PlatformEffector2D>();
        _Effector.colliderMask =
            (1 << LayerMask.NameToLayer("Platform")) |
            (1 << LayerMask.NameToLayer("Player")) |
            (1 << LayerMask.NameToLayer("Cloud")) |
            (1 << LayerMask.NameToLayer("Movable")) |
            (1 << LayerMask.NameToLayer("CloudSkill"));
    }
}
