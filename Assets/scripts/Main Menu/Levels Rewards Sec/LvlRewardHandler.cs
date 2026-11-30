using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LvlRewardHandler : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI LvlText;
    [SerializeField] private Button[] rewInfos;
    [SerializeField] private Button ClaimButt;
    [SerializeField] private GameObject ClaimRewsMark;
    [SerializeField] private TextMeshProUGUI LevelNotReachedText;
    List<InGameItemsMan.RewButtCheckList> RewButtData = new List<InGameItemsMan.RewButtCheckList>();
    public int GlobalLvl;
    private string ClaimedKey;
    
    private InGameItemsDataMan.LvlRewards RewDatas;
    private LevelCounter LvlItemsMan;
    private GlobalLvlsSecMan LvlsRewMan;

    private void Start()
    {
        RewButtData = InGameItemsMan.instance.GetRewButtData(rewInfos);
        LvlsRewMan = FindObjectOfType<GlobalLvlsSecMan>();
    }

    public void SetRewData(InGameItemsDataMan.LvlRewards Rew, int LvlNum, int ReachLvl, string Claimedkey = null)
    {
        RewDatas = Rew;
        ClaimedKey = Claimedkey;

        InGameItemsMan.instance.ItemDataCheck(Rew.LvlRewd, RewButtData);
        
        int LvlNumber = LvlNum++;
        bool RewClaimed = PlayerPrefs.GetInt(ClaimedKey + LvlNum, 0) == 0 ? false : true;
        GlobalLvl = ReachLvl;

        LvlText.text = LvlNumber.ToString();

        if (LvlNumber <= ReachLvl)
        {
            LevelNotReachedText.gameObject.SetActive(false);
            
            if (!RewClaimed)
            {
                ClaimButt.gameObject.SetActive(true);
                ClaimRewsMark.SetActive(false);
                ClaimButt.onClick.AddListener(() => GetRewds(LvlNum, ReachLvl));
            }
            else
            {
                ClaimButt.gameObject.SetActive(false);
                ClaimRewsMark.SetActive(true);
                ClaimButt.onClick.RemoveAllListeners();
            }
        }
        else
        {
            ClaimButt.gameObject.SetActive(false);
            ClaimRewsMark.SetActive(true);
            LevelNotReachedText.gameObject.SetActive(true);
            ClaimButt.onClick.RemoveAllListeners();
        }
    }

    private void GetRewds(int LvlNum, int ReachLvl)
    {
        PlayerPrefs.SetInt(ClaimedKey + LvlNum, 1);
        SetRewData(RewDatas, LvlNum, ReachLvl);
        LvlItemsMan.SetRewards(RewDatas.LvlRewd, null, false);
        LvlsRewMan.CheckForReachLvlRew(LvlNum);
    }
}
