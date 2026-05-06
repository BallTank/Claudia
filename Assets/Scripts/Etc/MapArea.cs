using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapArea : MonoBehaviour
{
    private GameObject _UIMap;
    public int _childNum;

    private void Start()
    {
        _childNum = transform.GetSiblingIndex();
        _UIMap = GameObject.Find("UIMapInfo").transform.GetChild(0).GetChild(0).GetChild(_childNum).gameObject;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            _UIMap.SetActive(true);
        }
    }

}
