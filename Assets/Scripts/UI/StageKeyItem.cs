using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageKeyItem : MonoBehaviour
{

    public int OpenStage;
    private int ClearStage;

    private Animator _Anim;
    private GameProgress _GP;

    private bool _devExcept;

    public GameObject Fx;

    private void Start()
    {
        
        ClearStage = SceneManager.GetActiveScene().buildIndex;
        _Anim = GetComponent<Animator>();
        if (GameObject.Find("GameProgress"))
        {
            _GP = GameObject.Find("GameProgress").GetComponent<GameProgress>();
        }
        else { _devExcept = true; }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            // 해당하는 스테이지 해금
            StageOpen();
            Instantiate(Fx, transform.position+Vector3.up*1.5f, transform.rotation);
            PlayerManager _Player = PlayerManager.Instance;
            // 플레이어 아이템 획득 애니메이션
            _Player.isMovable = false;
            _Player.isGet = true;
            _Player.MyAnimator.SetFloat("speed", 0);
            _Player.MyRigidbody2D.velocity = Vector2.zero;
            _Player.MyAnimator.ResetTrigger("jump");
            _Player.MyAnimator.SetTrigger("get");
            Destroy(GetComponent<BoxCollider2D>());
        }

    }

    public void ExitAnim()
    {
        PlayerManager.Instance.isMovable = true;
    }

    public void StageOpen()
    {
        if (!_devExcept)
        {
            _GP.stageProgress[OpenStage] = StageProgress.OPEN;
            if (OpenStage != 0) { _GP.stageProgress[ClearStage - 6] = StageProgress.CLEAR; }
        }
        if (_Anim) _Anim.SetBool("Exit", true);

    }
}
