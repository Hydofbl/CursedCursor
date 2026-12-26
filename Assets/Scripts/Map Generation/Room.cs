using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SpawnPoint
{
    public Transform SpawnPointTransform;
    [HideInInspector]
    public bool IsUsed = false;
}

public enum RoomRole
{
    Start, Passage, Junction, Key, File, Guardian, Card, Risk
}

public enum RoomStatus
{
    undiscovered,
    cleared,
}

public class Room : MonoBehaviour
{
    [Header("Room Info")]
    public bool IsStartingRoom;
    public RoomStatus Status;
    public RoomRole Role { get; internal set; }
    // Waves in the notation of VirusTuning.LevelPlan.
    internal string[] Waves = Array.Empty<string>();
    internal RoomLayout Layout { get; private set; }
    internal RoomDecay Decay { get; private set; }
    private int _wave;
    internal int Wave => _wave;
    // Half size of the floor that is still safe. Smaller while the virus crops the room.
    internal static readonly Vector2 FullArena = new Vector2(7.2f, 3.7f);
    internal Vector2 Kept = FullArena;
    private bool _orbitClaimed;

    public int Width;
    public int Height;

    public int X;
    public int Y;

    public List<Door> DoorList = new List<Door>();

    [Header("Enemy Spawning")]
    [SerializeField] private List<SpawnPoint> spawnPoints;

    private int _spawnedEnemyCount;
    private bool _shadowSpent;
    private SpriteRenderer _pinned;

    // Spend on launch, not on landing. Killing this hunter cannot pass the dash to another.
    internal bool TryClaimShadowDash()
    {
        if (_shadowSpent || !DungeonController.Instance.ShadowActive)
            return false;
        _shadowSpent = true;
        return true;
    }

    public int SpawnedEnemyCount
    {
        get 
        { 
            return _spawnedEnemyCount; 
        }
        set 
        {
            int previous = _spawnedEnemyCount;
            _spawnedEnemyCount = Mathf.Max(0, value);
            if (previous > 0 && _spawnedEnemyCount == 0)
                DungeonController.Instance.CompleteEncounter(this);
        }
    }

    private void Awake()
    {
        DoorList.Clear();
        DoorList.AddRange(GetComponentsInChildren<Door>());
    }

    private void Start()
    {
        Decay = RoomDecay.Attach(this);
    }

    public void RemoveUnconnectedDoors()
    {
        DoorList.ForEach(door =>
        {
            switch (door.type)
            {
                case Door.DoorType.left:
                    if (!HasNextRoom(X-1, Y))
                    {
                        door.HasNextRoom = false;
                    }
                    break;
                case Door.DoorType.right:
                    if (!HasNextRoom(X + 1, Y))
                    {
                        door.HasNextRoom = false;
                    }
                    break;
                case Door.DoorType.top:
                    if (!HasNextRoom(X, Y+1))
                    {
                        door.HasNextRoom = false;
                    }
                    break;
                case Door.DoorType.bottom:
                    if (!HasNextRoom(X, Y-1))
                    {
                        door.HasNextRoom = false;
                    }
                    break;
            }
        }
        );
    }

    public void ConnectDoors()
    {
        DoorList.ForEach(door =>
        {
            switch (door.type)
            {
                case Door.DoorType.left:
                    door.ConnectedRoom = DungeonController.Instance.GetRoom(X - 1, Y);
                    break;
                case Door.DoorType.right:
                    door.ConnectedRoom = DungeonController.Instance.GetRoom(X + 1, Y);
                    break;
                case Door.DoorType.top:
                    door.ConnectedRoom = DungeonController.Instance.GetRoom(X, Y + 1);
                    break;
                case Door.DoorType.bottom:
                    door.ConnectedRoom = DungeonController.Instance.GetRoom(X, Y - 1);
                    break;
            }
        });
    }

    public bool HasNextRoom(int x, int y)
    {
        return DungeonController.Instance.DoesRoomExist(x, y);
    }

    public void OpenDoors()
    {
        if (Role == RoomRole.Junction)
        {
            if (!_pinned && DungeonController.Instance.HasKey) _pinned = RoomAtmosphere.PinFile(this);
        }

        bool opened = false, waits = false;
        foreach (Door door in DoorList)
        {
            if (!door.gameObject.activeSelf) continue;
            bool was = door.IsOpen;
            // The clean grass opens each door when it touches it.
            float until = Decay && door.HasNextRoom ? Decay.Until(door.transform.position) : 0f;
            if (until > 0f && !was) { door.OpenIn(until); waits = true; continue; }
            door.SetDoorStatus(true);
            opened |= door.IsOpen && !was;
        }
        if (opened) LevelAudio.Instance.PlayDoorOpen();
        if ((opened || waits) && _foughtAt > 0f && Time.time - _foughtAt < 7f) RunHud.Say("fast");
    }

