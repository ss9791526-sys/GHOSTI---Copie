using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using static EnemuAttData;

public class AttJoyStickSys : MonoBehaviour
{

    public bool CantAimSys;
    public Joystick AttackJoyStick;
    private Vector2 Direction;

    public bool IsAttacking;
    private PlayerAttack playerAtt;

    public EnemuAttData.DemoClass SelAttDemoData;
    public EnemuAttData SelAttData;

    public bool LeftSideSwitch;

    //For Ground Check
    public bool IsGrounded;
    [Header("Bumbing Attack Section")]
    private float LineRange;
    List<BumpLineClass> ColliLines = new List<BumpLineClass>();

    [System.Serializable]
    public class BumpLineClass
    {
        public LineRenderer Line;
        public float LineRange;
        public Vector2 LineDir;
    }

    [Header("Building Attack Type X Zone Attack Type")]
    public Vector2 BuildPos, BuildMainPos;
    public float BuildXSize, BuildYSize;
    public bool UpDet, GroundDet, LeftDet, RightDet;

    Movements2D PlaMov;
    public void Initialize()
    {
        playerAtt = GetComponent<PlayerAttack>();

        PlaMov = GetComponent<Movements2D>();
    }

    private void Update()
    {
        IsGrounded = PlaMov.IsOnGround();
        if (!CantAimSys)
        {
            SetJoyStick();
        }
    }

    private void SetJoyStick()
    {
        if (AttackJoyStick != null)
            AttackTypeCheck();
    }

    private bool CanAttack => IsAttacking && !CantAimSys && !IsCantAtt;
  
    private Vector2 GetDir(float XPos = 0, float YPos = 0)
    {
        Vector2 Direction = Vector2.zero;
        float HorVal = AttackJoyStick.Horizontal + XPos;
        float VertVal = AttackJoyStick.Vertical + YPos;

        if (SelAttDemoData.aimType == AimType.PositiveYAim)
        {
            if (IsGrounded)
            {
                if (VertVal < 0)
                {
                    if (transform.localRotation.y > 0)
                    {
                        Direction = new Vector2(1f, 0f);
                    }
                    else
                        Direction = new Vector2(-1, -0f);
                }
            }
        }

        else if (SelAttDemoData.aimType == AimType.GroundAim)
        {
            canAtt = IsGrounded;
        }
        else if (SelAttDemoData.aimType == AimType.GroundPosYAim)
        {
            if (!IsGrounded)
            {
                 if(HorVal <= 0)
                    Direction = new Vector2(HorVal, 0);
                else
                    Direction = new Vector2(HorVal, VertVal);
            }
            else
                canAtt = true;
        }
        else if (SelAttDemoData.aimType == AimType.FixAim)
        {
            if (transform.localRotation.y > 0)
            {
                Direction = new Vector2(1f, 0);
            }
            else
                Direction = new Vector2(-1f, 0);
        }
        else if (SelAttDemoData.aimType == AimType.NormalAim)
        {
            Direction = new Vector2(HorVal, VertVal);
            canAtt = true;
        }

        return Direction;
    }

    Gradient AttDemoCol, CantAttCol;
    EnemuAttData.AttackSys AttDataType;
    UnityEvent JoyStickEvent = new UnityEvent();
   
    public void SetJoyStickData(Joystick joyStick, EnemuAttData Data, Gradient DemoGraCol, Gradient cantAttCol, EnemuAttData.AttackSys AttSys
        , UnityEvent JoyEvent)
    {
        if(AttackJoyStick != null)
        {
            if (AttackJoyStick != joyStick)
                if (JoyEvent != null)
                    JoyStickEvent = JoyEvent;
        }
        else
        {
            if (JoyEvent != null)
                JoyStickEvent = JoyEvent;
        }

        AttackJoyStick = joyStick;
        SelAttData = Data;
        SelAttDemoData = Data.GetData().AimData.demoClass;
        AttDemoCol = DemoGraCol;
        CantAttCol = cantAttCol;
        AttDataType = AttSys;
    }

