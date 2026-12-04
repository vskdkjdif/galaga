using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField] float movespeeed;
    [SerializeField] Vector2 moveVector;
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
        moveVector = context.ReadValue<Vector2>();
    }



    private void FixedUpdate()
    {
        playerRB.linearVelocity = moveVector * movespeeed;
    }

}
