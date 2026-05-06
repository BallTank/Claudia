using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor;

public class SelectSceneManager : MonoBehaviour
{
    private GameProgress _GP;
    private Animator _PopAnim;
    private Animator _RouteAnim;
    private Animator _PlayerAnim;
    private Image _PlayerImage;
    private int _stageNum;

    private GameObject _Cursor;

    public Sprite[] StageInfo;
    public GameObject SelectFx;
    public AK.Wwise.Event StartDoor = new AK.Wwise.Event(); // 소리

    void Start()
    {
        _GP = GameObject.Find("GameProgress").GetComponent<GameProgress>();
        _PopAnim = GameObject.Find("UI_SelectPopup").GetComponent<Animator>();
        _RouteAnim = GameObject.Find("UI_SelectRoute").GetComponent<Animator>();
        _PlayerAnim = _RouteAnim.transform.GetChild(0).GetComponent<Animator>();
        _PlayerImage = _PlayerAnim.GetComponent<Image>();

        _Cursor = GameObject.Find("UI_Cursor").transform.GetChild(0).gameObject;

        // 진척도 표시
        SetProgress();
    }
   

    void SetProgress()
    {
        for(int i=0; i<transform.childCount;i++)
        {
            transform.GetChild(i).GetComponent<Animator>().SetInteger("Progress", (int)_GP.stageProgress[i]);
            if (_GP.stageProgress[i] == StageProgress.OPEN) { _GP.stageProgress[i] = StageProgress.ALREADYOPEN; }
            if (_GP.stageProgress[i] == StageProgress.CLEAR) { _GP.stageProgress[i] = StageProgress.ALREADYCLEAR; }

            // 설명창 이미지 변경
            _Cursor.transform.GetChild(i).GetComponent<Image>().sprite = (int)_GP.stageProgress[i] != 0 ? StageInfo[i] : StageInfo[StageInfo.Length - 1];

            // 스티커 활성화
            _Cursor.transform.GetChild(i).GetChild(0).gameObject.SetActive((int)_GP.stageProgress[i] != 0 ? true : false);
        }
    }

    public void StageButton(int StageNum)
    {

        if(!_Cursor)
        {
            _Cursor = GameObject.Find("UI_Cursor").transform.GetChild(0).gameObject;
            for (int i = 0; i < transform.childCount; i++)
            {
                // 설명창 이미지 변경
                _Cursor.transform.GetChild(i).GetComponent<Image>().sprite = (int)_GP.stageProgress[i] != 0 ? StageInfo[i] : StageInfo[StageInfo.Length - 1];

                // 스티커 활성화
                _Cursor.transform.GetChild(i).GetChild(0).gameObject.SetActive((int)_GP.stageProgress[i] != 0 ? true : false);
            }
        }
        // 스테이지가 잠기지 않았으면
        if ((int)_GP.stageProgress[StageNum] != 0)
        {
            // 이동
            _RouteAnim.SetBool("isUp", _stageNum < StageNum);
            _RouteAnim.SetFloat("PlaySpeed", _stageNum < StageNum ? 1 : -1);
            _RouteAnim.SetInteger("selectNum", StageNum);

            // 플레이어 달리기, 플립
            if (_stageNum != StageNum)
            {
                _PlayerAnim.SetBool("isRun", true); Invoke("ArrivePlayer", Mathf.Abs(_stageNum - StageNum) * 0.8f);
                _PlayerAnim.transform.localScale = new Vector3(_stageNum < StageNum ? 1 : -1, 1, 1);
            }
            else
            {
                _PopAnim.SetBool((int)_GP.stageProgress[_stageNum] == 0 ? "Lock" : "Open", true);
            }
            _stageNum = StageNum;

        }
        else
        {
            _PopAnim.SetBool("Lock", true);
        }

        //var fx = Instantiate(SelectFx, transform.GetChild(StageNum).position, transform.rotation);
        Vector3 MousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        var fx = Instantiate(SelectFx, new Vector3(MousePos.x, MousePos.y, 0), transform.rotation);
        Destroy(fx, 2);

    }
    public void ArrivePlayer()
    {
        _PlayerAnim.SetBool("isRun", false);
        _PopAnim.SetBool((int)_GP.stageProgress[_stageNum] == 0 ? "Lock" : "Open", true);

    }
    public void StartButton()
    {
        GameObject.Find("LoadingManager").GetComponent<LoadingManager>().SceneNum = _stageNum + 6;
        AkSoundEngine.StopAll();
        StartDoor.Post(GameObject.Find("SoundBank"));
        SceneManager.LoadScene(2);
    }

    public void ExitButton()
    {
        _PopAnim.SetBool("Open", false);
    }

    public void EnterPointer(int StageNum)
    {
        _Cursor.transform.GetChild(StageNum).gameObject.SetActive(true);
    }
    public void ExitPointer(int StageNum)
    {
        _Cursor.transform.GetChild(StageNum).gameObject.SetActive(false);
    }
}
