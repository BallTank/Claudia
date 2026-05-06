using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShadowFollow : MonoBehaviour
{

    public LayerMask platformLayer;
    public Vector2 plusPos;

    public GameObject shadowPrefab;   // 섀도우 프리팹
    public Sprite shadowImage;
    public GameObject shadow;

    private void Start()
    {
        if (transform.tag == "Player") { plusPos = Vector2.down * 0.05f; }
        shadow = Instantiate(shadowPrefab, transform.position, transform.rotation);
        if (shadowImage) shadow.GetComponent<SpriteRenderer>().sprite = shadowImage;
    }
    // Update is called once per frame
    void Update()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector3.down, 999, platformLayer);
        
        if (hit) { shadow.transform.position = hit.point + plusPos; }
        else { Destroy(shadow); Destroy(this); }

    }
}