    bool canAtt;
    private void AttackTypeCheck()
    {
        if (AttackJoyStick.Horizontal != 0f && AttackJoyStick.Vertical != 0)
        {
            if(AttackJoyStick.Horizontal <= 0)
            {
                LeftSideSwitch = true;
                transform.localRotation = Quaternion.Euler(0, 180, 0);
            }
            else
            {
                LeftSideSwitch = false;
                transform.localRotation = Quaternion.Euler(0, 0, 0);
            }

            if (AttackJoyStick.Horizontal <= 0.2 && AttackJoyStick.Horizontal >= -.2f &&
                AttackJoyStick.Vertical <= 0.2 && AttackJoyStick.Vertical >= -.2f)
            {
                SelAttData.StartAiming(false, null);
                IsAttacking = false;
            }
            else
            {
                Vector2 Dir = GetDir();
                bool CanAim = true;
                bool canAttack = true;

                if (canAtt)
                {
                    if (SelAttDemoData.faceTargType == AttFaceType.FacingTar)
                    {
                        if (LeftSideSwitch)
                            Direction = new Vector2(Dir.x, Dir.y);   //Replace Dir.x by 1 or -1 For Lim 35 Rot Aim System
                        else
                            Direction = new Vector2(Dir.x, Dir.y);
                    }
                    else if (SelAttDemoData.faceTargType == AttFaceType.MoveToTarget)
                        ZoneEffectsSys();
                    else if (SelAttDemoData.faceTargType == AttFaceType.BuildType)
                        canAttack = BuildSystem();
                }
                else
                    CanAim = false;

                IsAttacking = canAttack;
                PlaMov.IsCantAnim(true);

                SelAttDemoData.WeaponFirePoint.transform.right = Direction;
                SelAttData.AnimSys(AttackJoyStick.Vertical);
                SelAttData.StartAiming(CanAim, GetGradient(canAttack));
            }
        }

        if (AttackJoyStick.Horizontal == 0 && AttackJoyStick.Vertical == 0)
        {
            if (JoyStickEvent != null)
                JoyStickEvent.Invoke();

            PlaMov.IsCantAnim(false);

            IsAttacking = false;
            SelAttData.StartAiming(false, null);
            AttackJoyStick = null;
        }
    }

    public bool IsCanAttack()
    {
        bool IsTrue = false;
        if (!CantAimSys && !IsCantAtt)
            IsTrue = true;

        return IsTrue;
    }


    private Gradient GetGradient(bool CanAtt)
    {
        Gradient Col = new Gradient();
        if (AttDataType == AttackSys.NormalAttack)
        {
            if (playerAtt.IsSuffAmmo())
            {
                if(CanAtt)
                    Col = AttDemoCol;
                else
                    Col = CantAttCol;
            }
            else
                Col = CantAttCol;
        }
        else
        {
            if (CanAtt)
                Col = AttDemoCol;
            else
                Col = CantAttCol;
        }

        return Col;
    }

    public void CantAtt(bool Cantaim)    // Called if The Player Is In Talking Mode or Game Paused
    {
        CantAimSys = Cantaim;
    }

    public bool IsOnRange;
    private void TargetInRange(bool NorXRangeDet, Transform StartPos, Transform[] MultPos = null)
    {
        if(MultPos == null)
        {
            if (StartPos != null)
                OnRangeCheck(NorXRangeDet, StartPos);
            else
                IsOnRange = true;
        }
        else
        {
            for(int i = 0; i < MultPos.Length; i++)
            {
                OnRangeCheck(NorXRangeDet, MultPos[i]);
            }
        }
       
        IsOnRange = false;
    }

    private void OnRangeCheck(bool NorXRangeDet, Transform StartPos)
    {
        LayerMask LineDetLayers = SelAttDemoData.LineDetTargets;
        float ShootRange = SelAttDemoData.AttRange;
        if (NorXRangeDet)
        {
            float RayCastLength = 1;

            RaycastHit2D CircleGrDet = Physics2D.CircleCast(StartPos.position, ShootRange, Vector2.down, RayCastLength, LineDetLayers);
            RaycastHit2D CircleUpDet = Physics2D.CircleCast(StartPos.position, ShootRange, Vector2.up, RayCastLength, LineDetLayers);
            RaycastHit2D CircleLeftDet = Physics2D.CircleCast(StartPos.position, ShootRange, Vector2.left, RayCastLength, LineDetLayers);
            RaycastHit2D CircleRightDet = Physics2D.CircleCast(StartPos.position, ShootRange, Vector2.right, RayCastLength, LineDetLayers);

            if (CircleGrDet.collider != null || CircleUpDet.collider != null || CircleLeftDet.collider != null || CircleRightDet.collider != null)
                IsOnRange = true;
            else
                IsOnRange = false;
        }
        else
        {
            RaycastHit2D hit = Physics2D.Raycast(SelAttDemoData.WeaponFirePoint.transform.position, Direction, ShootRange, LineDetLayers);
            if (hit.collider != null)
                IsOnRange = true;
            else
                IsOnRange = false;
        }
    }


