using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 버튼눌림 판단
public class ButtonPlatform : MonoBehaviour
{    
    // 눌리는 속도
    public float pushSpeed;
    private float minY;

    // 눌리는 오브젝트
    private Transform _button;
    [HideInInspector]
    public bool _isPush;
    [HideInInspector]
    public bool _isPlayerPush;

    private ButtonPlatformManager _BPM;
    private SoundObject _SO;

    private void Awake()
    {
        _button = transform.GetChild(0);

        // Max는 0
        minY = _button.localPosition.y - 0.4f;
        _BPM = GetComponentInParent<ButtonPlatformManager>();
        _SO = GetComponent<SoundObject>();
    }

    private void Update()
    {
        // 자식1로 플레이어가 들어오면 내려감 MinY까지
        if (_isPush || _isPlayerPush)
        {
            if (_button.localPosition.y > minY)
            {
                _BPM._isPushed[transform.GetSiblingIndex()] = false;
                _button.transform.position += Vector3.down * pushSpeed * Time.deltaTime;
            }
            // 완전 밟힘
            else
            {
                _BPM._isPushed[transform.GetSiblingIndex()] = true;
            }
        }
        else
        {
            // 아니면 올라감 OriginY까지
            if (_button.localPosition.y < 0)
            {
                _BPM._isPushed[transform.GetSiblingIndex()] = false;
                _button.transform.position += Vector3.up * pushSpeed * Time.deltaTime;
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.tag == "Movable")
        {
            _SO.AniSoundOn();
            _isPush = true;
        }
        if (collision.transform.tag == "Player")
        {
            _SO.AniSoundOn();
            _isPlayerPush = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.tag == "Movable")
        {
            _SO.AniSoundOff();
            _isPush = false;
        }
        if (collision.transform.tag == "Player")
        {
            _SO.AniSoundOff();
            _isPlayerPush = false;
        }
    }
}
