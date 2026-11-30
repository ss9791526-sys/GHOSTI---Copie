using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class InGamePointerObjData : MonoBehaviour
{
    [SerializeField] private PauseLvlMan.ObjsType objType;
    [Space]
    [SerializeField] public bool IsObjTargSys;
    [SerializeField] Sprite ObjImg;

    [Space]
    [SerializeField] bool IsPointerSys;
    [SerializeField] Sprite PointerImg;

    SpriteRenderer Sprite;

    private List<GameObject> ChildCountList = new List<GameObject>();
    bool Initialize;
    PauseLvlMan PauseMan;

    private void OnEnable()
    {
       if(!Initialize)
       {
         if(transform.childCount > 0) for(int i = 0; i < transform.childCount; i++) ChildCountList.Add(transform.GetChild(i).gameObject);

         if (Sprite == null) Sprite = GetComponent<SpriteRenderer>();
            PauseMan = FindObjectOfType<PauseLvlMan>();
         Initialize = true;
       }
    }

    public bool isactive, isActive;
    public void SetObjActiveSys(bool Active)
    {
        isActive = Active;
    }

    private void Update()
    {
      if(PauseMan == null) PauseMan = FindObjectOfType<PauseLvlMan>();

      if(Inroom)
        if(!isactive && isActive || isactive && !isActive) 
            PauseMan.SetInGameTargSimple(this.gameObject, isActive, objType, 
                IsPointerSys, PointerImg, IsObjTargSys, ObjImg);

        isactive = isActive;
    }

    public bool Inroom;
    public void InRoomObj(bool InRoom)
    {
      if(PauseMan == null) PauseMan = FindObjectOfType<PauseLvlMan>();

        Inroom = InRoom;
        if(InRoom)
            PauseMan.SetInGameTargSimple(this.gameObject, isactive, objType, 
                IsPointerSys, PointerImg, IsObjTargSys, ObjImg);
    }

    public void OnGrassEffect(bool IsGrassEff)
    {
        if (objType != PauseLvlMan.ObjsType.EnemyXDanger)
        {
            if (IsGrassEff)
            {
                isactive = false;
                if (ChildCountList.Count > 0) for (int i = 0; i < ChildCountList.Count; i++) ChildCountList[i].SetActive(false);
            }
            else
            {
                isactive = true;
                if (ChildCountList.Count > 0) for (int i = 0; i < ChildCountList.Count; i++) ChildCountList[i].SetActive(true);
            }
        }
    }

    public void SetType(PauseLvlMan.ObjsType Type)   // For Miss Steps Sys
    {
        objType = Type;
    }

    private void OnDisable()
    {

      if(PauseMan == null) PauseMan = FindObjectOfType<PauseLvlMan>(); 
        PauseMan.SetInGameTarg(this.gameObject, false, objType);
    }
}
