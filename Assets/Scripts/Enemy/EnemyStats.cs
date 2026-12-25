using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public int CurrentHealth;
    public int CurrentDamage;
    public int CurrentCoinAward;
    public float CurrentProjectileSpeed;

    public int MaxHealth { get; private set; }

    [SerializeField] private EnemyData enemyData;

    private void Awake()
    {
        GetComponentInChildren<SpriteRenderer>().sprite = enemyData.EnemySprites[Random.Range(0, enemyData.EnemySprites.Length)];

        CurrentHealth = MaxHealth = enemyData.Health;
        CurrentDamage = enemyData.Damage;
        CurrentCoinAward = VirusTuning.I.CoinPerEnemy;
        CurrentProjectileSpeed = enemyData.ProjectileSpeed;
    }

    internal void Override(Sprite sprite, int health, int damage, int coin)
    {
        if (sprite) GetComponentInChildren<EnemyVisual>().Swap(sprite);
        CurrentHealth = MaxHealth = health;
        CurrentDamage = damage;
        CurrentCoinAward = coin;
    }
}
