using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField] float movespeeed;
    [SerializeField] float moveVector;
    [SerializeField] GameObject laserShot;
    Rigidbody2D playerRB;

    public PlayerLaserScript[] ActivePlayerLasers;
    private void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
    }
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            ActivePlayerLasers = FindObjectsByType<PlayerLaserScript>();
            if(ActivePlayerLasers.Count() < 2)
            {
                Instantiate(laserShot, transform.position, transform.rotation);
            }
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
