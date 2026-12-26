using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    // Projectiles disappear when they reach the walls of the room
    private static readonly Vector2 RoomHalfSize = new Vector2(7.6f, 4f);

    private Room _room;
    private int _damage;

    public void Launch(Room room, Vector2 velocity, int damage)
    {
        _room = room;
        _damage = damage;

        transform.SetParent(null);

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        body.simulated = true;
        body.linearVelocity = velocity;
    }

    private void Update()
    {
        if (_room == null)
        {
            return;
        }

        Vector2 position = transform.position - _room.transform.position;
        bool isOutside = Mathf.Abs(position.x) > RoomHalfSize.x || Mathf.Abs(position.y) > RoomHalfSize.y;

        if (isOutside || _room.SpawnedEnemyCount <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Cursor"))
        {
            CursorManager.Instance.TakeDamage(_damage, "by.bullet", transform);
            Destroy(gameObject);
        }
    }
}