    public void CloseDoors()
    {
        foreach (Door door in DoorList)
            if (door.gameObject.activeSelf) door.SetDoorStatus(false);
    }

    internal int EnemyTotal
    {
        get
        {
            int sum = 0;
            foreach (string wave in Waves) sum += wave.Length;
            return sum;
        }
    }

    // Enemies still to beat before the doors open, waves to come included.
    internal int EnemiesLeft
    {
        get
        {
            int sum = Status == RoomStatus.cleared ? 0 : _spawnedEnemyCount;
            if (Status != RoomStatus.cleared) for (int i = _wave; i < Waves.Length; i++) sum += Waves[i].Length;
            return sum;
        }
    }

    // Starts the next wave. Returns false when there is none left.
    internal bool NextWave()
    {
        if (_wave >= Waves.Length) return false;
        if (_wave == 0)
        {
            Layout = RoomLayout.Build(this, VirusDirector.PlanRoom(this));
            ArenaAds.Ready(this);
        }
        string wave = Waves[_wave];
        _spawnedEnemyCount = wave.Length;
        StartCoroutine(Spawn(wave, _wave++ > 0));
        return true;
    }

    private float _foughtAt;
    // Where the last enemy fell.
    internal Vector2 LastFell;

    private System.Collections.IEnumerator Spawn(string wave, bool pause)
    {
        var t = VirusTuning.I;
        if (_foughtAt == 0f) _foughtAt = Time.time;
        if (pause) yield return new WaitForSeconds(Mathf.Max(0f, t.WaveBreath - Fx.Leap));
        foreach (var point in spawnPoints) point.IsUsed = false;
        var spots = new List<Vector2>();
        foreach (char letter in wave)
        {
            Vector2 at = letter == 'B' ? (Vector2)transform.position : FindSpot();
            spots.Add(at);
            if (pause) Fx.Hop(LastFell, at);
        }
        if (pause) yield return new WaitForSeconds(Mathf.Min(Fx.Leap, t.WaveBreath));
        for (int i = 0; i < spots.Count; i++) Fx.Marker(spots[i], wave[i] == 'B' ? 3f : 1.2f, t.SpawnMarker + (i + 1) * t.SpawnStagger, false);
        if (wave.Contains('B')) GameFeel.Instance.BossShot(VirusTuning.LevelIndex, transform.position, t.SpawnMarker + t.SpawnStagger);
        else Sfx.Play(Sound.Pop, .3f, .7f, t.SpawnMarker + t.SpawnStagger);
        yield return new WaitForSeconds(t.SpawnMarker);
        for (int i = 0; i < wave.Length; i++)
        {
            yield return new WaitForSeconds(t.SpawnStagger);
            EnemySpawner.Instance.Spawn(EnemySpawner.Read(wave[i]), spots[i], this);
        }
    }

    // A free point away from the pointer and outside the furniture.
    private Vector2 FindSpot()
    {
        SpawnPoint best = null;
        float score = float.MinValue;
        foreach (var point in spawnPoints)
        {
            if (point.IsUsed || !point.SpawnPointTransform) continue;
            Vector2 at = point.SpawnPointTransform.position;
            if ((Layout && Layout.Solid(at, .7f)) || ArenaAds.Covers(at, .7f)) continue;
            Vector2 local = at - (Vector2)transform.position;
            if (Mathf.Abs(local.x) > Kept.x - .4f || Mathf.Abs(local.y) > Kept.y - .4f) continue;
            float distance = Vector2.Distance(at, CursorManager.Instance.transform.position);
            float value = Mathf.Min(distance, VirusTuning.I.SpawnClearance) * 3f + UnityEngine.Random.value * 2f;
            if (value <= score) continue;
            score = value;
            best = point;
        }
        if (best == null) return (Vector2)transform.position + UnityEngine.Random.insideUnitCircle * 2f;
        best.IsUsed = true;
        return best.SpawnPointTransform.position;
    }

    internal bool ClaimOrbit() => !_orbitClaimed && (_orbitClaimed = true);

    // How many of its enemies take more than their health.
    internal int Tough, ToughHeads;

    internal BaseEnemyManager Reinforce(EnemyKind kind, Vector2 at, bool plain = false)
    {
        _spawnedEnemyCount++;
        DungeonController.Instance.AddEnemy();
        return EnemySpawner.Instance.Spawn(kind, at, this, plain);
    }
}
