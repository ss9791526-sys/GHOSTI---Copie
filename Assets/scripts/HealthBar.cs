using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.UI;
using static InGameItemsDataMan;
using static PlayerManager;

public class HealthBar : MonoBehaviour
{
    private Animator anim;
    ObjectType ObjType;
    private GameObject MainObject;
    [SerializeField] private bool ShowHp, ShowLvl;
    [SerializeField] bool IsInGameSlider;

    [Header("Hp Section ")]
    [SerializeField] GameObject HpSecHold;
    [SerializeField] Slider slider, BackSlider;
    [SerializeField] Gradient TakeDamGra, AddHpGra;
    [SerializeField] Image fill, BackFill;
    [SerializeField] private TextMeshProUGUI HpText, LvlText;
    public int CurrHp, MaxHp;
    public int Lvl;

    private bool SliderEff;
    [SerializeField] private float SliderTime = 1f;
    public float SliderTimeCount, SliderVal;
    public Slider EffSlider;

    [Header("Freezing Eff Slider")]
    [SerializeField] GameObject FreezeSecHold;
    [SerializeField] private Slider FreezeSlider;
    [SerializeField] private Gradient Freezegradient;
    [SerializeField] private Image Freezefill;
    public float FreezeVal;

    [Header("Shield Eff")]
    [SerializeField] GameObject ShieldSecHold;
    [SerializeField] Slider Shieldslider;
    [SerializeField] Slider ShieldBackSlider;
    [SerializeField] TextMeshProUGUI SliderValText;

    private bool ShieldSliderEff;
    [SerializeField] private float ShieldSliderTime = 1f;
    public float ShieldSliderTimeCount, ShieldSliderVal;
    public Slider ShieldEffSlider;

    [Header("In Game Effect Section")]
    [SerializeField] GameObject GameEffSecHold;
    [SerializeField] InGameItemsDataMan InGameEffDataMan;
    [SerializeField] private Image[] EffImgs;

    // For Eff Type One Time VFX
    public EffTypeData[] EffTypeDatas;
    public List<EffTypeData> EffTypes = new List<EffTypeData>();

    //For Effect Colors and VFX
    public List<EffDataColXVFX> EffColXVFX = new List<EffDataColXVFX>();

    public List<EffectData> effData = new List<EffectData>();

    //Ghost Mode Effect
    bool IsOnGhostMode;

    //For Close Ghost Eff System
    bool IsCloseGhostEff;

    //For Feeze Mov Sys Type
    bool IsFreezeMov, CallFreezeMov;

    //For Transform Eff
    bool IsTransform;

    [Header("Ammo Sys Only Player Section")]
    [SerializeField] private bool AmmoSystem;
    [SerializeField] private Image[] AmmoImg, BackGAmmoImg;
    [SerializeField] private Slider AmmoSlider;
    [SerializeField] private Gradient AmmoFullCol, AmmoEmptyCol;

    public float AddAmmoMul;
    public int MaxAmmo, AmmoNum;

    [System.Serializable]
    public class EffectData
    {
        public string EffectObjKey, EffHoldKey;
        public GameObject CloseEffObj;
        public GameObject EffVFX;
        public EffType effectType;
        public EffectSystem EffSys;
        public float EffVal;
        public float EffMul;
        public bool IsNotShowEff, IsCollEff;
        public Color EffCol;
        public PlayerData CharaData;
        public EffRateType ValType;

        //Dest Obj EffData Sec
        public bool IsDestObjEff;
        public string DestObjEffData;

        public bool IsTakeDamWithPerEff;

        //For Close Att Ghost Eff System
        public bool CanCloseGhpstEffInAtt;
        public bool IsOneEffValEff, IsAddValEffType;

        public bool IsCantGetEff, IsPauseEffSys;
        public bool IsPauseEff;

        public bool IsCloseEffSys;

        [Header("For Dam Eff Type ONLY")]
        public float SpeAttVal;
        public PlayerAttack PlaAttMC;
        public string ZoneEffTagKey;
        public EnemuAttData.AttackSys AttType;

