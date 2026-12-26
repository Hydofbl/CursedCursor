using UnityEngine;
using System.Collections.Generic;

public enum EnemyState
{
    Idle,
    PreAttack,
    Attack,
    Die
}

public abstract class BaseEnemyManager : MonoBehaviour
{
    public Room Room;
    public bool IsPassive;

    [Header("Enemy State")]
    public EnemyState CurrentState;

    [SerializeField]
    [Range(0f, 15f)]
    private float attackTime = 3f;
    [SerializeField]
    [Range(0f, 15f)]
    private float preAttackTime = 1.5f;

    protected EnemyStats Stats { get; private set; }
    protected EnemyVisual Visual { get; private set; }

    private static readonly List<BaseEnemyManager> Active = new List<BaseEnemyManager>(10);
    private float _stateTimer;
    private float _radius, _slowRemaining, _echoAt;
    private int _echoDamage;
    private bool _hitOnce;
    private Vector2 _echoDirection;
    protected Rigidbody2D Body { get; private set; }
    protected virtual float ChaseTime => preAttackTime;
    protected virtual float WarningTime => Mathf.Max(.1f, attackTime - preAttackTime);
    protected virtual bool InRange => true;
    protected virtual bool IsChasing => CurrentState == EnemyState.Idle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetEnemies() => Active.Clear();

    private void OnEnable() => Active.Add(this);
    protected virtual void OnDisable() => Active.Remove(this);

    // A locked target bounces the cut back.
    protected virtual bool Vulnerable => true;
    protected virtual float HitCooldown => VirusTuning.I.HitCooldown;
    protected virtual void OnHurt() { }
    internal float HitRadius => _radius;
    internal int Damage => Stats.CurrentDamage;
    private float _nextHit;
    private Vector2 _lastCut;

    protected virtual bool IsDangerous => false;
    // Text key of the end window when this body took the last health.
    protected virtual string By => "by.enemy";

    // Whose hit is being counted right now: the picture and its place in VirusArt.Heads (-1: a guardian).
    // Only set while CursorManager.TakeDamage runs, so whoever reads it there never gets an old one.
    internal readonly struct Culprit
    {
        internal readonly Sprite Face;
        internal readonly int Head;
        internal Culprit(Sprite face, int head) { Face = face; Head = head; }
    }
    internal static Culprit? Striker;

    internal static Culprit? Of(Transform source)
    {
        if (!source || !source.TryGetComponent<BaseEnemyManager>(out var enemy) || !enemy.Visual) return null;
        return new Culprit(enemy.Visual.Portrait, System.Array.IndexOf(VirusArt.I.Heads, enemy.Visual.Head));
    }

    private void Strike()
    {
        Striker = Of(transform);
        CursorManager.Instance.TakeDamage(Stats.CurrentDamage, By, transform);
        Striker = null;
        if (CursorManager.CombatActive) Struck();
    }

    // Its body has touched the player.
    protected virtual void Struck() { }

    // ------------------------------------------------ thrown back

    private float _restUntil;
    // Still flying back or standing still after it.
    protected bool Resting => Time.time < _restUntil;
    protected virtual bool Pushable => true;
    // Drops the attack it was about to make.
    protected virtual void Interrupt() { }

    protected void Shove(Vector2 to, float seconds, float rest)
    {
        if (CurrentState == EnemyState.Die || !isActiveAndEnabled) return;
        _restUntil = Time.time + seconds + rest;
        StartCoroutine(Fly(InBounds(to), seconds));
    }

    private System.Collections.IEnumerator Fly(Vector2 to, float seconds)
    {
        Vector2 from = Body.position;
        for (float age = 0f; age < seconds && CurrentState != EnemyState.Die;)
        {
            yield return new WaitForFixedUpdate();
            age += Time.fixedDeltaTime;
            // All of its speed at once, then it slides to a stop.
            float left = 1f - Mathf.Clamp01(age / seconds);
            Vector2 next = Vector2.Lerp(from, to, 1f - left * left * left);
            Body.MovePosition(Room.Layout ? Room.Layout.Slide(Body.position, next, _radius * .7f) : next);
        }
    }

    // The restore point throws everybody away from the player.
    internal static void PushAway(Room room, Vector2 at)
    {
        var t = VirusTuning.I.Fight;
        for (int i = Active.Count - 1; i >= 0; i--)
        {
            var enemy = Active[i];
            if (enemy.Room != room || enemy.CurrentState == EnemyState.Die || !enemy.Pushable) continue;
            Vector2 way = enemy.Body.position - at;
            way = way.sqrMagnitude > .0001f ? way.normalized : Vector2.up;
            enemy.Interrupt();
            enemy.Shove(enemy.Body.position + way * t.RestorePush, t.RestoreTime, .2f);
        }
    }

