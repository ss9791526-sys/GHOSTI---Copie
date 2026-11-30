using Assets.SimpleLocalization.Scripts;
using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static HealthBar;
using static InGameMiss;

public class EnemyFollow : MonoBehaviour
{
    public bool IsFollow, StartFollow;
    public bool Following;
    public GameObject target, DeteTarget, Attarget;
    private Animator anim;
    private EnemyAttack enemyAttack;
    BoxCollider2D BoxCol;
    EnemyHealth EnemyHp;

    private bool StopGame;

    [SerializeField] private EnemyData enemyData;
    private EnemyData.EnemyFollowDetails enemyFollowDet;

    [SerializeField] private FollowType followTargType;
    [SerializeField] private FollowType followType;
    [SerializeField] private LayerMask GroundLayer, GrassLayer, ObstLayers;
    [SerializeField] Transform GroundCheck;

    [Header("Patrol Sec")]
    [SerializeField] private bool CanPatr;
    [SerializeField] private FollowType PatrFollType;
    [SerializeField] private FollowSys PatrType;
    [SerializeField] private bool IsBackToStartPos;
    [SerializeField] FollowType BackToStartPosType;
    private FollowSys MovType;
    public float Followspeed;
    AudioSource FollSFXObj, GrouSFXObj;
    [Range(0, 1)]
    public float FollMaxMul = .24f;

    private float FollSpeed;

    //Patrol Sec
    public bool IsPatr;
    private AudioClip FollowSFX;

    private AudioClip GrouSFX, GrassSFX;

    ParticleSystem GrouVFX, GrassVFX;

    public enum FollowType
    {
        GroundEnemy,
        AirEnemy,
    }

    public enum FollowSys
    {
        NormalFoll, TransformFoll, NotMoving
    }

    //For Switcing Between Foll Or Mov Apart Speed Sys
    public bool IsMovApart;

    [Header("Only Ground Follow Sys")]
    [SerializeField] private Transform ObstDetObj;
    [SerializeField] private Transform DownGrouDet, DownGrouMaxRange, UpJumpLimObj, BackLeftDet, UpLeftJumpLim;
    [Space]
    [SerializeField] private bool CanJump;
    [SerializeField] private float JumpObstForce;
    [SerializeField] private ParticleSystem JumpEff;
    public float _fallMultiple = 8f;
    public float _lowJumpFallMultiple = 5f;

    [Header("Air Follow Section")]
    public Path path;
    private float nextWayPointDistance = 3f;
    private int currentWayPoint;
    private Seeker seeker;
    private int GraphNum;

    [Header("Transform Positions Follow System")]
    [SerializeField] private GameObject TransfEff;
    [SerializeField] private float tranTime;

    private bool StopTran, Transf;
    private float TimeCal, TransfTimeCal;


    //===================Effects =========================

    // Slow Mov Eff
    private Rigidbody2D _rb;
    //For Slow and Add Speed Val Eff
    float MovMul = 1f;

    ReachMovToPosData ReachPosData;

    public bool IsEnable;
    private void OnEnable()
    {
        IsEnable = true;
        StartPatr = true;
        //----------RbDrag For Slow Mov--------
        FollSpeed = Followspeed;
        StartPos = transform.position;
        StartPatroling(true);
    }

    private void OnDisable()
    {
        IsEnable = false;
    }

    LvlAudioManagement AudioMan;
    public void SetData()
    {
        anim = GetComponent<Animator>();

        if (enemyAttack == null)
            enemyAttack = GetComponent<EnemyAttack>();

        _rb = GetComponent<Rigidbody2D>();

        if (BoxCol == null)
            BoxCol = GetComponent<BoxCollider2D>();
        if(EnemyHp == null)
            EnemyHp = GetComponent<EnemyHealth>();
        seeker = GetComponent<Seeker>();
        AudioMan = FindObjectOfType<LvlAudioManagement>();
        GraphNum = PlayerManager.instance.AddGraph(GetComponent<BoxCollider2D>().size.y * .5f, enemyData.ObjData.ObjNameKey);

        StartObj = new GameObject("Start Pos");
        StartObj.transform.position = transform.position;
        StartObj.transform.parent = this.transform;

        if(GroundCheck != null)
        {
            GrouSFXObj = GroundCheck.gameObject.AddComponent<AudioSource>();
            GrouSFXObj.spatialBlend = 1;

            GrouSFX = AudioMan.GetSFXData(InGameItemsDataMan.InGameSFXType.GrouMov).SFX;
            GrassSFX = AudioMan.GetSFXData(InGameItemsDataMan.InGameSFXType.GrassMov).SFX;

            PlayerManager PlayerMan = FindObjectOfType<PlayerManager>();
            GameObject _grassVFX = PlayerMan.CallPoolObject(InGameItemsDataMan.InGameSFXType.GrassMov.ToString(), Vector2.zero, Quaternion.identity);
            if(_grassVFX != null)
            {
                GrassVFX = _grassVFX.GetComponent<ParticleSystem>();

                GrassVFX.transform.position = GroundCheck.transform.position;
                GrassVFX.transform.parent = GroundCheck.gameObject.transform;
            }

            GameObject _grouVFX = PlayerMan.CallPoolObject(InGameItemsDataMan.InGameSFXType.GrassMov.ToString(), Vector2.zero, Quaternion.identity);
           if(_grouVFX != null)
           {
                GrouVFX = _grouVFX.GetComponent<ParticleSystem>();

                GrouVFX.transform.position = GroundCheck.transform.position;
                GrouVFX.transform.parent = GroundCheck.gameObject.transform;
           }
        }

       SetScrData();
        if(FollowSFX != null)
        {
            GameObject follSFXObj = new GameObject("FollSFXAudSrc");
            follSFXObj.transform.parent = transform;
            follSFXObj.transform.position = Vector2.zero;

            FollSFXObj = follSFXObj.AddComponent<AudioSource>();
        }

        if (followType == FollowType.AirEnemy)
        {
          //  InvokeRepeating("UpdatePath", 0f, .4f);
            _rb.gravityScale = 0;
        }
        else
            _rb.gravityScale = 1;

      //  InvokeRepeating("SideDetCheck", .2f, .5f);
    }