        [Header("For Mov To Pos eff")]
        public ReachMovToPosData MovData;

        //For Time Eff
        public float TimeCount, EffTime;

        //Eff Rate SECTION
        public float RateCount, EffRate;

        //For In Zone Effect
        public EffectSystem effectSystem;
    }

    public enum EffectType
    {
        EffPerTime, InZoneEff
    }

    [System.Serializable]
    public class EffDataColXVFX
    {
        public GameObject EffObjKey;
        public bool IsCollEff;
        public Color EffCol;
        public GameObject Effect;
    }

    public class ObjScaleData
    {
        public GameObject ObjData;
        public BoxCollider2D BoxCol;
    }
    public List<ObjScaleData> EffList = new List<ObjScaleData>();

    public void Initialize()
    {
        if(anim == null)
            anim = GetComponent<Animator>();

        FreezeSlider.maxValue = 100;

        for (int i = 0; i < EffImgs.Length; i++)
            EffImgs[i].gameObject.SetActive(false);

        Shieldslider.gameObject.SetActive(false);
        ShieldBackSlider.gameObject.SetActive(false);

        EffTypeDatas = InGameEffDataMan.effTypeData;

        AddPoolObject("AddHpEff", InGameEffDataMan.AddHpEff.gameObject);
        AddPoolObject("AddFreezeEff", InGameEffDataMan.AddFreezeEff.gameObject);
        AddPoolObject("FreezeMovEff", InGameEffDataMan.FreezeMovEff.gameObject);
        AddPoolObject("AddWrldEff", InGameEffDataMan.AddWrldLvlEff.gameObject);

        GameEffSecHold.gameObject.SetActive(false);
        ObjectDest();
    }

    GameObject Object;
    public void SetBarObj(GameObject HpObject)
    {
        Object = HpObject;
    }

    public void ObjectDest() // To Restart All InGameEff
    {
        GameEffSecHold.gameObject.SetActive(false);
        ShieldSecHold.SetActive(false);
        FreezeSecHold.SetActive(false);

        if(EffImgs.Length > 0)
        {
            foreach (Image Img in EffImgs)
            {
                Img.sprite = null;
                Img.gameObject.SetActive(false);
            }
        }

        if(EffTypes.Count > 0)
            foreach (EffTypeData Data in EffTypes)
                if(Data.Effect != null)
                    DisableObj(Data.Effect.gameObject);
        EffTypes.Clear();

        if(EffColXVFX.Count > 0)
            foreach (EffDataColXVFX Data in EffColXVFX)
                if(Data.Effect != null)
                    DisableObj(Data.Effect.gameObject);
        EffColXVFX.Clear();
        LevelCounter.instance.EnemyDead(this);
        effData.Clear();
    }


    private void AddPoolObject(string Tag, GameObject Obj)
    {
        PlayerManager.instance.AddPoolObject(Tag, Obj, 30, true);

        ObjScaleData Data = new ObjScaleData();
        Data.ObjData = Obj;
        Data.BoxCol = Obj.GetComponent<BoxCollider2D>();
        EffList.Add(Data);
    }

    private GameObject CallPoolObject(string Tag, Vector2 Pos)
    {
        GameObject PoolObj = PlayerManager.instance.CallPoolObject(Tag, Pos, Quaternion.identity);
        if(PoolObj != null)
            EffectScalingSystem(PoolObj);

        return PoolObj;
    }

    private ObjectData GetData()
    {
        return PlayerManager.instance.GetPoolObjectInGameData(Object);
    }

    private void DisableObj(GameObject Obj)
    {
        if(Obj != null)
            PlayerManager.instance.DisableObject(Obj, false);
    }