    //F=======+++++++++++++ In Game Auto Attack=======

    //Called If The Player Is Attack Mode The Attack Will not Be Triggere Untill The Finish Of The AttDur
    public bool IsCantAtt;
    public void AttDurCantAtt(bool cantAtt)
    {
        PlaMov.CantFaceInMov(cantAtt);
        IsCantAtt = cantAtt;
    } 

    //----------------------Bumbing Attack Sys--------------------------

    private void BumpingAttSys()
    {
        if(AttackJoyStick.Horizontal != 0 && AttackJoyStick.Vertical != 0)
        {
            if (AttackJoyStick.Horizontal <= 0.2 && AttackJoyStick.Horizontal >= -.2f && AttackJoyStick.Vertical <= 0.2 && AttackJoyStick.Vertical >= -.2f)
            {
                
            }
            else
            {
                LinesMan();

            }
        }
        else
        {
            IsAttacking = true;
            if(ColliLines.Count > 0)
            {
                for(int i = 0; i < ColliLines.Count; i++)
                {
                    Destroy(ColliLines[i].Line.gameObject);
                }
            }
            ColliLines.Clear();
        }
    }

    private void LinesMan()
    {
        for (int i = 0; i < ColliLines.Count; i++)
        {
            RaycastHit2D hit = Physics2D.Raycast(ColliLines[i].Line.transform.position, ColliLines[i].LineDir, ColliLines[i].LineRange,
                SelAttDemoData.LineDetTargets);

            if(hit.collider != null)
            {
                float Distance = ((Vector2)hit.point - (Vector2)ColliLines[i].Line.gameObject.transform.position).magnitude;
                ColliLines[i].LineRange = Distance;
                ColliLines[i].Line.SetPosition(1, new Vector2(Distance, 0));

                if (ColliLines[i + 1] == null)
                {
                    ColliLines.Add(new BumpLineClass());
                    LineRange = 0;
                    return;
                }

                float ShootRange = SelAttDemoData.AttRange;
                for (int Num = 0; Num < ColliLines.Count; Num++)
                {
                    LineRange += ColliLines[Num].LineRange;
                }
                if(LineRange <= ShootRange)
                {
                    ColliLines[i + 1].LineRange = ShootRange - LineRange;

                    Vector2 Dir = Vector2.Reflect(ColliLines[i].Line.transform.right, hit.point.normalized);
                    ColliLines[i + 1].LineDir = Dir;
                    ColliLines[i + 1].Line.transform.right = Dir;
                    ColliLines[i + 1].Line.transform.position = hit.point;

                }
            }
            else
            {
                ColliLines[i].Line.SetPosition(1, new Vector2(ColliLines[i].LineRange, 0));
                LineRange = 0;
                return;
            }
        }
    }

    //---------------Building Attack System------------

    public Vector2 BuildVec;
    public bool IsInstantSnap;

    private bool TryFindurface()
    {
        Vector3 StartPos = new Vector3();
        Vector3 playerPos = transform.position;

        Vector2 TargPos = GetPos();
        Vector3 dir = (GetPos() - playerPos).normalized;
        float dist = Vector2.Distance(playerPos, TargPos);

        RaycastHit2D hit = Physics2D.Raycast(playerPos, dir, dist, SelAttDemoData.LineDetTargets);

        if (hit.collider != null)
            StartPos = hit.point;
        else
            StartPos = TargPos;

        bool Found = false;
        Vector2 boxSize = new Vector2(SelAttDemoData.BuildSize.x,
        SelAttDemoData.BuildSize.y);

        Vector3 Pos = StartPos;
        foreach (Vector2 direction in directions)
        {
            Collider2D Boxhit = Physics2D.OverlapBox(StartPos, boxSize, 0, SelAttDemoData.LineDetTargets);
            if(Boxhit != null)
            {
                Pos = StartPos + dir * 1;
                Found = true;
                break;
            }
        }
        if (Found)
        {
            SelAttDemoData.WeaponFirePoint.transform.position = Vector2.Lerp(SelAttDemoData.WeaponFirePoint.transform.position,
                Pos, Time.deltaTime * 10);
        }
        else
            SelAttDemoData.WeaponFirePoint.transform.position = StartPos;
        return Found;
    }