    public bool IsCheck;
    public float SideCheckDel;
    public void InGameChecks()
    {
        if (IsEnable)
        {
            IsCheck = true;
            SideDetCheck();
            UpdatePath();
        }
    }

    int ObjLvl;
    public void SetLvl(int objLvl)
    {
        ObjLvl = objLvl;
    }

    private void SetScrData()
    {
        enemyFollowDet = enemyData.EnemyFollowDet;
        Followspeed = enemyFollowDet.FollowSpeed;
        FollowSFX = enemyFollowDet.FollowSFX;
    }

    bool CantMovAnim;
    string CurrName;

    public void IsCantAnim(bool IsCant)
    {
        CantMovAnim = IsCant;
    }
    private void ChangeAnim(string AnimName)
    {
        if (!CantMovAnim)
        {
            bool CanAnim = false;
            if (CurrName != AnimName)
                CanAnim = true;

            int hash = Animator.StringToHash(AnimName);
            if (anim != null && anim.HasState(0, hash) && CanAnim)
            {
                anim.CrossFade(AnimName, 0.2f);
                CurrName = AnimName;
            }
        }
    }

    public void SetAnimSpeed(float Speed)
    {
        anim.speed = Speed;
    }

    public void IsAttacking(bool IsFinish)
    {
        IsStartAttack = IsFinish;
    }

    bool IsStartAttack;
    private void Update()
    {
        EffectMan();

        DetectionManager();

        if (StartFollow && Following && OnGround)
        {
            if(!IsStartAttack)
                anim.speed = 1 + MovMul;

            float Del = DetSFXDel * ((100 - Followspeed) / 100);
            if (!IsGrouXGrass)
            {
                PlaySFX(ref MovSFXDel, Del, GrouSFXObj, GrouSFX, GrouVFX);
            }
            else
                PlaySFX(ref MovSFXDel, Del, GrouSFXObj, GrassSFX, GrassVFX);
        }
    }

    private void FixedUpdate()
    {
        if (target != null && Following && !IsDashMov && !_IsKnocking)
        {
            SidesObstaclesDetection(followType, IsPatr);
        }
        if(!_IsKnocking) PatrolMan();

        if (!IsCheckWithTri)
            RayCastGroundCheck();

        float Mul = 0;
        float MaxSpe = 2;
        float MinSpe = .2f;

        if (MovMul > MaxSpe)
            Mul = MaxSpe;
        else if (MovMul < MinSpe)
            Mul = MinSpe;
        else
            Mul = MovMul;
        if(anim != null)
            anim.speed = Mul;
        Followspeed = FollSpeed * Mul;

        if (!StopGame)
        {
            if (StartFollow)
            {
                if (!GoToIdle && !_IsKnocking)
                    FollowSysContr();
            }

            if(!_IsKnocking) MovToPosEffman();
            TransEffMan();
        }

        if(!StopGrav)
            GravityMan();
    }

    public bool _IsKnocking;
    public void IsKnocking(bool IsKnock)
    {
         _IsKnocking = IsKnock;
    }

    public bool SwitchTar;
    public void SetDetectTarget(GameObject Target)
    {
        DeteTarget = Target;
        target = Target;
        StartFollowing(Target, false, FollowSys.NormalFoll, false, false);
    }

    private void BackToIdle()
    {
        if (!GoToIdle)
        {
            ChangeAnim("Idle");
            GoToIdle = true;
        }
    }