    protected virtual void Awake()
    {
        Stats = GetComponent<EnemyStats>();
        Visual = GetComponentInChildren<EnemyVisual>();
        Body = GetComponent<Rigidbody2D>();
        var circle = GetComponent<CircleCollider2D>();
        _radius = circle.radius * Mathf.Abs(transform.lossyScale.x);

        // Enemies of the same room should not attack all at once
        _stateTimer = Random.Range(-.55f, 0f);
    }

    private void Update()
    {
        if (!CursorManager.CombatActive) return;
        if (_echoDamage > 0 && CurrentState != EnemyState.Die && Time.time >= _echoAt)
        {
            ApplyHit(_echoDamage, _echoDirection, echo: true);
            _echoDamage = 0;
        }

        if (CurrentState == EnemyState.Die)
        {
            Die();
            return;
        }

        if (IsPassive)
        {
            return;
        }

        _slowRemaining = Mathf.Max(0f, _slowRemaining - Time.deltaTime);
        _stateTimer += Time.deltaTime * (IsChasing && _slowRemaining > 0 ? .4f : 1f);

        switch (CurrentState)
        {
            case EnemyState.Idle:
                if (_stateTimer >= ChaseTime && InRange && !Resting)
                {
                    _stateTimer = 0f;
                    CurrentState = EnemyState.PreAttack;
                    StartPreAttack();
                }
                break;
            case EnemyState.PreAttack:
                if (_stateTimer >= WarningTime)
                {
                    CurrentState = EnemyState.Attack;
                    StartAttack();
                }
                else
                {
                    UpdatePreAttack(Mathf.SmoothStep(0f, 1f, _stateTimer / WarningTime));
                }
                break;
        }
    }

    protected Vector2 InBounds(Vector2 position)
    {
        Vector2 center = Room.transform.position;
        Vector2 offset = position - center;
        float x = Mathf.Min(6f, Room.Kept.x - .7f), y = Mathf.Min(2.4f, Room.Kept.y - .7f);
        return center + new Vector2(Mathf.Clamp(offset.x, -x, x), Mathf.Clamp(offset.y, -y, y));
    }

    // Closest living enemy of a room. When touching is set, the edge of its body counts.
    internal static BaseEnemyManager Nearest(Room room, Vector2 at, float range, BaseEnemyManager except, bool touching = false)
    {
        BaseEnemyManager best = null;
        float closest = float.MaxValue;
        foreach (var enemy in Active)
        {
            if (enemy == except || enemy.Room != room || enemy.CurrentState == EnemyState.Die) continue;
            float distance = Vector2.Distance(enemy.Body.position, at);
            if (distance > range + (touching ? enemy._radius : 0f) || distance >= closest) continue;
            closest = distance;
            best = enemy;
        }
        return best;
    }

    internal static void Around(Room room, Vector2 at, float range, BaseEnemyManager except, System.Action<BaseEnemyManager> act)
    {
        for (int i = Active.Count - 1; i >= 0; i--)
        {
            var enemy = Active[i];
            if (enemy == except || enemy.Room != room || enemy.CurrentState == EnemyState.Die) continue;
            if (Vector2.Distance(enemy.Body.position, at) <= range + enemy._radius) act(enemy);
        }
    }

    // Everyone between two lines twitches once.
    internal static void Shiver(Room room, float from, float to)
    {
        foreach (var enemy in Active)
            if (enemy.Room == room && enemy.CurrentState == EnemyState.Idle && enemy.Body.position.x >= from && enemy.Body.position.x < to) enemy.Visual.Kick();
    }

    // Damage from a card, not from the pointer. Never triggers other cards.
    internal void TakePower(int damage, Vector2 direction)
    {
        if (CurrentState != EnemyState.Die && Vulnerable) ApplyHit(damage, direction, echo: true);
    }

    // Kinematic bodies don't push each other out of the way.
    protected void Steer(Vector2 velocity, float speed)
    {
        if (Resting) return;
        Vector2 separation = Vector2.zero;
        foreach (var other in Active)
        {
            if (other == this || other.Room != Room) continue;
            Vector2 delta = Body.position - other.Body.position;
            float clearance = _radius + other._radius + .2f;
            if (delta.sqrMagnitude >= clearance * clearance) continue;
            Vector2 away = delta.sqrMagnitude > .0001f ? delta.normalized :
                (GetInstanceID() > other.GetInstanceID() ? Vector2.up : Vector2.down);
            separation += away * (clearance - delta.magnitude);
        }
        Vector2 step = Vector2.ClampMagnitude(velocity + separation * 3f, 1f);
        float pace = _slowRemaining > 0f ? .4f : 1f;
        float distance = speed * pace * Time.fixedDeltaTime;
        Vector2 next = Vector2.MoveTowards(Body.position, InBounds(Body.position + step * distance), distance);
        if (Room.Layout) next = Room.Layout.Slide(Body.position, next, _radius * .7f);
        Body.MovePosition(next);
    }

