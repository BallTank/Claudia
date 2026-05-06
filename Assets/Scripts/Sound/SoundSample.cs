using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundSample : MonoBehaviour
{
    public AK.Wwise.Event FootStepEvent = new AK.Wwise.Event();


    //public AK.Wwise.Event FootStepEvent = new AK.Wwise.Event(); // 선언
    public AK.Wwise.Event JumpEvent = new AK.Wwise.Event(); // 선언


    public void Step()
    {
        FootStepEvent.Post(gameObject);
    }
    public void Jump()
    {
        JumpEvent.Post(gameObject);
    }
}
