using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubPlayerAnim : MonoBehaviour
{
    SubPlayerManager PM;

    private void Start() { PM = transform.GetComponentInParent<SubPlayerManager>(); }

    public void ExitHitAnim() { PM.PState = PlayerState.IDLE; }
}
