using System.Collections.Generic;
using UnityEngine;

public class GadgetsXNpcsBehav : MonoBehaviour
{
    private Rigidbody2D _rb;
    private Animator anim;
    private GameObject MC;
    private bool cantMov;

    [SerializeField] LayerMask ObstLayers, PlayerLayer;
    [SerializeField] private TargetsType targetsType;
    [SerializeField] private ObjType objType;
    [SerializeField] private BoxCollider2D BoxCol;
    [SerializeField] private int ObjLvl;

    public enum TargetsType
    {
        Enemies,
        Players
    }

    public enum ObjType
    {
        FollNPC,
        Gadget
    }

    [Header("Follow System")]
    [SerializeField] private bool CanMove;
    [SerializeField] private AirXGrouType MoveType;
    [SerializeField] private float FollGraphRange;

    [Header("For Groud FollType")]
    [SerializeField] private Transform DownObstDetObj, UpJumpLimObj;

    [Space]
    [Header("Only ForFoll NPC Type")]
    [SerializeField] private AirXGrouType DetType;
    [SerializeField] private float DetRange;
    [Header("For Ground Type")]
    [SerializeField] private Vector2 GrouDetRange;
    [SerializeField] private float GrouDetDis;
    public bool CantDtect;  // Called if The Obj In Attack Mode
    private Movements2D Mov;
    public Transform Target;
    public List<GameObject> TargetsInRange = new List<GameObject>();
    public List<GameObject> Targets = new List<GameObject>();


    [Header("BackTo MC Timing Sys (Only Foll NPC Type")]
    [SerializeField] private bool IsCanBackToMC;
    [SerializeField] private float MCRange;
    [SerializeField] private float FollMCRate = 2;
    public float FollMCRateCount;
    public bool CanFollMC;

    //Follow Bool
    public bool CanFoll;
    public bool CantFace;

    [Header("In Room System")]
    private bool McInRoom;

    public bool StartAtt;

    public enum AirXGrouType
    {
        none,
        AirType,
        GroundType
    }

    private void Start()
    {
        Mov = GetComponent<Movements2D>();
        BoxCol = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();

        Health Hp = GetComponent<Health>();
        Hp.SetGadgetLvl(ObjLvl);
    }


    private void IsCantFoll(bool Cantfollow)
    {
        if (Cantfollow)
            CanFoll = false;
        else
            CanFoll = true;

        if (!Cantfollow)
        {
        }
        else
        {
        }
    }

    private void Update()
    {
        MC = PlayerManager.instance.GetMC();
    }

    // ===========MC Following Sys========================================

    public bool CantFollMC;

    private void FollowMCSys()
    {
        Vector2 Dir = MC.transform.position - transform.position;

        if (!McInRoom)
            this.transform.position = MC.transform.position;

        RaycastHit2D MCLine = Physics2D.Raycast(transform.position, Dir, MCRange, PlayerLayer);

        if (MCLine.collider != null)
        {
            IsCantFoll(false);
            FollMCRateCount += Time.deltaTime;
            if (FollMCRateCount >= FollMCRate)
            {
                Target = MC.transform;
                FollMCRateCount = FollMCRate;
            }
        }
        else
        {
            IsCantFoll(true);

            FollMCRateCount = 0;
            Target = null;
            FacingTargetInMCRange();
        }
    }

    private void FacingTargetInMCRange()
    {
        if(MC.transform.position.x < transform.position.x)
            transform.localRotation = Quaternion.Euler(0, 180, 0);
        else
            transform.localRotation = Quaternion.Euler(0, 0, 0);
    }

    //==================Not In Room Section-----------------

    //----------------Left Right Sides Detection Obstacles-------------------

    public float TranToMcDel = 10, TranToMcCount;
    public bool IsTran;

    private void SidesObstaclesDetection()
    {
        if(MoveType == AirXGrouType.GroundType)
        {
            float SideDetLength = 1f;
            //RaycastHit2D RightSideDet = Physics2D.BoxCast(BoxCol.bounds.center, BoxCol.bounds.size, 0f, Vector2.right, SideDetLength, ObstLayers);
            //RaycastHit2D LeftSideDet = Physics2D.BoxCast(BoxCol.bounds.center, BoxCol.bounds.size, 0f, Vector2.left, SideDetLength, ObstLayers);

            //RaycastHit2D UpObstDetSide = Physics2D.Raycast(UpObstDetObj.position, Vector2.right, SideDetLength, ObstLayers);
            RaycastHit2D RightObstDetSide = Physics2D.Raycast(DownObstDetObj.position, Vector2.right, SideDetLength, ObstLayers);
            int MaxDownObstLim = 10;
            RaycastHit2D DownObstDet = Physics2D.Raycast(DownObstDetObj.position, Vector2.down, MaxDownObstLim, ObstLayers);

            if (DownObstDet.collider != null)   // If There The Ground Is not Far away
            {
                if (RightObstDetSide.collider != null)
                {
                    if (UpJumpLimObj != null)
                    {
                        RaycastHit2D UpJumpSide = Physics2D.Raycast(UpJumpLimObj.position, Vector2.right, SideDetLength, ObstLayers);

                        if (UpJumpSide.collider == null)
                        {
                            IsTran = false;
                            Mov.Jumping();
                        }
                        else
                        {
                            IsTran = true;
                        }
                    }
                }
                else
                {
                    IsTran = false;
                }
            }
            else
            {
                IsCantFoll(true);
                IsTran = true;
            }
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(transform.position, DetRange);

        Gizmos.DrawWireSphere(transform.position, MCRange);

        Gizmos.DrawWireSphere(transform.position, FollGraphRange);
    }

}
