using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    Animator animator;
    public static bool gameOver;

    private void Awake()
    {
        gameOver = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver)
        {
            animator.SetBool("IsGameOver", true);           //게임오버 애니매이션을 켠다
            Invoke("GotoMain", 6);                         //3초 지나면
        }
    }

    void GotoMain()
    {
        SceneManager.LoadScene("TitleScene");       //타이틀 씬으로 전환된다.
    }
   
    
}