    private bool NoData;
    private void Update()
    {
        ScrMan();

        if (effData.Count > 0)
            EffManager();
        else
        {
            GameEffSecHold.SetActive(false);
            if (NoData)
            {
                for (int i = 0; i < EffImgs.Length; i++)
                    EffImgs[i].gameObject.SetActive(false);

                GetData().ObjSprite.color = Color.white;
                NoData = false;
            }
        }

        if (IsInGameSlider)
        {
             LvlText.gameObject.transform.localRotation = MainObject.transform.localRotation;
             HpText.gameObject.transform.localRotation = MainObject.transform.localRotation;
        }
    }

    public void SetLevel(int Level)
    {
        Lvl = Level;
        ShowLvl = true;
        LvlText.text = Lvl.ToString();
    }


    public enum ObjectType
    {
        Player,
        Enemy, GadgetXNPC
    }

    public void SetMaxHealth(int health, GameObject Mainobject, ObjectType objType)
    {
        slider.maxValue = health;
        BackSlider.maxValue = health;
        MainObject = Mainobject;
        ObjType = objType;
        MaxHp = health;
        fill.color = Color.white;
        if(CurrHp <= 0)
        {
            slider.value = health;
            CurrHp = health;
        }
    }

    public void SetHealth(int health)
    {
        SliderTimeCount = 0;
        SliderVal = health;

        if (health >= CurrHp)
        {
            if (EffSlider != slider)
            {
                EffSlider = slider;
                EffSlider.maxValue = MaxHp;
                EffSlider.value = slider.value;
                BackFill.color = AddHpGra.Evaluate(EffSlider.normalizedValue);
                SliderEff = true;
            }
           
            BackSlider.value = health;
        }
        else
        {
            if (EffSlider != BackSlider)
            {
                EffSlider = BackSlider;
                EffSlider.maxValue = MaxHp;
                EffSlider.value = BackSlider.value;
                BackFill.color = TakeDamGra.Evaluate(EffSlider.normalizedValue);
                SliderEff = true;
            }

            slider.value = health;
        }
        CurrHp = health;
    }

    private void HpBarCoolDownSys()
    {
        if (SliderEff)
        {
            SliderTimeCount += Time.deltaTime;
            if(SliderTimeCount >= SliderTime)
            {
                SliderTimeCount = SliderTime;

                if (EffSlider.value <= SliderVal)
                {
                    EffSlider.value += 50f;

                    if(EffSlider.value >= SliderVal)
                    {
                        EffSlider.value = SliderVal;
                        SliderTimeCount = 0;
                        EffSlider = null;
                        SliderEff = false;
                    }
                }
                else
                {
                    EffSlider.value -= 50f;

                    if (EffSlider.value <= SliderVal)
                    {
                        EffSlider.value = SliderVal;
                        SliderTimeCount = 0;
                        EffSlider = null;
                        SliderEff = false;
                    }
                }
            }
        }

        if (ShieldSliderEff)
        {
            ShieldSliderTimeCount += Time.deltaTime;
            if (ShieldSliderTimeCount >= SliderTime)
            {
                ShieldSliderTimeCount = SliderTime;

                ShieldBackSlider.value -= 50f;

                if(ShieldBackSlider.value <= 0)
                {
                    ShieldBackSlider.value = 0;
                    ShieldBackSlider.gameObject.SetActive(false);
                    Shieldslider.gameObject.SetActive(false);
                    SliderTimeCount = 0;
                    ShieldBackSlider = null;
                    ShieldSliderEff = false;
                    return;
                }

                if (ShieldBackSlider.value <= ShieldSliderVal)
                {
                    ShieldBackSlider.value = ShieldSliderVal;
                    SliderTimeCount = 0;
                    ShieldBackSlider = null;
                    ShieldSliderEff = false;
                }
            }
        }
    }


    public void ShowHpSlider()
    {
        if(anim != null)
            anim.SetTrigger("Show");
    }

    public void CloseHpSlider()
    {
        if (anim != null)
            anim.SetTrigger("Close");
        CurrHp = 0;
    }


    //-------------------Freeze System section-----------------

