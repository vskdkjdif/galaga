using UnityEngine;

public class PlayerLaserScript : MonoBehaviour
{
    public Rigidbody2D Rigidbody;

    public float SpeedX;

    public float SpeedY;

    void Start()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        Rigidbody.linearVelocity = new Vector2(SpeedX, SpeedY);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Offscreen"))
        {
            Destroy(gameObject);
        }
    }
}
