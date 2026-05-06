using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class MapInfoUI : MonoBehaviour
{

    private Animator _anim;

    private Cinemachine.CinemachineClearShot _CS;

    void Start()
    {
        _CS = Camera.main.GetComponentInParent<CinemachineClearShot>();
        _anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.F1)) { _anim.SetBool("isInfo", true); }
        //if (Input.GetKey(KeyCode.Tab)) { _anim.SetBool("isMap", true); }
    }

    public void FalseInfo() { _anim.SetBool("isInfo", false); }
    public void FalseMap() { _anim.SetBool("isMap", false); }
    
}
