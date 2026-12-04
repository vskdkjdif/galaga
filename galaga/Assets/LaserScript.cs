using UnityEngine;

public class LaserScript : MonoBehaviour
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
}
