using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BridgeYuriEvent : MonoBehaviour
{

    public float FadeDelayTime; // 페이드 딜레이
    public float FadeTime; // 암흑 유지 시간
    public float EventTime; // 주디 유리 보여주는 시간
    
    private GameObject _Key;
    private GameObject _EventCut;
    private Animator _FadeIn;

    private int _progress;
    // 0 : 키가 없어졌다면 페이드 딜레이를 셈, 페이드하면 ++
    // 1 : 페이드 타임을 셈, 페이드 클리어하면 ++
    // 2 : 이벤트 타임을 셈, 0이하로 떨어지면 씬 전환


    void Start()
    {
        _Key = transform.GetChild(0).gameObject;
        _EventCut = transform.GetChild(1).gameObject;
        _FadeIn = GameObject.Find("UI_FadeIn").GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        switch(_progress)
        {
            case 0:
                if (!_Key) { FadeDelayTime -= Time.deltaTime; }
                if (FadeDelayTime <= 0) { _FadeIn.SetBool("isClear", false); _progress++; }
                break;
            case 1:
                FadeTime -= Time.deltaTime;
                if (FadeTime / 2 <= 0) { _EventCut.SetActive(true); }
                if (FadeTime <= 0) { _FadeIn.SetBool("isClear", true); PlayerManager.Instance.GetComponent<PlayerManager>().isMovable = false; _progress++; }
                break;
            case 2:
                EventTime -= Time.deltaTime;
                if (EventTime <= 0) { EndSB(); }
                break;
        }
    }

    private void EndSB()
    {
        if (GameObject.Find("Cloud"))
        {
            GameObject.Find("Cloud").GetComponent<CloudManager>().GP.SkillProgress = GameObject.Find("Cloud").GetComponent<CloudManager>().getSkill;
        }
        AkSoundEngine.StopAll();
        SceneManager.LoadScene(3);
    }

}
