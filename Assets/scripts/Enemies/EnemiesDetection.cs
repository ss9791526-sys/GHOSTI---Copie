using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemiesDetection : MonoBehaviour
{
    public bool StopDetect, CanDetect;
    public float DetectionTimeCount;

    public enum ObjType
    {
        PlayerXNPCGadg, Enemy
    }

    public List<GameObject> IsGhostTargets = new List<GameObject>();

    public List<EnemiesDetection> EnemiesIn = new List<EnemiesDetection>();

    private Animator anim;

    public GameObject FollowTarget;              // TargetType Is to Set The Player On Attack Mode Or Not
    public List<GameObject> TargetDet = new List<GameObject>(), TargetDisDet = new List<GameObject>();

    private bool Attack;

    private DialoguesManager.DialogueInfos DetectDia;
    private DialoguesManager DiaMan;

    [SerializeField] private float DetectionTime;
    [SerializeField] AudioClip DetectionSFX, StartFollSFX;
    [SerializeField] ObjType objType;
    [SerializeField] private GameObject DetectionImg;
    [SerializeField] private Gradient DetectionColGra;
    [SerializeField] private DetectionType DetType;
    [SerializeField] private float CloseEnemyDetRange;
    [SerializeField] private LayerMask ObstLayers;
    [SerializeField] private LayerMask TargetsLayers, CloseTarLayers;
    [SerializeField] private BoxCollider2D BoxCol;

    [Header("Ground Det Section")]
    [SerializeField] private Vector2 FirstDetRange; 
    [SerializeField] private float FirstcolliderDistance;
    [SerializeField] private Vector2 SecDetRange; 
    [SerializeField] private float SecondcolliderDistance;
    public GameObject GroundTarget;

    [Header("Air Det Section")]
    [SerializeField] private float FirstDetectionRange;
    [SerializeField] private float SecondDetectionRange;

    [Header("Range After Detection")]
    [Range(0, 1)]
    [SerializeField] private float AddRangeAftDete;
    public bool IsAttacking;
    private float StartDetRange, CloseEneRange;
    private float GrouDetRange, GrouColDis;

    [Header("GadgXNOC Type Only")]
    [SerializeField] bool NPCXGadCanMoc;
    [SerializeField] private bool IsCanBackToMC;
    [SerializeField] private float MCRange;
    [SerializeField] private float FollMCRate = 2;
    [SerializeField] LayerMask PlayerLayer;
    public float FollMCRateCount;
    float TranToMcDel = 10, TranToMcCount;
    bool IsTranToMC;

    public enum DetectionType
    {
        GroundDetection,
        AirDetection
    }

    Animator DetImgAnim;
    SpriteRenderer DetImg;
    InGamePointerObjData ObjData;
    // Cache for expensive GetData() calls
    private PlayerManager.ObjectData cachedData;

    private void Start()
    {
        StartDetRange = FirstDetectionRange;
        GrouDetRange = FirstDetRange.x;
        GrouColDis = FirstcolliderDistance;
        CloseEneRange = CloseEnemyDetRange;

        // Ensure data is initialized and cached once
        SetData();
    }

    bool IsDisable;
    private void OnEnable()
    {
        IsDisable = false;
    }

    private void OnDisable()
    {
        IsDisable = true;
        PlayerManager.instance.EnemyNotOnAtt(this.gameObject);
    }

    EnemyHealth EneHp;
    public void SetData()
    {
        if (anim == null)
            anim = GetComponent<Animator>();
        if (DiaMan == null)
            DiaMan = FindObjectOfType<DialoguesManager>();


        if(DetImgAnim == null)
            if(DetectionImg != null) DetImgAnim = DetectionImg.GetComponent<Animator>();
        if(DetImg == null)
            if(DetectionImg != null) DetImg = DetectionImg.GetComponent<SpriteRenderer>();
        ObjData = GetComponent<InGamePointerObjData>();
        // Cache pool object data to avoid repeated lookups
        cachedData = GetData();
        EneHp = GetComponent<EnemyHealth>();
    }

    private PlayerManager.ObjectData GetData()
    {
        return PlayerManager.instance.GetPoolObjectInGameData(this.gameObject);
    }

    private void Update()
    {
        if (!StopDetect)
        {
            DetTimeContr();
            RangeAftDet();
        }
        SelectRoom = PlayerManager.instance.GetRoomData();
    }

    public void SearchForTargetSystem()
    {
        if (!StopDetect && !IsDisable)
        {
            if (DetType == DetectionType.GroundDetection)
            {
                GroundDetSys();
            }
            else if (DetType == DetectionType.AirDetection)
                AirDetectionSys();
           // ClosingEneDet();
        }
    }

    public void StopDetectSys(bool Stopdetect)
    {
        StopDetect = Stopdetect;
        if(FollowTarget == null) CanDetect = true;
        else CanDetect = Stopdetect;
    }


    string CurrName;
    private void ChangeAnim(string AnimName)
    {
        if(anim != null)
        {
            IEnumerator WaitEvent()
            {
                yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
                if (objType == ObjType.Enemy)
                    GetData().EneFoll.IsCantAnim(false);
            }

            bool CanAnim = false;
            if (CurrName != AnimName)
                CanAnim = true;

            if (CanAnim)
            {
                if (objType == ObjType.Enemy)
                    GetData().EneFoll.IsCantAnim(true);
                anim.CrossFade(AnimName, 0.2f);
                CurrName = AnimName;
                StartCoroutine(WaitEvent());
            }

        }
        else
        {
            if (objType == ObjType.Enemy)
                GetData().EneFoll.IsCantAnim(false);
        }
    }

    bool EnemyOnAtt, IsDetecting;
    private void DetTimeContr()
    {
        if (CanDetect)
        {
            DetImg.color = DetectionColGra.Evaluate(DetectionTimeCount);

            if (DetectionTimeCount >= DetectionTime && FollowTarget != null)
            {
                if (EneHp != null)
                    EneHp.InitializeHpBar();
                if (objType == ObjType.Enemy)
                {
                    if (cachedData != null)
                    {
                        if(cachedData.EneFoll != null)
                            cachedData.EneFoll.ContiFollowing();
                        if (cachedData.EneAtt != null)
                            cachedData.EneAtt.CanAttSearch(true);

                        if (cachedData.EneHp != null)
                            cachedData.EneHp.SetActiveHpBar(true);
                    }
                }
                else
                {
                    if (cachedData != null)
                    {
                        if (cachedData.Mov != null)
                            cachedData.Mov.GadgIsMov(true, FollowTarget);
                        if (cachedData.PlaAtt != null)
                            cachedData.PlaAtt.CanAttSearch(true);
                    }
                }

                if (!Attack)
                {
                    DiaMan.SetDialogue(DetectDia);
                    DetImgAnim.SetTrigger("Alert");

                    PlayerManager.instance.CallPoolObject("SFX", transform.position, Quaternion.identity, true, StartFollSFX, true);
                }
                Attack = true;
                IsAttacking = true;

                DetectionTimeCount = DetectionTime;

                if (!EnemyOnAtt)
                {
                    if(objType == ObjType.Enemy)
                        PlayerManager.instance.EnemyOnAtt(this.gameObject, FollowTarget);
                    EnemyOnAtt = true;
                }
            }
            else
            {
                if (objType == ObjType.Enemy)
                {
                    if (cachedData != null)
                    {
                        if(cachedData.EneFoll != null) cachedData.EneFoll.PauseFollowing();
                        if(cachedData.EneAtt != null) cachedData.EneAtt.CanAttSearch(false);
                    }
                }
                else
                {
                    if (cachedData != null)
                    {
                        if(cachedData.Mov != null) cachedData.Mov.GadgIsMov(false, FollowTarget);
                        if(cachedData.PlaAtt != null) cachedData.PlaAtt.CanAttSearch(false);
                    }
                }

                if (DetectionTimeCount <= 0)
                {
                    FacingTarget();
                    DetectionImg.SetActive(false);
                    DetectionTimeCount = 0;
                    if(EneHp != null)
                        EneHp.RemoveHpBar();

                    IsDetecting = false;

                    FirstDetectionRange = StartDetRange;
                    FirstDetRange.x = GrouDetRange;
                    FirstcolliderDistance = GrouColDis;

                    IsAttacking = false;

                    FollowTarget = null;

                    if (objType == ObjType.Enemy)
                    {
                        PlayerManager.instance.EnemyNotOnAtt(this.gameObject);
                        if (cachedData != null)
                        {
                            if(cachedData.EneFoll != null) cachedData.EneFoll.StopFollow();
                            if(cachedData.EneFoll != null) cachedData.EneFoll.StartPatroling(true);
                        }
                    }

                    CanDetect = false;
                    if (cachedData != null && cachedData.EneHp != null)
                        cachedData.EneHp.SetActiveHpBar(false);
                }
            }
        }

        if (FollowTarget != null)
        {
            DetectionTimeCount += Time.deltaTime;
            CloseEneDetRange = true;
            DetectionImg.SetActive(true);
            if(ObjData != null)
                ObjData.SetObjActiveSys(true);
            if (objType == ObjType.Enemy)
            {
                if(GetData().EneFoll != null) GetData().EneFoll.StartPatroling(false);
            }
            if (!CanDetect)
            {
                if (objType == ObjType.Enemy && cachedData != null)
                    cachedData.EneFoll.SetDetectTarget(FollowTarget);

                CanDetect = true;
            }
            if (!IsDetecting)
            {
                PlayerManager.instance.CallPoolObject("SFX", transform.position, Quaternion.identity, true, DetectionSFX, true);
                ChangeAnim("Detect");
                IsDetecting = true;
            }

        }
        else
        {
            if (CanDetect && !IsDamagedEne)
            {
                if (Attack)
                {
                    if (ObjData != null)
                        ObjData.SetObjActiveSys(false);

                    DetImgAnim.SetTrigger("Normal");
                    Attack = false;
                }

                CloseEneDetRange = false;
                DetectionTimeCount -= Time.deltaTime;
            }
            else
            {
                if (objType == ObjType.PlayerXNPCGadg)
                    FollowMCSys();
            }
        }
    }

    //----------------------Player Detetction----------------------

    private void TargetDetection(List<GameObject> TargetType)
    {
        List<GameObject> MainList = new List<GameObject>();

        if(TargetType.Count > 0)
        {
            for (int i = 0; i < TargetType.Count; i++)
            {
                GameObject AddObj = null;

                Vector2 Dir = TargetType[i].transform.position - transform.position;
                float Dis = Vector2.Distance(TargetType[i].gameObject.transform.position, transform.position);

                // Reduce sampling frequency to lower number of raycasts (tune step as needed)
                for(float Line = -BoxCol.size.y; Line < BoxCol.size.y; Line += 0.25f)
                {
                    RaycastHit2D ObsLine = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y + Line), 
                        Dir, Dis, ObstLayers);
                    if (ObsLine.collider == null)
                    {
                        bool CanAdd = true;

                        if (SelectRoom != null)
                            CanAdd = SelectRoom.ObjectInRoom(TargetType[i]);
                        if (CanAdd)
                        {
                            AddObj = TargetType[i].gameObject;
                            break;
                        }
                    }
                }

                if (IsGhostTargets.Count > 0)
                {
                    for (int Num = 0; Num < IsGhostTargets.Count; Num++)
                    {
                        if (TargetType[i] == IsGhostTargets[Num])
                        {
                            AddObj = null;
                            break;
                        }
                    }
                }

                if(AddObj != null)
                    MainList.Add(AddObj);
            }
        }

        TargetDet = MainList;

        SetMainTarget();
    }

    private int SortingPos(GameObject PosA, GameObject PosB)
    {
        float DistanceA = Vector2.Distance(PosA.transform.position, transform.position);
        float DistanceB = Vector2.Distance(PosB.transform.position, transform.position);

        return DistanceA.CompareTo(DistanceB);
    }

    private void SetMainTarget()
    {
        if (TargetDet.Count > 0)
        {
            TargetDet.Sort(SortingPos);
            IsDamagedEne = false;
            FollowTarget = TargetDet[0];
        }
        else
            FollowTarget = null;
    }


    public void SetGhostTarg(GameObject target)               // This Function Is Called If The Target Ghost Effect Is Activated  ( Health Scr )
    {
        if (IsGhostTargets.Count > 0 && IsGhostTargets != null)
        {
            for (int i = 0; i < IsGhostTargets.Count; i++)
            {
                if (target == IsGhostTargets[i])
                    return;
            }
        }
          
        IsGhostTargets.Add(target);
    }


    public void SetNotGhostTarg(GameObject target)               // This Function Is Called If The Target Ghost Effect Is Not Longer Activated ( Health Scr)
    {
        if (IsGhostTargets != null)
        {
            if(IsGhostTargets.Count > 0)
            {
                for (int i = 0; i < IsGhostTargets.Count; i++)
                {
                    if (target == IsGhostTargets[i])
                    {
                        IsGhostTargets.Remove(target);
                        return;
                    }
                }
            }
        }
    }


    //---------------Ground Detection---------------------

    private void GroundDetSys()
    {
        TargetInSight();
    }


    private void TargetInSight()
    {
        // _reusableMainList.Clear();

        // primary box cast non alloc

        _reusableMainList.Clear();
        int count = Physics2D.BoxCastNonAlloc(
            BoxCol.bounds.center + transform.right * transform.localScale.x * FirstcolliderDistance,
            new Vector3(BoxCol.bounds.size.x * FirstDetRange.x, BoxCol.bounds.size.y * FirstDetRange.y, BoxCol.bounds.size.z),
            0, Vector2.right, _primaryHits, float.MaxValue, TargetsLayers);

        List<GameObject> FirstList = new List<GameObject>();
        for (int i = 0; i < count; i++)
        {
            var col = _primaryHits[i].collider;
            if (col != null && col.gameObject != null)
                FirstList.Add(col.gameObject);
        }

        // secondary box cast non alloc
        int secCount = Physics2D.BoxCastNonAlloc(
            BoxCol.bounds.center + transform.right * transform.localScale.x * SecondcolliderDistance,
            new Vector3(BoxCol.bounds.size.x * SecDetRange.x, BoxCol.bounds.size.y * SecDetRange.y, BoxCol.bounds.size.z),
            0, Vector2.right, _secondaryHits, float.MaxValue, TargetsLayers);

        for (int i = 0; i < secCount; i++)
        {
            GameObject col = _secondaryHits[i].collider.gameObject;
            bool CanAdd = true;

            for(int Num = 0; Num < FirstList.Count; Num++)
            {
                if (FirstList[Num] == col.gameObject)
                {
                    CanAdd = false;
                    break;
                }
            }
            if (CanAdd)
                FirstList.Add(col.gameObject);
        }

        // supprimer ghost targets rapidement (utiliser Contains est ok ; remplacez par HashSet si grande liste)
        if (IsGhostTargets.Count > 0 && FirstList.Count > 0)
        {
            for (int i = FirstList.Count - 1; i >= 0; i--)
            {
                if (IsGhostTargets.Contains(FirstList[i]))
                   FirstList.RemoveAt(i);
            }
        }

        // Obstacle Det
        if (FirstList.Count > 0)
        {
            // sample fewer ray offsets using _rayStep
            for (int t = 0; t < FirstList.Count; t++)
            {
                var tgt = FirstList[t];
                if (tgt == null) continue;
                Vector2 dir = tgt.transform.position - transform.position;
                float dis = Vector2.Distance(tgt.transform.position, transform.position);

                RaycastHit2D obs = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y),
                    dir, dis, ObstLayers);
                if (obs.collider == null)
                {
                    _reusableMainList.Add(tgt);
                }
            }
        }

        // construire TargetDet et choisir la cible la plus proche (évite Sort qui alloue)
        TargetDet.Clear();
        if (_reusableMainList.Count > 0)
        {
            GameObject best = null;
            float bestSqr = float.MaxValue;
            for (int i = 0; i < _reusableMainList.Count; i++)
            {
                var go = _reusableMainList[i];
                if (go == null) continue;
                float sqr = (go.transform.position - transform.position).sqrMagnitude;
                TargetDet.Add(go);
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    best = go;
                }
            }
            FollowTarget = best;
            IsDamagedEne = false;
        }
        else
        {
            TargetDet.Clear();
            FollowTarget = null;
        }

        if(FollowTarget != null)
        {
            //For Close Enemies To Start Attack Immediatly
            int CloseCount = Physics2D.BoxCastNonAlloc(
               BoxCol.bounds.center + transform.right * transform.localScale.x * SecondcolliderDistance,
               new Vector3(BoxCol.bounds.size.x * SecDetRange.x, BoxCol.bounds.size.y * SecDetRange.y, BoxCol.bounds.size.z),
               0, Vector2.right, _CloseHits, float.MaxValue, TargetsLayers);

            for (int i = 0; i < CloseCount; i++)
            {
                GameObject col = _CloseHits[i].collider.gameObject;
                if (col == null || col.gameObject == null) continue;
                if (col.gameObject == FollowTarget)
                {
                    DetectionTimeCount = DetectionTime;
                    break;
                }
            }
        }
    }

    //-------------------Air Detection Section-------------

    private void AirDetectionSys()
    {
        _reusableMainList.Clear();

        List<GameObject> FirstList = new List<GameObject>();
        RaycastHit2D[] cirCol = Physics2D.CircleCastAll(transform.position, FirstDetectionRange, Vector2.right, 0, TargetsLayers);
        for (int i = 0; i < cirCol.Length; i++)
            if (cirCol[i].collider != null)
                FirstList.Add(cirCol[i].collider.gameObject);

        if (IsGhostTargets.Count > 0 && FirstList.Count > 0)
        {
            for (int i = FirstList.Count - 1; i >= 0; i--)
            {
                if (IsGhostTargets.Contains(FirstList[i]))
                    FirstList.RemoveAt(i);
            }
        }

        for (int i = 0; i < FirstList.Count; i++)
        {
            var tgt = FirstList[i];
            if (tgt == null) continue;
            Vector2 dir = tgt.transform.position - transform.position;
            float dis = Vector2.Distance(tgt.transform.position, transform.position);
            RaycastHit2D obs = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y),
                    dir, dis, ObstLayers);
            if (obs.collider == null)
                _reusableMainList.Add(tgt);
        }


        // build TargetDet + select nearest
        TargetDet.Clear();
        if (_reusableMainList.Count > 0)
        {
            GameObject best = null;
            float bestSqr = float.MaxValue;
            for (int i = 0; i < _reusableMainList.Count; i++)
            {
                var go = _reusableMainList[i];
                if (go == null) continue;
                float sqr = (go.transform.position - transform.position).sqrMagnitude;
                TargetDet.Add(go);
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    best = go;
                }
            }
            FollowTarget = best;
            IsDamagedEne = false;
        }
        else
        {
            FollowTarget = null;
        }

        if (FollowTarget != null)
        {
            Vector2 Dir = FollowTarget.transform.position - transform.position;
            RaycastHit2D DetLine = Physics2D.Raycast(transform.position, Dir, SecondDetectionRange, TargetsLayers);
            if (DetLine.collider != null)
                DetectionTimeCount = DetectionTime;
        }
    }

    private void FacingTarget()
    {
        if(FollowTarget != null)
        {
            if (FollowTarget.transform.position.x < transform.position.x)
            {
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
            else
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
        } 
    }

    //============================== Detection Range After==========================

    private void RangeAftDet()
    {
        if (IsAttacking)
        {
            if (DetType == DetectionType.AirDetection)
            {
                FirstDetectionRange = StartDetRange * (1 + AddRangeAftDete);
            }
            else if (DetType == DetectionType.GroundDetection)
            {
                FirstcolliderDistance = GrouColDis * (1 + AddRangeAftDete);
                FirstDetRange.x = GrouDetRange * (1 + AddRangeAftDete);
            }
            CloseEnemyDetRange = CloseEneRange * (1 + AddRangeAftDete);
        }
        else
        {
            if (DetType == DetectionType.AirDetection)
            {
                FirstDetectionRange = StartDetRange;
            }
            else if (DetType == DetectionType.GroundDetection)
            {
                FirstcolliderDistance = GrouColDis;
                FirstDetRange.x = GrouDetRange;
            }
            CloseEnemyDetRange = CloseEneRange;
        }
    }



    //========================BackTo Mc System====================

    RoomCamSwitch SetectRoom;
    public bool CantFollMC;
    private bool McInRoom;
    RoomCamSwitch SelectRoom;
    private void FollowMCSys()
    {
        GameObject MC = PlayerManager.instance.GetMC();
        Vector2 Dir = MC.transform.position - transform.position;
        if (SelectRoom != null)
            McInRoom = SelectRoom.ObjectInRoom(MC);
        else McInRoom = false;

        if (!McInRoom)
            this.transform.position = MC.transform.position;

        RaycastHit2D[] MCLine = Physics2D.RaycastAll(transform.position, Dir, MCRange, PlayerLayer);

        bool MCOnRange = false;
        for(int i = 0; i < MCLine.Length; i++)
        {
            if (MCLine[i].collider.gameObject == MC)
            {
                MCOnRange = true;
                break;
            }
        }

        if (!MCOnRange)
        {
            FollMCRateCount += Time.deltaTime;
            if (FollMCRateCount >= FollMCRate)
            {
                if(GetData().Mov != null) GetData().Mov.GadgIsMov(true, MC);
                FollMCRateCount = FollMCRate;
            }
        }
        else
        {
            FollMCRateCount = 0;
            if (GetData().Mov != null) GetData().Mov.GadgIsMov(false, MC);
        }
    }


    //-------------------Public Fonctons For Bullet Detetction And Zone Enemies Detection----------

    public void EnemyDetFalse()       // Called When The Close Enemy Is not In the Range and the Enemy is Not In the Attack Mode
    {
        if(FollowTarget != null)
            FollowTarget = null;
    }


   public GameObject Targ;
    public void CloseEneSetAttackedTarget(GameObject TargetObj, ObjType _objType, LayerMask ObjLayer, bool IsOnAttack = false)            // Called If The Enemy is Close To Another Enemy and he is in The Attack Mode  
    {
        if (ObjLayer == TargetsLayers && _objType == objType)
        {
            if (FollowTarget == null && FollowTarget != TargetObj)
            {
                FollowTarget = TargetObj;
            }
            Targ = TargetObj;
            DetectionTimeCount = DetectionTime;
            if(EneHp != null)
                EneHp.InitializeHpBar();
        }
    }

    bool IsDamagedEne;      //Called To start Following The mc when The Ene Is Damaged This Bool Disabled When The MC is in the Detect Range
    public void SetAttack(GameObject Player)                                    // Called if The Enemy Take Damage (Projectile Script
    {
        if(Player != null)
        {
            if (TargetDet.Count <= 0)
            {
                IsDamagedEne = true;
                CloseEneSetAttackedTarget(Player, objType, TargetsLayers);
            }
        }
    }

    bool CloseEneDetRange;
    private void ClosingEneDet()
    {
        if (CloseEneDetRange && objType == ObjType.Enemy && !IsDisable)
        {
            RaycastHit2D[] CirCol = Physics2D.CircleCastAll(transform.position, CloseEnemyDetRange, Vector2.right, CloseTarLayers);
            if (CirCol.Length > 0)
            {
                for(int i = 0; i < CirCol.Length; i++)
                {
                    PlayerManager.ObjectData Data = PlayerManager.instance.GetPoolObjectInGameData(CirCol[i].collider.gameObject);
                    if (Data != null)
                    {
                        EnemiesDetection ObjData = PlayerManager.instance.GetPoolObjectInGameData(CirCol[i].collider.gameObject).EneDet;
                        if (ObjData != null)
                        {
                            Vector2 Dir = CirCol[i].transform.position - transform.position;

                            float Dis = Vector2.Distance(CirCol[i].collider.gameObject.transform.position, transform.position);
                            RaycastHit2D ObsLine = Physics2D.Raycast(transform.position, Dir, Dis, ObstLayers);

                            if (ObsLine.collider == null && SelectRoom.ObjectInRoom(CirCol[i].collider.gameObject))
                            {
                                ObjData.CloseEneSetAttackedTarget(FollowTarget, objType, TargetsLayers, Attack);
                            }
                            else
                                ObjData.EnemyDetFalse();
                        }
                    }
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        if (DetType == DetectionType.GroundDetection)
        {
            Gizmos.DrawWireCube(BoxCol.bounds.center + transform.right * transform.localScale.x * FirstcolliderDistance, 
                new Vector3(BoxCol.bounds.size.x * FirstDetRange.x, BoxCol.bounds.size.y * FirstDetRange.y, BoxCol.bounds.size.z));

            Gizmos.DrawWireCube(BoxCol.bounds.center + transform.right * transform.localScale.x * SecondcolliderDistance, 
                new Vector3(BoxCol.bounds.size.x * SecDetRange.x, BoxCol.bounds.size.y * SecDetRange.y, BoxCol.bounds.size.z));
        }

        if (DetType == DetectionType.AirDetection)
        {
            Gizmos.DrawWireSphere(transform.position, FirstDetectionRange);
            Gizmos.DrawWireSphere(transform.position, SecondDetectionRange);
        }
        Gizmos.DrawWireSphere(transform.position, CloseEnemyDetRange);
    }


    // réutilisables pour éviter allocations répétées
    private RaycastHit2D[] _primaryHits = new RaycastHit2D[30];
    private RaycastHit2D[] _secondaryHits = new RaycastHit2D[30];
    private RaycastHit2D[] _CloseHits = new RaycastHit2D[30];
    public List<GameObject> _reusableMainList = new List<GameObject>(16);
    private float _rayStep = 0.5f; // tuning : plus grand -> moins de raycasts
}
