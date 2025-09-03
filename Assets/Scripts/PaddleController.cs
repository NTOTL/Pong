using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public Rigidbody2D rb;
    public int playerId;
    public float moveSpeed = 2f;

    private void Update()
    {
        float value = ProcessInput();
        Move(value);
    }

    private float ProcessInput()
    {
        float movement = 0f;
        switch (playerId)
        {
            case 1:
                movement = Input.GetAxis("MovePlayer1");
                break;
            case 2:
                movement = Input.GetAxis("MovePlayer2");
                break;
        }

        return movement;
    }

    private void Move(float value)
    {
        Vector2 velocity = rb.linearVelocity;
        velocity.y = value * moveSpeed;
        rb.linearVelocity = velocity;
    }
}
