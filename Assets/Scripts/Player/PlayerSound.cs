using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    Animator animator;

    public AK.Wwise.Event MoveEvent = new AK.Wwise.Event(); // 이동
    public AK.Wwise.Event JumpEvent = new AK.Wwise.Event(); // 점프
    public AK.Wwise.Event DamagedEvent = new AK.Wwise.Event(); // 데미지를 입음
    public AK.Wwise.Event CallEvent = new AK.Wwise.Event(); // 구름을 부름
    public AK.Wwise.Event LightningAtkEvent = new AK.Wwise.Event(); // 구름을 부름

    //public AK.Wwise.Event TeleportEvent = new AK.Wwise.Event(); // 텔레포트
    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {

    }

    public void MoveSound()
    {
        if (!animator.GetCurrentAnimatorStateInfo(1).IsTag("Jump") && !animator.GetCurrentAnimatorStateInfo(1).IsTag("Falling"))
            MoveEvent.Post(gameObject);
    }
    public void JumpSound() { JumpEvent.Post(gameObject); }
    public void DamagedSound() { DamagedEvent.Post(gameObject); }
    public void CallSound() { CallEvent.Post(gameObject); }
    public void LightningSound() { LightningAtkEvent.Post(gameObject); }
}
