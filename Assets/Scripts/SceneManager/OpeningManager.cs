using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class OpeningManager : MonoBehaviour
{
    // 지금 컷
    private int count;
    private GameObject _BackKey;

    void Start()
    {
        count = 0;
        _BackKey = GameObject.Find("BackKey");
    }

    private void Update()
    {
        // 뒤로가는 키 비활성화
        if (count == 0) { _BackKey.SetActive(false); }
        else { _BackKey.SetActive(true); }

        // 최대가 아니면 
        if (count != transform.childCount)
        {
            transform.GetChild(count).gameObject.SetActive(true);
        }

    }
    public void NextKey()
    {
        // ResetCut();

        // 최대가 아니면 다음컷
        if (count != transform.childCount-1) { count++; }
        else
        {
            GameObject.Find("LoadingManager").GetComponent<LoadingManager>().SceneNum = 4;
            SceneManager.LoadScene("LoadingScene");
            // count = 0;
        }
    }

    public void BackKey()
    {
        if (count!=0)
        {
            ResetCut();
            count--;
        }
    }

    public void ResetCut()
    {

        for (int i = 0; i < transform.childCount; i++)
        { transform.GetChild(i).gameObject.SetActive(false); }
    }
}
