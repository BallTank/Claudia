using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CursorSystem : MonoBehaviour
{
    public AK.Wwise.Event ClickSound = new AK.Wwise.Event(); // 소리

    public Sprite cursorIdle;
    public Sprite cursorClick;
    public Vector3 errorRange;
    

    Image _image;

    private void Start()
    {
        // 커서 비활성화
        Cursor.visible = false;
        _image = GetComponentInChildren<Image>();

    }
    private void Update()
    {
        transform.GetChild(0).position = Input.mousePosition + errorRange;
        if (Input.GetMouseButtonDown(0)) { ClickSound.Post(gameObject); }
        if (Input.GetMouseButton(0)) { _image.sprite = cursorClick; }
        else { _image.sprite = cursorIdle; }
    }
}
