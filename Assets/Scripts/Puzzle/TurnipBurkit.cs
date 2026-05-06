using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 나중에 TurnipBurkit으로 변경
public class TurnipBurkit : MonoBehaviour
{
    public int turnipMax;
    private Dialogue farmerDialogue;
    [TextArea(1, 2)] public string[] farmerSentences;

    private Dialogue HungryDialogue;
    [TextArea(1, 2)] public string[] HungrySentences;

    public int _turnipCount;
    private GameObject _turnipSpawner;

    public Transform RayPosL;
    public Transform RayPosR;

    private void Start()
    {
        farmerDialogue = GameObject.Find("Dog_Human").GetComponentInChildren<Dialogue>();
        HungryDialogue = GameObject.Find("Sheep_Hungry").GetComponentInChildren<Dialogue>();
    }

    void Update()
    {
        // 스포너가 없고 찾을 수 있으면 찾는다
        if (!_turnipSpawner && GameObject.Find("Gimmick_TurnipSpawner(Clone)"))
        { _turnipSpawner = GameObject.Find("Gimmick_TurnipSpawner(Clone)"); }

        // 찾았으면 마스크 오브젝트 설정
        if (_turnipSpawner) { _turnipSpawner.GetComponent<ObjectSpawner>().MaskObject = gameObject; }

        // 다 찼으면 스포너 제거, 농부 대사 변경
        if (_turnipCount >= turnipMax)
        {
            Destroy(_turnipSpawner);
            farmerDialogue.sentences = farmerSentences;
            
            if (Vector2.Distance(transform.position, HungryDialogue.transform.position) <= 4.0f)
            {
                HungryDialogue.sentences = HungrySentences;
                //HungryDialogue.transform.GetComponent<DialogueTrigger>().enabled = true;
                //HungryDialogue.transform.parent.GetChild(1).GetComponent<DialogueTrigger>().enabled = true;
                Destroy(gameObject);
            }

        }
    }

    void RayEdge()
    {
        int layerMask = (-1) - ((1 << LayerMask.NameToLayer("UI")) | (1 << LayerMask.NameToLayer("Cloud")));
        RaycastHit2D hitL = Physics2D.Raycast(RayPosL.position, Vector3.up, 0.5f, layerMask);
        RaycastHit2D hitR = Physics2D.Raycast(RayPosR.position, Vector3.up, 0.5f, layerMask);

        if (hitL.transform) { if (hitL.transform.GetComponent<TurnipMove>()) { hitL.transform.GetComponent<TurnipMove>().isBreak = true; } }
        if (hitR.transform) { if (hitR.transform.GetComponent<TurnipMove>()) { hitR.transform.GetComponent<TurnipMove>().isBreak = true; } }
    }
    
}
