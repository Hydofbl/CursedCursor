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
    Start, Passage, Junction, Key, File, Guardian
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
    internal Encounter Encounter { get; set; }

    public int Width;
    public int Height;

    public int X;
    public int Y;

    public List<Door> DoorList = new List<Door>();

    [Header("Enemy Spawning")]
    [SerializeField] private List<SpawnPoint> spawnPoints;

    private int _spawnedEnemyCount;
    private bool _shadowSpent;
    private SpriteRenderer _junctionFlower;

    // Spend on launch, not on landing. Killing this hunter cannot pass the dash to another.
    internal bool TryClaimShadowDash()
    {
        if (Role != RoomRole.Guardian || _shadowSpent || !DungeonController.Instance.ShadowActive)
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
        RoomAtmosphere.Dress(this);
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
            if (!_junctionFlower) _junctionFlower = RoomAtmosphere.AddFlower(this);
            if (DungeonController.Instance.HasKey) _junctionFlower.sprite = RoomAtmosphere.File;
        }

        foreach (Door door in DoorList)
            if (door.gameObject.activeSelf) door.SetDoorStatus(true);
    }

    public void CloseDoors()
    {
        foreach (Door door in DoorList)
            if (door.gameObject.activeSelf) door.SetDoorStatus(false);
    }

    public void SpawnEnemies(DungeonGenerationData dungeonData, Encounter encounter)
    {
        foreach (var point in spawnPoints) point.IsUsed = false;
        _spawnedEnemyCount = EnemySpawner.Instance.SpawnEnemies(dungeonData.MeleePref, encounter.MeleeCount, spawnPoints, this, encounter.IsPassive);
        _spawnedEnemyCount += EnemySpawner.Instance.SpawnEnemies(dungeonData.RangedPref, encounter.RangedCount, spawnPoints, this, encounter.IsPassive);
        if (_spawnedEnemyCount < encounter.EnemyCount)
        {
            Debug.LogWarning($"Only {_spawnedEnemyCount} spawn points available in room {X},{Y}.");
            DungeonController.Instance.RemoveMissingEnemies(encounter.EnemyCount - _spawnedEnemyCount);
        }
        if (_spawnedEnemyCount == 0) DungeonController.Instance.CompleteEncounter(this);
    }
}
