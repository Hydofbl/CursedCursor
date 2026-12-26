using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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
            Bullets.I.Clear(false);
            Fx.Deaths.Clear();
            Fx.Remains.Clear();
            if (RunPowers.I) RunPowers.I.EnterRoom();
            // A tear only announces the guardian. In every room it would hide the camera.
            if (value.Role == RoomRole.Guardian) Glitch.Kick(.35f + .1f * VirusTuning.LevelIndex, .22f);
            StartCoroutine(MoveCameraToRoom(value));
        }
    }

    private Room _currentRoom;
    private Transform _rail;
    private RoomInfo _currentRoomData;
    private Queue<RoomInfo> _loadRoomQueue = new Queue<RoomInfo>();

    private bool _isLoadingRoom = false;
    private bool _isUnconnectedDoorsRemoved = false;

    private List<DungeonPlanner.Cell> _plan;
    private Room _fileRoom;
    // Reclaiming a known file silences the shadow for this level too.
    internal bool ShadowActive => RunProgress.Copy &&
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

    internal void Build(List<DungeonPlanner.Cell> plan)
    {
        _plan = plan;
        foreach (var cell in plan) AddRoom(new RoomInfo { X = cell.At.x, Y = cell.At.y });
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
            if (_plan == null) return;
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
        Vector2 to = room.transform.position;
        if (!_rail)
        {
            _rail = new GameObject("Camera rail").transform;
            _rail.position = to;
            RoomSides.Attach();
            var follow = virtualCamera.GetCinemachineComponent<CinemachineTransposer>();
            if (follow) follow.m_XDamping = follow.m_YDamping = 0f;
            virtualCamera.Follow = _rail;
            yield return null;
            yield return new WaitForSeconds(.3f);
        }
        else if (Juice.Motion <= 0f)
        {
            _rail.position = to;
            yield return new WaitForSeconds(.1f);
        }
        else
        {
            // Lift the print, push it along, put it down.
            const float over = .18f;
            Vector2 from = _rail.position, way = (to - from).normalized, past = to + way * over;
            GameFeel.Instance.Frame(Vector2.zero, 4.8f, 0f, .1f);
            Sfx.Play(Sound.Swoosh, .2f, .7f);
            yield return new WaitForSeconds(.06f);
            float time = (Mathf.Abs(way.x) > .5f ? .44f : .34f) * (room.Role == RoomRole.Guardian ? 1.35f : 1f);
            for (float t = 0f; t < 1f;)
            {
                t += Mathf.Min(Time.deltaTime, .034f) / time;
                Vector2 before = _rail.position;
                _rail.position = Vector2.Lerp(from, past, Mathf.SmoothStep(0f, 1f, t));
                CursorManager.Instance.Drift = ((Vector2)_rail.position - before) / Mathf.Max(.001f, Time.deltaTime);
                yield return null;
            }
            CursorManager.Instance.Drift = Vector2.zero;
            // A room that is already clean opens while the print is put down. The way you came first.
            if (room.Status == RoomStatus.cleared) room.OpenDoors();
            GameFeel.Instance.Frame(Vector2.zero, 5f, 0f, .14f);
            for (float t = 0f; t < 1f;)
            {
                t += Mathf.Min(Time.deltaTime, .034f) / .14f;
                _rail.position = Vector2.Lerp(past, to, Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }
        }
        InTransition = false;
        if (room.Status == RoomStatus.undiscovered)
        {
            if (!room.NextWave()) CompleteEncounter(room);
        }
        else if (room.Status == RoomStatus.cleared && !room.DoorList.Exists(d => d.IsOpen))
        {
            room.OpenDoors();
        }
    }

    private void AssignEncounters()
    {
        foreach (var cell in _plan)
        {
            Room room = GetRoom(cell.At.x, cell.At.y);
            room.Role = cell.Role;
            room.Waves = cell.Waves.Length == 0 ? Array.Empty<string>() : cell.Waves.Split('|');
            // A short test keeps one enemy in each room and every rule.
            if (QuickTest.Enabled && room.Waves.Length > 0) room.Waves = new[] { room.Waves[0].Substring(0, 1) };
            if (room.Role == RoomRole.File) _fileRoom = room;
        }
        TotalEnemyCount = CurrentEnemyCount = LoadedRooms.Sum(room => room.EnemyTotal);
        ShowEnemies();
    }

    private void ShowEnemies()
    {
        IngameUIManager.Instance.SetTotalEnemy(TotalEnemyCount);
        IngameUIManager.Instance.SetCurrentEnemy(CurrentEnemyCount);
    }

    internal void AddEnemy()
    {
        TotalEnemyCount++;
        CurrentEnemyCount++;
        ShowEnemies();
    }

    internal void CompleteEncounter(Room room)
    {
        if (room != CurrentRoom || room.Status == RoomStatus.cleared || room.NextWave()) return;

        bool mutedShadow = room == _fileRoom && ShadowActive;
        room.Status = RoomStatus.cleared;
        if (room.Role != RoomRole.Guardian && room.Decay) room.Decay.Clean();
        ArenaAds.RoomDone();
        Bullets.I.Clear();
        if (room.Role == RoomRole.Key && !HasKey)
        {
            HasKey = true;
            RunHud.Say("key");
            RunHud.KeyTaken();
            PermissionPanel.Notify("run.keyTaken");
        }
        if (room.Role == RoomRole.File)
        {
            int previousFiles = RunProgress.Files;
            RunProgress.RecoverFile();
            // Keep the shield and card unlock messages on their first recovery.
            bool unlockedReward = RunProgress.Files > previousFiles && RunProgress.Files <= 2;
            if (mutedShadow && !unlockedReward) PermissionPanel.Notify("run.shadowMuted");
        }
        if (room.Role == RoomRole.Guardian && (HasKey || BossTest.On))
        {
            GameManager.Instance.ChangeState(GameState.LevelEnd);
            return;
        }
        // The quiet room, the key and the risky room each end with a card.
        if (room.Role == RoomRole.Card || room.Role == RoomRole.Key || room.Role == RoomRole.Risk)
            StartCoroutine(Reward(room));
        else room.OpenDoors();
    }

    private IEnumerator Reward(Room room)
    {
        var t = VirusTuning.I.Fight;
        // Her setup can come through in the same moment. One thing after the other.
        while (InstallShow.Running) yield return null;
        yield return new WaitForSeconds((room.Role == RoomRole.Card ? .25f : .7f) - t.CardFall - t.CardLies);
        var card = RoomAtmosphere.Card(room);
        yield return RoomAtmosphere.Fall(card, t.CardFall);
        yield return new WaitForSeconds(t.CardLies);
        yield return new WaitUntil(() => GameManager.Instance.CurrentState == GameState.Gameplay);
        RunProgress.OfferCards(() =>
        {
            if (card) Destroy(card.gameObject);
            room.OpenDoors();
        });
    }
}