    private static readonly Vector2[] directions =
    {
        Vector2.up, Vector2.down, Vector2.right, Vector2.left
    };

    private bool BuildSystem()
    {
        Vector3 StartPos = new Vector3();
        Vector3 playerPos = transform.position;

        Vector2 TargPos = GetPos();
        Vector3 dir = (GetPos() - playerPos).normalized;
        float dist = Vector2.Distance(playerPos, TargPos);

        RaycastHit2D hit = Physics2D.Raycast(playerPos, dir, dist, SelAttDemoData.LineDetTargets);

        if (hit.collider != null)
            StartPos = hit.point;
        else
            StartPos = TargPos;
        Debug.DrawLine(transform.position, StartPos);


        BuildVec = StartPos;
     //   RaycastHit2D Up = Physics2D.BoxCast(StartPos, Scale, 0f, Vector2.up, 1, SelAttDemoData.LineDetTargets);

        float FinalX = StartPos.x;
        float FinalY = StartPos.y;

        //  if (Down.collider != null && Up.collider != null)
        //  {
        //   float botton = Down.point.y + halfY;
        //  float top = Up.point.y - halfY;
        // FinalY = (botton + top) * .5f;
        //  }

        //For Ground Or Air Build System Aim Type
        bool CanAim = false; 
        if (SelAttDemoData.buildType == BuildType.OnAir)
        {
            CanAim = true;
        }

        Vector2 BoxScale = SelAttDemoData.BuildSize * .9f;
        float halfX = SelAttDemoData.BuildSize.x / 2;
        float halfY = SelAttDemoData.BuildSize.y / 2;
        RaycastHit2D UpBox = Physics2D.BoxCast(StartPos, BoxScale, 0f, Vector2.up, 1f, SelAttDemoData.LineDetTargets);
      
         if (UpBox.collider != null && StartPos.y > transform.position.y)
        {
            Vector2 Pos = StartPos;
            FinalY = Pos.y - halfY;
            for (float i = 0; i < halfY; i += .1f)
            {
                Vector2 pos = new Vector2(FinalX, Pos.y - i);
                RaycastHit2D down = Physics2D.BoxCast(pos, BoxScale, 0f, Vector2.up, 1f, SelAttDemoData.LineDetTargets);
                if (down.collider == null)
                {
                    Vector2 _pos = StartPos;
                    FinalY = _pos.y - i;
                    break;
                }
            }
        }

        RaycastHit2D downBox = Physics2D.BoxCast(StartPos, BoxScale, 0f, Vector2.down, 1f, SelAttDemoData.LineDetTargets);
        if (downBox.collider != null && StartPos.y < transform.position.y)
        {
            if (SelAttDemoData.buildType == BuildType.OnGround)
            {
                CanAim = true;
            }
            Vector2 Pos = StartPos;
            FinalY = Pos.y + halfY;
            for (float i = 0; i < halfY; i += .1f)
            {
                Vector2 pos = new Vector2(FinalX, Pos.y + i);
                RaycastHit2D down = Physics2D.BoxCast(pos, BoxScale, 0f, Vector2.down, 1f, SelAttDemoData.LineDetTargets);
                if (down.collider == null)
                {
                    Vector2 _pos = StartPos;
                    FinalY = _pos.y + i;
                    break;
                }
            }
        }

        float RightLeftPos = StartPos.x;
        if (StartPos.x > transform.position.x)
        {
            FinalX = RightLeftPos - halfX;
        }
        if (StartPos.x < transform.position.x)
        {
            FinalX = RightLeftPos + halfX;
        }

        SelAttDemoData.WeaponFirePoint.transform.position = new Vector2(FinalX, FinalY);

        return CanAim;
    }

