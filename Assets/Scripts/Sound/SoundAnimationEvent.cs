using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundAnimationEvent : MonoBehaviour
{
    private SoundSample _soundSample;

    private void Start()
    {
        
        _soundSample = GetComponentInParent<SoundSample>();
    }

    public void StepSound()
    {
        _soundSample.GetComponent<SoundSample>().Step();
    }

    public void JumpSound()
    {
        _soundSample.GetComponent<SoundSample>().Jump();
    }
}
