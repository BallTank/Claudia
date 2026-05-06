using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MudManager : MonoBehaviour
{
    public int HP;
    private float _time;

    private Animator _anim;

    void Start() { _anim = GetComponentInChildren<Animator>(); }

    void Update()
    {
        if (_time > 0)
        {
            _anim.SetBool("Rain", true);
            if (HP <= 0) { _anim.SetTrigger("Dead"); }
        }
        else
        {
            _anim.SetBool("Rain", false);
        }
    }

    private void FixedUpdate()
    {
        if (_time > 0) { _time -= Time.deltaTime; }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Rain") { _time = 1; HP--; }
    }
}
