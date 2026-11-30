using UnityEngine;
using Cinemachine;
using UnityEngine.UI;

public class LvlCamManager : MonoBehaviour
{
    [SerializeField] CinemachineVirtualCamera VCam;
    [SerializeField] Animator CamAnim;  // To Set The Cam Animator For Shake Or Slow Mot Cam Eff
    [SerializeField] SpriteRenderer[] LvlBackGImgs, LvlObjectsImgs;

    GameObject MainCam;
    public GameObject FollChara, FollObj;
  
    public float VCamSize;

    private bool ZoomEff;
    public float ZoomVal;

    //Cam Data
    bool CantZoomEff;
    public float NorCamVal, OnAttCamVal;

    //=============Shaking Camera System===============

    public float ShakeDel = 1, ShakeVal;
    public Transform ShakeObj;
    public Vector2 ShakeObjPos;
    ShakeData shakeData;
    bool CanShake;
    [System.Serializable]
    public class ShakeData
    {
        public bool CanShake;
        [Range(0f, 10f)]
        public float ShakeVal;
    }
    bool IsDamShake;

    //For Slow Hp Cam Shake Effect
    bool SlowHpShake;
    float HpPor;

    public static LvlCamManager instance;

    private void Awake()
    {
        instance = this;
        VCamColl = VCam.GetComponent<CinemachineConfiner>();
        MainCam = GameObject.FindGameObjectWithTag("MainCamera");
    }

    private void Update()
    {
        if(FollObj != null && FollChara != null)
        {
            FollObj.transform.position = FollChara.transform.position;
        }

        if(VCam != null && FollChara != null)
        {
            VCam.m_Lens.OrthographicSize = VCamSize;
            VCam.m_Follow = FollObj.transform;
            VCam.transform.position = FollChara.transform.position;
        }

        if (!CantZoomEff)
        {
            if (ZoomEff)
            {
                if (VCamSize <= ZoomVal)
                {
                    VCamSize += Time.deltaTime * 10;
                    if (VCamSize >= ZoomVal)
                    {
                        VCamSize = ZoomVal;
                        ZoomEff = false;
                    }
                }
                else
                {
                    VCamSize -= Time.deltaTime * 10;
                    if (VCamSize <= ZoomVal)
                    {
                        VCamSize = ZoomVal;
                        ZoomEff = false;
                    }
                }
            }
        }
       

        //Shake Section

        ShakeMan();

        if (!IsDamShake && SlowHpShake)
        {
            CamAnim.speed = HpPor;
        }
        else
        {
            if (!IsDamShake)
            {
                CamAnim.speed = 1;
            }
        }
      
    }

   public void SetLvlData(LevelData LevData)
   {
      for(int i = 0; i < LvlBackGImgs.Length; i++)
         LvlBackGImgs[i].sprite = LevData.LvlBackGImg;

      for(int i = 0; i < LvlObjectsImgs.Length; i++)
         LvlObjectsImgs[i].sprite = LevData.LvlObjectsImg;
   }

    CinemachineConfiner VCamColl;
    public void SetCamColl(Collider2D CamColl)
    {   
        VCamColl.m_BoundingShape2D = CamColl;
    }

    public void InitializeScr(GameObject follPlayer)
    {
        FollChara = follPlayer;
        CamSetFollChara(follPlayer);
    }

    public void SetCamData(float norCamVal, float onAttCamVal)
    {
        NorCamVal = norCamVal;
        OnAttCamVal = onAttCamVal;
    }

    public void CamBackToNor()
    {
        NorCamValSys();
        CantZoomEff = false;
        LevelCounter.instance.SlowMotEff(false);
    }

    public void SlowMotCamEff()
    {
        if (VCamSize >= ZoomVal / 1.5)
            VCamSize -= Time.unscaledDeltaTime / 2;
        else
            VCamSize = ZoomVal / 2;

        LevelCounter.instance.SlowMotEff(true);
        CantZoomEff = true;
    }


    public void SlowHpCamShake(bool IsShake, float Por = 0)
    {
        if (IsShake)
        {
            SlowHpShake = true;
            CamAnim.SetTrigger("SlowHp Shake");
        }
        else
        {
            SlowHpShake = false;
            CamAnim.SetTrigger("BackToIdle");
        }
        HpPor = 1 + Por;
        PauseLvlMan.instance.IsLowHp(IsShake, Por);
    }

    public void OnAttCam()
    {
        ZoomVal = OnAttCamVal;
        ZoomEff = true;
    }

    public void NorCamValSys()
    {

        ZoomVal = NorCamVal;
        ZoomEff = true;
    }

    public void CamSetFollChara(GameObject follChara)            // Called From Dialogue Manager For Character Dai Switch
    {
        if(FollObj == null)
        {
            FollObj = Instantiate(new GameObject("Follow Cam Obj"), transform.position, Quaternion.identity);
            FollObj.AddComponent<BoxCollider2D>();
            FollObj.AddComponent<Rigidbody2D>();
            FollObj.GetComponent<Rigidbody2D>().freezeRotation = true;
            FollObj.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePosition;
            FollObj.GetComponent<BoxCollider2D>().isTrigger = true;
            FollObj.tag = "Follow Cam";
            FollObj.transform.parent = this.transform;
        }
        FollChara = follChara;
    }


    public void CamZoomEff(float Zoomval)
    {
        ZoomVal = Zoomval;
        ZoomEff = true;
        CantZoomEff = false;
    }

    //================================Dam Shake Cam Effect=================


    //Make ShakeDel == 1 instead of The ShaveVal
    public void ShakeCamEffect(ShakeData _shakeData, Transform EffObj)
    {
        if (_shakeData.CanShake)
        {
            if (_shakeData.ShakeVal >= ShakeDel)
            {
                IsDamShake = true;
                shakeData = _shakeData;

                ShakeDel = _shakeData.ShakeVal;
                ShakeObj = EffObj;
                ShakeObjPos = ShakeObj.position;
                CanShake = true;
                int ShakeNum = (int)Random.Range(0, 5);
                CamAnim.SetTrigger("Shake" + ShakeNum);
            }

        }
    }

    private void ShakeMan()
    {
        if (ShakeObj != null)
            ShakeObjPos = ShakeObj.position;
        if (CanShake)
        {
            ShakeDel -= Time.deltaTime;
            float MaxDis = 30;
            float Dis = Vector2.Distance(ShakeObjPos, MainCam.transform.position);

            if (Dis < MaxDis)
            {
                ShakeVal = shakeData.ShakeVal - ((Dis / MaxDis) * shakeData.ShakeVal);
                CamAnim.speed = ShakeVal;
            }
            else
                ShakeDel = 0;

            if (ShakeDel <= 0)
            {
                CamAnim.SetTrigger("BackToIdle");
                IsDamShake = false;

                if(SlowHpShake)
                    CamAnim.SetTrigger("SlowHp Shake");

                ShakeDel = 0;
                shakeData = null;
                ShakeObj = null;
                ShakeObjPos = Vector2.zero;
                CanShake = false;
            }
        }
    }

}
