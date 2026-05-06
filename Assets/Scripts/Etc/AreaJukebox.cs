using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaJukebox : MonoBehaviour
{

    public int MusicNum;
    private GameObject OriginMusic;
    private GameObject SelectMusic;

    void Start()
    {
        SelectMusic = GameObject.Find("BGM").transform.GetChild(MusicNum).gameObject;
        for (int i = 0; i < SelectMusic.transform.parent.childCount; i++)
        {
            if (SelectMusic.transform.parent.GetChild(i).gameObject.activeSelf) { OriginMusic = SelectMusic.transform.parent.GetChild(i).gameObject; return; }
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
            OriginMusic.SetActive(false); SelectMusic.SetActive(true);
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Player")
            OriginMusic.SetActive(false); SelectMusic.SetActive(true);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
            OriginMusic.SetActive(true); SelectMusic.SetActive(false);
    }

}
