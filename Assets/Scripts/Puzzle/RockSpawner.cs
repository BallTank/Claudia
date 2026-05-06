using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class RockSpawner : MonoBehaviour
{
    // 기본 변수
    public GameObject ObjectPrefab; // 스폰 할 오브젝트 프리팹
    public Sprite[] ObjectSprite; // 스폰 할 오브젝트 이미지

    public Animator[] ChildAnim;

    int childCount;

    void Start()
    {
        childCount = transform.childCount;
        ChildAnim = new Animator[childCount];
        for (int i = 0; i < childCount; i++) { ChildAnim[i] = transform.GetChild(i).GetComponent<Animator>(); }
    }


    void Update()
    {

        for (int i = 0; i < childCount; i++)
        {
            if (transform.GetChild(i).childCount == 0)
            {
                ChildAnim[i].SetBool("enable", true);
                var _rock = Instantiate<GameObject>(ObjectPrefab, transform.GetChild(i));
                _rock.GetComponent<Animator>().SetBool("Active", true);
                _rock.GetComponent<SpriteRenderer>().sprite = ObjectSprite[i];
            }
            else { ChildAnim[i].SetBool("enable", false); }
        }
    }
}
