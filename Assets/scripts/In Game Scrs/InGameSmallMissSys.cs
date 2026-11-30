using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class InGameSmallMissSys : MonoBehaviour
{
    public bool LockBool, InMiss;
    public string DataKey;

    [SerializeField] private List<LevelCounter.RewData> MissRew;

    [Header("Set InLvl")]
    [SerializeField] private InGameMiss Mission;

    [Header("Effects System")]
    public ParticleSystem MissDoneVFX;
    public AudioClip MissDoneSFX;

    public enum StartMissType
    {
        InRange,
        OnClick, InStartOfTheLvl
    }


    Animator Anim;
    LvFinStarsCou StarsMan;
    PlayerManager PlaMan;
    PauseLvlMan PauseMan;
    LevelCounter LvlMan;
    public void SetKey(string Key, RewChest Chest = null)
    {
       // DataKey = Key;

        LockBool = PlayerPrefs.GetInt(DataKey, 0) == 0 ? false : true;
        Anim = GetComponent<Animator>();
        StarsMan = FindObjectOfType<LvFinStarsCou>();
        PlaMan = FindObjectOfType<PlayerManager>();
        PauseMan = FindObjectOfType<PauseLvlMan>();
        LvlMan = FindObjectOfType<LevelCounter>();

        LockCheck();

        StarsMan.SetExplorationObj(this.gameObject, LockBool);
        PlaMan.AddPoolObject("MissDone", MissDoneVFX.gameObject, 5, true);
    }

    string CurrName;
    private void ChangeAnim(string AnimName)
    {
        bool CanAnim = false;
        if (CurrName != AnimName)
            CanAnim = true;

        if (CanAnim)
        {
            Anim.CrossFade(AnimName, 0.2f);
            CurrName = AnimName;
        }
    }

    private void LockCheck()
    {
        if (LockBool)
            ChangeAnim("Destroy");
    }


    private void OnTriggerEnter2D(Collider2D hit)
    {
        if (!LockBool && !InMiss)
        {
            UnityEvent Event = new UnityEvent();
            Event.AddListener(StartMiss);

           PauseMan.ActionButtSet(Event, "_Start Challenge", DataKey, true, hit.gameObject, true, null);
        }
    }

    private void OnTriggerExit2D(Collider2D hit)
    {
        if (!LockBool && !InMiss)
        {
            PauseMan.ActionButtClose(DataKey, hit.gameObject);
        }
    }

    private void StartMiss()
    {
        UnityEvent Action = new UnityEvent();
        Action.AddListener(FinishMissEvent);
        InGameMissionsMan.instance.SetInGameMiss(Mission, Action, true, this);
        PauseMan.ActionButtClose(DataKey, PlayerManager.instance.GetMC().gameObject);
        InMiss = true;
    }

    public void OnMiss(bool onMiss)
    {
        if (onMiss) ChangeAnim("OnMiss");
        else ChangeAnim("Ilde");
    }


    private void FinishMissEvent()
    {
        PlayerPrefs.SetInt(DataKey, 1);
        LockBool = true;
       LvlMan.SetRewards(MissRew, null, true, FinishingScreenAnimation.RewType.StoryQuest);
        PlaMan.CallPoolObject("MissDone", transform.position, Quaternion.identity);
        PlaMan.CallPoolObject("SFX", transform.position, Quaternion.identity, true, MissDoneSFX); 

        LockCheck();
    }
}