    // A segment catches fast strokes even when neither endpoint touches the target.
    internal static void Sweep(Room room, Vector2 start, Vector2 end, float radius, int damage)
    {
        Vector2 stroke = end - start;
        float lengthSquared = stroke.sqrMagnitude;
        if (lengthSquared < .000001f) return;
        foreach (var enemy in Active)
        {
            if (enemy.Room != room || enemy.CurrentState == EnemyState.Die) continue;
            Vector2 offset = enemy.Body.position - start;
            float reach = enemy._radius + radius;
            // A fresh entry is required. Staying inside or leaving doesn't hit again.
            if (offset.sqrMagnitude <= reach * reach) continue;
            float t = Mathf.Clamp01(Vector2.Dot(offset, stroke) / lengthSquared);
            if ((offset - stroke * t).sqrMagnitude > reach * reach) continue;
            if (enemy.IsDangerous) enemy.Strike();
            else enemy.GetHit(damage);
            if (!CursorManager.CombatActive) break;
        }
    }

    protected abstract void StartPreAttack();

    // Progress goes from 0 to 1 while the enemy warns the player
    protected abstract void UpdatePreAttack(float progress);

    protected abstract void StartAttack();

    protected virtual void EndAttack()
    {
        _stateTimer = 0f;
        CurrentState = EnemyState.Idle;
    }

    internal static float LastHit { get; private set; }

    public void GetHit(int hitDamage)
    {
        if (CurrentState == EnemyState.Die || Time.time < _nextHit) return;
        _nextHit = Time.time + HitCooldown;
        LastHit = Time.time;
        if (!Vulnerable)
        {
            Visual.Kick(30f);
            GameFeel.Instance.PlayBlocked(transform.position, CursorManager.Instance.MoveDirection);
            return;
        }
        if (RunPowers.I) hitDamage = RunPowers.I.ModifyHit(hitDamage);
        if (_slowRemaining > 0f)
        {
            hitDamage = Mathf.RoundToInt(hitDamage * VirusTuning.I.QuarantineBonus);
            RunHud.PowerHit(RunProgress.Permission.Quarantine);
        }
        Vector2 direction = CursorManager.Instance.MoveDirection;
        ApplyHit(hitDamage, direction);
        if (RunPowers.I) RunPowers.I.AfterHit(this, hitDamage);
        if (_hitOnce || CurrentState == EnemyState.Die) return;
        _hitOnce = true;
        if (RunProgress.Quarantine) _slowRemaining = 1.2f;
        if (RunProgress.Copy)
        {
            RunHud.PowerHit(RunProgress.Permission.Copy);
            _echoDamage = Mathf.Max(1, hitDamage / 2);
            _echoDirection = direction;
            _echoAt = Time.time + .18f;
        }
    }

    private void ApplyHit(int hitDamage, Vector2 direction, bool echo = false)
    {
        Stats.CurrentHealth -= hitDamage;
        _lastCut = direction;
        Visual.ShowHealth((float)Stats.CurrentHealth / Stats.MaxHealth);
        Visual.PlayHit(direction);
        GameFeel.Instance.Number((Vector2)transform.position + Vector2.up * (_radius + .15f), hitDamage, NumberKind.Hit, this);
        if (echo) GameFeel.Instance.PlayCopyHit(transform.position, direction);
        else GameFeel.Instance.PlayEnemyHit(transform.position, direction);

        if (Stats.CurrentHealth <= 0)
        {
            CurrentState = EnemyState.Die;
        }
        OnHurt();
    }

    private void Die()
    {
        if (RunPowers.I) RunPowers.I.Killed(this);
        Visual.LeaveBody(_lastCut);
        Room.Decay.Heal(transform.position, VirusTuning.I.KillHealRadius);
        Room.LastFell = Body.position;
        Room.SpawnedEnemyCount--;

        DungeonController.Instance.CurrentEnemyCount--;
        int coins = CursorManager.Instance.ApplyCoinGain(Mathf.RoundToInt(
            Stats.CurrentCoinAward * (Room.Role == RoomRole.Risk ? VirusTuning.I.RiskCoinMultiplier : 1f)));
        GameDataManager.Instance.AddCoin(coins);
        Fx.Coins(transform.position, coins, VirusTuning.I.Fight.CoinsOut);
        GameFeel.Instance.Number((Vector2)transform.position + Vector2.up * (_radius + .15f), coins, NumberKind.Coin);
        IngameUIManager.Instance.SetCurrentEnemy(DungeonController.Instance.CurrentEnemyCount);

        bool guardianDefeated = Room.Role == RoomRole.Guardian && Room.SpawnedEnemyCount == 0;
        bool roomDone = Room.SpawnedEnemyCount <= 0 && Room.Status == RoomStatus.cleared;
        GameFeel.Instance.PlayEnemyDeath(transform.position, guardianDefeated, roomDone);
        if (roomDone && !guardianDefeated) Fx.Remains.SelectAll(Room, transform.position);

        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Cursor"))
        {
            return;
        }

        if (IsDangerous)
        {
            Strike();
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (IsDangerous && collision.gameObject.CompareTag("Cursor"))
        {
            Strike();
        }
    }
}