    public void SetFreezeVal(float freezeVal)
    {
        FreezeSlider.value = freezeVal;
        FreezeVal = freezeVal;
        Freezefill.color = Freezegradient.Evaluate(FreezeSlider.normalizedValue);
    }

    //==========================Add WrldLvl Eff==================


    public void AddWrldLvl()
    {
        if (ObjType == ObjectType.Enemy)
            GetData().EneHp.ResetWrldLvl();
        else
            GetData().Hp.ResetWrldLvl();

        CallPoolObject("AddWrldEff", MainObject.transform.position);
    }

    //---------------------Ammos System Section----------------------

    CharaInGameData data;
    public void SetMaxAmmo(int Maxammo, float AddAmmomul, CharaInGameData Data)
    {
        MaxAmmo = Maxammo;
        AddAmmoMul = AddAmmomul;
        data = Data;

        AmmoSlider.maxValue = MaxAmmo;

        if (!Data.attackInfodet.IsRepeatedAtt)
        {
            for (int i = 0; i < MaxAmmo; i++)
            {
                AmmoImg[i].gameObject.SetActive(true);
            }
            for (int Num = MaxAmmo; Num < BackGAmmoImg.Length; Num++)
            {
                AmmoImg[Num].gameObject.SetActive(false);
            }
        }
        else
            for (int Num = 0; Num < AmmoImg.Length; Num++) 
                AmmoImg[Num].gameObject.SetActive(false);


        if (!Data.attackInfodet.IsRepeatedAtt)
        {
            for (int i = 0; i < MaxAmmo; i++)
            {
                BackGAmmoImg[i].gameObject.SetActive(true);
            }
            for (int Num = MaxAmmo; Num < BackGAmmoImg.Length; Num++)
            {
                BackGAmmoImg[Num].gameObject.SetActive(false);
            }
        }
        else
            for (int Num = 0; Num < BackGAmmoImg.Length; Num++) 
                BackGAmmoImg[Num].gameObject.SetActive(false);

        AmmoSlider.value = MaxAmmo * AddAmmomul;
        AmmoSlider.maxValue = MaxAmmo * AddAmmomul;
        AmmoSystem = true;
    }


    bool IsAutoAtt;
    public float RealTimeCount, AmmoVal;
    private void AmmoMan()
    {
        if (!IsAutoAtt)
        {
            if(AmmoNum < MaxAmmo)
            {
                RealTimeCount += Time.deltaTime;
                AmmoVal += Time.deltaTime;
                AmmoSlider.value = AmmoVal;

                if (RealTimeCount >= AddAmmoMul)
                {
                    AmmoNum++;
                    RealTimeCount = 0;

                    if(!data.attackInfodet.IsRepeatedAtt)
                    {
                        for (int Num = AmmoNum; Num < MaxAmmo; Num++)
                           AmmoImg[Num].color = AmmoEmptyCol.Evaluate(1);
                        for (int i = 0; i < AmmoNum; i++)
                           AmmoImg[i].color = AmmoFullCol.Evaluate(1);
                    }
                }
            }
            else
            {
                AmmoNum = MaxAmmo;
                RealTimeCount = 0;
                AmmoSlider.value = MaxAmmo * AddAmmoMul;
                for (int i = 0; i < AmmoNum; i++)
                     AmmoImg[i].color = AmmoFullCol.Evaluate(1);
            }
        }
    }

    public void SetAmmo(int Ammo)
    {
        AmmoNum = Ammo;
        AmmoVal = Ammo * AddAmmoMul;

        if(!data.attackInfodet.IsRepeatedAtt)
        {
              for (int Num = AmmoNum; Num < MaxAmmo; Num++)
                   AmmoImg[Num].color = AmmoEmptyCol.Evaluate(1);
             for (int i = 0; i < AmmoNum; i++)
                   AmmoImg[i].color = AmmoFullCol.Evaluate(1);
        }
    }

