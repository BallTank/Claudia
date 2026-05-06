using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AlphabetBlock : MonoBehaviour
{
    public string Alphabets = "ELNOP";
    public char Alphabet;
    public string word;

    private Text _text;

    private AlphabetBlock _BottomBlock;

    void Start()
    {
        _text = GetComponentInChildren<Text>();
        Alphabet = Alphabets.ToCharArray(Random.Range(0, 5), 1)[0];
        _text.text = Alphabet.ToString();
    }

    void Update()
    {
        GetBottomBlock();

        if (_BottomBlock!=null)
        {
            word = Alphabet + _BottomBlock.word;
        }
        else
        {
            word = Alphabet.ToString();
        }
    }

    void GetBottomBlock()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position + Vector3.down * 0.5f, 0.5f);


        if (colliders.Length != 0)
        {
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].GetComponent<AlphabetBlock>() && transform != colliders[i].transform)
                {
                    _BottomBlock = colliders[i].gameObject.GetComponent<AlphabetBlock>();
                    return;
                }
                else { _BottomBlock = null; }
            }
        }
        else
        {
            _BottomBlock = null;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Lightning")
        {
            if(word == "OPEN")
            {
            }
            
        }
    }
}
