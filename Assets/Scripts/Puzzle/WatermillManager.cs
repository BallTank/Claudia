using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Watermill에서 받은 정보로 모두를 회전시킴
// 소리작동

public class WatermillManager : MonoBehaviour
{
    public static WatermillManager watermillManager;
    

    public AK.Wwise.Event SoundEvent = new AK.Wwise.Event(); // 소리

    // 자식 오브젝트들
    private List<GameObject> _wheels = new List<GameObject>();
    
    public float MaxwheelPow;
    [HideInInspector]
    public float wheelPow;

    [HideInInspector]
    public float soundTime; // 소리 재생 시간
    private bool _soundStart = true;
    

    void Start()
    {
        watermillManager = this;
        for (int i = 0; i < transform.childCount; i++)
        { _wheels.Add(transform.GetChild(i).gameObject);}

        soundTime = 1;
    }
    private void LateUpdate()
    {
        if (soundTime >= 0) { soundTime -= Time.deltaTime; }
    }
    void Update()
    {
        // 최대 회전속도 조절
        if (wheelPow > MaxwheelPow) { wheelPow = MaxwheelPow; }
        else if (wheelPow < -MaxwheelPow) { wheelPow = -MaxwheelPow; }

        //RotationWheel();

        // 사운드
        if (soundTime >= 0) { SoundOn(); }
        else { SoundOff(); }
        
    }

    // 수동 온오프 사운드
    public void SoundOn() { if (!_soundStart) { SoundEvent.Post(gameObject); _soundStart = true; } }
    public void SoundOff() { SoundEvent.Stop(gameObject); _soundStart = false; }
    
    
    void RotationWheel()
    {
        // wheelPow를 짝수는 반전
        for (int i = 0; i < _wheels.Count; i++)
        {
            if (i % 2 == 0) { _wheels[i].transform.Rotate(0, 0, -wheelPow * Time.deltaTime); }
            else { _wheels[i].transform.Rotate(0, 0, wheelPow* Time.deltaTime); }
        }
    }

    public void SetWheelDir(float dir)
    {
        // 호출될때마다 소리시간 초기화
        soundTime = 1;
        wheelPow += dir;
        
    }

}
