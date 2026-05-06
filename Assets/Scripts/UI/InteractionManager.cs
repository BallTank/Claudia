using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// 찹업창과 대사창 통합을 위함
// 아직 개시 전
public class InteractionManager : MonoBehaviour
{
    private Transform _useOdject;
    private Transform _selectOdject;
    private PlayerManager _PM;
    private DialogueManager _DM;
    private PopupWindow _PW;

    void Start()
    {
        _DM = GetComponent<DialogueManager>();
        _PW = GetComponent<PopupWindow>();
    }


    void Update()
    {
        // 사용중인 오브젝트가 없으면
        if(!_useOdject)
        {
            // 가까운 자식 탐색
            FindInteraction();
        }
        // 찾았을때
        else
        {
            // 대화 상호작용이면
            if (_useOdject.GetComponent<Dialogue>())
            {
                //_DM.
            }

            // 정보창 상호작용이면
            else if(_useOdject.GetComponent<PopupWindow>())
            {

            }

        }
    }

    void FindInteraction()
    {
        // 근처 다이얼로그들
        Transform _nearOdject = null;
        float _nearDistance = 5f;

        for (int i = 0; i < transform.childCount - 1; i++)
        {
            if (Vector2.Distance(transform.GetChild(i).position, _PM.transform.position) < _nearDistance)
            {
                _nearOdject = transform.GetChild(i);
                _nearDistance = Vector2.Distance(transform.GetChild(i).position, _PM.transform.position);
            }
        }
        _selectOdject = _nearOdject;
        // 강제대화면 우선순위(priorityDialogue)에 넘김
        if (_selectOdject && _selectOdject.GetComponent<Dialogue>() && _selectOdject.GetComponent<Dialogue>().ForcedDialogue) { _useOdject = _selectOdject; }

    }
}
