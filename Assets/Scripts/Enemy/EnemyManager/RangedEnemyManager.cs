using UnityEngine;

// Charges a projectile over its head, then throws it at the cursor
public class RangedEnemyManager : BaseEnemyManager
{
    [Header("Projectile")]
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Vector2 chargeOffset = new Vector2(0f, 0.9f);

    private EnemyProjectile _projectile;
    private Vector3 _projectileScale;

    protected override void StartPreAttack()
    {
        // Destroyed together with the enemy if it dies before throwing
        _projectile = Instantiate(projectilePrefab, (Vector2)transform.position + chargeOffset, Quaternion.identity, transform);
        _projectileScale = _projectile.transform.localScale;
        _projectile.transform.localScale = Vector3.zero;
    }

    protected override void UpdatePreAttack(float progress)
    {
        _projectile.transform.localScale = _projectileScale * progress;
        Visual.Warning = progress;
    }

    protected override void StartAttack()
    {
        _projectile.transform.localScale = _projectileScale;
        Visual.Warning = 0f;

        Vector2 direction = CursorManager.Instance.transform.position - _projectile.transform.position;
        _projectile.Launch(Room, direction.normalized * Stats.CurrentProjectileSpeed, Stats.CurrentDamage);
        _projectile = null;
        LevelAudio.Instance.PlayProjectileThrow();

        EndAttack();
    }
}
