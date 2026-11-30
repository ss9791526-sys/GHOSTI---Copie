using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using System.Linq;
using static LevelCounter;
using static InGameItemsDataMan;

public class InGameSpeItemsMan : MonoBehaviour
{
    private PauseLvlMan PauseMan;
    private LevelCounter LvlItemsMan;
    private LvlAudioManagement AudioMan;
    PlayerManager PlaMan;

    [Header("Use Items Section")]
    [SerializeField] private GameObject UseItemsSec;
    [SerializeField] private Button[] UseItemButtons;

    private Dictionary<InGameItemsDataMan.InGameItems, int> Items = new Dictionary<InGameItemsDataMan.InGameItems, int>();
    public List<InGameItemsDataMan.InGameItems> SpeItems = new List<InGameItemsDataMan.InGameItems>();


    [Header("InGame Buy Items Section")]
    [SerializeField] InGameItemsDataMan ItemsData;
    [SerializeField] private ObjsAnimManager BuyItemPanelAnim;
    [SerializeField] private Button[] BuyItemsButtons;
    [SerializeField] private Image[] ItemsBuyed;
    [SerializeField] private AudioClip BuyItemSFX, BackGSFX;
    [SerializeField] private Button CloseBuyItemsPnlButt;
    [SerializeField] private ObjsAnimManager CloseBuyItemsPnl;
    [SerializeField] private GameObject OneTimeNoticePnl;
    private GameObject Player;

    [Header("Item Info Section")]
    // Items Infos Section
    [SerializeField] private Image ItemImg, ItemBackG;
    [SerializeField] private Button BuyItemButt, RemoveItemButt;
    [SerializeField] TextMeshProUGUI CostText;
    [SerializeField] private ObjsAnimManager CloseItemInfoPnl;
    [SerializeField] private TranslatorText ItemNameText, ItemDescText;

    [Header("InGame Full Hp Eff")]
    [SerializeField] private Button AddFullHpButt;
    [SerializeField] TextMeshProUGUI FullHpCostText;
    [SerializeField] private Image[] FullHpEffImgs;
    private int HpButtNum, MaxFullHpEff = 3;

    [Header("Add Spe Items Num Eff")]
    [SerializeField] private Button[] AddItemNumButts;
    int SpeItemsNum;
    int MinItems = 3, MaxPerItem = 3;

    private void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    private void UpBarAnim(bool StartAnim)
    {
        LvlItemsMan.ItemsUpBarAnim(StartAnim);
    }

    public void PauseSystem(bool IsPause)
    {
        if(IsPause) UseItemsSec.SetActive(false);
        else UseItemsSec.SetActive(true);
    }

    public static InGameSpeItemsMan instance;
    private Image[] BackGUseButtImgs, UseButtImgs;
    private TextMeshProUGUI[] UseItemsTexts, ItemsCDTexts;

    private void Awake()
    {
        instance = this;
    }

    LvFinStarsCou StarsMan;
    private void Start()
    {
        PauseMan = FindObjectOfType<PauseLvlMan>();
        LvlItemsMan = FindObjectOfType<LevelCounter>();
        AudioMan = FindObjectOfType<LvlAudioManagement>();
        PlaMan = FindObjectOfType<PlayerManager>();
        StarsMan = FindObjectOfType<LvFinStarsCou>();

        StartAnim(CloseBuyItemsPnl);
       StartAnim(CloseItemInfoPnl);

        BackGUseButtImgs = new Image[UseItemButtons.Length];
        UseButtImgs = new Image[UseItemButtons.Length];
        UseItemsTexts = new TextMeshProUGUI[UseItemButtons.Length];
        ItemsCDTexts = new TextMeshProUGUI[UseItemButtons.Length];

        for(int Num = 0; Num < UseItemButtons.Length; Num++)
        {
            UseItemButtons[Num].gameObject.SetActive(false);
            BackGUseButtImgs[Num] = UseItemButtons[Num].GetComponent<Image>();
            UseButtImgs[Num] = UseItemButtons[Num].GetComponentInChildren<Image>();
            UseItemsTexts[Num] = UseItemButtons[Num].GetComponentInChildren<TextMeshProUGUI>();

            ItemsCDTexts[Num] = UseButtImgs[Num].GetComponentInChildren<TextMeshProUGUI>();
        }
        SetBuySecItemsData();
    }

