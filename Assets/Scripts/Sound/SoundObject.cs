using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundObject : MonoBehaviour
{
    // 메모공간
    [TextArea]
    public string Memo;

    public bool IsBGM;
    public bool IsStart;
    public AK.Wwise.Event SoundEvent = new AK.Wwise.Event(); // 소리
    public AK.Wwise.Event SoundSecondEvent = new AK.Wwise.Event(); // 한 애니메이션에 두가지 소리일 경우

    [Range(0f, 100f)]
    public float BGMRange = 100;
    public AK.Wwise.RTPC BGM;

    // 백그라운드면 스타트 할때만
    private void Start() { if (IsBGM) { SoundEvent.Post(gameObject);}  /*Debug.Log(Memo + "," + gameObject.name);*/ }

    // 애니메이션 사운드
    public void AniSound() { SoundEvent.Post(gameObject); }
    public void AniSecondSound() { SoundSecondEvent.Post(gameObject); }

    // 수동 온오프 사운드
    public void AniSoundOn() { if (!IsStart) { SoundEvent.Post(gameObject); IsStart = true; } }
    public void AniSoundOff() {  SoundEvent.Stop(gameObject); IsStart = false; }

}
