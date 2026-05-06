using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudSound : MonoBehaviour
{
    Animator animator;
    private CloudManager _cloud;

    public AK.Wwise.Event MoveEvent = new AK.Wwise.Event(); // 이동
    public AK.Wwise.Event TeleEvent = new AK.Wwise.Event(); // 텔포
    public AK.Wwise.Event LightEvent = new AK.Wwise.Event(); // 번개
    public AK.Wwise.Event RainEvent = new AK.Wwise.Event(); // 비
    public AK.Wwise.Event BoxEvent = new AK.Wwise.Event(); // 이동

    private Animator _player;

    //public AK.Wwise.Event TeleportEvent = new AK.Wwise.Event(); // 텔레포트
    private void Start()
    {
        animator = GetComponent<Animator>();
        _cloud = GetComponentInParent<CloudManager>();
    }

    private void Update()
    {
        if (_cloud.CState != CloudState.RAIN) { RainStop(); }

    }

    public void MoveSound() { MoveEvent.Post(gameObject); }
    public void TeleSound() { TeleEvent.Post(gameObject); }
    public void LightSound() { LightEvent.Post(gameObject);}
    public void RainStart() { RainEvent.Post(gameObject); }
    public void RainStop() { RainEvent.Stop(gameObject); }
    public void BoxSound() { BoxEvent.Post(gameObject); }


}
