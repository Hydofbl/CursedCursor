using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class RoomInfo
{
    public GameObject RoomPref;
    public int X;
    public int Y;
}

public class DungeonController : MonoBehaviour
{
    public GameObject[] RoomPrefs;
    public List<Room> LoadedRooms = new List<Room>();

    [Header("Virtual Camera")]
    [SerializeField] private CinemachineVirtualCamera virtualCamera;
    [SerializeField] private CinemachineBrain brain;

    public Room CurrentRoom
    {
        get
        {
            return _currentRoom;
        }
        set
        {
            if (!value || value == _currentRoom || RunProgress.Choosing) return;
            if (_currentRoom)
            {
                if (InTransition || _currentRoom.Status != RoomStatus.cleared ||
                    !_currentRoom.DoorList.Exists(d => d.IsOpen && d.ConnectedRoom == value)) return;
                _currentRoom.CloseDoors();
            }
            _currentRoom = value;
            InTransition = true;
            RunProgress.EnterRoom();
            StartCoroutine(MoveCameraToRoom(value));
        }
    }

    private Room _currentRoom;
    private RoomInfo _currentRoomData;
    private Queue<RoomInfo> _loadRoomQueue = new Queue<RoomInfo>();

    private bool _isLoadingRoom = false;
    private bool _isUnconnectedDoorsRemoved = false;

    private DungeonGenerationData _dungeonData;
    private Encounter[] _encounters;
    private int _completedEncounters;
    private Room _fileRoom;
    // Reclaiming a known file silences the shadow for this level too.
    internal bool ShadowActive => RunProgress.Copy && SceneManager.GetActiveScene().buildIndex == 2 &&
        _fileRoom && _fileRoom.Status != RoomStatus.cleared;
    public bool HasKey { get; private set; }
    public bool InTransition { get; private set; } = true;

    public int TotalEnemyCount = 0;

    public int CurrentEnemyCount { get; set; }

    public static DungeonController Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Update()
    {
        UpdateRoomQueue();
    }

    public void SetEncounters(DungeonGenerationData dungeonData, Encounter[] encounters)
    {
        _dungeonData = dungeonData;
        _encounters = encounters;
    }

    #region Map Generation
    void UpdateRoomQueue()
    {
        if (_isLoadingRoom)
        {
            return;
        }

        if (_loadRoomQueue.Count == 0)
        {
            if (!_isUnconnectedDoorsRemoved)
            {
                _isUnconnectedDoorsRemoved = true;
                RemoveUnconnectedDoors();
                ConnectDoors();
                AssignEncounters();
                CurrentRoom = LoadedRooms.Find(room => room.X == 0 && room.Y == 0);
            }

            return;
        }

        _currentRoomData = _loadRoomQueue.Dequeue();
        _isLoadingRoom = true;

        LoadRoom(_currentRoomData);
    }

    public void AddRoom(RoomInfo roomInfo)
    {
        if (DoesRoomExist(roomInfo))
        {
            return;
        }

        RoomInfo newRoomData = new RoomInfo();
        newRoomData.RoomPref = RoomPrefs[UnityEngine.Random.Range(0, RoomPrefs.Length)];
        newRoomData.X = roomInfo.X;
        newRoomData.Y = roomInfo.Y;

        _loadRoomQueue.Enqueue(newRoomData);
    }

    void LoadRoom(RoomInfo roomInfo)
    {
        GameObject newRoomInfo = Instantiate(roomInfo.RoomPref);

        if (newRoomInfo.TryGetComponent<Room>(out Room room))
        {
            RegisterRoom(room);
        }
        else
        {
            Destroy(newRoomInfo);
            _isLoadingRoom = false;
        }
    }

    public void RegisterRoom(Room room)
    {
        room.transform.position = new Vector3(
            _currentRoomData.X * room.Width,
            _currentRoomData.Y * room.Height,
            0
        );

        room.X = _currentRoomData.X;
        room.Y = _currentRoomData.Y;
        room.transform.parent = transform;

        if(room.X == 0 && room.Y == 0)
        {
            room.IsStartingRoom = true;
        }

        _isLoadingRoom = false;

        LoadedRooms.Add(room);
    }

