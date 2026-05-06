using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudLightning : MonoBehaviour
{

    // 추락속도
    public float fallSpeed;

    // 생명
    public float lightLife;
    private float _timeLife;

    public GameObject Fx;

    private void FixedUpdate()
    {
        _timeLife += Time.deltaTime;
    }

    void Update()
    {
        // 추락
        transform.position += Vector3.down * fallSpeed;
        // 제거
        if (_timeLife >= lightLife) { Destroy(gameObject); }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Ground" || collision.transform.tag == "Creature" || collision.transform.tag == "Movable" || collision.transform.tag == "MoveGround")
        {
            GameObject createFx = Instantiate(Fx, new Vector2(transform.position.x, transform.position.y) + Vector2.down, transform.rotation);
            Destroy(createFx, 0.3f); Destroy(gameObject);
        }
    }
    
}