    private void ScrMan()
    {
        HpBarCoolDownSys();
        if (AmmoSystem)
            AmmoMan();

        if (ShowHp)
        {
            HpText.gameObject.SetActive(true);
            HpText.text = CurrHp + " / " + MaxHp;
        }
        else
            HpText.gameObject.SetActive(false);

        if (ShowLvl)
            LvlText.text = Lvl.ToString();
        else
            LvlText.text = "";

        if (CurrHp >= MaxHp)
            CurrHp = MaxHp;

    }

    //==================Shield Effect=========================

    public void SetShieldVal(int ShieldVal, int ShieldMaxVal)
    {
        ShieldSliderEff = true;
        ShieldSliderTimeCount = 0;
        ShieldSliderVal = ShieldVal;
        Shieldslider.value = ShieldVal;
        Shieldslider.maxValue = ShieldMaxVal;
    }

    //==================In Game Effect System================

    public void AddEff(EffectData data)
    {
        if (!data.IsNotShowEff)
        {
            effData.Add(data);
            NoData = true;

            //Instantiate The VFX and Color
            bool EffAlready = false;
            if (EffColXVFX.Count > 0)
            {
                for (int i = 0; i < EffColXVFX.Count; i++)
                {
                    if (EffColXVFX[i].EffObjKey == data.CloseEffObj)
                    {
                        EffAlready = true;
                        break;
                    }
                }
            }
            if (!EffAlready)
            {
                EffDataColXVFX VFXData = new EffDataColXVFX();
                VFXData.IsCollEff = data.IsCollEff;
                VFXData.EffCol = data.EffCol;
                if(data.EffVFX != null)
                {
                    EffectScalingSystem(data.EffVFX.gameObject);
                    VFXData.Effect = data.EffVFX;
                }

                VFXData.EffObjKey = data.CloseEffObj;
                EffColXVFX.Add(VFXData);
            }
        }
    }

    public void IsAddHpEff()
    {
        PlayerManager.instance.CallPoolObject("AddHpEff", MainObject.transform.position, Quaternion.identity);
    }

    public void IsAddFreeEff()
    {
        PlayerManager.instance.CallPoolObject("AddFreezeEff", MainObject.transform.position, Quaternion.identity);
    }

    public void RemoveEff(GameObject ObjKey)
    {
        List<EffectData> List = new List<EffectData>();
        List<EffectData> Datas = effData;
        if(Datas.Count > 0)
        {
            foreach (EffectData Data in Datas)
                if (Data.CloseEffObj == ObjKey)
                    List.Add(Data);

            foreach (EffectData Data in List)
                CloseEff(Data.EffectObjKey);
        }
    }

    public void CloseEff(string EffObjName)
    {
        EffectVFXSys();

        List<EffectData> List = new List<EffectData>();

        for (int i = 0; i < effData.Count; i++) 
            if (effData[i].EffectObjKey == EffObjName)
                List.Add(effData[i]);

        if (List.Count > 0)
            for(int i = 0; i < List.Count; i++)
                effData.Remove(List[i]);

        //Searching If There Is An Effect For Each Type To Destroy The One Time Eff Per Type
        if(EffTypeDatas.Length > 0)
        {
            for (int i = 0; i < EffTypeDatas.Length; i++)
            {
                EffectSystem EffType = EffTypeDatas[i].EffType;

                //Deleting The Effect Type VFX 
                bool EffAlready = false;

                for (int Num = 0; Num < effData.Count; Num++)
                {
                    if (effData[Num].EffSys == EffType)
                    {
                        EffAlready = true;
                        break;
                    }
                }

                //If No Effect Type has been founded, The Effect Type Will be Destroyed
                if (!EffAlready)
                {
                    for (int Num1 = 0; Num1 < EffTypes.Count; Num1++)
                    {
                        if (EffType == EffTypes[Num1].EffType)
                        {
                            if (EffTypes[Num1].Effect != null)
                                PlayerManager.instance.DisableObject(EffTypes[Num1].Effect.gameObject, false);

                            EffTypes.Remove(EffTypes[Num1]);
                            break;
                        }
                    }

                    if (EffType == EffectSystem.GhostEffType)
                        IsOnGhostMode = false;
                    if (EffType == EffectSystem.CloseGhostEff)
                        IsCloseGhostEff = false;
                    if (EffType == EffectSystem.ShieldType)
                    {
                        Shieldslider.gameObject.SetActive(false);
                        ShieldBackSlider.gameObject.SetActive(false);
                    }
                }
            }
        }
    }