    void BuildLeftRightCheck()
    { //Left Check
      //  Vector2 LeftRightPos = new Vector2(FinalX, FinalY);
      //  RaycastHit2D RightBox = Physics2D.BoxCast(LeftRightPos, BoxScale, 0f, Vector2.right, 1f, SelAttDemoData.LineDetTargets);
      //  RaycastHit2D LeftBox = Physics2D.BoxCast(LeftRightPos, BoxScale, 0f, Vector2.left, 1f, SelAttDemoData.LineDetTargets);

        //  if (RightBox.collider != null && StartPos.x > transform.position.x)
        //  {
        // Vector2 Pos = new Vector2(FinalX, FinalY);
        //  FinalY = Pos.x - halfX;
        //  for (float i = 0; i < halfX; i += .1f)
        // {
        // Vector2 pos = new Vector2(Pos.x - i, FinalY);
        // RaycastHit2D down = Physics2D.BoxCast(pos, BoxScale, 0f, Vector2.right, 0f, SelAttDemoData.LineDetTargets);
        //  if (down.collider == null)
        // {
        // Vector2 _pos = new Vector2(FinalX, FinalY);
        // FinalX = _pos.x - i;
        // break;
        // }
    
    // if (LeftBox.collider != null && StartPos.x < transform.position.x)
    // {
    //  Vector2 Pos = new Vector2(FinalX, FinalY);
    // FinalY = Pos.x + halfX;
    //     for (float i = 0; i < halfX; i += .1f)
    //         {
    //  Vector2 leftPos = new Vector2(FinalX, FinalY);
    //  Vector2 pos = new Vector2(leftPos.x + i, FinalY);
    //  RaycastHit2D down = Physics2D.BoxCast(pos, BoxScale, 0f, Vector2.left, 0f, SelAttDemoData.LineDetTargets);
    // if (down.collider == null)
    //  {
    //    Vector2 _pos = StartPos;
    //  FinalX = _pos.y + i;
    //   break;
    // }
    //  }

    }

    private bool BildMan()
    {
        float ShootRange = SelAttDemoData.AttRange;
        float Xpos = transform.position.x + (GetDir().x * ShootRange);
        float Ypos = (transform.position.y + (GetDir().y * ShootRange)) + (BuildYSize / 2);
        float LineRan = Vector2.Distance(new Vector2(Xpos, Ypos), transform.position);
        LayerMask GroundLayer = SelAttDemoData.LineDetTargets;

        Vector2 RayCastDir = new Vector2(AttackJoyStick.Horizontal, AttackJoyStick.Vertical);
        RaycastHit2D GrouDet = Physics2D.Raycast(transform.position, RayCastDir, LineRan, SelAttDemoData.LineDetTargets);
        float LineRange;

        if (GrouDet.collider != null)
        {
            float BuildXPos = 0;
            float BuildYpos = 0;

            LineRange = Vector2.Distance(GrouDet.point, transform.position);
            if (GrouDet.point.x >= transform.position.x)
                BuildXPos = GrouDet.point.x - (BuildYSize / 2);
            else
                BuildXPos = GrouDet.point.x + (BuildYSize / 2);

            if (GrouDet.point.y >= transform.position.y)
                BuildYpos = GrouDet.point.y - (BuildYSize / 2);
            else
                BuildYpos = GrouDet.point.y + (BuildYSize / 2);

            BuildMainPos = new Vector2(BuildXPos, BuildYpos);
        }
        else
        {
            LineRange = Vector2.Distance(new Vector2(Xpos, Ypos), transform.position);
            BuildMainPos = new Vector2(Xpos, Ypos);
        }

        Debug.DrawRay(transform.position, RayCastDir * LineRange, Color.green);

        float XDet = 0;
        float YDet = 0;

        for(float i = 0; i < BuildXSize - .1f; i += .1f)
        {
            RaycastHit2D BoxRightDet = Physics2D.BoxCast(BuildMainPos, new Vector2(i, BuildYSize), 0, Vector2.right, 0, SelAttDemoData.LineDetTargets);
            RaycastHit2D BoxLeftDet = Physics2D.BoxCast(BuildMainPos, new Vector2(i, BuildYSize), 0, Vector2.left, 0, SelAttDemoData.LineDetTargets);

            if(BoxRightDet.collider != null)
            {
                XDet = -(BuildXSize - i);
                //XDet -= 1;
                break;
            }
            else if (BoxLeftDet.collider != null)
            {
                XDet = BuildXSize - i;
                //XDet += 1;
                break;
            }
            else
                XDet = 0;
        }

        for(float i = 0; i < BuildYSize - .1f; i += .1f)
        {
            Vector2 BoxPos = new Vector2(BuildMainPos.x + XDet, BuildMainPos.y);
            RaycastHit2D BoxUpDet = Physics2D.BoxCast(BoxPos, new Vector2(BuildXSize, i), 0, Vector2.up, 0, SelAttDemoData.LineDetTargets);
            RaycastHit2D BoxDownDet = Physics2D.BoxCast(BoxPos, new Vector2(BuildXSize, i), 0, Vector2.down, 0, GroundLayer);
            if(BoxUpDet.collider != null)
            {
                YDet = -(BuildYSize - i);
                break;
            }
            else if (BoxDownDet.collider != null)
            {
                YDet = BuildYSize - i;
                break;
            }
            else
                YDet = 0;
        }
        BuildPos = new Vector2(XDet, YDet);

        Vector2 Position = new Vector2(BuildMainPos.x + XDet, BuildMainPos.y + YDet);
        SelAttDemoData.WeaponFirePoint.transform.position = Position;

        RaycastHit2D BoxdownDet = Physics2D.BoxCast(Position, new Vector2(BuildXSize, BuildYSize), 0, Vector2.down, 0, GroundLayer);
        if(SelAttDemoData.buildType == BuildType.OnGround)
        {
            if (BoxdownDet.collider != null)
            {
                IsAttacking = true;
            }
            else
                IsAttacking = false;
        }
        else if (SelAttDemoData.buildType == BuildType.OnAir)
            IsAttacking = true;

        bool CanBuild;
        if (IsAttacking)
            CanBuild = true;
        else
            CanBuild = false;
        return CanBuild;
    }

