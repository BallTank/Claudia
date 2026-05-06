using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppleTreeManager : MonoBehaviour
{
    public GameObject Apple;


    void Start()
    {
        transform.GetChild(Random.Range(0, 3)).GetComponent<ObjectTrigger>().setObject = Apple; 
    }
}
