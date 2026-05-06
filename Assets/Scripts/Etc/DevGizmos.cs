using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;


public class DevGizmos : MonoBehaviour
{
    public List<PolygonCollider2D> AreaConfine;
    public Color gizmoColor;
    void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        FindConfine();
        DrawConfine();
        SetCamera();
    }
    
    void FindConfine()
    {
        AreaConfine.Clear();

        // 자식오브젝트 "Confine"의 자식수대로 추가
        for (int i = 0; i < transform.GetChild(0).childCount; i++)
        {

            if (transform.GetChild(0).GetChild(i).GetComponent<PolygonCollider2D>())
            {
                AreaConfine.Add(transform.GetChild(0).GetChild(i).GetComponent<PolygonCollider2D>());
            }
        }
    }

    void DrawConfine()
    {
        foreach (PolygonCollider2D Area in AreaConfine)
        {
            //Gizmos.DrawCube(Area.bounds.center, Area.bounds.size);
            for (int i = 0; i < Area.GetPath(0).Length; i++)
            {
                for (int j = 0; j < Area.GetPath(0).Length; j++)
                {
                    Gizmos.DrawLine(Area.GetPath(0)[i] + (Vector2)Area.transform.position, Area.GetPath(0)[j] + (Vector2)Area.transform.position);
                }
            }
        }

    }

    void SetCamera()
    {
        for(int i=0;i<AreaConfine.Count;i++)
        {
            GetComponent<Cinemachine.CinemachineClearShot>().
                ChildCameras[i].GetComponent<Cinemachine.CinemachineConfiner>().
                m_BoundingShape2D = AreaConfine[i];
        }
    }
        
}

