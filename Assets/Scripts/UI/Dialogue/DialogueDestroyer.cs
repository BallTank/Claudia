using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// DM의 사용중 dialogue와 count를 가져와 판단

public class DialogueDestroyer : MonoBehaviour
{
    private DialogueManager _DM;
    private Dialogue _Dialogue;

    public GameObject DestroyFx;
    public int count;
    public List<GameObject> DestroyObjects;

    void Start()
    {
        _DM = GameObject.Find("UIDialogue").GetComponent<DialogueManager>();
        _Dialogue = transform.GetComponent<Dialogue>();
    }

    void Update()
    {
        if (_DM._selectDialogue == _Dialogue)
        {
            if (_DM.count == count)
            {
                foreach (GameObject G in DestroyObjects)
                {
                    Instantiate(DestroyFx, G.transform.position, transform.rotation);
                    Destroy(G);
                }
                Destroy(this);
            }
        }
    }
}