    private void CheckDet()
    {
        float ShootRange = SelAttDemoData.AttRange;
        float Xpos = transform.position.x + AttackJoyStick.Horizontal * ShootRange;
        float Ypos = transform.position.y + AttackJoyStick.Vertical * ShootRange;
        LayerMask GroundLayer = SelAttDemoData.LineDetTargets;
        // RaycastHit2D GroundDete = Physics2D.Raycast(ShootDemo.transform.position, Vector2.down, BuildSize, GroundLayer);
        //  RaycastHit2D UpDete = Physics2D.Raycast(ShootDemo.transform.position, Vector2.up, BuildingSize, GroundLayer);
        //RaycastHit2D LeftDete = Physics2D.Raycast(ShootDemo.transform.position, Vector2.left, BuildingSize, GroundLayer);
        //RaycastHit2D RightDete = Physics2D.Raycast(ShootDemo.transform.position, Vector2.right, BuildingSize, GroundLayer);

        Vector2 RayCastDir = new Vector2(AttackJoyStick.Horizontal, AttackJoyStick.Vertical);
        float RayCastRange = ShootRange * Mathf.Abs(AttackJoyStick.Horizontal);
        RaycastHit2D LineDete = Physics2D.Raycast(transform.position, RayCastDir, RayCastRange, GroundLayer);
        Vector2 BoxPos;
        float LineRange;

        if (LineDete.collider != null)
        {
            LineRange = Vector2.Distance(LineDete.point, transform.position);
            BoxPos = new Vector2(LineDete.point.x, LineDete.point.y + BuildYSize / 2);
        }
        else
        {
            LineRange = Vector2.Distance(new Vector2(Xpos, Ypos), transform.position);
            BoxPos = new Vector2(Xpos + BuildYSize / 2, Ypos);
        }


        Debug.DrawRay(transform.position, RayCastDir * LineRange, Color.green);

        SelAttDemoData.WeaponFirePoint.transform.position = new Vector2(XPos(BoxPos), YPos(BoxPos));

        RaycastHit2D DownDet = Physics2D.BoxCast(SelAttDemoData.WeaponFirePoint.transform.position, new Vector2(BuildXSize, BuildYSize), 0,
       Vector2.down, GroundLayer);

        if (DownDet.collider != null)
            IsAttacking = true;
        else
            IsAttacking = false;
    }

