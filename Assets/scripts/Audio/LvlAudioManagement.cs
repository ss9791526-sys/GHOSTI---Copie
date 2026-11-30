using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using static PlayerManager;
using static InGameItemsDataMan;

public class LvlAudioManagement : MonoBehaviour
{
    [System.Serializable]
    public class MultSFXClass
    {
        public SFXDetail[] SFXdetails;
        [System.Serializable]
        public class SFXDetail
        {
            public float SFXDelai;
            public AudioClip SFXClip;
        }
    }

    [SerializeField] private Sprite MuteSfxImg, PlaySFXImg;
    [SerializeField] private Sprite MuteMusicImg, PlayMusicImg;
    [SerializeField] private Button MuteSFXButt, MuteMusicButt;
    [SerializeField] InGameItemsDataMan WrldEffData;
    [SerializeField] private LayerMask PlayerLayer;
    [SerializeField] AudioMixerGroup MusicMix, SFXMix;

    [Header("Click SFX Data")]
    [SerializeField] private RuntimeAnimatorController ButtAnim;
    [SerializeField] private GameObject ButtEffObj;

    [Header("In Game SFX")]
    private InGameSFXData[] inGameSFX;

    public bool SFXmute, Musicmute, IsStopUnscTime;

    public GameObject MainCamera;
    public AudioSource CamAudSrc;
    private LvlCamManager CamMan;


    [Header("Slow Moton Section")]
    public float PitchMul = 1f, SlowMotDur = 1f;
    public bool SlowMot;
    public float SlowMotDurCal;


    [System.Serializable]
    public class SlowMotData
    {
        public bool IsSlowMotionAtt;
        public LayerMask ObstLayers;
        public SlowMotType slowMotType;

        [Space]
        public CircleCollider2D CirCol;
        public BoxCollider2D SlowBoxCol;
    }
    public enum SlowMotType
    {
        CircleType,
        BoxType
    }

    //For Music and Pause SFX
    public static LvlAudioManagement instance;
    PlayerManager PlaMan;
    void Awake()
    {
        CamMan = FindObjectOfType<LvlCamManager>();
        inGameSFX = WrldEffData.inGameSFX;
        PlaMan = FindObjectOfType<PlayerManager>();

        instance = this;
    }

    GameObject BackGMusic;
    AudioSource BackGAudSrc;

    private void Start()
    {
        MuteMusicButt.onClick.AddListener(MusicMute);
        MuteSFXButt.onClick.AddListener(SFXMute);

        MainCamera = GameObject.FindGameObjectWithTag("MainCamera");

        if (BackGObj == null)
        {
            BackGObj = new GameObject("BackG Music");
            BackGObj.transform.position = MainCamera.transform.position;
        }

        CamAudSrc = BackGObj.AddComponent<AudioSource>();

        MuteSFXButtImg = MuteSFXButt.GetComponent<Image>();
        MuteMusicButtImg = MuteMusicButt.GetComponent<Image>();

        Musicmute = PlayerPrefs.GetInt("MusicMute", 0) == 0 ? false : true;

        if (MuteSFXButt != null)
        {
            if (SFXmute)
                MuteSFXButtImg.sprite = MuteSfxImg;
            else
                MuteSFXButtImg.sprite = PlaySFXImg;

        }
        if (MuteMusicButt != null)
        {
            if (Musicmute)
                MuteMusicButtImg.sprite = MuteMusicImg;
            else
                MuteMusicButtImg.sprite = PlayMusicImg;

            CamAudSrc.mute = Musicmute;
        }
        AddPoolObject();

        BackGMusic = new GameObject("BackGMusicSFX");
        BackGAudSrc = BackGMusic.AddComponent<AudioSource>();
    }

    public AudioMixerGroup GetMixer(bool IsMusicXSFXMix)
    {
        AudioMixerGroup Mix = null;
        if(!IsMusicXSFXMix) Mix = MusicMix;
        else Mix = SFXMix;
        return Mix;
    }

