using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class TitleSceneManager : MonoBehaviour
{

    public void ButtonStart()
    {
        GameObject.Find("LoadingManager").GetComponent<LoadingManager>().SceneNum = 1;
        GameObject.Find("SoundBank").GetComponent<SoundObject>().AniSound();
        SceneManager.LoadScene(2);
    }
    public void ButtonExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    public void ButtonOption()
    {
        GameObject.Find("UI_Sound").transform.GetChild(0).gameObject.SetActive(true);
    }
    public void ButtonCredit()
    {
        GameObject.Find("SoundBank").GetComponent<SoundObject>().AniSound();
        SceneManager.LoadScene("EndingCredit");
    }

}
