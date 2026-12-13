using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public int CurrentHealth;
    public int CurrentDamage;
    public int CurrentCoinAward;
    public float CurrentProjectileSpeed;

    [SerializeField] private EnemyData enemyData;

    private void Awake()
    {
        GetComponentInChildren<SpriteRenderer>().sprite = enemyData.EnemySprites[Random.Range(0, enemyData.EnemySprites.Length)];

        CurrentHealth = enemyData.Health;
        CurrentDamage = enemyData.Damage;
        CurrentCoinAward = enemyData.CoinAward;
        CurrentProjectileSpeed = enemyData.ProjectileSpeed;
    }
}