    public void RemoveUnconnectedDoors()
    {
        LoadedRooms.ForEach(room => room.RemoveUnconnectedDoors());
    }

    public void ConnectDoors()
    {
        LoadedRooms.ForEach(room => room.ConnectDoors());
    }
    #endregion

    public bool DoesRoomExist(RoomInfo info)
    {
        return DoesRoomExist(info.X, info.Y);
    }

    public bool DoesRoomExist(int x, int y)
    {
        return _loadRoomQueue.Any(info => info.X == x && info.Y == y) || LoadedRooms.Find(room => room.X == x && room.Y == y);
    }

    public Room GetRoom(int x, int y)
    {
        return LoadedRooms.Find(room => room.X == x && room.Y == y);
    }

    IEnumerator MoveCameraToRoom(Room room)
    {
        virtualCamera.Follow = room.transform;

        // Allow damping to finish before accepting an attack in the new room.
        yield return null;
        float deadline = Time.time + Mathf.Max(0.5f, brain.m_DefaultBlend.m_Time);
        while (Time.time < deadline && Vector2.Distance(brain.transform.position, room.transform.position) > 0.25f)
            yield return null;
        InTransition = false;
        if (room.Status == RoomStatus.undiscovered)
        {
            room.SpawnEnemies(_dungeonData, room.Encounter);
        }
        else if (room.Status.Equals(RoomStatus.cleared))
        {
            room.OpenDoors();
        }
    }

    private void AssignEncounters()
    {
        int count = LoadedRooms.Count;
        bool tutorial = _encounters[0].IsPassive;
        for (int i = 0; i < count; i++)
        {
            Room room = LoadedRooms[i];
            room.Role = i == 0 ? RoomRole.Start :
                i == count - 4 ? RoomRole.Junction :
                i == count - 3 ? RoomRole.Key :
                i == count - 2 ? RoomRole.File :
                i == count - 1 ? RoomRole.Guardian : RoomRole.Passage;
            if (room.Role == RoomRole.File) _fileRoom = room;
            room.Encounter = _encounters[tutorial && i > 0 ? i + 1 : i];
        }
        TotalEnemyCount = _encounters.Sum(encounter => encounter.EnemyCount);
        CurrentEnemyCount = TotalEnemyCount;

        IngameUIManager.Instance.SetTotalEnemy(TotalEnemyCount);
        IngameUIManager.Instance.SetCurrentEnemy(CurrentEnemyCount);
    }

    internal void CompleteEncounter(Room room)
    {
        if (room != CurrentRoom || room.Status == RoomStatus.cleared) return;
        _completedEncounters++;
        if (room.IsStartingRoom && room.Encounter.IsPassive && _completedEncounters == 1)
        {
            room.Encounter = _encounters[1];
            room.SpawnEnemies(_dungeonData, room.Encounter);
            return;
        }

        bool mutedShadow = room == _fileRoom && ShadowActive;
        room.Status = RoomStatus.cleared;
        if (room.Role == RoomRole.Key) HasKey = true;
        if (room.Role == RoomRole.File)
        {
            int previousFiles = RunProgress.Files;
            RunProgress.RecoverFile();
            // Keep the shield and card unlock messages on their first recovery.
            bool unlockedReward = RunProgress.Files > previousFiles && RunProgress.Files <= 2;
            if (mutedShadow && !unlockedReward) PermissionPanel.Notify("run.shadowMuted");
        }
        if (room.Role == RoomRole.Guardian && HasKey)
        {
            GameManager.Instance.ChangeState(GameState.LevelEnd);
            return;
        }
        if (_completedEncounters == 2) RunProgress.OfferCards(room.OpenDoors);
        else room.OpenDoors();
    }

    internal void RemoveMissingEnemies(int missing)
    {
        TotalEnemyCount -= missing;
        CurrentEnemyCount -= missing;
        IngameUIManager.Instance.SetTotalEnemy(TotalEnemyCount);
        IngameUIManager.Instance.SetCurrentEnemy(CurrentEnemyCount);
    }
}
