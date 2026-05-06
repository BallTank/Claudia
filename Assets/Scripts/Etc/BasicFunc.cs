using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BasicFunc : MonoBehaviour
{
    public int sceneNum;
    public bool isGameManager;
    public bool isLoading;
    public bool isDistance;
    public bool isPause;
    public float setFloat;

    public GameObject _object;

    private void Start()
    {
        if (isGameManager) { _object = transform.Find("PauseUI").gameObject; }
        if (isDistance) { _object = PlayerManager.Instance.gameObject; }
    }

    private void Update()
    {
        if (isGameManager) { GameManager(); }
        if (Input.GetKey(KeyCode.Insert)) { AkSoundEngine.StopAll(); ResetKey(); }
        if (Input.GetKey(KeyCode.Home))
        {
            AkSoundEngine.StopAll();
            if (GameProgress.Instance) { GameProgress.Instance.ResetAwake(); }
            SceneManager.LoadScene(0);
        }
        if (isDistance && Vector2.Distance(_object.transform.position, transform.position) <= setFloat) { AkSoundEngine.StopAll(); Invoke("EndSB", 1); }
    }

    private void OnEnable()
    {
        if (isPause) { Time.timeScale = 0; }
    }
    private void OnDisable()
    {
        if (isPause) { Time.timeScale = 1; }
    }
    public void EndSB()
    {
        if (!(SceneManager.GetActiveScene().buildIndex == 4 || SceneManager.GetActiveScene().buildIndex == 5))
        {
            if (GameObject.Find("Cloud"))
            {
                GameObject.Find("Cloud").GetComponent<CloudManager>().GP.SkillProgress 
                    = GameObject.Find("Cloud").GetComponent<CloudManager>().getSkill;
            }
        }
        GameObject.Find("LoadingManager").GetComponent<LoadingManager>().SceneNum = sceneNum;
        AkSoundEngine.StopAll();
        SceneManager.LoadScene(2);

    }

    void ResetKey()
    {
        if (GameObject.Find("LoadingManager")) { GameObject.Find("LoadingManager").GetComponent<LoadingManager>().SceneNum = SceneManager.GetActiveScene().buildIndex; }
        if (GameObject.Find("LoadingManager")) { GameObject.Find("LoadingManager").GetComponent<LoadingManager>().SceneNum = SceneManager.GetActiveScene().buildIndex; }
        SceneManager.LoadScene(2);
    }

    void GameManager()
    {
        // Esc를 누르면 창닫기. 팝업이 켜져있지 않은 경우
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if(!PopupWindow.Instance._WindowUI.activeSelf&& !GameObject.Find("UICanvas").transform.GetChild(2).gameObject.activeSelf)
            {
                // 정지UI가 켜져있으면 끄고, 꺼져있으면 켠다
                if (!_object) { _object = transform.Find("PauseUI").gameObject; }
                if (_object.activeSelf) { NonePause(); _object = transform.Find("PauseUI").gameObject; }
                else { _object.SetActive(true); }

            }
            else if(GameObject.Find("UICanvas").transform.GetChild(2).gameObject.activeSelf)
            {
                GameObject.Find("UICanvas").transform.GetComponentInChildren<CloudSkillItem>().CloseButton();
            }
        }
    }
    public void FixedUpdate() { if (isLoading) { setFloat -= Time.deltaTime; if (setFloat < 0) { SceneManager.LoadScene(sceneNum); } } }

    public void SceneChange() { SceneManager.LoadScene(sceneNum);  }

    public void ButtonExit() { StartCoroutine("ExitFunc"); }

    IEnumerator ExitFunc()
    {
        yield return new WaitForSeconds(1.0f); SceneManager.LoadScene(sceneNum);
    }
    public void NonePause() { _object.gameObject.SetActive(false); }
}