    float MaxMul = .24f;
    public void StartFollowing(GameObject Target, bool isMovApart, FollowSys _followType, bool IsIdleSpeed, bool IsPatrMov, 
        bool IsGoTostartPos = false)    //-----------Called From Enemy Det If the Enemy Has Detect a Target
    {
        if (!IsDashMov)
        {
            if (_followType == FollowSys.NormalFoll)
            {
                if (IsIdleSpeed)
                {
                    FollSpeed = enemyFollowDet.PatrolSpeed;
                    FollowSFX = enemyFollowDet.PatrolSFX;
                    followType = PatrFollType;
                    ChangeAnim("Patrol");
                    Following = true;
                }
                else
                {
                    FollSpeed = enemyFollowDet.FollowSpeed;
                    FollowSFX = enemyFollowDet.FollowSFX;
                    followType = followTargType;
                    ChangeAnim("Follow");
                }

                if (IsGoTostartPos)
                    followType = BackToStartPosType;
                else
                {
                    if (IsIdleSpeed)
                    {
                        followType = PatrFollType;
                    }
                    else
                    {
                        followType = followTargType;
                    }
                }

                if (!isMovApart)
                {
                    if (IsPatrMov)
                    {
                        DeteTarget = ObstDetObj.gameObject;
                        target = ObstDetObj.gameObject;
                    }
                    else
                    {
                        DeteTarget = Target;
                        target = DeteTarget;
                    }
                }
                else
                    target = Target;

                IsMovApart = isMovApart;
                IsPatr = IsPatrMov;
            }
            else
            {
                ChangeAnim("Transform");
            }
            FollMaxMul = MaxMul;
            MovType = _followType;
            StartFollow = true;
        }
    }

    bool StopGrav, IsDashMov;
    public void IsDashFollowType(GameObject Target, float MovSpeed, float MaxSpeeMul, bool IsStopGrav, bool isDashMov)
    {
        if (IsDashMov)
        {
            DeteTarget = Target;
            target = Target;
            FollSpeed = MovSpeed;
            FollMaxMul = MaxSpeeMul;

            StopGrav = IsStopGrav;
            if (IsStopGrav)
                _rb.gravityScale = 0;
        }
        else
        {
            StopGrav = false;
        }
        IsDashMov = isDashMov;
    }

    public void StopFollow()                  //----------------Called From Enemy Det Scr If The Enemy Is No Longer Detecting A Target
    {
        if (!IsPatr)
        {
            target = null;
            StartFollow = false;
            Following = false;
        }
    }

    public void PauseFollowing()               //-----------Called From Enemy Attack if The Enemy Is Not OnAttack OR The enemy Is Not In the Room Limits
    {
        Following = false;
        CantMovAnim = true;
    }

    public void ContiFollowing()           //-----------Called From Enemy Attack if The Enemy Is OnAttack OR The Enemy Is On The Room Limits
    {
        Following = true;
        CantMovAnim = true;
    }

    //==================Groudn Grass Detection================

    public float DetSFXDel;
    float MovSFXDel, FollSFXDel;
    public void DetectionManager()
    {
        if (StartFollow && Following)
        {
            float Del = DetSFXDel * ((100 - Followspeed) / 100);
            PlaySFX(ref FollSFXDel, Del * 2, FollSFXObj, FollowSFX);
        }
    }


   private void PlaySFX(ref float MovDel, float Del, AudioSource audioSource, AudioClip Clip, ParticleSystem VFX = null)
    {
        AudioMan.PlayInTimeSFX(ref MovDel, Del, audioSource, Clip, VFX);
    }

    bool OnGround, IsGrouXGrass;
    [Space]
    public bool IsCheckWithTri;
    public void IsOnGround(bool IsOnGround , bool IsGrouXGrass)
    {
        OnGround = IsOnGround;

        if (StartFollow && Following && OnGround)
        {
            float Del = DetSFXDel * ((100 - Followspeed) / 100);
            if (!IsGrouXGrass)
            {
                PlaySFX(ref MovSFXDel, Del, GrouSFXObj, GrouSFX, GrouVFX);
            }
            else
                PlaySFX(ref MovSFXDel, Del, GrouSFXObj, GrassSFX, GrassVFX);
        }
    }

    private void RayCastGroundCheck()
    {
        OnGround = IsGrounded();
    }

    private bool IsGrounded()
    {
        bool IsGround = false;
        RaycastHit2D Box = Physics2D.BoxCast(transform.position, BoxCol.size, 0, Vector2.down, 1, GroundLayer);
        RaycastHit2D GrassDet = Physics2D.BoxCast(transform.position, BoxCol.size, 0, Vector2.down, 1, GrassLayer);

        if (Box.collider != null)
        {
            IsGround = true;
        }

        if(GrassDet.collider != null)
            IsGrouXGrass = true;
        else if(Box.collider != null)
            IsGrouXGrass = false;
        return IsGround;
    }

    //--------------------------------Ground Follow Sys----------------------

