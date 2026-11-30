using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static EnemuAttData;
using static PlayerManager;
using UnityEngine.Events;

public class ZoneEffectsSys : MonoBehaviour
{
    public bool IsSelfEff;
    public bool IsZoneEff;

    [Header("Self Eff System")]
    [SerializeField] private InGameEffectData SelfEff;
    public InGameEffectData GetData()
    {
        return SelfEff;
    }

    [Header("Zone Eff Sys")]
    public ObjsDataScrObj ObjData;
    [SerializeField] private bool IsInGameEff;
    [SerializeField] private int BaseVal;

    [Space]
    [SerializeField] AttackSys attType;
    [SerializeField] CharaType charaType;

    [SerializeField] private ParticleSystem ZoneEffect, EndEff;
    [SerializeField] private float StartEffDelay;
    GameObject ZoneEffObj;

    [Space]
    [SerializeField] bool CanDestObjs;
    private float EffectDurCount;
    private float StartDelCount;

    [Space]
    [SerializeField] private bool ShowDemo;
    [SerializeField] private GameObject EffDemo;

    [Header("Explo Zone Section")]
    [SerializeField] private EnemuAttData ExploEffDet;

    [Header("Zone EffectSystem")]
    [SerializeField] private EffectTimetype effectTimetype;
    [SerializeField] private float EffectDur;

    [SerializeField] private bool IsPlayerEff;
    [SerializeField] private bool IsEnemyEff, IsReturnToCheckPoint;
    [SerializeField] private ZoneEffectsSys effectDet;
    public bool ZoneEff;

    private int EffectVal;
    private bool StartEff, StartDelayCount;

    private float SpeAttAddVal;
    public PlayerData EffPlayer;
    public ObjsDataScrObj CharaData;
    private PlayerAttack EffMC;

    public List<GameObject> InZoneObjs = new List<GameObject>();


    public enum CharaType
    {
        PlayerXNPCSXGadgets, Enemy
    }

    public enum EffectTimetype
    {
        InfinityEff,
        Timeeff, OneTimeEff
    }


    //========For Hit Mult Targets Section===============
    string HitObjTag;
    bool IsHitMultObjTag;
    EnemuAttData attData;

    [System.Serializable]
    public class ExploEffDetails
    {
        public float ExploDelay;
        public EnemuAttData AttackData;
    }

    private void AddPoolObj(string Tag, GameObject Pref)
    {
        PlayerManager.instance.AddPoolObject(Tag, Pref, 30, true);
    }

    private GameObject CallPoolObject(string Tag)
    {
        return PlayerManager.instance.CallPoolObject(Tag, transform.position, Quaternion.identity);
    }

    SpriteRenderer DemoImg;
    string ObjTag;
    int ObjLvl;

    public void SetScrData(string Tag)
    {
        ObjTag = Tag;
        if (EffDemo != null)
            DemoImg = EffDemo.GetComponent<SpriteRenderer>();
        Col = GetComponent<Collider2D>();

        if (ZoneEffect != null)
            AddPoolObj(ObjTag + "ZoneEffect", ZoneEffect.gameObject);
        if (EndEff != null)
            AddPoolObj(ObjTag + "EndEff", EndEff.gameObject);

        if (IsZoneEff)
        {
            if(ExploEffDet != null)
                ExploEffDet.Initialize(this.gameObject, Tag + "ZoneEffect", null);

            if (effectDet != null)
                PlayerManager.instance.AddPoolObjectSelfEffVers(effectDet,Tag + "ZoneEff");
        }
    }

    private void Start()
    {
        if (IsInGameEff)
        {
            if(ObjData != null)
                SetScrData(ObjData.ObjNameKey);
            EffectVal = BaseVal;

            IsStartEff();
            StartEff = true;
        }
    }

    public void SetValData(ObjsDataScrObj ObjData, int objLvl, bool IsMultTarg = false, string MultTarTag = "", EnemuAttData AttData = null,
        AttackSys AttType = AttackSys.none, PlayerData playerData = null, PlayerAttack PlaAtt = null)
    {
        CharaData = ObjData;
        EffPlayer = playerData;
        ObjLvl = objLvl;

        if(PlaAtt != null)
        {
            EffMC = PlaAtt;
        }

        if (!IsInGameEff)
        {
            if (AttType == AttackSys.NormalAttack || AttType == AttackSys.none)
            {
                if (PlaAtt != null)
                    SpeAttAddVal = ObjData.InGameAttAddSpeAttVal;
                EffectVal = ObjData.InGameDamVal;
            }
            else
            {
                if (PlaAtt != null)
                    SpeAttAddVal = ObjData.InGameSpeAttAddSpeAttVal;
                EffectVal = ObjData.InGameSpeAttDamVal;
            }
        }
        else EffectVal = BaseVal;

        attData = AttData;
        IsHitMultObjTag = IsMultTarg;
        HitObjTag = MultTarTag;


        InZoneObjs.Clear();
        IsStartEff();
        StartEff = true;
    }


