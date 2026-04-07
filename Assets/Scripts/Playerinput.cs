using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private PlayerMovement movement;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");
        bool jump = Input.GetKeyDown(KeyCode.Space);

        if (move > 0 || jump)
        {
            movement.SetMove(move);
            movement.SetJump(jump);
        }
    }
}