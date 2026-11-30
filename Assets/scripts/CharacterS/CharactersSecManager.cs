using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CharactersSecManager : MonoBehaviour
{
    [SerializeField] private CharactersDataHolder PlayerDatas;
    [SerializeField] private UpdateUi CharacterInfoPref;
    [SerializeField] private GameObject CharactersInfosHolder;
    [SerializeField] private OpenCharacterSecAnim CharaDataHolderScr;
    [SerializeField] Button OpenSecButt;
    [SerializeField] GameObject UpdImgNotif;

    [SerializeField] private Vector2 CellSize;
    [SerializeField] private GameObject LockParent;
    [SerializeField] private GameObject UnLockParent;
    public PlayerData SelChaData;
    public string CharacterSelected;

    public List<PlayerData> LockPlayer = new List<PlayerData>(), UnLockPlayer = new List<PlayerData>();
    private List<UpdateUi> Characters = new List<UpdateUi>();

    public List<UpdateUi> LockPlayerUi = new List<UpdateUi>(), UnlockPlayerUi = new List<UpdateUi>();

    [Header("Sorting By Rarity")]
    private List<PlayerData> BasicChara = new List<PlayerData>(), RareChara = new List<PlayerData>(),
        EpicChara = new List<PlayerData>(), SuperRareChara = new List<PlayerData>(),
        LegenChara = new List<PlayerData>(), MythicChara = new List<PlayerData>();

    [Header("Button")]
    [SerializeField] private Button SortByBasMytRarBut;
    [SerializeField] private Button SortByMytBasRarBut, SortByPowBut, NextBut, PrevBut;
    [SerializeField] private TranslatorText SortText, CharactersTotalText;
    private int SortTypeNum;

    [Header("Notification System")]
    [SerializeField] private Button OpenScrButt;
    [SerializeField] private Image NotiImg;
    [SerializeField] private TextMeshProUGUI NotifiNumText;

    public static CharactersSecManager instance;
    private void Awake()
    {
        instance = this;
    }


    private void Start()
    {
        for (int i = 0; i < PlayerDatas.CharactersData.Length; i++)
        {
            GameObject Data = Instantiate(CharacterInfoPref.gameObject, CharactersInfosHolder.transform.position, Quaternion.identity);
            Data.transform.localScale = Vector3.one;
            Characters.Add(Data.GetComponent<UpdateUi>());

            //======================== For ColdStart Glitch System ==============================
            CharaDataHolderScr.SetChara(PlayerDatas.CharactersData[i]);
        }

        OpenSecButt.onClick.AddListener(StartButtFonct);

        Initialize();
        for (int i = 0; i < PlayerDatas.CharactersData.Length; i++)
            if (DailyQuestSys.instance.PrefSelPlayer(false) == PlayerDatas.CharactersData[i].CharaData.ObjNameKey)
                CharaDataHolderScr.SetChara(PlayerDatas.CharactersData[i]);
        // To Set Butt Fonct
        SortTypeBut();
    }

    private void StartButtFonct()
    {
        Initialize();
    }

    public void InitializeScr()      // Called From The Open Characters Scr in The Updtae And UnLock Chara, For ReStart Initializing Data
    {
        Initialize();
    }

    public void SetQuestData(PlayerData playerData)   // For UnLock Chara Quest
    {
        for (int i = 0; i < LockPlayer.Count; i++)
        {
            if (LockPlayer[i] == playerData)
            {
                CharaDataHolderScr.SetQuestCharacter(playerData);
                CharacterSelected = DailyQuestSys.instance.PrefSelPlayer(false);
                Initialize();
            }
               
        }

        for (int i = 0; i < UnLockPlayer.Count; i++)
        {
            if (UnLockPlayer[i] == playerData)
            {

                int X = (int)(UnLockParent.transform.localPosition.y / 2);
                int Y = (int)(UnlockPlayerUi[i].gameObject.transform.localPosition.y);
                int PosY = X + Y;

                CharactersInfosHolder.transform.localPosition = new Vector3(CharactersInfosHolder.transform.localPosition.x, PosY, 0);
                UnlockPlayerUi[i].SelectCharaEff();
                return;
            }
        }
    }

    public void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    public int CoinsReqItems(PlayerData playerData)
    {
        int BaseVal = 40;
        float ValToChange = .5f;

        int playerLevel = DailyQuestSys.instance.PrefPlayerLvl(playerData, false);
        int Val1 = (int)(BaseVal * ValToChange) * (playerLevel - 1);
        int Val2 = (int)(Val1 * ValToChange) * (playerLevel);
        int Val = (int)BaseVal + Val2;
        return Val;
    }

    public int UpgReqItems(PlayerData playerData)
    {
        int BaseVal = 60;
        float ValToChange = .5f;

        int playerLevel = DailyQuestSys.instance.PrefPlayerLvl(playerData, false);
        int Val1 = (int)(BaseVal * ValToChange) * (playerLevel - 1);
        int Val2 = (int)(Val1 * ValToChange) * (playerLevel);
        int Val = (int)BaseVal + Val2;
        return Val;
    }

    public void IsCharaUpdNotif(bool IsNotif)
    {
        UpdImgNotif.gameObject.SetActive(IsNotif);
    }

    private void Initialize()
    {
        for (int i = 0; i < Characters.Count; i++)   // For Scroll Not and Clitching Respond Bug
        {
            Characters[i].gameObject.SetActive(false);
        }
        IsCharaUpdNotif(false);

        CharactersLockRang();

        SortUi();
        SortTypeNum = PlayerPrefs.GetInt("Sort", 0);
        SortType();
        int PlayerCount = LockPlayer.Count + 1;
        TextTransl(CharactersTotalText, "<_Characters> < (" + PlayerCount.ToString() + "/" + PlayerDatas.CharactersData.Length + ")>" );
    }

    private void MakePlayerDataNull()
    {
        LockPlayer.Clear();
        UnLockPlayer.Clear();
        LockPlayerUi.Clear();
        UnlockPlayerUi.Clear();
    }

    private void SortType()
    {
        if (SortTypeNum == 0)
        {
            MakedataNull();
            SortRarityCharaBasToMyth();
        }

        else if (SortTypeNum == 1)
        {
            MakedataNull();
            SortRarCharaMythToBas();
        }

        else if (SortTypeNum == 2)
            SortByPowerButtDesc();
        else if (SortTypeNum == 3)
            SortByPowerButt();

        for (int i = 0; i < Characters.Count; i++)   // For Scroll Not and Clitching Respond Bug
        {
            Characters[i].gameObject.SetActive(true);
        }

      //  MakePlayerDataNull();
    }

    private void SortTypeBut()
    {
        NextBut.onClick.RemoveAllListeners();
        NextBut.onClick.AddListener(NextButt);

        PrevBut.onClick.RemoveAllListeners();
        PrevBut.onClick.AddListener(PreviousButt);
    }

    private void NextButt()
    {
        SortTypeNum++;
        if (SortTypeNum > 3)
        {
            SortTypeNum = 0;
        }

        PlayerPrefs.SetInt("Sort", SortTypeNum);
        Initialize();
    }

    private void PreviousButt()
    {
        SortTypeNum--;
        if (SortTypeNum < 0)
        {
            SortTypeNum = 2;
        }

        PlayerPrefs.SetInt("Sort", SortTypeNum);
        Initialize();
    }

    //--------------Lock Sorting ------------------

    private void CharactersLockRang()
    {
        MakePlayerDataNull();
        CharacterSelected = DailyQuestSys.instance.PrefSelPlayer();

        for (int i = 0; i < PlayerDatas.CharactersData.Length; i++)
        {
            var data = PlayerDatas.CharactersData[i];
         //   var ui = Characters.Find(c => c.name == data.CharaData.ObjNameKey);

            bool IsSelected = PlayerDatas.CharactersData[i].CharaData.ObjNameKey == CharacterSelected;
            bool IsUnlocked = data.IsFreeChara || DailyQuestSys.instance.PrefIsLockPlayer(false, data);

            if (IsSelected)
            {
                SelChaData = PlayerDatas.CharactersData[i];
                LockPlayerUi.Add(Characters[i]);
                LockPlayer.Add(data);
            }
            else
            {
                if (IsUnlocked)
                {
                    LockPlayerUi.Add(Characters[i]);
                    LockPlayer.Add(data);
                }
                else
                {
                    UnlockPlayerUi.Add(Characters[i]);
                    UnLockPlayer.Add(data);
                }
            }
        }
    }

    private void AddCharaData()
    {
        CharacterSelected = DailyQuestSys.instance.PrefSelPlayer();
        for (int i = 0; i < PlayerDatas.CharactersData.Length; i++)
        {
            var data = PlayerDatas.CharactersData[i];

            bool IsUnlocked = data.IsFreeChara || DailyQuestSys.instance.PrefIsLockPlayer(false, data) ||
                PlayerDatas.CharactersData[i].CharaData.ObjNameKey == CharacterSelected;

            if (IsUnlocked)
            {
                LockPlayerUi.Add(Characters[i]);
            }
            else
            {
                UnlockPlayerUi.Add(Characters[i]);
            }
        }
    }

    private void SortUi()
    {
        for (int i = 0; i < LockPlayerUi.Count; i++)
        {
            LockPlayerUi[i].transform.SetParent(LockParent.transform);
            LockPlayerUi[i].transform.localScale = Vector3.one;

        }
        for (int i = 0; i < UnlockPlayerUi.Count; i++)
        {
            UnlockPlayerUi[i].transform.SetParent(UnLockParent.transform);
            UnlockPlayerUi[i].transform.localScale = Vector3.one;
        }
        LockParent.transform.position = Vector3.one;
        UnLockParent.transform.position = Vector3.one;
    }

    //--Sorting By Attack------------------------
    private void SortingByAttButt()
    {
        LockPlayer.Sort(SortByAtt);
        UnLockPlayer.Sort(SortByAtt);
        UpdateLockRank();
        UpdateUnLockRank();
    }

    private int SortByAtt(PlayerData PlayerA, PlayerData PlayerB)
    {
        float PlayerAAtt = DailyQuestSys.instance.PrefPlayerLvl(PlayerA, false) * PlayerA.CharaInfo.attackInfodet.OnHitdet.BaseDamVal;
        float PlayerBAtt = DailyQuestSys.instance.PrefPlayerLvl(PlayerB, false) * PlayerB.CharaInfo.attackInfodet.OnHitdet.BaseDamVal;
        return PlayerAAtt.CompareTo(PlayerBAtt);
    }

    private void UpdateLockRank()
    {
        for (int i = 0; i < LockPlayer.Count; i++)
        {
            LockPlayerUi[i].transform.SetParent(LockParent.transform);
            LockPlayerUi[i].SetData(LockPlayer[i]);
        }
    }

    private void UpdateUnLockRank()
    {
        for (int i = 0; i < UnLockPlayer.Count; i++)
        {
            UnlockPlayerUi[i].transform.SetParent(UnLockParent.transform);
            UnlockPlayerUi[i].SetData(UnLockPlayer[i]);
        }
    }

    //===========================================Sort By Hp Val Type========

    private void SortByHpVal()
    {

    }


    //--------------Sorting By Rarity---------------


    private void SortRarityCharaBasToMyth()
    {
        SortingChara(LockPlayer);
        SortingChara1();
        UpdatingRarDataFromBasicToMythic(LockPlayerUi, LockPlayer);

        MakedataNull();
        SortingChara(UnLockPlayer);
        SortingChara1();
        UpdatingRarDataFromBasicToMythic(UnlockPlayerUi, UnLockPlayer);
        SortTypeNum = 0;
        PlayerPrefs.SetInt("Sort", SortTypeNum);
        TextTransl(SortText, "_Sort by rarity");
    }

    private void SortRarCharaMythToBas()
    {
        SortingChara(LockPlayer);
        SortingChara1();
        UpdatingRarDataFromMythicToBasic(LockPlayerUi, LockPlayer);

        MakedataNull();
        SortingChara(UnLockPlayer);
        SortingChara1();
        UpdatingRarDataFromMythicToBasic(UnlockPlayerUi, UnLockPlayer);
        SortTypeNum = 1;
        PlayerPrefs.SetInt("Sort", SortTypeNum);
        TextTransl(SortText, "_Sort by rarity (desc)");

    }

    private void SortingChara(List<PlayerData> playerData)
    {
        for (int i = 0; i < playerData.Count; i++)
        {
            if (playerData[i].CharaRari == LevelCounter.RariItem.BasicItems)
                BasicChara.Add(playerData[i]);
            else if (playerData[i].CharaRari == LevelCounter.RariItem.RareItems)
                RareChara.Add(playerData[i]);
            else if (playerData[i].CharaRari == LevelCounter.RariItem.EpicItems)
                EpicChara.Add(playerData[i]);
            else if (playerData[i].CharaRari == LevelCounter.RariItem.SuperRareItems)
                SuperRareChara.Add(playerData[i]);
            else if (playerData[i].CharaRari == LevelCounter.RariItem.LegendaryItems)
                LegenChara.Add(playerData[i]);
            else if (playerData[i].CharaRari == LevelCounter.RariItem.MythicItems)
                MythicChara.Add(playerData[i]);
        }
        playerData.Clear();
    }

    private int SortByNum(PlayerData PlayerA, PlayerData PlayerB)
    {
        int PlayerAAtt = 0;
        int PlayerBAtt = 0;

        for (int i = 0; i < PlayerDatas.CharactersData.Length; i++)
            if(PlayerA == PlayerDatas.CharactersData[i])
                PlayerAAtt = i;
        for (int i = 0; i < PlayerDatas.CharactersData.Length; i++)
            if (PlayerB == PlayerDatas.CharactersData[i])
                PlayerBAtt = i;

        return PlayerAAtt.CompareTo(PlayerBAtt);
    }

    private void SortingChara1()
    {
        BasicChara.Sort(SortByNum);
        RareChara.Sort(SortByNum);
        EpicChara.Sort(SortByNum);
        SuperRareChara.Sort(SortByNum);
        LegenChara.Sort(SortByNum);
        MythicChara.Sort(SortByNum);
    }

    public void MakedataNull()
    {
        BasicChara.Clear();
        RareChara.Clear();
        EpicChara.Clear();
        SuperRareChara.Clear();
        LegenChara.Clear();
        MythicChara.Clear();
    }

    private void UpdatingData(List<PlayerData> PlayerData, List<PlayerData> PrevDataList)
    {
        if (PlayerData.Count > 0)
        {
            for (int i = 0; i < PlayerData.Count; i++)
            {
                PrevDataList.Add(PlayerData[i]);
            }
        }
    }

    private void UpdatingRarDataFromBasicToMythic(List<UpdateUi> Parent, List<PlayerData> List)
    {
        UpdatingData(BasicChara, List);
        UpdatingData(RareChara, List);
        UpdatingData(EpicChara, List);
        UpdatingData(SuperRareChara, List);
        UpdatingData(LegenChara, List);
        UpdatingData(MythicChara, List);

        AddData(Parent, List);
    }


    private void UpdatingRarDataFromMythicToBasic(List<UpdateUi> Parent, List<PlayerData> List)
    {
        UpdatingData(MythicChara, List);
        UpdatingData(LegenChara, List);
        UpdatingData(SuperRareChara, List);
        UpdatingData(EpicChara, List);
        UpdatingData(RareChara, List);
        UpdatingData(BasicChara, List);

        AddData(Parent, List);
    }

    private void TextTransl(TranslatorText Text, string TextString)
    {
        Text.ReadTextFile(null, TextString);
    }

    //------- Sorting By Power --------------

    private int SortByPower(PlayerData PlayerA, PlayerData PlayerB)
    {
        int PlayerPowerA = DailyQuestSys.instance.PrefPlayerLvl(PlayerA, false);
        int PlayerPowerB = DailyQuestSys.instance.PrefPlayerLvl(PlayerB, false);

        int PlayerNumA = 0;
        int PlayerNumB = 0;

        for (int i = 0; i < PlayerDatas.CharactersData.Length; i++)
            if (PlayerA == PlayerDatas.CharactersData[i])
                PlayerNumA = i;
        for (int i = 0; i < PlayerDatas.CharactersData.Length; i++)
            if (PlayerB == PlayerDatas.CharactersData[i])
                PlayerNumB = i;

        if (PlayerPowerA == PlayerPowerB)
        {
            return PlayerNumA.CompareTo(PlayerNumB);
        }
        else
            return PlayerPowerA.CompareTo(PlayerPowerB);
    }

    private void SortCharaPower(bool IsDescSort = true)
    {
        List<PlayerData> LockPlayerList = LockPlayer;
        List<PlayerData> UnLockPlayerList = UnLockPlayer;

        LockPlayerList.Sort(SortByPower);
        UnLockPlayerList.Sort(SortByPower);
        LockPlayer = LockPlayerList;
       // if(!IsDescSort) for(int i = LockPlayerList.Count - 1; i >= 0; i--) LockPlayer[(LockPlayerList.Count - 1) - i] = LockPlayerList[i];
      
        UnLockPlayer = UnLockPlayerList;
      //  if(!IsDescSort) for(int i = UnLockPlayerList.Count - 1; i >= 0; i--) UnLockPlayer[(UnLockPlayerList.Count - 1) - i] = UnLockPlayerList[i];
       
    }

    private void AddData(List<UpdateUi> PlayerUi, List<PlayerData> PlayerData, bool IsDescSort = true)
    {
        if (PlayerUi == LockPlayerUi)
        {
            PlayerUi[0].SetData(SelChaData);
            LockPlayerUi.Remove(PlayerUi[0]);
            LockPlayer.Remove(SelChaData);
        }

     if(IsDescSort)
     {
        for (int i = 0; i < PlayerData.Count; i++)
        {
            PlayerUi[i].SetData(PlayerData[i]);
        }
     }
     else
     {
        for (int Num = PlayerData.Count - 1; Num >= 0; Num--)
        {
            PlayerUi[PlayerData.Count - 1 - Num].SetData(PlayerData[Num]);
        }
      }
    }

    private void SortByPowerButtDesc()
    {
        SortCharaPower();
        AddData(LockPlayerUi, LockPlayer, false);
        AddData(UnlockPlayerUi, UnLockPlayer, false);
        SortTypeNum = 2;
        PlayerPrefs.SetInt("Sort", SortTypeNum);
        TextTransl(SortText, "_Sort by level of power (desc)");
    }


    private void SortByPowerButt()
    {
        SortCharaPower(false);
        AddData(LockPlayerUi, LockPlayer);
        AddData(UnlockPlayerUi, UnLockPlayer);
        SortTypeNum = 3;
        PlayerPrefs.SetInt("Sort", SortTypeNum);
        TextTransl(SortText, "_Sort by level of power");
    }
}