    Image MuteSFXButtImg, MuteMusicButtImg;
    private void Update()
    {
        Musicmute = PlayerPrefs.GetInt("MusicMute", 0) == 0 ? false : true;

        if(MuteSFXButt != null)
        {
            if (SFXmute)
                MuteSFXButtImg.sprite = MuteSfxImg;
            else
                MuteSFXButtImg.sprite = PlaySFXImg;

        }
        if(MuteMusicButt != null)
        {
            if (Musicmute)
                MuteMusicButtImg.sprite = MuteMusicImg;
            else
                MuteMusicButtImg.sprite = PlayMusicImg;

            CamAudSrc.mute = Musicmute;
        }

        if (SlowMot)
        {

            FreezeRateTime = 0;
            StartFreezeEff = false;
            FreezeRate = 0;

            if (!IsStopUnscTime)
                SlowMotDurCal += Time.unscaledDeltaTime;
            CamMan.SlowMotCamEff();

            // To Add Values for
            if (SlowMotDurCal >= SlowMotDur)
            {
                SlowMotDurCal = SlowMotDur;
                Time.timeScale += (1 / SlowMotDur) * Time.unscaledDeltaTime;
                Time.timeScale = Mathf.Clamp(Time.timeScale, 0f, 1f);

                PitchMul += (1 / SlowMotDur) * Time.unscaledDeltaTime;
                PitchMul = Mathf.Clamp(Time.timeScale, 0f, 1f);
                if (PitchMul == 1 && SlowMot)
                {
                    CamMan.CamBackToNor();
                    SlowMotDurCal = 0;
                    SlowMot = false;
                }
            }
        }


        if (StartFreezeEff)
        {
            FreezeRateTime += Time.deltaTime;
            if (FreezeRateTime > 1)
            {
                StartFreezeEff = false;
                FreezeRateTime = 0;
                FreezeRate = 0;
            }
            else
            {
                if (FreezeRate > 4)
                {
                    StartSlowMot(1);
                    StartFreezeEff = false;
                    FreezeRateTime = 0;
                    FreezeRate = 0;
                }
            }
        }

        if (DoFreezeEff)
        {
            float FreeDur = 1;
            if(!IsStopUnscTime)
                FreezeVal += Time.unscaledDeltaTime;

            if (FreezeVal < FreeDur)
            {
                Time.timeScale = 0;
            }
            else
            {
                FreezeVal = FreeDur;
                Time.timeScale += Time.unscaledDeltaTime;
                Time.timeScale = Mathf.Clamp(Time.timeScale, 0f, 1f);
                if(Time.timeScale >= .9)
                {
                    Time.timeScale = 1;
                    FreezeVal = 0;
                    DoFreezeEff = false;
                }
            }
        }

        if(CamAudSrc != null)
            CamAudSrc.pitch = PitchMul;
    }

