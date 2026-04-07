using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    public float distance = 0.6f;
    public LayerMask groundLayer;

    public bool GetGround(out RaycastHit2D hit, Vector2 direction)
    {
        hit = Physics2D.Raycast(transform.position, direction, distance, groundLayer);
        return hit.collider != null;
    }
}
