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

    internal BaseEnemyManager Spawn(EnemyKind kind, Vector2 at, Room room)
    {
        bool head = kind == EnemyKind.Hunter || kind == EnemyKind.Passive || kind == EnemyKind.Runt || kind == EnemyKind.Thrower;
        BaseEnemyManager enemy = head
            ? Instantiate(kind == EnemyKind.Thrower ? Data.RangedPref : Data.MeleePref, at, Quaternion.identity, parentTransform).GetComponent<BaseEnemyManager>()
            : Window(kind, at);
        enemy.Room = room;
        enemy.IsPassive = kind == EnemyKind.Passive;
        enemy.GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Interpolate;
        if (kind == EnemyKind.Runt)
        {
            enemy.transform.localScale *= .7f;
            enemy.GetComponent<EnemyStats>().Override(null, 15, VirusTuning.I.LevelDamage[VirusTuning.LevelIndex] / 2, 5);
        }
        // Defrag lets one enemy per room carry a ring of its own.
        if (RunProgress.Has(RunProgress.Permission.Defrag) && kind != EnemyKind.Passive && room.ClaimOrbit())
            for (int i = 0; i < 3; i++) Bullets.I.Orbiter(enemy, i * 120f, 1.25f, enemy.Damage);
        return enemy;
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
            boss ? tuning.BossHealth[level] : Mathf.RoundToInt(tuning.LevelHealth[level] * stats.Health),
            tuning.LevelDamage[level], boss ? tuning.CoinPerBoss : tuning.CoinPerEnemy);
        enemy.Dress();
        return enemy;
    }
}