    private float XPos(Vector2 BuildPos)
    {
        float Pos = 0f;
        LayerMask GroundLayer = SelAttDemoData.LineDetTargets;
        RaycastHit2D RightDet = Physics2D.BoxCast(BuildPos, new Vector2(BuildXSize, BuildYSize), 0, Vector2.right, GroundLayer);

        RaycastHit2D LeftDet = Physics2D.BoxCast(BuildPos, new Vector2(BuildXSize, BuildYSize), 0, Vector2.left, GroundLayer);

        if (RightDet.collider != null)
        {
            for (int i = 0; i < BuildXSize / 2; i++)
            {
                Pos = RightDet.transform.position.x - i;
                Vector2 BoxPos = new Vector2(Pos, BuildPos.y);
                RaycastHit2D Det = Physics2D.BoxCast(BoxPos, new Vector2(BuildXSize, BuildYSize), 0, Vector2.right, GroundLayer);
                if (Det.collider == null)
                    break;
            }
        }
        else if (LeftDet.collider != null)
        {
            for (int i = 0; i < BuildXSize / 2; i++)
            {
                Pos = LeftDet.transform.position.x + i;
                Vector2 BoxPos = new Vector2(Pos, BuildPos.y);
                RaycastHit2D Det = Physics2D.BoxCast(BoxPos, new Vector2(BuildXSize, BuildYSize), 0, Vector2.left, GroundLayer);
                if (Det.collider == null)
                    break;
            }
        }
        else
            Pos = BuildPos.x;

        return Pos;
    }

    private float YPos(Vector2 BuildPos)
    {
        LayerMask GroundLayer = SelAttDemoData.LineDetTargets;
        float Pos = 0f;
        RaycastHit2D UpDet = Physics2D.BoxCast(BuildPos, new Vector2(BuildXSize, BuildYSize), 0,
        Vector2.up, GroundLayer);

        RaycastHit2D DownDet = Physics2D.BoxCast(BuildPos, new Vector2(BuildXSize, BuildYSize), 0,
        Vector2.down, GroundLayer);

        if (UpDet.collider != null)
        {
            for (int i = 0; i < BuildYSize / 2; i++)
            {
                Pos = UpDet.transform.position.y - i;
                Vector2 BoxPos = new Vector2(BuildPos.x, Pos);
                RaycastHit2D Det = Physics2D.BoxCast(BoxPos, new Vector2(BuildXSize, BuildYSize), 0, Vector2.up, GroundLayer);
                if (Det.collider == null)
                    break;
            }
        }
        else if (DownDet.collider != null)
        {
            for (int i = 0; i < BuildYSize / 2; i++)
            {
                Pos = DownDet.transform.position.y + i;
                Vector2 BoxPos = new Vector2(BuildPos.y, Pos);
                RaycastHit2D Det = Physics2D.BoxCast(BoxPos, new Vector2(BuildXSize, BuildYSize), 0, Vector2.down, GroundLayer);
                if (Det.collider == null)
                    break;
            }
        }
        else
            Pos = BuildPos.y;

        return Pos;
    }

