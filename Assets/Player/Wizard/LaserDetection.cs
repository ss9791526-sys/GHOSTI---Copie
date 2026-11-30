using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserDetection : MonoBehaviour
{

    [SerializeField] private BoxCollider2D BoxCol;
    [SerializeField] private LayerMask Layer;
    [SerializeField] private GameObject Poi, Player;
    public LineRenderer Line;
    public float Num;


    private void Update()
    {
        float extraHeightText = .2f;
        RaycastHit2D DownrayCastHit2D = Physics2D.BoxCast(BoxCol.bounds.center, BoxCol.bounds.size, 0f, Vector2.down, extraHeightText, Layer);
        RaycastHit2D RightrayCastHit2D = Physics2D.BoxCast(BoxCol.bounds.center, BoxCol.bounds.size, 0f, Vector2.right, extraHeightText, Layer);
        RaycastHit2D LeftrayCastHit2D = Physics2D.BoxCast(BoxCol.bounds.center, BoxCol.bounds.size, 0f, Vector2.left, extraHeightText, Layer);
        RaycastHit2D UprayCastHit2D = Physics2D.BoxCast(BoxCol.bounds.center, BoxCol.bounds.size, 0f, Vector2.up, extraHeightText, Layer);

        if (DownrayCastHit2D.collider != null)
        {
            if(DownrayCastHit2D.point.x <= (Player.transform.position.x + Line.GetPosition(1).x))
            {
                Poi.transform.position = DownrayCastHit2D.point;
            }
        }

        if (UprayCastHit2D.collider != null)
        {
            if (UprayCastHit2D.point.x <= (Player.transform.position.x + Line.GetPosition(1).x))
            {
                Poi.transform.position = UprayCastHit2D.point;
            }
        }

        if (RightrayCastHit2D.collider != null)
        {
            if (RightrayCastHit2D.point.x <= (Player.transform.position.x + Line.GetPosition(1).x))
            {
                Poi.transform.position = RightrayCastHit2D.point;
            }
        }

        if (LeftrayCastHit2D.collider != null)
        {
            if (LeftrayCastHit2D.point.x <= (Player.transform.position.x + Line.GetPosition(1).x))
            {
                Poi.transform.position = LeftrayCastHit2D.point;
            }
        }
    }
}
