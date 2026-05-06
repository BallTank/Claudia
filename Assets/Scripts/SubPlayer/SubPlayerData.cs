using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubPlayerData : ScriptableObject
{
    [Header("Basic Data")]
    [Tooltip("최대 체력")]
    public int maxHp;
    [Tooltip("이동 속도")]
    public float moveSpeed;
    [Tooltip("미는 속도")]
    public float pushSpeed;
    [Tooltip("점프 속도")]
    public float jumpSpeed;
    [Tooltip("최대 점프")]
    public float jumpMax;
    [Tooltip("중력")]
    public float gravity;

    [Header("Layer Data")]
    public LayerMask GroundLayer;
    public LayerMask MovableLayer;

    [Header("Prefab Data")]
    public GameObject LandFX;


}