    public bool FlipRightLeft;
    private void GroundMoveSys()
    {
        float Hori = 0;
        if (!FlipRightLeft)
            Hori = 1;
        else Hori = -1;
        //Range To Make some Random Speed
        float Speed = Followspeed * Random.Range(0.1f, 1);

        _rb.AddForce(new Vector2(Hori, 0) * Speed, ForceMode2D.Force);
        float maxMoveSpeed = Speed * FollMaxMul;

        if (Mathf.Abs(_rb.linearVelocity.x) > maxMoveSpeed)
        {
            _rb.linearVelocity = new Vector2(Mathf.Sign(_rb.linearVelocity.x) * maxMoveSpeed, _rb.linearVelocity.y);
        }

        if (!IsMovApart)
        {
            if (!IsPatroling)
            {
                if (_rb.linearVelocity.x > 0.1f)
                {
                    FlipRightLeft = false;
                    transform.rotation = Quaternion.Euler(0, 0, 0);
                }
                else if (_rb.linearVelocity.x < 0.1f)
                {
                    FlipRightLeft = true;
                    transform.rotation = Quaternion.Euler(0, 180, 0);
                }
                else
                {
                    if (DeteTarget.transform.position.x <= transform.position.x)
                    {
                        transform.rotation = Quaternion.Euler(0, 180, 0);
                        FlipRightLeft = true;
                    }
                    else
                    {
                        transform.rotation = Quaternion.Euler(0, 0, 0);
                        FlipRightLeft = false;
                    }
                }
            }
        }
    }

    private void GravityMan()
    {
        if (followType == FollowType.GroundEnemy)
        {
            if (!OnGround)
            {
                if (_rb.linearVelocity.y < 0)
                {
                    _rb.gravityScale = _fallMultiple;
                }
                else
                    _rb.gravityScale = 1f;
                // else if (_rb.velocity.y > 0)
                // {
                //      _rb.gravityScale = _lowJumpFallMultiple;
                //  }
            }
            else
            {
                _rb.gravityScale = 1f;
            }
        }
        else
            _rb.gravityScale = 0f;
    }

    //---------------Air Follow Sys------------------------------


    private void UpdatePath()
    {
        if (followType == FollowType.AirEnemy)
        {
            if (target != null && IsEnable)
            {
                if (seeker.IsDone())
                    seeker.StartPath(_rb.position, target.transform.position, OnPathComplete, 1 << GraphNum);
            }
        }
    }

