using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public enum CameraState
{
    Fallow = 0,
    Shake,
    Vertical,
    Horizon
}

[ExecuteInEditMode]
public class CameraLookAt : MonoBehaviour
{
    private static CameraLookAt instance;
    public static CameraLookAt Instance
    {
        get
        {
            if (instance == null) { instance = GameObject.FindObjectOfType<CameraLookAt>(); }
            return instance;
        }
    }

    public CameraState CState;
    public float timer;
    
    [HideInInspector]
    public Transform _Follow;
    private void Start()
    {
        _Follow = PlayerManager.Instance.transform;
    }
    private void FixedUpdate()
    {
        if (timer > 0) { timer -= Time.deltaTime; }
    }
    void LateUpdate()
    {
        if (timer <= 0)
        {
            timer = 0;
            CState = CameraState.Fallow;
        }

        switch (CState)
        {
            case CameraState.Fallow: transform.position = _Follow.position; break;
            case CameraState.Shake: transform.position = (Vector3)Random.insideUnitCircle * 5 + _Follow.position; break;
            case CameraState.Vertical: transform.position = Vector3.up * Random.Range(-5, 5) + _Follow.position; break;
            case CameraState.Horizon: transform.position = Vector3.right * Random.Range(-5, 5) + _Follow.position; break;
        }

    }
}
