using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class UpdateUi : MonoBehaviour
{
    public PlayerData CharaInfo;
    [SerializeField] private Button OpenButt;
    [SerializeField] TranslatorText CharName;
    [SerializeField] TextMeshProUGUI CharLevel, CoinsUpdText, UpgItemsText, CostText;
    [SerializeField] Image CharaAvatar, AvatarBack, CostIconImg;
    [SerializeField] GameObject SelectedCharaScreen, LockScreen, UpdScr, LvlMaxPnl;
    [SerializeField] private ParticleSystem QuestCharaEff;
    [SerializeField] private InGameItemsDataMan RariMan;
    [SerializeField] int MaxLvl = 10;

    public bool IsLock;

    [Header("PlayerStats")]
    private int playerLevel;

    public void SetData(PlayerData Data)
    {
        CharaInfo = Data;

        OpenButt.onClick.RemoveAllListeners();
        OpenButt.onClick.AddListener(() => OpenCharacterSecAnim.instance.SetChara(CharaInfo));
        SetPlayerInfo();
    }

    public void SelectCharaEff()
    {
        QuestCharaEff.Play();
    }

    private void SetPlayerInfo()
    {
        playerLevel = DailyQuestSys.instance.PrefPlayerLvl(CharaInfo, false);

        LockBoolCheck();
        CharName.ReadTextFile(null, "_" + CharaInfo.CharaData.ObjNameKey);
        CharLevel.text = playerLevel.ToString();
        CharaAvatar.sprite = CharaInfo.CharaData.ObjAvatar;

        RariManSys();
    }

    private bool CoinsValCheck(TextMeshProUGUI Text, int CostVal)
    {
        bool Coins = LevelCounter.instance.CoinsCheck(CostVal, Text);
        if (Coins)
            CharactersSecManager.instance.IsCharaUpdNotif(true);

        return Coins;
    }

    private bool UpgIteValCheck(TextMeshProUGUI Text, int CostVal)
    {
        bool Items = LevelCounter.instance.UpgIteCheck(CostVal, Text);
        if(Items)
            CharactersSecManager.instance.IsCharaUpdNotif(true);

        return Items;
    }

    //-----------First Section------------

    private void LockBoolCheck()
    {
        if (CharaInfo.IsFreeChara)
            IsLock = true;

        else
            IsLock = DailyQuestSys.instance.PrefIsLockPlayer(false, CharaInfo);
        charaLockMan();
    }


    private void charaLockMan()
    {
        if (IsLock == true)
        {
            bool CanUpd = false;
            if (CoinsValCheck(CoinsUpdText, CharactersSecManager.instance.CoinsReqItems(CharaInfo)) &&
                UpgIteValCheck(UpgItemsText, CharactersSecManager.instance.UpgReqItems(CharaInfo)))
                CanUpd = true;

            UpdScr.SetActive(CanUpd);

            LvlMaxPnl.SetActive(playerLevel >= MaxLvl);
            LockScreen.SetActive(false);
        }
        else
        {
            LevelCounter.instance.RariItemCheck(CharaInfo.Price, CharaInfo.CharaRari, CostText, CostIconImg);
            LockScreen.SetActive(true);
        }

        string CharacterSelected = DailyQuestSys.instance.PrefSelPlayer(false);

        if(CharacterSelected == CharaInfo.CharaData.ObjNameKey)
            SelectedCharaScreen.SetActive(true);
        else
            SelectedCharaScreen.SetActive(false);
    }

    private void RariManSys()
    {
        for(int i = 0; i < RariMan.rarityData.Length; i++)
        {
            if (RariMan.rarityData[i].RariItemType == CharaInfo.CharaRari)
            {
                AvatarBack.sprite = RariMan.rarityData[i].RarityColImg;
            }
        }
    }

}
