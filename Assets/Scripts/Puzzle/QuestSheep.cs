using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 똑똑한 양
public class QuestSheep : MonoBehaviour
{
    public Transform EventPos;
    private Transform Player;

    public bool startQuest;
    public bool readyBrave;
    public bool readyHungry;

    private Dialogue BraveDialogue;
    private Dialogue HungryDialogue;

    public Animator BridgeAnim;
    [TextArea(1, 2)]
    public string[] CarefulSentences;
    [TextArea(1, 2)]
    public string[] BraveSentences;
    [TextArea(1, 2)]
    public string[] HungrySentences;


    // 연출
    private bool _isEvent = false;
    public Cinemachine.CinemachineVirtualCamera _VirtualCamera;

    void Start()
    {
        Player = PlayerManager.Instance.transform;
        BraveDialogue = GameObject.Find("Sheep_Brave").GetComponentInChildren<Dialogue>();
        HungryDialogue = GameObject.Find("Sheep_Hungry").GetComponentInChildren<Dialogue>();
    }

    void Update()
    {
        /*
        // 처음 자동대화
        if (!startQuest && Vector2.Distance(transform.position, Player.position) <= 7.5f) { transform.GetComponent<Dialogue>().SendDialogue(); startQuest = true; }

        // 용감은 대화 함 했을때
        if (!readyBrave) { readyBrave = BraveDialogue.useDialogue; }

        // 배고픈은 퀘스트 완료했을때
        if (!readyHungry) { readyHungry = HungryDialogue.transform.parent.GetChild(1).GetComponent<DialogueTrigger>().enabled && HungryDialogue.useDialogue; }

        // 둘 중 하나를 찾았으면 다시 알리지 않음
        if (readyHungry || readyBrave) { Destroy(transform.GetComponent<DialogueTrigger>()); }

        // 마지막 양과 대화를 하면 대사를 바꾸고 이벤트 진행
        if (readyHungry && readyBrave)
        {


            // 대화가 끝나면
            if (!HungryDialogue.useDialogue && !BraveDialogue.useDialogue)
            {
                // 대사변경
                BraveDialogue.sentences = BraveSentences;
                HungryDialogue.sentences = HungrySentences;
                GetComponent<Dialogue>().sentences = CarefulSentences;

            }

            // 영역에 들어서면 이벤트 진행
            if (Vector2.Distance(EventPos.position, Player.position) <= 0.5f && !_isEvent)
            {
                Camera.main.transform.root.Find("Camera Setting").gameObject.active = false;
                BridgeAnim.transform.GetChild(0).gameObject.active = true;

                Player.GetComponent<PlayerFinal>().isMovable = false;
                BridgeAnim.SetBool("Bridge", true);
                _isEvent = true;
            }

        }

        // BridgeTest();
        */
    }

    void BridgeTest()
    {

        if (Vector2.Distance(EventPos.position, Player.position) <= 0.5f && !_isEvent)
        {
            
            Camera.main.transform.root.Find("Camera Setting").gameObject.active = false;
            BridgeAnim.transform.GetChild(0).gameObject.active = true;

            Player.GetComponent<PlayerManager>().isMovable = false;
            BridgeAnim.SetBool("Bridge", true);
            _isEvent = true;

        }
    }
}
