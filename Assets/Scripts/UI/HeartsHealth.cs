using UnityEngine;
using UnityEngine.UI;

public class HeartsHealth : MonoBehaviour
{
    public int health;          //현 체력
    public int numOfHearts;    //최대 하트의 개수 

    public Image[] hearts;      //하트 이미지, 하트 오브젝트들을 여기에 집어 넣는다.
    public Sprite fullHeart;    //빨간 하트이미지
    public Sprite emptyHeart;   //까만 하트

    private void Update()
    {
        if (health > numOfHearts) { health = numOfHearts; }     //현재체력이 최대 하트보다 많다면, 현재하트개수를 최대하트개수로 조정한다.

        for (int i = 0; i < hearts.Length; i++)                 //하트이미지의 개수만큼 for 돌린다. i는 현재 하트, health는 까만 하트까지 포함한 현재 체력
        {
            if (i < health) { hearts[i].sprite = fullHeart; }   //현재 체력들을 빨간 하트로 만든다.
            else { hearts[i].sprite = emptyHeart; }             //나머지는 까만 하트로

            if (i < numOfHearts) { hearts[i].enabled = true; }  //현재 체력들은 이미지를 보여준다.
            else { hearts[i].enabled = false; }                 //나머지는 안보여준다, 까만 하트도 안보여준다. 
        }
    }
}
