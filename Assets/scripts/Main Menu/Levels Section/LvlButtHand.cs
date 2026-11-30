using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LvlButtHand : MonoBehaviour
{
    [SerializeField] Button Butt;

    [SerializeField] InGameItemsDataMan ItemsMan;
    [SerializeField] LevelData LvlData;
    [SerializeField] ActLvlsHolderScrObj ActData;
    [SerializeField] private GameObject StarsHolder;
    [SerializeField] private Image Star1Img, Star2Img, Star3Img, LvlTypeImg;
    [SerializeField] private Sprite FullStarImg, EmpStarImg;
    [SerializeField] private TextMeshProUGUI LvlNumText;
    [SerializeField] private GameObject LockScr;
    [SerializeField] private ParticleSystem SetLvlEff;

    public bool SetReachLvl(LevelData LvlType)
    {
        bool CanPass = false;

        if (LvlData == LvlType)
        {
            CanPass = true;
            SetLvlEff.Play();
        }
        return CanPass;
    }

    public bool SetLvlTypeReach(LevelData.LevelType LvlType)
    {
        bool CanPass = false;

        if(LvlData.Leveltype == LvlType)
        {
            CanPass = true;
            SetLvlEff.Play();
        }
        return CanPass;
    }

    InGameItemsMan inGameItemsMan;
    LevelCounter LvlMan;
    DailyQuestSys QuestsMan;

    public void Initialize()
    {
        int LvlReached = DailyQuestSys.instance.PrefLvlNum(ActData, LevelData.LevelType.NormalLevel, false);

        if(inGameItemsMan == null) inGameItemsMan = FindObjectOfType<InGameItemsMan>();
        if(LvlMan == null) LvlMan = FindObjectOfType<LevelCounter>();
        if(QuestsMan == null) QuestsMan = FindObjectOfType<DailyQuestSys>();

        Butt.onClick.RemoveAllListeners();
        LvlTypeImg.sprite = ItemsMan.GetLvlTypeIcon(LvlData);
    if(LvlData != null)
    {
        if (LvlData.Leveltype == LevelData.LevelType.MissionTypeLevel || LvlData.Leveltype == LevelData.LevelType.NormalLevel)
        {
            LvlNumText.gameObject.SetActive(true);
            LvlNumText.text = LvlData.levelNum.ToString();
            StarsHolder.SetActive(true);

                int StarsNum = DailyQuestSys.instance.PrefStars(ActData, LvlData, false);
                if (StarsNum >= 1)
                    Star1Img.sprite = FullStarImg;
                else
                    Star1Img.sprite = EmpStarImg;
                if (StarsNum >= 2)
                    Star2Img.sprite = FullStarImg;
                else
                    Star2Img.sprite = EmpStarImg;
                if (StarsNum >= 3)
                    Star3Img.sprite = FullStarImg;
                else
                    Star3Img.sprite = EmpStarImg;
        }
        else
        {
            StarsHolder.SetActive(false);
            LvlNumText.gameObject.SetActive(false);
        }

     if(!LevelsSecManager.instance.IsTestGameMode() )
     {
         if (LvlReached < LvlData.levelNum)
         {
            LockScr.SetActive(true);
            Butt.onClick.RemoveAllListeners();
            Butt.onClick.AddListener(() =>
                LevelCounter.instance.NoticeTextAction("<_Finish level> < > <" + (LvlData.levelNum - 1).ToString() + "> < > <_to unlock this level!>"));
         }
         else
         {
            LockScr.SetActive(false);
            Butt.onClick.RemoveAllListeners();
            Butt.onClick.AddListener(() => LevelsSecManager.instance.SetLevelData(LvlData, ActData));
         }
      }


      else
      {
            LockScr.SetActive(false);
            Butt.onClick.RemoveAllListeners();
            Butt.onClick.AddListener(() => LevelsSecManager.instance.SetLevelData(LvlData, ActData));
      }
    }
  }
}