    private void EffectVFXSys()
    {
        //Removing InGameEff VFX System
        for(int i = 0; i < effData.Count; i++)
        {
            bool DestEff = true;
            for(int Num = 0; Num < effData.Count; Num++)
            {
                if (effData[i] != effData[Num])
                {
                    if (effData[Num].CloseEffObj == effData[i].CloseEffObj)
                    {
                        DestEff = false;
                        break;
                    }
                }
            }

            if (DestEff)
            {
                for(int Eff = 0; Eff < EffColXVFX.Count; Eff++)
                {
                    if (EffColXVFX[Eff].EffObjKey == effData[i].CloseEffObj)
                    {
                        if (EffColXVFX[Eff].Effect != null)
                            PlayerManager.instance.DisableObject(EffColXVFX[Eff].Effect.gameObject, false);
                        EffColXVFX.RemoveAt(Eff);
                        break;
                    }
                }
            }
        }

        //Removing EffSFX if There Is Effect with CloseEffSys
        List<EffDataColXVFX> List = new List<EffDataColXVFX>();

        foreach(EffDataColXVFX VFXData in EffColXVFX)
        {
            foreach (EffectData Data in effData)
            {
                bool CanDest = true;
                if (Data.CloseEffObj == VFXData.EffObjKey)
                {
                    CanDest = false;
                    break;
                }
                if (CanDest)
                {
                    if (VFXData.Effect != null)
                        PlayerManager.instance.DisableObject(VFXData.Effect.gameObject, false);
                    List.Add(VFXData);
                }
            }
        }

        foreach (EffDataColXVFX Data in List)
            EffColXVFX.Remove(Data);
    }

    public void CallEffect(EffectSystem effType, bool CloseGhostEff = false, bool isFreezeMov = false, bool IsTrans = false)
    {
        if(effType == EffectSystem.AddHp)
        {
            CallPoolObject("AddHpEff", MainObject.transform.position);
        }
        else  if (effType == EffectSystem.FreezeType)
        {
            CallPoolObject("AddFreezeEff", MainObject.transform.position);
        }
        else if (effType == EffectSystem.CloseGhostEff)
            IsOnGhostMode = CloseGhostEff;
        else if (effType == EffectSystem.FreezeMovType)
        {
            IsFreezeMov = isFreezeMov;
        }
    }

