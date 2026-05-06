using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatPlatform : MonoBehaviour
{
    public bool pushPlatform;
    public bool jumpPlatform;

    // Push
    float _originY;
    float _time;

    public float maxTime = 0.5f;
    public float speed = 1.2f;

    public int originChildCount;

    // jump
    public float JumpForce=17;

    public AK.Wwise.Event SoundEvent = new AK.Wwise.Event();

    void Start()
    {
        if(pushPlatform)
        {
            _originY = transform.position.y;
            gameObject.tag = "MoveGround";
            originChildCount = transform.childCount;
        }

    }

    private void FixedUpdate()
    {
        if(pushPlatform)
        {
            if (transform.childCount != originChildCount)
            {
                if (_time < maxTime) { _time += Time.deltaTime; }
            }
        }

    }
    // Update is called once per frame
    void Update()
    {
        if (pushPlatform) { PushUpdate(); }
    }


    void PushUpdate()
    {
        if (_time > 0)
        {
            if (_time <= maxTime / 2) { transform.position += Vector3.down * Time.deltaTime * speed; }
            else if (_time < maxTime) { transform.position += Vector3.up * Time.deltaTime * speed; }
            else { transform.position = new Vector3(transform.position.x, _originY, transform.position.z); }
        }
        if (transform.childCount == originChildCount)
        {
            _time = 0;
            if (transform.position.y < _originY) { transform.position += Vector3.up * Time.deltaTime * speed; }
            else if (transform.position.y > _originY) { transform.position = new Vector3(transform.position.x, _originY, transform.position.z); }

        }
    }
}
