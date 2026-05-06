using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiddleBackground : MonoBehaviour
{
    public float MoveDistance; // 단방향

    private Vector2 originPos;
    private Transform _Player;
    private Transform _Camera;
    private Transform _Target;

    void Start()
    {
        _Player = PlayerManager.Instance.transform;
        _Camera = Camera.main.transform;

        _Target = _Camera;
        originPos = transform.position;
    }
    
    void Update()
    {
        //if (Mathf.Abs(_Player.position.x - originPos.x) <= farDistance)
        //{
            if (_Target.position.x < originPos.x)
            {
                float t = (originPos.x - _Target.position.x) / MoveDistance;
                float x = Mathf.Lerp(originPos.x, originPos.x + MoveDistance, t);
                transform.position = new Vector3(x, transform.position.y, transform.position.z);
            }
            else if(originPos.x< _Target.position.x)
            {
                float t = (_Target.position.x - originPos.x) / MoveDistance;
                float x = Mathf.Lerp(originPos.x,originPos.x - MoveDistance,  t);
                transform.position = new Vector3(x, transform.position.y, transform.position.z);
            }
            else
            {
                transform.position = originPos;
            }
        //}
        
    }
}
