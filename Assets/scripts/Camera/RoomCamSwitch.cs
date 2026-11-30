using System.Collections.Generic;
using UnityEngine;

public class RoomCamSwitch : MonoBehaviour
{
    private bool InRoom;
    private LevelCounter ItemsMan;
    private LvlCamManager CamMan;

    private Transform CheckPoint;

    [SerializeField] PolygonCollider2D RoomCamColl;
    [SerializeField] private Collider2D[] EnterRoomColl;
    [SerializeField] Collider2D[] CheckPoints;

    [Header("If There is RoomParts lim In The Room")]
    [SerializeField] private Collider2D[] PartsLim;

    [Header("Room Cam Values")]
    [SerializeField] private float NorCamVal;
    [SerializeField] private float OnAttVal;


    [Header("If There Is Objs To InterWith")]
    public List<InGamePointerObjData> interObjData = new List<InGamePointerObjData>();

    List<RoomCamSwitch> Rooms = new List<RoomCamSwitch>();

    BoxCollider2D BoxColl;
    PlayerManager PlaMan;
    private void Start()
    {
        if(BoxColl == null) BoxColl = GetComponent<BoxCollider2D>();
        if(CheckPoints.Length > 0)
        {
            for (int i = 0; i < CheckPoints.Length; i++)
            {
                CheckPoints[i].gameObject.AddComponent<CheckPointSys>();
                CheckPoints[i].gameObject.GetComponent<CheckPointSys>().SetRoomData(this);
            }
        }

        if (PartsLim.Length > 0)
            for (int i = 0; i < PartsLim.Length; i++)
                PartsLim[i].gameObject.AddComponent<PartsLimSys>();
        if(ItemsMan == null)
            ItemsMan = FindObjectOfType<LevelCounter>();

        PlaMan = FindObjectOfType<PlayerManager>();
        CamMan = FindObjectOfType<LvlCamManager>();

        RoomCamSwitch[] rooms = FindObjectsOfType<RoomCamSwitch>();
        for (int i = 0; i < rooms.Length; i++)
            if (rooms[i] != this)
                Rooms.Add(rooms[i]);

        if(EnterRoomColl.Length > 0)
        {
            for(int i = 0; i < EnterRoomColl.Length; i++)
            {
                PlaMan.SetRoomEnterColl(EnterRoomColl[i]);
                EnterRoomCollSys Data = EnterRoomColl[i].gameObject.AddComponent<EnterRoomCollSys>();
                Data.SetRoomData(this);
            }
        }
    }

    private void Update()
    {
        if (CantDetect)
        {
            if (interObjData.Count > 0)
                for (int i = 0; i < interObjData.Count; i++)
                    interObjData[i].InRoomObj(true);
        }
    }

    public bool CantDetect;
    public List<GameObject> InRoomObjects = new List<GameObject>();

    private void StartScanSystem()
    {
        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = false;

        Collider2D[] results = new Collider2D[50];

        int count = GetComponent<Collider2D>().Overlap(filter, results);

        for(int i = 0; i < count; i++)
        {
            var other = results[i];
            if (other == null) continue;

            var data = PlaMan.GetPoolObjectInGameData(other.gameObject);
            AddObject(other.gameObject);
        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        bool CantAdd = false;
        PlayerManager.ObjectData Data = PlaMan.GetPoolObjectInGameData(other.gameObject);
        if(Data != null) if(Data.Proj != null) ProjList.Add(other.gameObject);

        if(InRoomObjects.Count > 0)
            if (InRoomObjects.Contains(other.gameObject))
                CantAdd = true;

        if (!CantAdd)
        {
            AddObject(other.gameObject);
        }
     }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (ProjList.Count > 0)
            for(int i = 0; i < ProjList.Count; i++) 
                if(ProjList[i].gameObject == other.gameObject){
                   PlaMan.GetPoolObjectInGameData(other.gameObject).Proj.NotInRoomDestProj();
                   ProjList.Remove(other.gameObject);
                 } 

        if (InRoomObjects.Count > 0)
            if (InRoomObjects.Contains(other.gameObject))
                InRoomObjects.Remove(other.gameObject);
    }
    public List<GameObject> ProjList = new List<GameObject>();

