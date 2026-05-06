using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 임시 스크립트입니다.
// BasicFunc를 풀어줍니다.
// Esc를 누를때 나타나는 Exit에만 쓰입니다

public class UICanvas : MonoBehaviour
{
    public GameObject _object;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   public void CloseObject()
    {
        _object.SetActive(false);
        transform.parent.parent.GetComponent<BasicFunc>()._object = transform.parent.parent.Find("PauseUI").gameObject;
    }
   public void OpenObject()
    {
        _object.SetActive(true);
        transform.parent.parent.GetComponent<BasicFunc>()._object = _object;
    }
}
