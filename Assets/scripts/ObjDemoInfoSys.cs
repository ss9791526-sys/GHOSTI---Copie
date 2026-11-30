using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjDemoInfoSys : MonoBehaviour
{
    [SerializeField] private ObjsDataScrObj Data;
    [SerializeField] ObjType objType;

    public enum ObjType
    {
        PlayerXNPCXEnemy,
        Demo
    }

    private bool InRange;

    void OnTriggerEnter2D(Collider2D Coll)
    {
        GameObject Player = PlayerManager.instance.GetMC();
        if (Coll.gameObject == Player)
        {
            if (!InRange)
                InGameItemsMan.instance.SetObjData(Data, objType);
            InRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D Coll)
    {
        GameObject Player = PlayerManager.instance.GetMC();
        if (Coll.gameObject == Player)
        {
            if (InRange)
            {
                if (objType == ObjType.Demo)
                    InGameItemsMan.instance.DemoNotOnRange(Data);
            }
            InRange = false;
        }
    }
}
