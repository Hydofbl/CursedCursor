using UnityEngine;

// Charges a projectile over its head, then throws it at the cursor
public class RangedEnemyManager : BaseEnemyManager
{
    [Header("Projectile")]
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Vector2 chargeOffset = new Vector2(0f, 0.9f);

    private EnemyProjectile _projectile;
    private Vector3 _projectileScale;
    [SerializeField] private float strafeSpeed = 2.1f;
    [SerializeField] private float preferredDistance = 4.5f;
    private float _side = 1f;

    private void FixedUpdate()
    {
        if (IsPassive || !Room || CurrentState != EnemyState.Idle || !CursorManager.CombatActive) return;
        Vector2 gap = (Vector2)CursorManager.Instance.transform.position - Body.position;
        Vector2 toward = gap.normalized;
        Vector2 tangent = Vector2.Perpendicular(toward);
        Vector2 probe = Body.position + tangent * (_side * .3f);
        if ((probe - InBounds(probe)).sqrMagnitude > .01f) _side = -_side;
        Steer(toward * Mathf.Clamp(gap.magnitude - preferredDistance, -1f, 1f) + tangent * (_side * .7f), strafeSpeed);
    }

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
        Destroy(_projectile.gameObject);
        _projectile = null;
        // The clipboard permission teaches every thrower a second shot.
        int count = RunProgress.Has(RunProgress.Permission.Clipboard) ? 2 : 1;
        Bullets.I.Fan((Vector2)transform.position + chargeOffset, direction, count, 12f, Stats.CurrentProjectileSpeed, Stats.CurrentDamage);
        Visual.Kick();
        LevelAudio.Instance.PlayProjectileThrow();

        EndAttack();
    }
}