    Collider2D Col;
    private void StartScanSystem()
    {
        if(Col != null)
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.useTriggers = false;

            Collider2D[] results = new Collider2D[200];

            int count = Col.Overlap(filter, results);

            for (int i = 0; i < count; i++)
            {
                var other = results[i];
                if (other == null) continue;
                CheckAddObj(other.gameObject);
            }

        }
    }

    private void IsStartEff()
    {
        if (CharaData != null)
        {
            //================To Add RangeScale Eff=====================
            transform.localScale = new Vector3(1 + CharaData.AddAttXProjRangeEff, 1 + CharaData.AddAttXProjRangeEff,
                1 + CharaData.AddAttXProjRangeEff);

            //==============For Add Att Dur Eff====================
            float EffDur = EffectDur;
            EffectDur = EffDur * (1 + CharaData.AddAttXProjeDur);
        }

        ZoneEffObj = CallPoolObject(ObjTag + "ZoneEffect");
    }

    private void ScrMan()
    {
        if (!StartDelayCount)
        {
            StartDelCount += Time.deltaTime;

            if (StartDelCount >= StartEffDelay)
            {
                if (EffDemo != null)
                    EffDemo.SetActive(false);

                ZoneEff = true;

                StartDelCount = 0;

                ShowDemo = false;
                StartScanSystem();
                ObjectIsOn = true;
                StartDelayCount = true;
            }
        }

        if (ShowDemo)
        {
            EffDemo.SetActive(true);
            float Scale = StartDelCount / StartEffDelay;
             DemoImg.color = new Color(1, 1, 1, Scale);
        }
        else
        {
            if (EffDemo != null)
                EffDemo.SetActive(false);
        }

        if (ExploEffDet != null)
        {
            ExploEffDet.StartAttacking(EffectVal, ObjLvl, CharaData, this.gameObject, this.gameObject);
        }

        if (ZoneEff)
        {
            if(effectTimetype == EffectTimetype.Timeeff || effectTimetype == EffectTimetype.InfinityEff)
            {
                if(effectTimetype == EffectTimetype.Timeeff)
                {
                    EffectDurCount += Time.deltaTime;
                    if (EffectDurCount >= EffectDur)
                    {
                        if (InZoneObjs.Count > 0)
                        {
                            for (int i = 0; i < InZoneObjs.Count; i++)
                                CloseEff(InZoneObjs[i]);
                        }
                        EffectDurCount = 0;
                        ZoneEff = false;
                        StartEff = false;
                        DestroyObj();
                    }
                }
            }
            else
            {
                if(InZoneObjs.Count > 0)
                {
                    if (charaType == CharaType.PlayerXNPCSXGadgets)
                        if (EffMC != null)
                            EffMC.TargetHit(attType);

                    for (int i = 0; i < InZoneObjs.Count; i++)
                        PlayerManager.instance.StartEff(effectDet, EffectVal, InZoneObjs[i], this.gameObject, InZoneObjs[i].transform.position,
                            EffPlayer, EffPlayer, EffMC, SpeAttAddVal);
                }
                ZoneEff = false;
            }
        }

        if(!ZoneEff && StartDelayCount)
            DestroyObj();
    }

    private void Update()
    {
        if(StartEff)
            ScrMan();
    }

    bool ObjectIsOn;
    private void DestroyObj()
    {
        ObjectIsOn = false;
        if(EndEff != null)
        {
            CallPoolObject(ObjTag + "EndEff");
        }
        if(ZoneEffObj != null)
            PlayerManager.instance.DisableObject(ZoneEffObj, false);

        if (IsHitMultObjTag)
            attData.RemoveMultTarObj(this.gameObject);
        InZoneObjs.Clear();
        StartDelayCount = false; 
        StartEff = false;
        PlayerManager.instance.DisableObject(this.gameObject, false);
    }

    private void CloseEff(GameObject Obj)
    {
        PlayerManager.instance.CloseEff(Obj, effectDet);

        ObjectData ObjData = PlayerManager.instance.GetPoolObjectInGameData(Obj);

        for (int EffNum = 0; EffNum < effectDet.GetData().EffDet.Length; EffNum++)
        {
            if (effectDet.GetData().EffDet[EffNum].EffType == EffectSystem.CloseGhostEff)
            {
                InGameEffObjSys InGameObj = ObjData.EffData;
                if (InGameObj != null)
                    InGameObj.DisableGrassEff(false);
            }
        }
    }

    private PlayerManager.ObjectData GetObjData(GameObject Obj)
    {
       return PlayerManager.instance.GetPoolObjectInGameData(Obj);
    }

