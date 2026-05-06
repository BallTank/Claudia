using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventCommand : MonoBehaviour
{
    public bool ForcedEvent; // 강제인가?

    // 출력 상태
    [TextArea(1, 2)]
    public string[] CommandList;

    public EventCommand nextEvent; // 다음 이벤트 (Basic)

}