    public void DoSlowMotion(float SlowMotdur, GameObject SlowMotMC, SlowMotData Data = null)
    {
        GameObject MC = PlaMan.GetMC();

        bool DoSlowMot = false;

        if (Data == null)
        {
            //Slow Effect Start Only If The Target Is The MC
            if (SlowMotMC == MC)
            {
                DoSlowMot = true;
            }
        }
        else
        {
            bool InRange = false;

            if (Data.IsSlowMotionAtt)
            {
                if (Data.CirCol != null)
                {
                    if (Data.slowMotType == SlowMotType.CircleType)
                    {
                        RaycastHit2D[] CircleHit = Physics2D.CircleCastAll(Data.CirCol.bounds.center, Data.CirCol.radius, Vector2.right, 1,
                            PlayerLayer);

                        if (CircleHit.Length > 0)
                        {
                            for (int i = 0; i < CircleHit.Length; i++)
                                if (CircleHit[i].collider.gameObject == MC.gameObject)
                                    InRange = true;
                        }
                    }
                    else if (Data.slowMotType == SlowMotType.BoxType)
                    {
                        RaycastHit2D[] BoxHit = Physics2D.BoxCastAll(Data.SlowBoxCol.bounds.center, Data.SlowBoxCol.size, 0, Vector2.right, 1,
                            PlayerLayer);

                        if (BoxHit.Length > 0) 
                            for (int i = 0; i < BoxHit.Length; i++)
                                if (BoxHit[i].collider.gameObject == MC.gameObject)
                                    InRange = true;
                    }
                }

                //For Obstacle Det Section
                if (InRange)
                {
                    if (SlowMotMC != MC)
                    {
                        Vector2 Dir = SlowMotMC.transform.position - MC.transform.position;
                        float Dis = Vector2.Distance(MC.transform.position, SlowMotMC.transform.position);
                        RaycastHit2D ObsLine = Physics2D.Raycast(MC.transform.position, Dir, Dis, Data.ObstLayers);
                        if (ObsLine.collider == null)
                            DoSlowMot = true;
                    }
                    else
                        DoSlowMot = true;
                }
            }
        }

        if (DoSlowMot)
        {
            StartSlowMot(SlowMotdur);
        }
    }

    private void StartSlowMot(float SlowMotdur)
    {
        Time.timeScale = .05f;
        Time.fixedDeltaTime = Time.timeScale * .02f;
        PitchMul = .05f;
        SlowMotDur = SlowMotdur;
        SlowMot = true;

        StartFreezeEff = false;
        FreezeRateTime = 0;
        FreezeRate = 0;
    }


    private void MusicMute()
    {
        if (Musicmute)
        {
            Musicmute = false;
            PlayerPrefs.SetInt("MusicMute", 0);
        }
        else
        {
            Musicmute = true;
            PlayerPrefs.SetInt("MusicMute", 1);
        }
        CamAudSrc.mute = Musicmute;
    }

    private void SFXMute()
    {
        if (SFXmute)
        {
            SFXmute = false;
            PlayerPrefs.SetInt("SFXMute", 0);
        }
        else
        {
            SFXmute = true;
            PlayerPrefs.SetInt("SFXMute", 1);
        }
    }


    //================Freeze Time Effect System=========

    public bool DoFreezeEff, StartFreezeEff;
    int FreezeRate;
    public float FreezeVal, FreezeRateTime;

    public void FreezeTimeEff(bool IsBossEne)
    {
        if (IsBossEne)
        {
            StartSlowMot(1);
        }
        else
        {
            FreezeRateTime = 0;
            StartFreezeEff = true;
            FreezeRate++;
        }
    }

    //==============Stop Unscaled Time==============

    public void StopUnscTime(bool StopTime)
    {
        IsStopUnscTime = StopTime;
    }

    //----------------In Game SFX -----------------------


    public void JumpSFX(Vector3 Pos)
    {
        float rate = 0;
        PlayInGameSFX(InGameSFXType.Jump, Pos, ref rate, 0);
    }
    public void FallSFX(Vector3 Pos)
    {
        float rate = 0;
        PlayInGameSFX(InGameSFXType.Fall, Pos, ref rate, 0);
    }

    private void PlayInGameSFX(InGameSFXType SFXType, Vector3 Pos, ref float AddFloat, float Rate)
    {
        for (int i = 0; i < inGameSFX.Length; i++)
        {
            if (SFXType == inGameSFX[i].SFXType)
            {
                PlaMan.CallPoolObject("SFX", Pos, Quaternion.identity, true, inGameSFX[i].SFX, true);
                PlaMan.CallPoolObject(SFXType.ToString(), Pos, Quaternion.identity);
            }
        }
    }

