using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageBehaviour : StateMachineBehaviour
{
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)   //현재 애니메이션에 들어가 있다면
    {
        PlayerManager.Instance.TakingDamage = true;                                       //뎀지 받는 거 참
        animator.GetComponent<PlayerManager>().MyRigidbody2D.velocity = Vector2.zero;     //속도 0

        int dir;                                                                        //캐릭터 방향
        if (PlayerManager.Instance.FacingRight) dir = -1;                                 //캐릭터가 오른쪽을 보고있다면 dir = -1
        else { dir = -1; }                                                              //아니라면                   dir = -1     이 if문을 왜 썼는지 지금보니 모르겠다.

        animator.GetComponent<PlayerManager>().MyRigidbody2D.velocity = new Vector2(      //속력을 현재 속력에서 넉백길이* dir만큼 더해준다.
                PlayerManager.Instance.MyRigidbody2D.velocity.x + PlayerManager.Instance.KnockBack * dir,
                PlayerManager.Instance.MyRigidbody2D.velocity.y);
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    
    //}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)//현재 애니메이션에 나온다면
    {
        PlayerManager.Instance.TakingDamage = false;      //데미지를 받는가 거짓
    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