private readonly HashSet<GameObject> inZoneSet = new HashSet<GameObject>();
    private void OnTriggerEnter2D(Collider2D hit)
    {
        if (ZoneEff && effectTimetype != EffectTimetype.OneTimeEff && ObjectIsOn)
        {
            GameObject Obj = hit.gameObject;

            bool CantPlaAdd = IsHitMultObjTag && BigRangeSys(hit.gameObject);
      //      if(IsHitMultObjTag && !BigRangeSys(hit.gameObject) || !IsHitMultObjTag) 
       //         if (InZoneObjs.Count > 0)
       //             for (int i = 0; i < InZoneObjs.Count; i++)
          //              if (InZoneObjs[i] == Obj)
          //              {
           //                 CantPlaAdd = true;
            //                break;
            //            }

          //  if (!CantPlaAdd)
           // {
            //    CheckAddObj(hit.gameObject);
           // }

             if(!CantPlaAdd && inZoneSet.Contains(Obj) ) return;
             CheckAddObj(hit.gameObject);             
        }
    }

    private void CheckAddObj(GameObject hit)
    {
        List<GameObject> Players = PlayerManager.instance.GetPlayersInGame();
        List<GameObject> Enemies = PlayerManager.instance.GetEnemiesInGame();
        if (IsPlayerEff && Players.Contains(hit) )
        {
             AddObj(hit.gameObject, true);
        }
        if (IsEnemyEff && Enemies.Contains(hit) )
        {
             AddObj(hit.gameObject, false);
        }
    }

    private bool BigRangeSys(GameObject HitEne)
    {
        return attData.CheckIsHitTarg(HitObjTag, HitEne);
    }

    private void AddObj(GameObject Obj, bool IsPlayerObj)
    {
        if (IsReturnToCheckPoint)
            if (IsPlayerObj)
                PlayerManager.instance.CheckPointsDam(Obj);

        InZoneObjs.Add(Obj);
        inZoneSet.Add(Obj);
        CallEffect(Obj);
        return;
    }

    private void OnTriggerExit2D(Collider2D hit)
    {
        if (ZoneEff && effectTimetype != EffectTimetype.OneTimeEff && ObjectIsOn)
        {
            if (InZoneObjs.Count > 0)
            {
                  if (IsHitMultObjTag && !attData.RemoveMultTar(this.gameObject, hit.gameObject) || !IsHitMultObjTag)
                 {
                        if (InZoneObjs.Contains(hit.gameObject) )
                        {
                            ObjectData ObjData = GetObjData(hit.gameObject);
                            if (ObjData != null)
                            {
                                CloseEff(hit.gameObject);
                                ObjData.ObjSprite.color = Color.white;
                                inZoneSet.Remove(hit.gameObject);
                                InZoneObjs.Remove(hit.gameObject);
                            }
                            return;
                        }
                  }
            }
        }
    }

    //==========================Zone Effects System===========================

    private void CallEffect(GameObject Target)
    {
        ObjectData ObjData = GetObjData(Target);
        if (charaType == CharaType.PlayerXNPCSXGadgets)
        {
            if (EffMC != null)
                EffMC.TargetHit(attType);
            if (ObjData.EneHp != null)
                ObjData.EneHp.AttCloseGhostMode();
        }
        else if (charaType == CharaType.Enemy)
            if (ObjData.Hp != null)
                ObjData.Hp.AttCloseGhostMode();

        PlayerManager.instance.StartEff(effectDet, EffectVal, this.gameObject, Target, Target.transform.position,EffPlayer, EffPlayer, EffMC, SpeAttAddVal);
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
    }
}
