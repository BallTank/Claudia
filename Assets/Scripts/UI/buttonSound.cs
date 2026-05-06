using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class buttonSound : MonoBehaviour
{
    public AK.Wwise.Event ButtonClickSound = new AK.Wwise.Event(); // 소리
    public AK.Wwise.Event OtherClickSound = new AK.Wwise.Event();
    


    public void MainButtonClick()
    {
        ButtonClickSound.Post(gameObject);
    }


    public void OtherButtonClick()
    {
        OtherClickSound.Post(gameObject);

    }

    private void Update()
    {
    }
}
