using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrownManager : MonoBehaviour
{
    public Vector2 startPos;
    private GameObject _player;
    private Animator _anim;

    void Start() { transform.position = startPos; _player = GameObject.Find("Player"); _anim = GetComponent<Animator>(); }

    void Update() { if (Vector2.Distance(transform.position, _player.transform.position) <= 1f) { _anim.SetBool("enable",true); } }
}