    private void CheckingDetections()
    {
        LayerMask GroundLayer = SelAttDemoData.LineDetTargets;
        float ShootRange = SelAttDemoData.AttRange;
        float XPos = transform.position.x + AttackJoyStick.Horizontal * ShootRange;
        float YPos = transform.position.y + AttackJoyStick.Vertical * ShootRange;

        // RaycastHit2D GroundDete = Physics2D.Raycast(ShootDemo.transform.position, Vector2.down, BuildSize, GroundLayer);
        //  RaycastHit2D UpDete = Physics2D.Raycast(ShootDemo.transform.position, Vector2.up, BuildingSize, GroundLayer);
        //RaycastHit2D LeftDete = Physics2D.Raycast(ShootDemo.transform.position, Vector2.left, BuildingSize, GroundLayer);
        //RaycastHit2D RightDete = Physics2D.Raycast(ShootDemo.transform.position, Vector2.right, BuildingSize, GroundLayer);

        Vector2 RayCastDir = new Vector2(AttackJoyStick.Horizontal, AttackJoyStick.Vertical);
        float RayCastRange = ShootRange * Mathf.Abs(AttackJoyStick.Horizontal);

        RaycastHit2D LineDete = Physics2D.Raycast(transform.position, RayCastDir, RayCastRange, GroundLayer);

         float Dis = Vector2.Distance(new Vector2(XPos, YPos), transform.position);

        float Dis2 = 0;
        float LineRange = 0;

        Vector2 DetPos = new Vector2();
        if (LineDete.collider != null)
        {
            Dis2 = Vector2.Distance(LineDete.point, transform.position);

            LineRange = Vector2.Distance(LineDete.point, transform.position);
            DetPos = LineDete.point;
        }
        else
        {
            LineRange = Vector2.Distance(new Vector2(XPos, YPos), transform.position);
            DetPos = new Vector2(XPos, YPos);
        }

        Debug.DrawRay(transform.position, RayCastDir * LineRange, Color.green);

        SelAttDemoData.WeaponFirePoint.transform.position = DetPos;
        
        Vector2 Pos = new Vector2(DetPos.x ,DetPos.y);

        RaycastHit2D rightBox = Physics2D.BoxCast(Pos, new Vector2(BuildXSize, BuildYSize), 0, Vector2.right, 1, GroundLayer);  // This -.2f is Added to avoid Bug With the LeftRight BoxDet
        RaycastHit2D leftBox = Physics2D.BoxCast(Pos, new Vector2(BuildXSize, BuildYSize), 0, Vector2.left, 1, GroundLayer);  // This -.2f is Added to avoid Bug With the LeftRight BoxDet
      

        Vector2 RightLeftPos = new Vector2();
        float DisNew = 0;

        if(rightBox.collider != null || leftBox.collider != null)
        {
            if (rightBox.collider != null)
            {
                DisNew = (BuildXSize / 2) - Vector2.Distance(rightBox.point, Pos);
                RightLeftPos = new Vector2(Pos.x - DisNew, Pos.y + (BuildYSize / 2));
            }
            else if (leftBox.collider != null)
            {
                DisNew = (BuildXSize / 2) - Vector2.Distance(leftBox.point, Pos);
                RightLeftPos = new Vector2(Pos.x + DisNew, Pos.y + (BuildYSize / 2));
            }
        }
        else
            RightLeftPos = new Vector2(Pos.x, Pos.y + (BuildYSize / 2));

        // Check For Up Detection
        RaycastHit2D UpBox = Physics2D.BoxCast(RightLeftPos , new Vector2(BuildXSize, BuildYSize), 0, Vector2.up, 1, GroundLayer);
       
        Vector2 UpPos = new Vector2();
        float UpDis = 0;
        if (UpBox.collider != null)
        {
            UpDis = BuildYSize - Vector2.Distance(UpBox.point, Pos);

            UpPos = new Vector2(RightLeftPos.x , RightLeftPos.y - UpDis);
        }
        else
            UpPos = RightLeftPos;

        RaycastHit2D DownBox = Physics2D.BoxCast(UpPos, new Vector2(BuildXSize, BuildYSize), 0, Vector2.down, 1, GroundLayer);

       if (DownBox.collider != null)        // Checks For Ground Detection And Build if The Hitting Is True
        {
            IsAttacking = true;
            GroundDet = true;
        }
        else
        {
            IsAttacking = false;
            GroundDet = false;
        }

        SelAttDemoData.WeaponFirePoint.transform.position = UpPos;
    }

    //-----------------Zone Effects Sys================

    private void ZoneEffectsSys()
    {
        SelAttDemoData.WeaponFirePoint.transform.position = GetPos();
    }

    private Vector3 GetPos()
    {
        Vector3 Vec = new Vector3();
        float ShootRange = SelAttDemoData.AttRange;
        float XPos = transform.position.x + AttackJoyStick.Horizontal * ShootRange;
        float YPos = transform.position.y + AttackJoyStick.Vertical * ShootRange;
        Vector2 RayCastDir = new Vector2(AttackJoyStick.Horizontal, AttackJoyStick.Vertical);
        float RayCastRange = Vector2.Distance(new Vector2(XPos, YPos), transform.position);

        RaycastHit2D LineDete = Physics2D.Raycast(transform.position, RayCastDir, RayCastRange, SelAttDemoData.LineDetTargets);

        if (LineDete.collider != null)
        {
            Vec = LineDete.point;
        }
        else
        {
            Vec = new Vector2(XPos, YPos);
        }
        return Vec;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        if(SelAttDemoData != null)
            if (SelAttDemoData.WeaponFirePoint != null)
                Gizmos.DrawWireCube(SelAttDemoData.WeaponFirePoint.transform.position, SelAttDemoData.BuildSize);
    }
}