    void BuyFonct(int Val, UnityEvent BuyFonct = null)
    {
        LvlItemsMan.AddItemsMan(-Val, LevelCounter.ItemType.Gems, BuyFonct);
    }

    private void Update()
    {
        Player = PlaMan.GetMC();
    }

    private void OpenSpeItem()
    {
        if(Items.Count > 0)
        {
            for (int i = 0; i < Items.Count; i++)
            {
                UseItemButtons[i].gameObject.SetActive(true);

                UseButtImgs[i].sprite = SpeItems[i].Itemimg;

                UseItemsTexts[i].text = Items[SpeItems[i]].ToString();
                UseItemFon(i);
            }
            for (int Num = Items.Count; Num < UseItemButtons.Length; Num++)
            {
                UseItemButtons[Num].gameObject.SetActive(false);
                UseItemButtons[Num].onClick.RemoveAllListeners();
            }
        }
        else
        {
            for (int Num = 0; Num < UseItemButtons.Length; Num++)
            {
                UseItemButtons[Num].gameObject.SetActive(false);
                UseItemButtons[Num].onClick.RemoveAllListeners();
            }
        }
    }

    private void UseItemFon(int Num)
    {
        UseItemButtons[Num].onClick.RemoveAllListeners();
        UseItemButtons[Num].onClick.AddListener(() => UseItem(SpeItems[Num], UseItemButtons[Num], Num));
    }

    private void UseItem(InGameItemsDataMan.InGameItems Item, Button EventButt, int ButtNum)
    {
        StarsMan.CallItemXTomeEff(Item.ItemName);
        Items[Item]--;
        OpenSpeItem();

        if (Items[Item] <= 0)
        {
            Items.Remove(Item);
            SpeItems.Remove(Item);
            return;
        }
        ItemsCD(EventButt, Item, ButtNum);
        return;
    }


    private IEnumerator ItemsCD(Button EventButt, InGameItemsDataMan.InGameItems Item, int ButtNum)
    {
        EventButt.interactable = false;
        for (int i = 0; i < Item.ItemCD; i++)
        {
            int CDVal = Item.ItemCD;
            ItemsCDTexts[ButtNum].text = (CDVal - i).ToString();
            yield return new WaitForSeconds(1);
        }
        ItemsCDTexts[ButtNum].text = "";
        EventButt.interactable = true;
    }

    //=================Items Buy Section ==================

    private void SetBuySecItemsData()
    {
        foreach(Button Butt in BuyItemsButtons)
        {
            BuyItemsButtImgs.Add(Butt.GetComponentInChildren<Image>());
            BuyItemsButtTexts.Add(Butt.GetComponentInChildren<TextMeshProUGUI>());
        }

        foreach(Image Butt in ItemsBuyed)
        {
            ItemsBuyedImgs.Add(Butt.GetComponentInChildren<Image>());
            ItemsBuyedText.Add(Butt.GetComponentInChildren<TextMeshProUGUI>());
        }
        foreach(Button Butt in AddItemNumButts)
            AddItemNumButtsTexts.Add(Butt.GetComponentInChildren<TextMeshProUGUI>());

        BuyItemButtCostText = BuyItemButt.GetComponentInChildren<TextMeshProUGUI>();
    }

    List<Image> BuyItemsButtImgs = new List<Image>();
    List<TextMeshProUGUI> BuyItemsButtTexts = new List<TextMeshProUGUI>();

