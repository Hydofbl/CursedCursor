using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform parentTransform;

    public static EnemySpawner Instance;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    internal DungeonGenerationData Data;
    private Transform _nursery;

    internal static EnemyKind Read(char letter) => letter switch
    {
        'p' => EnemyKind.Passive, 'T' => EnemyKind.Thrower, 'S' => EnemyKind.Spammer, 'E' => EnemyKind.Eye,
        'G' => EnemyKind.Gate, 'M' => EnemyKind.Miner, 'L' => EnemyKind.Lock, 'B' => EnemyKind.Boss, _ => EnemyKind.Hunter
    };

    internal BaseEnemyManager Spawn(EnemyKind kind, Vector2 at, Room room, bool plain = false)
    {
        bool head = kind == EnemyKind.Hunter || kind == EnemyKind.Passive || kind == EnemyKind.Runt || kind == EnemyKind.Thrower;
        BaseEnemyManager enemy = head
            ? Instantiate(kind == EnemyKind.Thrower ? Data.RangedPref : Data.MeleePref, at, Quaternion.identity, parentTransform).GetComponent<BaseEnemyManager>()
            : Window(kind, at);
        enemy.Room = room;
        enemy.IsPassive = kind == EnemyKind.Passive;
        enemy.GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Interpolate;
        // The heads take their health from the same list as the windows.
        if (kind is EnemyKind.Hunter or EnemyKind.Thrower)
        {
            var stats = enemy.GetComponent<EnemyStats>();
            stats.Override(null, VirusTuning.I.HealthOf(kind == EnemyKind.Thrower ? VirusTuning.I.ThrowerHealth : 1f), stats.CurrentDamage, stats.CurrentCoinAward);
        }
        if (kind == EnemyKind.Runt)
        {
            enemy.Small = true;
            enemy.transform.localScale *= .7f;
            enemy.GetComponent<EnemyStats>().Override(null, 15, VirusTuning.I.LevelDamage[VirusTuning.LevelIndex] / 2, 5);
        }
        if (!plain) Harden(enemy, kind, room);
        // Defrag lets one enemy per room carry a ring of its own.
        if (RunProgress.Has(RunProgress.Permission.Defrag) && kind != EnemyKind.Passive && room.ClaimOrbit())
            for (int i = 0; i < 3; i++) Bullets.I.Orbiter(enemy, i * 120f, 1.25f, enemy.Damage);
        return enemy;
    }

    // A few in every room do not go at the first cut, and each one shows why.
    private static void Harden(BaseEnemyManager enemy, EnemyKind kind, Room room)
    {
        var t = VirusTuning.I;
        int level = VirusTuning.LevelIndex;
        if (kind is EnemyKind.Passive or EnemyKind.Runt or EnemyKind.Boss or EnemyKind.Eye or EnemyKind.Gate) return;
        if (level == 0 && RunHud.RoomsEntered < t.ToughFrom || room.Tough >= t.ToughPerRoom[level]) return;
        // Windows show the better trick, so a head only gets a peel when places are left, and one per room.
        if (kind is not (EnemyKind.Lock or EnemyKind.Spammer or EnemyKind.Miner))
        {
            int windows = 0;
            foreach (var wave in room.Waves) foreach (char letter in wave) if (letter is 'S' or 'M' or 'L') windows++;
            if (room.ToughHeads > 0 || windows >= t.ToughPerRoom[level]) return;
            room.ToughHeads++;
        }
        room.Tough++;
        switch (kind)
        {
            case EnemyKind.Lock: ((PatternEnemy)enemy).Bolt(t.LockBolts); break;
            case EnemyKind.Spammer: ((PatternEnemy)enemy).ComesBack = true; break;
            case EnemyKind.Miner: ((PatternEnemy)enemy).Eat(); break;
            default: Peel(enemy, t.Peels[level]); break;
        }
    }

    private static readonly float[][] Around = { new[] { 270f }, new[] { 215f, 325f }, new[] { 215f, 325f, 90f } };

    // Beside and below the face, never on it.
    internal static void Peel(BaseEnemyManager enemy, int count)
    {
        if (count <= 0) return;
        float r = enemy.HitRadius;
        enemy.Armor = Plates.Put(enemy.transform, new[] { VirusTuning.LevelIndex == 0 ? "boss_guard_plate" : "boss_guard_plate_r" }, Around[Mathf.Min(count, 3) - 1], r * 1.5f, r * 1.12f, false, 21);
    }

    // Built from the thrower prefab, which already has the body, layers and hit materials.
    private BaseEnemyManager Window(EnemyKind kind, Vector2 at)
    {
        if (!_nursery)
        {
            _nursery = new GameObject("Nursery").transform;
            _nursery.gameObject.SetActive(false);
        }
        var tuning = VirusTuning.I;
        var stats = tuning.Of(kind);
        int level = VirusTuning.LevelIndex;
        bool boss = kind == EnemyKind.Boss;
        // Nothing wakes up inside the inactive nursery, so the parts can be exchanged first.
        var go = Instantiate(Data.RangedPref, at, Quaternion.identity, _nursery);
        go.name = kind.ToString();
        DestroyImmediate(go.GetComponent<RangedEnemyManager>());
        go.transform.localScale = Vector3.one;
        go.GetComponent<CircleCollider2D>().radius = stats.Radius;
        PatternEnemy enemy = boss ? go.AddComponent<BossEnemy>() : go.AddComponent<PatternEnemy>();
        enemy.Kind = kind;
        go.transform.SetParent(parentTransform, true);
        go.GetComponent<EnemyStats>().Override(null,
            boss ? tuning.BossHealth[level] : tuning.HealthOf(stats.Health),
            tuning.LevelDamage[level], boss ? tuning.CoinPerBoss : tuning.CoinPerEnemy);
        enemy.Dress();
        return enemy;
    }
}
