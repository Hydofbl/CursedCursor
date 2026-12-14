using UnityEngine;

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

    private float _stateTimer;

    // Touching an enemy is the player's attack, unless the enemy is dangerous at that moment
    protected virtual bool IsDangerous => false;

    protected virtual void Awake()
    {
        Stats = GetComponent<EnemyStats>();
        Visual = GetComponentInChildren<EnemyVisual>();

        // Enemies of the same room should not attack all at once
        _stateTimer = Random.Range(-1f, 0f);
    }

    private void Update()
    {
        if (CurrentState == EnemyState.Die)
        {
            Die();
            return;
        }

        if (IsPassive)
        {
            return;
        }

        _stateTimer += Time.deltaTime;

        switch (CurrentState)
        {
            case EnemyState.Idle:
                if (_stateTimer >= preAttackTime)
                {
                    CurrentState = EnemyState.PreAttack;
                    StartPreAttack();
                }
                break;
            case EnemyState.PreAttack:
                if (_stateTimer >= attackTime)
                {
                    CurrentState = EnemyState.Attack;
                    StartAttack();
                }
                else
                {
                    UpdatePreAttack(Mathf.InverseLerp(preAttackTime, attackTime, _stateTimer));
                }
                break;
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

    public void GetHit(int hitDamage)
    {
        Stats.CurrentHealth -= hitDamage;

        Visual.PlayHit();
        GameFeel.Instance.PlayEnemyHit(transform.position, CursorManager.Instance.MoveDirection);

        if (Stats.CurrentHealth <= 0)
        {
            CurrentState = EnemyState.Die;
        }
    }

    private void Die()
    {
        Room.SpawnedEnemyCount--;

        DungeonController.Instance.CurrentEnemyCount--;
        GameDataManager.Instance.AddCoin(CursorManager.Instance.ApplyCoinGain(Stats.CurrentCoinAward));
        IngameUIManager.Instance.SetCoinAmount(GameDataManager.Instance.GetCoin());
        IngameUIManager.Instance.SetCurrentEnemy(DungeonController.Instance.CurrentEnemyCount);

        GameFeel.Instance.PlayEnemyDeath(transform.position, DungeonController.Instance.CurrentEnemyCount == 0);

        if (Room.SpawnedEnemyCount <= 0 && DungeonController.Instance.CurrentEnemyCount > 0)
        {
            LevelAudio.Instance.PlayDoorOpen();
        }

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
            CursorManager.Instance.TakeDamage(Stats.CurrentDamage);
        }
        else
        {
            GetHit(CursorManager.Instance.CursorDamage);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (IsDangerous && collision.gameObject.CompareTag("Cursor"))
        {
            CursorManager.Instance.TakeDamage(Stats.CurrentDamage);
        }
    }
}
