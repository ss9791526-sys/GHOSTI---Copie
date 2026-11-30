using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class RoomCamPartLim : MonoBehaviour
{
    private GameObject VCam;
    private PolygonCollider2D PolCol;

    private void Start()
    {
        PolCol = GetComponent<PolygonCollider2D>();
    }

    public void SetCam(GameObject Cam)
    {
        VCam = Cam;
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !other.isTrigger)
        {
            VCam.GetComponent<CinemachineConfiner>().m_BoundingShape2D = PolCol;
        }
    }

}
