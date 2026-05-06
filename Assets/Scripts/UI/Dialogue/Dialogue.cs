using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum DialogueActing
{
    START = 0,
    IDLE,
    SPECIAL0,
    SPECIAL1,
    SPECIAL2,
    END
}

public class Dialogue : MonoBehaviour
{
    public bool ForcedDialogue; // 강제인가?

    public Animator Actor; // 말하는 사람
    [TextArea(1, 5)]
    public string[] sentences; // 대사
    public DialogueActing[] sentencesActing; // 애니메이션 동작
    public GameObject[] DropObject; // 오브젝트 생성
    public Vector2[] DropPosition; // 오브젝트 생성

    public Dialogue nextDialogue; // 다음 대사 (Basic)

    public AK.Wwise.Event SoundEvent = new AK.Wwise.Event(); // 소리
    
}
