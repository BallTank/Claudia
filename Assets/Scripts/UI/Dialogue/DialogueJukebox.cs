using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// DM의 사용중 dialogue를 가져와 판단

public class DialogueJukebox : MonoBehaviour
{

    private DialogueManager _DM;
    private Dialogue _Dialogue;

    public int MusicNum;
    private GameObject OriginMusic;
    private GameObject SelectMusic;
    private bool _isUsing;


    void Start()
    {
        _DM = GameObject.Find("UIDialogue").GetComponent<DialogueManager>();
        _Dialogue = transform.GetComponent<Dialogue>();
        SelectMusic = GameObject.Find("BGM").transform.GetChild(MusicNum).gameObject;
        for(int i=0; i<SelectMusic.transform.parent.childCount;i++)
        {
            if (SelectMusic.transform.parent.GetChild(i).gameObject.activeSelf) { OriginMusic = SelectMusic.transform.parent.GetChild(i).gameObject; return; }
        }
    }


    void Update()
    {
        // 자기 대사와 대화하고 있으면 true
        if (_DM._selectDialogue == _Dialogue) { _isUsing = true; }
        else { _isUsing = false; }

        if (_isUsing)
        {         
            if(!OriginMusic)
            {
                for (int i = 0; i < SelectMusic.transform.parent.childCount; i++)
                {
                    if (SelectMusic.transform.parent.GetChild(i).gameObject.activeSelf) { OriginMusic = SelectMusic.transform.parent.GetChild(i).gameObject; }
                }
            }
            // UI가 false면 초기화
            if (_DM.Talking) { OriginMusic.SetActive(false); SelectMusic.SetActive(true); }
            else { SelectMusic.SetActive(false); OriginMusic.SetActive(true); }
        }

        if(!_Dialogue)
        {
            SelectMusic.SetActive(false); OriginMusic.SetActive(true);
            Destroy(this);
        }
    }

    private void OnDestroy()
    {
        if (SelectMusic) { SelectMusic.SetActive(false); }
        if (OriginMusic) { OriginMusic.SetActive(true); }
    }
}