    private void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWayPoint = 0;
        }
    }

    private void AirFollow()
    {
        if(path != null)
        {
            int NextPos = currentWayPoint;
            int NextPosNum = NextPos++;
            Vector2 direction = new Vector2();

            if (NextPosNum >= path.vectorPath.Count)
            {
                if (!IsMovApart)
                {
                    if (DeteTarget.transform.position.x <= transform.position.x)
                    {
                        transform.rotation = Quaternion.Euler(0, 180, 0);
                        FlipRightLeft = true;
                    }
                    else
                    {
                        transform.rotation = Quaternion.Euler(0, 0, 0);
                        FlipRightLeft = false;
                    }
                    return;
                }
            }

            if (!IsMovApart)
            {
                if (path.vectorPath[NextPosNum].x > transform.position.x)
                {
                    FlipRightLeft = false;
                    transform.rotation = Quaternion.Euler(0, 0, 0);
                }
                else if (path.vectorPath[NextPosNum].x < transform.position.x)
                {
                    FlipRightLeft = true;
                    transform.rotation = Quaternion.Euler(0, 180, 0);
                }
                direction = ((Vector2)path.vectorPath[currentWayPoint] - _rb.position).normalized;

                //Range To Make some Random Speed
                float Speed = ((Followspeed * 4) * 10) * Random.Range(0.1f, 1);

                Vector2 force = direction * Speed * Time.deltaTime;

                float distance = Vector2.Distance(_rb.position, path.vectorPath[currentWayPoint]);

                _rb.AddForce(force);

                float maxMoveSpeed = ((Followspeed * 4) * 10) * FollMaxMul;
                if (Mathf.Abs(_rb.linearVelocity.x) > maxMoveSpeed)
                {
                    _rb.linearVelocity = new Vector2(Mathf.Sign(_rb.linearVelocity.x) * maxMoveSpeed, _rb.linearVelocity.y);
                }

                if (distance < nextWayPointDistance)
                    currentWayPoint++;
            }
            else
            {
                direction = target.transform.position - transform.position;

                //Range To Make some Random Speed
                float Speed = ((Followspeed) * 10) * Random.Range(0.1f, 1);

                Vector2 force = direction * Speed * Time.deltaTime;

                float distance = Vector2.Distance(_rb.position, target.transform.position);

                _rb.AddForce(force);

                float maxMoveSpeed = ((Followspeed * 4) * 10) * FollMaxMul;
                if (Mathf.Abs(_rb.linearVelocity.x) > maxMoveSpeed)
                {
                    _rb.linearVelocity = new Vector2(Mathf.Sign(_rb.linearVelocity.x) * maxMoveSpeed, _rb.linearVelocity.y);
                }
            }

        }
    }

    private void FollowSysContr()
    {
        if (target != null)
        {
            if (Following || IsDashMov)
            {
                if (MovType == FollowSys.NormalFoll)
                {
                    bool PatrFollow = false;
                    if (IsPatroling)
                    {
                        if (!StartPatr)
                        {
                            PatrFollow = true;
                        }
                    }

                    if (!PatrFollow)
                    {
                        if (followType == FollowType.GroundEnemy)
                        {
                            GroundMoveSys();
                        }
                        else if (followType == FollowType.AirEnemy)
                        {
                            AirFollow();
                            IsFollow = true;
                        }
                    }
                    else
                        GroundMoveSys();
                }
                else if (MovType == FollowSys.TransformFoll)
                {
                    TransformPosSys();
                }
                else if (MovType == FollowSys.NotMoving)
                {
                    if (DeteTarget.transform.position.x <= transform.position.x)
                    {
                        transform.rotation = Quaternion.Euler(0, 180, 0);
                    }
                    else
                    {
                        transform.rotation = Quaternion.Euler(0, 0, 0);
                    }
                }
                else
                {
                    ChangeAnim("Idle");
                }
            }
            else
            {
                ChangeAnim("Idle");
            }
        }
    }

    //------------------Transform Position Follow System----------------

    private void TransformPosSys()
    {
        if (!StopTran)
        {
            EnemyHp.CantTakeDam(true);
            
            if (DeteTarget.transform.position.x <= transform.position.x)
            {
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
            else
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
            TimeCal += Time.deltaTime;

            if (TimeCal >= tranTime)
            {
                Instantiate(TransfEff, transform.position, Quaternion.identity);
                TimeCal = 0;
                Transf = true;
                StopTran = true;
            }
        }
        if (Transf)
        {
            EnemyHp.CantTakeDam(false);
            transform.position = target.transform.position;
            Instantiate(TransfEff, transform.position, Quaternion.identity);
            StopTran = false;
            Transf = false;
            ChangeAnim("Idle");
        }
    }


    //----------------Left Right Sides Detection Obstacles-------------------
    bool GoToIdle;
    //Jump Effect
    public bool IsJump;
    float JumpDelCount;

    public FollowType DetCheckType;
    public Transform ObstDet, UpDetLiDet;

    public void SidesObstaclesDetection(FollowType detCheckType, bool IsCanSwitch = false)
    {
        if (target != null && !IsCanSwitch || IsCanSwitch)
        {
            if (!IsMovApart)
            {
                DetCheckType = detCheckType;
                ObstDet = ObstDetObj;
                UpDetLiDet = UpJumpLimObj;
            }
            else
            {
                ObstDet = BackLeftDet;
                UpDetLiDet = UpLeftJumpLim;
            }
            DetCheckType = detCheckType;
        }
    }

    public void StartJump()
    {
        if (CanJump)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);
            StartCoroutine(JumpEffSys(.6f, JumpObstForce, Vector2.up));
            if (JumpEff != null)
                PlayerManager.instance.CallPoolObject(enemyData.ObjData.ObjNameKey + "JumpEff",
                   transform.position, Quaternion.identity);
            anim.SetTrigger("Jump");
            IsJump = true;
        }
    }

    private IEnumerator JumpEffSys(float DashDur, float DashPower, Vector2 Dir)
    {
        _rb.linearVelocity = Dir * DashPower;

        yield return new WaitForSeconds(DashDur);

        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);
    }

    public bool IsObstDet, IsUpJumpLim;
    private void SideDetCheck()
    {
        if (DetCheckType == FollowType.GroundEnemy)
        {
            if(ObstDet != null)
            {
                float SideDetLength = 1f;
                RaycastHit2D RightObstDetSide = Physics2D.Raycast(ObstDet.position, Vector2.right, SideDetLength, ObstLayers);
                RaycastHit2D LeftObstDetSide = Physics2D.Raycast(ObstDet.position, Vector2.left, SideDetLength, ObstLayers);

                RaycastHit2D DownObstDetSide = Physics2D.Raycast(DownGrouDet.position, Vector2.down, SideDetLength, ObstLayers);

                bool CantSwitch = false;

                if (RightObstDetSide.collider != null || LeftObstDetSide.collider != null)
                {
                    if (UpJumpLimObj != null && CanJump)
                    {
                        RaycastHit2D UpJumpSide = Physics2D.Raycast(UpJumpLimObj.position, Vector2.right, SideDetLength, ObstLayers);

                        RaycastHit2D UpLeftJumpSide = Physics2D.Raycast(UpJumpLimObj.position, Vector2.left, SideDetLength, ObstLayers);

                        if (UpJumpSide.collider == null && !FlipRightLeft || UpLeftJumpSide.collider == null && FlipRightLeft)
                        {
                            CantSwitch = true;
                            IsUpJumpLim = true;
                            StartJump();
                        }
                    }

                    if(!CantSwitch)
                    {
                        if (IsPatr)
                        {
                            if (!StartPatr)
                            {
                                if (ObstDet.position.x > transform.position.x)
                                {
                                    FlipRightLeft = true;
                                    transform.localRotation = Quaternion.Euler(0, 180, 0);
                                }
                                else
                                {
                                    FlipRightLeft = false;
                                    transform.localRotation = Quaternion.Euler(0, 0, 0);
                                }
                            }
                            else
                            {
                                BackToIdle();
                                float BackToStartPosDel = 5;
                                BackToStartPosDelCount += Time.deltaTime;
                                if (BackToStartPosDelCount > BackToStartPosDel)
                                {
                                    PauseLvlMan.instance.TransToPoseff(StartPos, this.gameObject);
                                }
                            }
                        }
                        else
                            BackToIdle();
                    }
                }

                if (DownObstDetSide.collider == null)
                {
                    float DownRange = DownGrouDet.transform.position.y - DownGrouMaxRange.position.y;
                    RaycastHit2D DownJumpSide = Physics2D.Raycast(DownGrouDet.position, Vector2.down, DownRange, ObstLayers);
                    if (DownJumpSide.collider == null)
                    {
                        if (IsPatr)
                        {
                            if (!StartPatr)
                            {
                                IsObstDet = true;
                                if (ObstDet.position.x > transform.position.x)
                                {
                                    FlipRightLeft = true;
                                    transform.localRotation = Quaternion.Euler(0, 180, 0);
                                }
                                else
                                {
                                    FlipRightLeft = false;
                                    transform.localRotation = Quaternion.Euler(0, 0, 0);
                                }
                            }
                            else
                            {
                                BackToIdle();
                                float BackToStartPosDel = 5;
                                BackToStartPosDelCount += Time.deltaTime;
                                if(BackToStartPosDelCount > BackToStartPosDel)
                                {
                                    PauseLvlMan.instance.TransToPoseff(StartPos, this.gameObject);
                                }
                            }
                        }
                        else
                            BackToIdle();
                    }
                    else
                    {
                        BackToStartPosDelCount = 0;
                        GoToIdle = false;
                    }
                    //Set The System For Set Idle Anim Sec HERE
                }
                else
                {
                    BackToStartPosDelCount = 0;
                    GoToIdle = false;
                }
            }
        }
        else
        {
            if (IsPatr)
            {
                RaycastHit2D RightObstDetSide = Physics2D.Raycast(ObstDet.position, Vector2.right, 1, ObstLayers);

                if (RightObstDetSide.collider != null)
                {
                    IsObstDet = true;
                    if (ObstDet.position.x > transform.position.x)
                    {
                        FlipRightLeft = true;
                        transform.localRotation = Quaternion.Euler(0, 180, 0);
                    }
                    else
                    {
                        FlipRightLeft = false;
                        transform.localRotation = Quaternion.Euler(0, 0, 0);
                    }
                }
            }
        }
    }


    //=========================Patrol System==========================

    public bool StartPatr, CantPatr;
    public GameObject PatrObj;

   public bool IsPatroling;
    public Vector2 StartPos;
    float BackToStartPosDelCount;
    GameObject StartObj;

    public void StartPatroling(bool startPatr)
    {
        IsPatroling = startPatr;
        StartPatr = startPatr;
    }

    private void PatrolMan()
    {
        if (IsPatroling)
        {
            if (StartPatr)
            {
                if (IsBackToStartPos)
                {
                    float StartDis = Vector2.Distance(StartPos, transform.position);
                    if (StartDis <= 3)
                    {
                        StartPatr = false;
                        Following = false;
                    }
                    else
                    {
                        StartObj.transform.position = StartPos;
                        StartFollowing(StartObj, false, PatrType, false, false, true);
                        Following = true;
                    }
                }
                else
                {
                    StartPatr = false;
                    Following = false;
                }
            }
            else
            {
                if (CanPatr)
                {
                    if (!CantPatr)
                    {
                        float PatrDir = Random.Range(0, 2);

                        if (Mathf.Ceil(PatrDir) == 0)
                        {
                            FlipRightLeft = true;
                            transform.localRotation = Quaternion.Euler(0, 180, 0);
                        }
                        else
                        {
                            FlipRightLeft = false;
                            transform.localRotation = Quaternion.Euler(0, 0, 0);
                        }
                        StartFollowing(null, false, EnemyFollow.FollowSys.NormalFoll, true, true);
                        CantPatr = true;
                    }
                }
            }
        }
        else
        {
            CantPatr = false;
            StartPatr = false;
        }
    }

    //========================Scripts Effects=========================

    public List<EffectData> effectData = new List<EffectData>();
    private HealthBar healthBar;
    public List<ReachMovToPosData> MovToPosEffList = new List<ReachMovToPosData>();

    public void SetHpBar(HealthBar HpBar)
    {
        healthBar = HpBar;
    }

    private void EffectMan()
    {
        if (effectData.Count > 0)
        {
            foreach (EffectData effData in effectData)
            {
                if (effData.effectType == EffType.EffPerSec)
                {
                    effData.TimeCount += Time.deltaTime;

                    if (effData.TimeCount >= effData.EffTime)
                    {
                        CloseEffSys(effData.EffectObjKey);
                        effectData.Remove(effData);
                        return;
                    }
                }
            }
        }

        //Check For Mov To Pos Eff i--

        if (MovToPosEffList.Count > 0)
            ReachPosData = MovToPosEffList[MovToPosEffList.Count - 1];
        else ReachPosData = null;
    }


    public void AddEff(EffectData Data)
    {
        EffectSystem effSys = Data.effectSystem;
        bool CantAdd = true;

        if (effSys == EffectSystem.MovXTranType || effSys == EffectSystem.SlowMov || effSys == EffectSystem.AddSpeed)
            CantAdd = false;

        if (!CantAdd)
        {
            if(PlayerManager.instance.AddCloseEffSys(effectData, Data, this.gameObject, healthBar))
            {
                healthBar.AddEff(Data);
                effectData.Add(Data);
                if (!Data.IsPauseEff)
                    AddCloseEffSys(Data, false);
            }
        }
    }

    public void AddCloseEffSys(EffectData Data, bool AddXRemEff)
    {
        float EffMul = Data.EffMul;

        if (AddXRemEff)
            EffMul = EffMul * -1;

        EffectSystem effSys = Data.EffSys;

        if (effSys == EffectSystem.SlowMov)
            MovMul -= EffMul;
        else if (effSys == EffectSystem.AddSpeed)
            MovMul += EffMul;

        Data.IsPauseEff = AddXRemEff;
    }

    public void CloseEffSys(string ObjKey)
    {
        for (int i = 0; i < effectData.Count; i++)
            if (effectData[i].EffectObjKey == ObjKey)
            {
                CloseEffMul(effectData[i]);
                healthBar.CloseEff(ObjKey);
            }
    }

    public void CloseEff(GameObject CloseEffKey)
    {
        if (effectData.Count > 0)
        {
            for (int i = 0; i < effectData.Count; i++)
            {
                if (effectData[i].CloseEffObj == CloseEffKey)
                {
                    CloseEffMul(effectData[i]);
                    healthBar.RemoveEff(CloseEffKey);
                }
            }
        }
    }

    private void CloseEffMul(EffectData Data)
    {
        effectData.Remove(Data);
        PlayerManager.instance.CloseEffMul(effectData, Data, this.gameObject);
    }


    //-------------------------Move Objs Effect Sys------------------

    private float MovToEffForceMul;
    private Vector2 MovPos;
    private bool IsMovEff;

    private void MovToPosEffman()
    {
        if (IsMovEff)
        {
            if (!Following)
            {
                transform.position = Vector2.Lerp(transform.position, MovPos, enemyData.EnemyFollowDet.FollowSpeed * MovToEffForceMul
                    * Time.deltaTime);
            }
            _rb.gravityScale = MovToEffForceMul;
        }
        else
            MovToEffForceMul = 0;
    }

    //---------------- Transform Eff System-----------------------

    public void TransfEffMovType(Vector2 Transpos, ReachMovToPosData ReachMovEffdata, GameObject hitObj,
        int baseDam, string EffTag, bool IsEffByObj)
    {
        if (enemyData.EnemyHpDet.IsCanMovToPosEff && IsEffByObj)
        {
            ReachMovToPosData Data = ReachMovEffdata;
            Data.TranPos = TranXMovPos(Transpos);
            Data.TranEff = EffTag;
            MovToPosEffList.Add(Data);
        }
    }

    public void TransfEffGhostType(Vector2 Transpos, ReachMovToPosData ReachMovEffdata, GameObject hitObj,
        int baseDam, string EffTag, bool IsEffByObj)
    {
        if (enemyData.EnemyHpDet.IsCanMovToPosEff && IsEffByObj)
        {
            float XPos = 0;
            float YPos = 0;

            float PosX = 0;
            float PosY = 0;

            if (Mathf.Abs(Transpos.x - transform.position.x) > BoxCol.size.x)
            {
                if (Transpos.x > transform.position.x)
                    XPos = Transpos.x - BoxCol.size.x;
                else
                    XPos = Transpos.x + BoxCol.size.x;

                Vector2 XPosition = new Vector2(XPos, BoxCol.bounds.center.y - (BoxCol.bounds.center.y * .2f));

                RaycastHit2D RightDet = Physics2D.BoxCast(XPosition, BoxCol.size, 0, Vector2.right, 1, ObstLayers);
                RaycastHit2D LeftDet = Physics2D.BoxCast(XPosition, BoxCol.size, 0, Vector2.left, 1, ObstLayers);
                if (LeftDet.collider != null || RightDet.collider != null)
                    PosX = XPos;
                else if (LeftDet.collider == null && RightDet.collider == null)
                    PosX = Transpos.x;
            }
            else
                PosX = transform.position.x;

            if (Mathf.Abs(Transpos.y - transform.position.y) > BoxCol.size.y)
            {
                if (Transpos.y > transform.position.y)
                    YPos = Transpos.y - BoxCol.size.y;
                else
                    YPos = Transpos.y + BoxCol.size.y;

                Vector2 YPosition = new Vector2(BoxCol.bounds.center.x - (BoxCol.bounds.center.x * .2f), YPos);

                RaycastHit2D UpDet = Physics2D.BoxCast(YPosition, BoxCol.size, 0, Vector2.up, 1, ObstLayers);
                RaycastHit2D DownDet = Physics2D.BoxCast(YPosition, BoxCol.size, 0, Vector2.down, 1, ObstLayers);
                if (DownDet.collider != null || UpDet.collider != null)
                    PosY = YPos;
                else if (DownDet.collider == null && UpDet.collider == null)
                    PosY = Transpos.y;
            }
            else
                PosY = transform.position.y;

            ReachMovToPosData Data = ReachMovEffdata;
            Data.TransformPos = new Vector2(PosX, PosY);
            Data.TranEff = EffTag;
            MovToPosEffList.Add(Data);
        }
    }

    private Vector2 TranXMovPos(Vector2 Transpos)
    {
        float YDiff = Transpos.y - transform.position.y;
        float XDiff = Transpos.x - transform.position.x;

        float XPos = 0;
        float YPos = 0;
        if (Mathf.Abs(YDiff) > BoxCol.size.y)
        {
            float yPos = 0;
            if (Transpos.y > transform.position.y)
                yPos = -BoxCol.size.y;
            else
                yPos = BoxCol.size.y;
            YPos = Transpos.y + (yPos / 1.5f);
        }
        else
        {
            YPos = transform.position.y;
        }

        if (Mathf.Abs(XDiff) > BoxCol.size.x)
        {
            float xPos = 0;
            if (Transpos.x > transform.position.x)
                xPos = -BoxCol.size.x;
            else
                xPos = BoxCol.size.x;
            XPos = Transpos.x + (xPos / 1.5f);
        }
        else
        {
            XPos = transform.position.x;
        }

        Vector2 TranPos = new Vector2(XPos, YPos);
        return TranPos;
    }

    private void TransEffMan()
    {
        if (ReachPosData != null)
        {
            if (ReachPosData.effType == MovToPosType.MovToPos || ReachPosData.effType == MovToPosType.GetObjToPos)
            {
                transform.position = Vector2.Lerp(transform.position, ReachPosData.TranPos, ReachPosData.MovSpeed * Time.deltaTime);

                bool CancelEff = false;

                if (ReachPosData.effDurType == EffType.Onehit)
                {  //  healthBar.CallEffect(EffectSystem.TransToPos, false, false, true);
                    float Dis = Vector2.Distance(ReachPosData.TranPos, transform.position);
                    if (Dis <= 2)
                    {
                        CancelEff = true;
                    }
                }
                else
                {
                    ReachPosData.Data.EffTime -= Time.deltaTime;
                    if (ReachPosData.Data.EffTime <= 0)
                    {
                        CancelEff = true;
                    }
                }

                if (CancelEff)
                {
                    ContiFollowing();
                    if (enemyAttack != null)
                        enemyAttack.CancelAttack();
                    if (ReachPosData.ReachPosAttData != null)
                        ReachPosData.ReachPosAttData.StartAttacking(ReachPosData.BaseDam, ObjLvl, null, this.gameObject,
                            this.gameObject);
                    PlayerManager.instance.CallPoolObject(ReachPosData.TranEff, transform.position, Quaternion.identity);
                    MovToPosEffList.Remove(ReachPosData);
                    CloseEffMul(ReachPosData.Data);
                }
                else
                {
                    //healthBar.CallEffect(EffectSystem.TransToPos, false, false, true);
                    PauseFollowing();
                }
            }
            if (ReachPosData.effType == MovToPosType.TransfToPos || ReachPosData.effType == MovToPosType.GetObjTransfToPos)
            {
                ReachPosData.TransTime -= Time.deltaTime;
                if (ReachPosData.TransTime <= 0)
                {
                    transform.position = ReachPosData.TransformPos;
                    transform.localScale = Vector2.one;

                    if (ReachPosData.ReachPosAttData != null)
                        ReachPosData.ReachPosAttData.StartAttacking(ReachPosData.BaseDam, ObjLvl, null, this.gameObject,
                        this.gameObject);

                    PlayerManager.instance.CallPoolObject(ReachPosData.TranEff, transform.position, Quaternion.identity);
                    ReachPosData.TransTime = 0;
                    MovToPosEffList.Remove(ReachPosData);
                    CloseEffMul(ReachPosData.Data);
                }
            }
        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        if(BoxCol != null)
        {
            //For Ground Det
            Vector2 GrouDownPos = new Vector2(BoxCol.bounds.center.x, BoxCol.bounds.center.y - (BoxCol.size.y / 2));
            Vector2 GrouDownSize = new Vector2(BoxCol.size.x - .1f, 1);
            Gizmos.DrawWireCube(GrouDownPos, GrouDownSize);
        }
    }
}

public class GroundDetSys : MonoBehaviour
{
    EnemyFollow EneFoll;
    public void SetData(EnemyFollow eneFoll)
    {
        EneFoll = eneFoll;
    }

    void OnTriggerEnter2D(Collider2D Coll)
    {
        bool OnGround = true;
        bool IsOnGrass = false;
        if (Coll.gameObject.CompareTag("Ground"))
        {
            IsOnGrass = false;
        }
        else if (Coll.gameObject.CompareTag("Grass"))
            IsOnGrass = true;
        else
            OnGround = false;

        EneFoll.IsOnGround(OnGround, IsOnGrass);

    }
}
