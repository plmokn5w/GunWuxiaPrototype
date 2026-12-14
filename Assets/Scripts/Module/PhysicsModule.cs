
using UnityEngine;

public class PhysicsModule : MonoBehaviour
{
    public Vector3 velocity = Vector3.zero;
    public Vector2 horizontalVelocity = Vector2.zero;
    public float verticalVelocity = 0f;

    public Rigidbody rigidbody;

    public void Move(Vector2 dir, float speed) { horizontalVelocity = dir.normalized * speed; }

    public void Stop() { horizontalVelocity = Vector2.zero; }

    private void FixedUpdate()
    {
        velocity = new Vector3(horizontalVelocity.x, verticalVelocity, horizontalVelocity.y);
        rigidbody.linearVelocity = velocity;
    }
}
