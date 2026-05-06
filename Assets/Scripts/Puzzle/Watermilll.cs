using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// WatermillManager에 회전 신호 값을 줌
public class Watermilll : MonoBehaviour
{
    private WatermillManager _WM;
    private float _mySign;

    void Start()
    {
        _WM = GetComponentInParent<WatermillManager>();
        _mySign = transform.GetSiblingIndex() % 2 == 0 ? 1 : -1;
    }

    private void Update()
    {
        transform.Rotate(0, 0, _WM.wheelPow * -_mySign * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Rain")
        {
            _WM.SetWheelDir(collision.transform.position.x <= transform.position.x ? -1 * _mySign : 1 * _mySign);
        }
    }
}
