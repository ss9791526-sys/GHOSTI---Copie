using System.Collections;
using System.Collections.Generic;
using static InGameItemsMan;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static ShopSection;
using UnityEngine.Rendering;

public class ShopOfferHolder : MonoBehaviour
{
    [SerializeField] Button OpenOfferButt;
    [SerializeField] TranslatorText OfferNameText;
    [SerializeField] Image OfferBackG;

    [SerializeField] Button[] OfferItemsButt, CostValButt;
    [SerializeField] GridLayoutGroup Offersgridlayout;
    [SerializeField] Vector2 OffersGridScale;

    [SerializeField]
    List<LevelCounter.RewData> CostItems = new List<LevelCounter.RewData>(),
        OfferItems = new List<LevelCounter.RewData>();

    [Space]
    private List<RewButtCheckList> OfferItemsData = new List<RewButtCheckList>(), CostData = new List<RewButtCheckList>();
    [Range(0, 3)]
    int MaxCount = 0;

    InGameItemsMan ItemsMan;
    ShopSection ShopMan;
    public void Initialize(OfferData Data)
    {
        CostItems = Data.CostItems;
        OfferItems = Data.OfferItems;
        if(ItemsMan == null) ItemsMan = FindObjectOfType<InGameItemsMan>();
        if(ShopMan == null) ShopMan = FindObjectOfType<ShopSection>();

        OfferItemsData = ItemsMan.GetRewButtData(OfferItemsButt);
        CostData = ItemsMan.GetRewButtData(CostValButt);

        ItemsMan.ItemDataCheck(CostItems, CostData, false, FinishingScreenAnimation.RewType.none, false, null, true);
        ItemsMan.ItemDataCheck(OfferItems, OfferItemsData , false, FinishingScreenAnimation.RewType.none, false, null, false);

        MaxCount = OfferItems.Count;
        Offersgridlayout.cellSize = new Vector3(OffersGridScale.x / MaxCount, OffersGridScale.y / MaxCount);
        OfferNameText.ReadTextFile(null, Data.OfferName);

        OpenOfferButt.onClick.RemoveAllListeners();
        OpenOfferButt.onClick.AddListener(() => ShopMan.SelData(Data));
        OfferBackG.sprite = Data.BackG;
    }
}
