using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField] float movespeeed;
    [SerializeField] float moveVector;
    [SerializeField] GameObject laserShot;
    Rigidbody2D playerRB;
    private void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
    }
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Instantiate(laserShot, transform.position, transform.rotation);
        }
    }


    public void OnMove(InputAction.CallbackContext context)
    {
        moveVector = context.ReadValue<Vector2>().x;
    }



    private void FixedUpdate()
    {
        playerRB.linearVelocityX = moveVector * movespeeed;
    }

}
