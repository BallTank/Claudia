using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationFunc : MonoBehaviour
{
    void PlatypusAnim() { transform.GetComponentInParent<PlatypusManager>().isStepped = false; transform.GetComponentInParent<PlatypusManager>().isSturn = false; }
//    void FireAnim() { for (int i = transform.childCount; i > 0; i--) { Destroy(transform.GetChild(i - 1).gameObject); } }
    void FireRed() { transform.GetChild(3).GetComponent<Animator>().SetBool("start", true); }
    //void EarthwormAnim() { transform.GetComponentInParent<EarthwormManager>().isUp = false; }

    void BridgeAnim()
    {
        transform.GetChild(0).gameObject.SetActive(false);
        Camera.main.transform.root.Find("Camera Setting").gameObject.SetActive(true);
        PlayerManager.Instance.transform.GetComponent<PlayerManager>().isMovable = true;
    }

    void DestroyObject() { Destroy(transform.root.gameObject); }
    void DestroyParent() { Destroy(transform.parent.gameObject); }
    void DestroyMe() { Destroy(gameObject); }

    void DestroyBoxColliderParent() { Destroy(transform.GetComponentInParent<BoxCollider2D>()); }

    void UILockFalse() { GetComponent<Animator>().SetBool("Lock", false); }
    public void RoutePlayer() { GetComponent<Animator>().SetBool("isRun", false); }

    public void PriorityDig()
    {
        GameObject.Find("UIDialogue").GetComponent<DialogueManager>().priorityDialogue = GetComponent<Dialogue>(); 
    }
}
