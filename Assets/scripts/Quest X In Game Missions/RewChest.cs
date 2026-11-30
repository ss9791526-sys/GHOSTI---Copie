using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;

public class RewChest : MonoBehaviour
{
    [SerializeField] ChestLockType chestLockType;
    [SerializeField] private string ChestLockKey;
    [SerializeField] private List<LevelCounter.RewData> ChestRew;

    [Header("VFX X SFX")]
    [SerializeField] private ParticleSystem UnLockChectVFX;
    [SerializeField] private ParticleSystem OpenChestVFX;
    [SerializeField] private AudioClip UnLockChectSFX, OpenChestSFX;

    [Header("Edited In Lvl Game")]
    [SerializeField] private bool IsQuestChest;
    [SerializeField] InGameMiss MissObj;

    public bool ChestOpened;

   public bool ChestActive;

    PauseLvlMan PauseMan;
    Animator Anim;

    bool DestObj;
    Material MAT;
    float FadeNum;

    public enum ChestLockType
    {
        IsLocked,
        SetActive
    }

    private void SetExplorationRate()
    {
        StarsMan.SetExplorationObj(this.gameObject, ChestOpened);
    }

    private void Update()
    {
        if (DestObj)
        {
            FadeNum -= Time.deltaTime;
            MAT.SetFloat("_Fade", FadeNum);
            if(FadeNum <= 0)
            {
                gameObject.SetActive(false);
            }
        }
    }

    string CurrName;
    private void ChangeAnim(string AnimName, UnityEvent FinEvent = null)
    {
        IEnumerator WaitEvent(UnityEvent Event)
        {
            yield return new WaitForSeconds(Anim.GetCurrentAnimatorStateInfo(0).length);
            Event.Invoke();
        }

        bool CanAnim = false;
        if (CurrName != AnimName)
            CanAnim = true;

        if (CanAnim)
        {
            Anim.CrossFade(AnimName, 0.2f);
            if(FinEvent != null)
            {
                StartCoroutine(WaitEvent(FinEvent));
            }

            CurrName = AnimName;
        }
    }


    private void SetPointer()
    {
        if (!ChestOpened)
        {
            //if (IsQuestChest)
           //     PointerData.SetObjActiveSys(ChestActive);
        }
      //  else
          //  PointerData.SetObjActiveSys(false);
    }

    LvFinStarsCou StarsMan;
    PlayerManager PlaMan;
    public void SetChestKey(string Key)
    {
        PauseMan = FindObjectOfType<PauseLvlMan>();
        StarsMan = FindObjectOfType<LvFinStarsCou>();
        Anim = GetComponent<Animator>();
        
       ChestLockKey = Key;

        ChestOpened = PlayerPrefs.GetInt(ChestLockKey, 0) == 0 ? false : true;

        SetExplorationRate();
        //If The Chest Is Opened The Fonction Stops Here

        ChestActive = PlayerPrefs.GetInt(ChestLockKey + chestLockType, 0) == 0 ? false : true;
          UnLockChest();
        PlaMan.AddPoolObject("OpenChest", OpenChestVFX.gameObject, 5, true);
        PlaMan.AddPoolObject("UnlockChest", OpenChestVFX.gameObject, 5, true);
    }


    private void UnLockChest()
    {
        if (IsQuestChest)
        {
            if (chestLockType == ChestLockType.SetActive)
            {
                gameObject.SetActive(ChestActive);
            }
        }
        else
        {
            PlayerPrefs.SetInt(ChestLockKey + chestLockType, 1);
            ChestActive = true;
        }

        if (ChestActive)
        {
             if (ChestOpened)
                  ChangeAnim("OpenChest");
              else
                  ChangeAnim("UnlockChest");
         }
         else
         {
              if(MissObj != null) MissObj.SetChest(true, this);
         }
        
        SetPointer();
    }

    //Called If The tyou need To Finish a Quest To SetActive This Chest
    public void LockChest(bool Islock)
    {
        PlayerPrefs.SetInt(ChestLockKey + chestLockType, 1);
        ChestActive = Islock;
        PlaMan.CallPoolObject("SFX", transform.position, Quaternion.identity, true, UnLockChectSFX, false);

        PlaMan.CallPoolObject("UnLockChest", transform.position, Quaternion.identity);
        ChangeAnim("UnlockChest");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (ChestActive)
        {
            UnityEvent Event = new UnityEvent();
            Event.AddListener(OpenChest);

            PauseMan.ActionButtSet(Event, "_Open chest", ChestLockKey, false, collision.gameObject, false, null);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (ChestActive)
        {
            UnityEvent Event = new UnityEvent();
            Event.AddListener(OpenChest);

            PauseMan.ActionButtClose(ChestLockKey, collision.gameObject);
        }
    }

    private void OpenChest()
    {
        PlaMan.CallPoolObject("OpenChest", transform.position, Quaternion.identity);
        PlaMan.CallPoolObject("SFX", transform.position, Quaternion.identity, true, OpenChestSFX);

        PauseMan.ActionButtClose(ChestLockKey, null);


        PlayerPrefs.SetInt(ChestLockKey, 1);
        ChestOpened = true;

        SetExplorationRate();
        SetPointer();

        LevelCounter.instance.SetRewards(ChestRew, null , true, FinishingScreenAnimation.RewType.Chest);

        ChangeAnim("OpenChest");
    }
}