    public void PlayerInRoom()
    {
        RoomCamColl.gameObject.SetActive(true);
        BoxColl.enabled = true;
        if (PartsLim.Length <= 0)
            CamMan.SetCamColl(RoomCamColl);
        PlaMan.SetCamSett(NorCamVal, OnAttVal);
    }

    public void AddObject(GameObject Coll)
    {
        bool CanAdd = true;
        PlayerManager.ObjectData Data = GetObjData(Coll);

        if(Data != null)
        {
            if (Data.PointerData != null)
            {
                Data.PointerData.InRoomObj(true);
            }
            if (Data.EneHp != null)
                CanAdd = true;
            if (Data.Hp != null)
                CanAdd = true;
        }
        if (CanAdd)
            InRoomObjects.Add(Coll);
    }

    public PlayerManager.ObjectData GetObjData(GameObject Obj)
    {
        return PlayerManager.instance.GetPoolObjectInGameData(Obj);
    }

    public void EnableRoom()
    {
        StartScanSystem();
    }

    public void DisableRoom()
    {
        if(InRoomObjects.Count > 0)
            foreach(GameObject Obj in InRoomObjects)
            {
                PlayerManager.ObjectData Data = PlaMan.GetPoolObjectInGameData(Obj);
                if(Data != null)
                    if (Data.PointerData != null)
                        Data.PointerData.InRoomObj(false);
            }
        this.gameObject.SetActive(false);
        InRoomObjects.Clear();
    }

    public void SetCheskPoint(Transform Pos)
    {
        CheckPoint = Pos;
        if(PlaMan == null) PlaMan = FindObjectOfType<PlayerManager>();

        if (CheckPoint != null)
            PlaMan.SetCheckPoint(CheckPoint.transform);
    }

    //--------------------Gadgets In Room System-----------------------
    public bool ObjectInRoom(GameObject Object)
    {
        return InRoomObjects.Contains(Object);
    }
}


public class CheckPointSys : MonoBehaviour
{
    RoomCamSwitch Room;

    public void SetRoomData(RoomCamSwitch room)
    {
        Room = room;

        Collider2D Col = GetComponent<Collider2D>();

        if (Col != null)
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.useTriggers = false;

            Collider2D[] results = new Collider2D[200];

            int count = Col.Overlap(filter, results);

            for (int i = 0; i < count; i++)
            {
                var other = results[i];
                if (other == null) continue;

                if (other.gameObject.CompareTag("Follow Cam"))
                {
                    if(Room != null) Room.SetCheskPoint(transform.GetChild(0).transform);
                    break;
                }
            }

        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Follow Cam"))
        {
            if(Room != null) Room.SetCheskPoint(transform.GetChild(0).transform);
        }
    }
}

public class PartsLimSys : MonoBehaviour
{
    LvlCamManager CamMan;
    PolygonCollider2D Coll;

    private void Start()
    {
        CamMan = FindObjectOfType<LvlCamManager>();
        Coll = GetComponentInChildren<PolygonCollider2D>();
        Coll.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Follow Cam"))
        {
            CamMan.SetCamColl(Coll);
        }
    }
}

public class EnterRoomCollSys : MonoBehaviour
{
    public RoomCamSwitch RoomData;

    Collider2D Col;
    private void StartScanSystem()
    {
        Col = GetComponent<Collider2D>();

        if (Col != null)
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.useTriggers = false;

            Collider2D[] results = new Collider2D[200];

            int count = Col.Overlap(filter, results);

            for (int i = 0; i < count; i++)
            {
                var other = results[i];
                if (other == null) continue;

                if (other.gameObject.CompareTag("Follow Cam"))
                {
                    RoomData.gameObject.SetActive(true);
                    PlayerManager.instance.SetRoomData(RoomData);
                    break;
                }
            }

        }
    }

    public void SetRoomData(RoomCamSwitch Room)
    {
        RoomData = Room;
        RoomData.gameObject.SetActive(false);
        StartScanSystem();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Follow Cam"))
        {
            RoomData.gameObject.SetActive(true);
            PlayerManager.instance.SetRoomData(RoomData);
        }
    }
}