    public void PlayInTimeSFX(ref float MovSFXDel, float Del, AudioSource audioSource, AudioClip Clip, ParticleSystem VFX = null)
    {
        if (IsPlaySFX(ref MovSFXDel, Del) && !IsPausing)
        {
            if (audioSource != null && Clip != null)
            {
                audioSource.pitch = Random.Range(0.8f, 1.3f);
                audioSource.volume = Random.Range(.8f, 1.3f);
                audioSource.mute = GetMuteSFXbool();
                audioSource.clip = Clip;
                audioSource.outputAudioMixerGroup = SFXMix;
                audioSource.PlayOneShot(Clip);
            }
            if (VFX != null)
            {
                VFX.gameObject.SetActive(true);
                VFX.Play();
            }
        }
    }


    private bool IsPlaySFX(ref float Timing, float TimeCount)
    {
        Timing += Time.deltaTime;
        if (Timing >= TimeCount)
        {
            Timing = 0;
            return true;
        }
        else return false;
    }

    public InGameSFXData GetSFXData(InGameSFXType SFXType)
    {
        InGameSFXData Data = new InGameSFXData();
        if(inGameSFX != null) 
           if(inGameSFX.Length > 0 ) 
             for (int i = 0; i < inGameSFX.Length; i++) 
                  if (SFXType == inGameSFX[i].SFXType) Data = inGameSFX[i];
        
        return Data;
    }

    //---------------OneShot Sound---------------------

    public bool GetMuteSFXbool()
    {
        return PlayerPrefs.GetInt("SFXMute", 0) == 0 ? false : true;
    }


    //-------------Music Sound Sec--------------------

    GameObject BackGObj;
    public void MusicPlaying(AudioClip Clip)
    {
        SFXmute = PlayerPrefs.GetInt("SFXMute", 0) == 0 ? false : true;
        Musicmute = PlayerPrefs.GetInt("MusicMute", 0) == 0 ? false : true;

        MainCamera = GameObject.FindGameObjectWithTag("MainCamera");

        if (BackGObj == null)
        {
            MainCamera = GameObject.FindGameObjectWithTag("MainCamera");
            BackGObj = new GameObject("BackG Music");
            BackGObj.transform.position = MainCamera.transform.position;
        }

        CamAudSrc = BackGObj.AddComponent<AudioSource>();
        CamAudSrc.mute = Musicmute;

        CamAudSrc.clip = Clip;
        CamAudSrc.PlayOneShot(Clip);
        CamAudSrc.loop = true;
        CamAudSrc.outputAudioMixerGroup = MusicMix;
    }

    public void PlayBackGMusic(bool IsPlay, AudioClip Clip)
    {
        if (IsPlay)
        {
          if(Clip != null)
          {
            CamAudSrc.gameObject.SetActive(false);
            BackGAudSrc.clip = Clip;
            BackGAudSrc.mute = Musicmute;
            BackGAudSrc.PlayOneShot(Clip);
            BackGMusic.gameObject.SetActive(true);
            BackGAudSrc.loop = true;
            BackGAudSrc.outputAudioMixerGroup = MusicMix;
          }
        }
        else
        {
            CamAudSrc.gameObject.SetActive(true);
            BackGMusic.gameObject.SetActive(false);
        }
    }

    //========================= Pause SFX, and Music Effect========================
    bool IsPausing;
    public void PauseSFX(bool IsPause)
    {
        float Vol = 0;
        if (IsPause)
            Vol = .5f;
        else
            Vol = 1;
        IsPausing = IsPause;

        if (BackGObj == null)
        {
            MainCamera = GameObject.FindGameObjectWithTag("MainCamera");
            BackGObj = new GameObject("BackG Music");
            BackGObj.transform.position = MainCamera.transform.position;
            CamAudSrc = BackGObj.AddComponent<AudioSource>();
        }

        if(CamAudSrc != null) CamAudSrc.volume = Vol;
    }

    //--------------------------------Button SFX-------------------------------------


    public void ButtonXCamSFX(AudioClip Audio)
    {
       CallPoolObject(MainCamera.transform.position, Audio, false);
    }

