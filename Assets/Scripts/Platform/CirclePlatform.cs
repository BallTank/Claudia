using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class CirclePlatform : MonoBehaviour
{
    [SerializeField]
    Transform rotationCenter;

    [SerializeField]
    float rotationRadius, angularSpeed;

    float posX, posY, angle;


    public bool start = false;
    public float DisplayAngle;

    private WatermillManager _WM;
    private float _mySign;

    private void Start()
    {
        _mySign = transform.parent.GetSiblingIndex() % 2 == 0 ? -1 : 1;
        _WM = transform.parent.parent.parent.GetComponentInChildren<WatermillManager>();
        angle = CalculateAngle(rotationCenter.position, transform.position);
        rotationRadius = Vector2.Distance(rotationCenter.position, transform.position);
    }
    private void Update()
    {
        angularSpeed = _WM.wheelPow * _mySign;
        DisplayAngle = angle;
        angle += Time.deltaTime * angularSpeed;

        posX = rotationCenter.position.x + Mathf.Cos(angle * Mathf.Deg2Rad) * rotationRadius;
        posY = rotationCenter.position.y + Mathf.Sin(angle * Mathf.Deg2Rad) * rotationRadius;

        transform.position = new Vector2(posX, posY);


        if (angle > 360f)
        {
            angle = 0f;
        }
    }

    private float CalculateAngle(Vector2 center, Vector2 platform)
    {
        //angle = Quaternion.FromToRotation(Vector2.up, platform - center).eulerAngles.z;
        Vector2 v = platform - center;
        float output;
        output = Mathf.Atan2(v.y, v.x) * (Mathf.Rad2Deg);
        if(output < 0) { output += 360; }
        return output;
    }
}