    private void EffManager()
    {
        foreach (EffectData effect in effData)
        {
            bool EffAlready = false;
            if (EffTypes.Count > 0)
            {
                for (int i = 0; i < EffTypes.Count; i++)
                {
                    if (effect.EffSys == EffTypes[i].EffType)
                    {
                        EffAlready = true;
                        EffectSystem effectType = effect.EffSys;

                        if (effectType == EffectSystem.GhostEffType)
                            IsOnGhostMode = true;
                        if (effectType == EffectSystem.CloseGhostEff)
                            IsCloseGhostEff = true;
                        break;
                    }
                }
            }

            if (!EffAlready)
            {
                EffTypeData NewData = new EffTypeData();
                NewData.EffType = effect.EffSys;
              //  NewData.IsShow
                EffTypes.Add(NewData);
                return;
            }
        }
        if (EffTypes.Count > 0)
        {
            for (int i = 0; i < EffTypes.Count; i++)
            {
                GameEffSecHold.gameObject.SetActive(true);

                EffImgs[i].gameObject.SetActive(true);
                for (int Num = 0; Num < EffTypeDatas.Length; Num++)
                {
                    if (EffTypes[i].EffType == EffTypeDatas[Num].EffType)
                    {
                        if (EffTypeDatas[Num].Effect != null)
                        {
                            if (EffTypes[i].Effect == null)
                            {
                                GameObject Eff = CallPoolObject("HealthBarEff" + EffTypeDatas[Num].EffType.ToString(), MainObject.transform.position);
                                Eff.transform.parent = MainObject.transform;
                                EffTypes[i].Effect = PlayerManager.instance.GetPoolObjectInGameData(Eff).VFXData;
                            }
                        }
                        if (EffTypeDatas[Num].EffImg != null)
                            EffImgs[i].sprite = EffTypeDatas[Num].EffImg;
                    }
                }
            }
            for (int i = EffTypes.Count; i < EffImgs.Length; i++)
                EffImgs[i].gameObject.SetActive(false);
        }
        else
        {
            for (int i = 0; i < EffImgs.Length; i++)
                EffImgs[i].gameObject.SetActive(false);
        }

        Color EffCol = Color.white;
        for (int i = EffColXVFX.Count - 1; i >= 0; i--)
        {
            if (EffColXVFX[i].IsCollEff)
            {
                EffCol = EffColXVFX[i].EffCol;
                break;
            }
        }

        if (!IsCloseGhostEff)
        {
            if (IsOnGhostMode)
            {
                Color NewCol = Color.white;
                if (ObjType == ObjectType.Enemy)
                {
                    NewCol = new Color(EffCol.r, EffCol.g, EffCol.b, 0f);
                    GetData().EneHp.IsOnGhostMode(true);
                }
                else
                {
                    NewCol = new Color(EffCol.r, EffCol.g, EffCol.b, 0.4f);
                    GetData().Hp.IsOnGhostMode(true);
                }
                GetData().ObjSprite.color = NewCol;
            }
            else
            {
                if (ObjType == ObjectType.Enemy)
                    GetData().EneHp.IsOnGhostMode(false);
                else
                    GetData().Hp.IsOnGhostMode(false);

                Color NewCol = new Color(EffCol.r, EffCol.g, EffCol.b, 1f);
                GetData().ObjSprite.color = NewCol;
            }
        }
        else
        {
            Color NewCol = new Color(EffCol.r, EffCol.g, EffCol.b, 1f);
            GetData().ObjSprite.color = NewCol;
        }

        //For Freeze Mov For 3Sec Eff
        if (IsFreezeMov)
        {
            if (!CallFreezeMov)
            {
                GameObject EffObj = PlayerManager.instance.CallPoolObject("FreezeMovEff", MainObject.transform.position, Quaternion.identity);
                EffectData Data = new EffectData();
                Data.EffCol = Color.white;
                Data.EffSys = EffectSystem.FreezeMovType;
                Data.EffVFX = EffObj;
                AddEff(Data);
                CallFreezeMov = true;
            }
        }
        else
        {
            if (CallFreezeMov)
            {
                CloseEff("HealthBar FreezeMov");
                CallFreezeMov = false;
            }
        }
    }

    private void EffectScalingSystem(GameObject Effect)
    {
        BoxCollider2D EffBoxCol = PlayerManager.instance.GetPoolObjectInGameData(Effect).BoxCol;
        Vector2 Size = new Vector2(EffBoxCol.size.x, EffBoxCol.size.y);

        Vector2 Size2 = Vector2.zero;
        if(GetData().BoxCol != null)
            Size2 = new Vector2(GetData().BoxCol.size.x, GetData().BoxCol.size.y);
        else if(GetData().CirCol != null)
            Size2 = new Vector2(GetData().CirCol.radius, GetData().CirCol.radius);

       Vector2 EffSize = new Vector2(Size2.x / Size.x, Size2.y / Size.y);

        Effect.transform.localScale = EffSize;
        if(Effect.transform.childCount > 0)
            for (int i = 0; i < Effect.transform.childCount; i++)
                Effect.transform.GetChild(i).localScale = EffSize;
    }
}