    public AudioClip SetClickSFX(InGameSFXType clickType, Button Butt)
    {
         return WrldEffData.GetSFX(clickType);
    }

    private void ComplexeFonct(InGameSFXType clickType, GameObject Butt)
    {

        GameObject Eff = Instantiate(ButtEffObj, Butt.transform.position, Quaternion.identity);
        float ButtWidth = Eff.GetComponent<RectTransform>().rect.width;
        float ButtHeight = Eff.GetComponent<RectTransform>().rect.height;
        float Width = Eff.GetComponent<RectTransform>().rect.width;
        float Height = Eff.GetComponent<RectTransform>().rect.height;

        Eff.transform.parent = Butt.transform;
        Eff.transform.localScale = Vector3.one;

        float Wi = ButtWidth / Width;
        float Hei = ButtHeight / Height;

        for (int i = 0; i < Eff.transform.childCount; i++)
            Eff.transform.GetChild(i).transform.localScale = new Vector3(Wi, Hei, 0);

        Butt.AddComponent<Animator>();
        Butt.GetComponent<Animator>().runtimeAnimatorController = ButtAnim;
    }

    //-------------Multiple SFX Man-----------------

    public void PlayMultSFX(MultSFXClass SFXDetails)
    {
        for (int i = 0; i < SFXDetails.SFXdetails.Length; i++)
            StartCoroutine(PlaySFXDetai(SFXDetails.SFXdetails[i]));
    }

    private IEnumerator PlaySFXDetai(MultSFXClass.SFXDetail SFXDetails)
    {
        yield return new WaitForSecondsRealtime(SFXDetails.SFXDelai);
        ButtonXCamSFX(SFXDetails.SFXClip);
    }

    //=============================SFX Pool Object For Main Menu Scene================

    public List<ObjectData> objectsData = new List<ObjectData>();
    GameObject SFXHold;

    Dictionary<string, Queue<GameObject>> poolDict = new Dictionary<string, Queue<GameObject>>();
    private void AddPoolObject()
    {
        Queue<GameObject> ObjectPool = new Queue<GameObject>();
        SFXHold = new GameObject("ScriptSFX Hold");

        for (int i = 0; i < 30; i++)
        {
            GameObject DataObj = new GameObject("LvlAud Man SFXObj");

            ObjectData Data = new ObjectData();

            Data.AudSrc = DataObj.AddComponent<AudioSource>();
            Data.ObjData = DataObj;

            DataObj.transform.parent = SFXHold.transform;

            DataObj.SetActive(false);
            objectsData.Add(Data);

            ObjectPool.Enqueue(DataObj);
        }

        poolDict.Add("LvlAud Man SFXObj", ObjectPool);
    }

    public GameObject CallPoolObject(Vector2 Pos, AudioClip Clip, bool IsRepSFX)
    {
        ObjectData ObjData = objectsData[0];
        GameObject ObjectToSpawn = poolDict["LvlAud Man SFXObj"].Dequeue();

        ObjectToSpawn.SetActive(true);
        ObjectToSpawn.transform.position = Pos;

        if (ObjData != null)
        {
            objectsData.Remove(ObjData);
            AudioSource audioSource = ObjData.AudSrc;
            if (IsRepSFX)
            {
                audioSource.pitch = Random.Range(0.85f, 1.15f);
                audioSource.volume = Random.Range(.85f, 1);
            }

            audioSource.mute = GetMuteSFXbool();
            audioSource.clip = Clip;
            audioSource.PlayOneShot(Clip);
        }

        poolDict["LvlAud Man SFXObj"].Enqueue(ObjectToSpawn);
        objectsData.Add(ObjData);
        StartCoroutine(CloseSFX(Clip, ObjectToSpawn));

        return ObjectToSpawn;
    }

    private IEnumerator CloseSFX(AudioClip Clip, GameObject Obj)
    {
        yield return new WaitForSeconds(Clip.length);
        Obj.SetActive(false);
    }
}
