using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GlobalLvlsSecMan : MonoBehaviour
{
    [Header("Notification Section")]
    [SerializeField] private Image NotifImg;

    [Header("InGame Missions Section")]
    [SerializeField] private ObjsAnimManager OpenLvlRewsManAnim;
    [SerializeField] private ObjsAnimManager CloseLvlRewManAnim;
    [SerializeField] private Button OpenLvlsRewdManButt, CloseLvlRewsManButt;
    [SerializeField] private LvlRewardHandler LvlRewHandlerPref;
    [SerializeField] private GameObject LvlRewHandlerObj;
    [SerializeField] private InGameItemsDataMan GameRewards;
    [SerializeField] private string ClaimedKey;
    LevelCounter LvlIteMan;
    private int ReachLvl;

    [Header("For Sanpping Effect")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform contentPanel, sampleListItem;
    [SerializeField] private HorizontalLayoutGroup HLG;
    public LvlRewardHandler[] LvlRewObjs;
    private bool MissionOpened;
    private bool IsSnapped;
    public float SnapForce = 100f, SnapSpeed;
    public int CurrPos;


    private void Start()
    {
        LvlIteMan = FindObjectOfType<LevelCounter>();
        LvlIteMan.GetGlobalLvl(ReachLvl);     // To Set Global Lvl
        CheckForReachLvlRew(ReachLvl);  // Only For Notif Sys Img
        SetLvlRews();
    }

    private void Update()
    {
        if(MissionOpened)
            MovToEff();
    }

    private void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    public void CheckForReachLvlRew(int RewNum)
    {
        for(int i = 0; i <= ReachLvl; i++)
        {
            bool RewClaimed = PlayerPrefs.GetInt(ClaimedKey + i, 0) == 0 ? false : true;
            if (!RewClaimed)       
            {
                if (i > RewNum)    // if The Collected Rew Is Below The Reached Not Claimed Rew, The Scroll Will Face The Small Not Claimed Rew
                {
                    RectTransform Item = LvlRewObjs[i].gameObject.GetComponent<RectTransform>();
                    contentPanel.localPosition = new Vector3(Item.localPosition.x, Item.localPosition.y, contentPanel.localPosition.z);
                    NotifImg.gameObject.SetActive(true);
                    return;
                }
                else
                {
                    NotifImg.gameObject.SetActive(true);
                    return;
                }
            }
        }

        // If all Rewards Claimed
        NotifImg.gameObject.SetActive(false);
    }

    //======================Lvls Rew Section=======================

    private void SetLvlRews()
    {
        if (LvlRewObjs.Length <= 0)
        {
            LvlRewObjs = new LvlRewardHandler[GameRewards.GameLvlRewds.Length];
            for (int i = 0; i < GameRewards.GameLvlRewds.Length; i++)
            {
                GameObject Obj = Instantiate(LvlRewHandlerPref.gameObject, LvlRewHandlerObj.transform.position, Quaternion.identity);
                Obj.transform.parent = LvlRewHandlerObj.transform;
                LvlRewObjs[i] = Obj.GetComponent<LvlRewardHandler>();
            }
        }

        OpenLvlsRewdManButt.onClick.AddListener(OpenSec);
        CloseLvlRewsManButt.onClick.AddListener(() => StartAnim(CloseLvlRewManAnim));
    }

    private void OpenSec()
    {
        LvlIteMan.GetGlobalLvl(ReachLvl);     // To Set Global Lvl
        CheckForReachLvlRew(ReachLvl);  // Only For Notif Sys Img

        for (int i = 0; i < GameRewards.GameLvlRewds.Length; i++)
        {
            LvlRewObjs[i].SetRewData(GameRewards.GameLvlRewds[i], i, ReachLvl, ClaimedKey);
        }

        StartAnim(OpenLvlRewsManAnim);

        OpenLvlsRewdManButt.interactable = false;
        sampleListItem = LvlRewObjs[0].gameObject.GetComponent<RectTransform>();

        RectTransform Item = LvlRewObjs[ReachLvl].gameObject.GetComponent<RectTransform>();
        contentPanel.localPosition = new Vector3(Item.localPosition.x, Item.localPosition.y, contentPanel.localPosition.z);

        //RewardsCollected();
        MissionOpened = true;
    }

    private void MovToEff()
    {
        if (LvlRewObjs != null && LvlRewObjs.Length > 0)
        {
            int currentItem = Mathf.RoundToInt((0 - contentPanel.localPosition.x / (sampleListItem.rect.width + HLG.spacing)));
            CurrPos = currentItem;

            if (scrollRect.velocity.magnitude < 200 && !IsSnapped)
            {
                scrollRect.velocity = Vector2.zero;

                SnapSpeed += SnapForce * Time.deltaTime;
                contentPanel.localPosition = new Vector3(Mathf.MoveTowards(contentPanel.localPosition.x,
                    0 - (currentItem * (sampleListItem.rect.width + HLG.spacing)), SnapSpeed),
                    contentPanel.localPosition.y, contentPanel.localPosition.z);

                for (int i = 0; i < LvlRewObjs.Length; i++)
                {
                    if (currentItem == i)
                    {
                        LvlRewObjs[i].transform.localScale = new Vector3(1, 1, 1);
                    }
                    else
                        LvlRewObjs[i].transform.localScale = new Vector3(.5f, .5f, .5f);
                }

                if (contentPanel.localPosition.x == 0 - (currentItem * (sampleListItem.rect.width + HLG.spacing)))
                    IsSnapped = true;

            }

            if (scrollRect.velocity.magnitude > 200)
            {
                IsSnapped = false;
                SnapSpeed = 0;
            }

            for (int i = 0; i < LvlRewObjs.Length; i++)
            {
                if ((int)CurrPos == i)
                {
                    LvlRewObjs[i].transform.localScale = new Vector3(1, 1, 1);
                }
                else
                    LvlRewObjs[i].transform.localScale = new Vector3(.5f, .5f, .5f);
            }
        }

    }

}