    public void OpenBuyItems()
    {
        CloseBuyItemsPnlButt.onClick.RemoveAllListeners();
        CloseBuyItemsPnlButt.onClick.AddListener(() => CloseItemsPnl());
        UpBarAnim(true);
        StartAnim(BuyItemPanelAnim);

        for (int i = 0; i < BuyItemsButtons.Length; i++)
        {
            BuyItemsButtImgs[i].sprite = ItemsData.InGameItemsData[i].Itemimg;
            LvlItemsMan.GemsCheckVal(ItemsData.InGameItemsData[i].ItemCost, BuyItemsButtTexts[i]);
            SetButtEvent(i);
        }

        SetEffButtSys();

        int BaseVal = 30;
        if(HpButtNum < MaxFullHpEff)
        {
            AddFullHpButt.gameObject.SetActive(true);
            AddFullHpButt.onClick.RemoveAllListeners();
            AddFullHpButt.onClick.AddListener(() => AddFullHpEffNum(BaseVal * HpButtNum));

            LvlItemsMan.GemsCheckVal(BaseVal + (BaseVal * HpButtNum), FullHpCostText);
        }
        else
        {
            AddFullHpButt.gameObject.SetActive(false);
        }

        PauseMan.PauseSys(false, true);

        for (int i = 0; i < AddItemNumButts.Length; i++)
        {
            if (i != MinItems + SpeItemsNum)
                AddItemNumButts[i].gameObject.SetActive(false);
            else
                AddItemNumButts[i].gameObject.SetActive(true);
        }

        for (int i = 0; i < HpButtNum; i++)
            FullHpEffImgs[i].gameObject.SetActive(true);
        for(int i = HpButtNum; i < FullHpEffImgs.Length; i++)
            FullHpEffImgs[i].gameObject.SetActive(false);

        ItemInfo(ItemsData.InGameItemsData[0]);
        BuyItemsButtons[0].Select();
        BuyItemsRangeCheck();
    }

    List<Image> ItemsBuyedImgs = new List<Image>();
    List<TextMeshProUGUI> ItemsBuyedText = new List<TextMeshProUGUI>();
    private void BuyItemsRangeCheck()
    {
        if (SpeItems.Count > 0)
        {
            for (int i = 0; i < SpeItems.Count; i++)
            {
                ItemsBuyed[i].gameObject.SetActive(true);
                ItemsBuyedImgs[i].sprite = SpeItems[i].Itemimg;
                ItemsBuyedText[i].text = Items[SpeItems[i]] + "/" + MaxPerItem.ToString();
            }
            for (int Num = SpeItems.Count; Num < ItemsBuyed.Length; Num++)
            {
                ItemsBuyed[Num].gameObject.SetActive(false);
                ItemsBuyed[Num].sprite = null;
                ItemsBuyedText[Num].text = "";
            }
        }
        else
        {
            for (int Num = 0; Num < ItemsBuyed.Length; Num++)
            {
                ItemsBuyed[Num].gameObject.SetActive(false);
                ItemsBuyed[Num].sprite = null;
                ItemsBuyedText[Num].text = "";
            }
        }
    }

    List<TextMeshProUGUI> AddItemNumButtsTexts = new List<TextMeshProUGUI>();
    private void SetEffButtSys()
    {
        if(MinItems + SpeItemsNum < AddItemNumButts.Length)
        {
            int CostBaseVal = 30;
            int Val = CostBaseVal + (CostBaseVal * SpeItemsNum);
            TextMeshProUGUI Text = AddItemNumButtsTexts[SpeItemsNum + MinItems];
            UnityEvent Event = new UnityEvent();
            LvlItemsMan.GemsCheckVal(Val, Text);

            Event.AddListener(() => AddSpeItemEffNum(Val));

            AddItemNumButts[SpeItemsNum].onClick.AddListener(Event.Invoke);
        }
    }

    private void AddFullHpEffNum(int Cost)
    {
        UnityEvent Event = new UnityEvent();
        Event.AddListener(AddFullHpVal);
        BuyFonct(Cost, Event);
    }

    private void AddSpeItemEffNum(int Cost)
    {
        UnityEvent Event = new UnityEvent();
        Event.AddListener(AddSpeItemsVal);
        BuyFonct(Cost, Event);
    }

    private void AddFullHpVal()
    {
        HpButtNum++;
        PauseMan.AddFullHpEffNum();
    }

    private void AddSpeItemsVal()
    {
        SpeItemsNum++;
    }

    private void SetButtEvent(int Num)
    {
        BuyItemsButtons[Num].onClick.AddListener(() => ItemInfo(ItemsData.InGameItemsData[Num]));
    }

    TextMeshProUGUI BuyItemButtCostText;
    private void ItemInfo(InGameItemsDataMan.InGameItems Item)
    {
        BuyItemButt.onClick.RemoveAllListeners();
        RemoveItemButt.gameObject.SetActive(false);
        RemoveItemButt.onClick.RemoveAllListeners();

        TranslateText(ItemNameText, "_" + Item.ItemName);
        TranslateText(ItemDescText, Item.ItemName + ".desc");
        ItemImg.sprite = Item.Itemimg;
        LvlItemsMan.GemsCheckVal(Item.ItemCost * HpButtNum, CostText);

        BuyItemButt.onClick.AddListener(() => BuyItems(Item.ItemName, false, Item));
        BuyItemButtCostText.text = Item.ItemCost.ToString();

        if(SpeItems.Count > 0)
        {
            foreach (InGameItemsDataMan.InGameItems SpeData in SpeItems)
            {
                if(Item == SpeData)
                {
                    RemoveItemButt.gameObject.SetActive(true);
                    RemoveItemButt.onClick.AddListener(() => RemoveItemEvent(Item));
                    break;
                }
            }
        }
    }

