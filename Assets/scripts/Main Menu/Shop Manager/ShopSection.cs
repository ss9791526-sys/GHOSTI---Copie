using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using static InGameItemsMan;

public class ShopSection : MonoBehaviour
{
    [SerializeField] private ObjsAnimManager OpenPnlAnim, ClosePnlAnim;
    [SerializeField] private Button OpenSecButt, CloseSecButt;
    [SerializeField] ShopOfferHolder OfferPref;
    [SerializeField] List<OfferData> Offers;
    [SerializeField] GameObject OffersHolder;

    [Header("OfferData Sec")]
    [SerializeField] GameObject OfferDescPnl;
    [SerializeField] Image OfferBackG;
    [SerializeField] TranslatorText OfferNameText;
    [SerializeField] Button CloseOfferButt, BuyOfferButt;
    [SerializeField] Button[] OfferItemsButt, CostValButt;
    [SerializeField] GridLayoutGroup Offersgridlayout;
    [SerializeField] Vector2 OffersGridScale;
    public List<RewButtCheckList> OfferItemsData = new List<RewButtCheckList>(), CostData = new List<RewButtCheckList>();


    public static ShopSection instance;

    private void Awake()
    {
        instance = this;
        StartAnim(ClosePnlAnim);
        OfferDescPnl.SetActive(false);
    }

    private void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    [System.Serializable]
    public class OfferData
    {
        public string OfferName;

        public List<LevelCounter.RewData> CostItems, OfferItems;
        public Sprite BackG;
    }

    InGameItemsMan ItemsMan;
    LevelCounter LvlMan;
    private void Start()
    {
        CloseSecButt.onClick.RemoveAllListeners();
        CloseSecButt.onClick.AddListener(() => StartAnim(ClosePnlAnim));

        OpenSecButt.onClick.RemoveAllListeners();
        OpenSecButt.onClick.AddListener(OpenSecSys);

        if(ItemsMan == null) ItemsMan = FindObjectOfType<InGameItemsMan>();
        if(LvlMan == null) LvlMan = FindObjectOfType<LevelCounter>();

        OfferItemsData = ItemsMan.GetRewButtData(OfferItemsButt);
        CostData = ItemsMan.GetRewButtData(CostValButt);

        foreach(OfferData data in Offers)
        {
            GameObject OfferObj = Instantiate(OfferPref.gameObject, transform.position, Quaternion.identity);
            ShopOfferHolder offer = OfferObj.GetComponent<ShopOfferHolder>();
            offer.Initialize(data);
            OfferObj.transform.SetParent(OffersHolder.transform);
            OfferObj.transform.localScale = Vector3.one;
        }

    }

    private void OpenSecSys()
    {
        StartAnim(OpenPnlAnim);
    }

    [Range(0, 3)]
    int MaxCount = 0;
    public void SelData(OfferData data)
    {
        ItemsMan.ItemDataCheck(data.CostItems, CostData, false, FinishingScreenAnimation.RewType.none, false, null,
            true);
        ItemsMan.ItemDataCheck(data.OfferItems, OfferItemsData);

        OfferDescPnl.SetActive(true);
        CloseOfferButt.onClick.RemoveAllListeners();
        CloseOfferButt.onClick.AddListener(() => OfferDescPnl.SetActive(false));

        BuyOfferButt.onClick.RemoveAllListeners();
        //Buy System Hre
        UnityEvent BuyEvent = new UnityEvent();
        BuyEvent.AddListener(() => LvlMan.SetRewards(data.OfferItems, null, false));
        BuyEvent.AddListener(() => OfferDescPnl.SetActive(false));

        BuyOfferButt.onClick.AddListener(() => LvlMan.BuyFonct(data.CostItems, BuyEvent));
        OfferNameText.ReadTextFile(null, data.OfferName);
        OfferBackG.sprite = data.BackG;

        MaxCount = data.OfferItems.Count;
        Offersgridlayout.cellSize = new Vector3(OffersGridScale.x / MaxCount, OffersGridScale.y / MaxCount);
    }

}
