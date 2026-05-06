using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public enum StageProgress
{
    LOCK=0,
    OPEN,
    ALREADYOPEN,
    CLEAR,
    ALREADYCLEAR
}

public class GameProgress : MonoBehaviour
{
    public static GameProgress Instance;
    private int _devStage;

    private bool _isAwake;

    public StageProgress[] stageProgress;
    public bool[] SkillProgress = new bool[3];

    private void Awake()
    {
        ResetAwake();
    }

    public void ResetAwake()
    {

        //  이동스킬 획득
        SkillProgress[2] = true;

        // 중복생성 금지, 제거금지
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 스테이지 확인
        _devStage = GameObject.Find("UI_SelectStage").transform.childCount;

        stageProgress = new StageProgress[_devStage];

        stageProgress[0] = StageProgress.OPEN;
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex == 3)
        {
            // 스테이지 확인
            if (!_isAwake)
            {
                _isAwake = true;
                _devStage = GameObject.Find("UI_SelectStage").transform.childCount;
            }
        }
        else { _isAwake = false; }
    }


}