    private void BuyItems(string Item, bool IsNotBuyFonct = false, InGameItemsDataMan.InGameItems ItemData = null)
    {
        UnityEvent Event = new UnityEvent();
        Event.AddListener(() => AddItemEvent(Item));

        if (!IsNotBuyFonct)
        {
            if (SpeItems.Count <= MinItems + SpeItemsNum)
            {
                int Value = 0;
                for (int i = 0; i < SpeItems.Count; i++)
                {
                    if (Item == SpeItems[i].ItemName)
                    {
                        if (Items[SpeItems[i]] >= MaxPerItem)
                        {
                            Value = SpeItems[i].ItemCost;
                            LvlItemsMan.NoticeTextAction("_You reached max item number!");
                            return;
                        }
                    }
                }

                if (LvlItemsMan.GemsCheckVal(Value, null))
                    BuyFonct(Value, Event);
            }
            else
                LvlItemsMan.NoticeTextAction("_You reached max item number!");
        }
        else Event.Invoke();
        if (ItemData != null)
            ItemInfo(ItemData);
    }

    private void AddItemEvent(string Item)
    {
        bool CantAdd = false;
        for (int i = 0; i < SpeItems.Count; i++)
        {
            if (Item == SpeItems[i].ItemName)
            {
                if (Items[SpeItems[i]] <= MaxPerItem)
                {
                    Items[SpeItems[i]]++;
                    CantAdd = true;
                }
            }
        }

       
        if (!CantAdd)
        {
            for (int i = 0; i < ItemsData.InGameItemsData.Length; i++)
            {
                if (Item == ItemsData.InGameItemsData[i].ItemName)
                {
                    SpeItems.Add(ItemsData.InGameItemsData[i]);
                    Items.Add(ItemsData.InGameItemsData[i], 1);
                }
            }
        }
        OpenSpeItem();
        BuyItemsRangeCheck();
    }

    private void RemoveItemEvent(InGameItems ItemData)
    {
        string Item = ItemData.ItemName;
        ItemInfo(ItemData);
        for (int i = 0; i < SpeItems.Count; i++)
        {
            if (Item == SpeItems[i].ItemName)
            {
                if (Items[SpeItems[i]] <= MaxPerItem)
                {
                    Items[SpeItems[i]]--;
                    LvlItemsMan.AddItemsMan(SpeItems[i].ItemCost, LevelCounter.ItemType.Gems);
                }
            }
        }

        for (int i = 0; i < SpeItems.Count; i++)
        {
            if (Item == SpeItems[i].ItemName)
            {
                if (Items[SpeItems[i]] <= 0)
                {
                    Items.Remove(SpeItems[i]);
                    SpeItems.RemoveAt(i);
                }
            }
        }

        OpenSpeItem();
        BuyItemsRangeCheck();
    }

    private void CloseItemsPnl()
    {
        StartAnim(CloseBuyItemsPnl);
        UpBarAnim(false);
        PauseMan.PauseSys(false, false);
    }

    public bool IsCanAddItem(InGameItemsDataMan.InGameItems Item)
    {
        bool CanAdd = true;

        if (SpeItems.Count <= MinItems + SpeItemsNum)  // Only 4 Items That Can Be Crafted{
        {
            for (int i = 0; i < SpeItems.Count; i++)
            {
                if (Item == SpeItems[i])
                {
                    if (Items[Item] >= MaxPerItem)
                    {
                        CanAdd = false;
                        break;
                    }
                }
            }
        }
        else
            CanAdd = false;
        return CanAdd;
    }

    public void AddItem(string Item) // Called From InGameItems
    {
        BuyItems(Item, true);
    }


    private void TranslateText(TranslatorText Text, string Key)
    {
        Text.ReadTextFile(null, Key);
    }
}
