using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class LampManager : MonoBehaviour
{

    public GameObject Crown;
    public GameObject Ghost;
    private SpriteRenderer Darkness;
    private GameObject FirstCamera;
    private GameObject AllCamera;

    private float _alpha;
    private bool _useUpdate;
    

    void Start()
    {
        Darkness = GameObject.Find("Darkness").GetComponent<SpriteRenderer>();
        _alpha = Darkness.color.a;
        FirstCamera = GameObject.Find("Camera Setting");
        AllCamera = transform.GetChild(0).gameObject;
    }

    void Update()
    {
        if(_useUpdate)
        {
            _alpha -= Time.deltaTime;
            Darkness.color = new Color(0, 0, 0, _alpha);
        }
    }

    void CastleEvent()
    {
        Instantiate(Crown);
        Instantiate(Ghost);

        FirstCamera.active = false;
        AllCamera.active = true;
    }

    void StartFire() { _useUpdate = true; }
}
