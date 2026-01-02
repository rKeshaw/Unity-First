using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleClampedMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float fixedHeight = 1.6f;

    [Header("Room bounds")]
    public float minX = -4.5f;
    public float maxX =  4.5f;
    public float minZ = -4.5f;
    public float maxZ =  4.5f;

    void Update()
    {
        if (Keyboard.current == null) return;

        float x = 0f;
        float z = 0f;
        if (Keyboard.current.leftArrowKey.isPressed)  x -= 1f;
        if (Keyboard.current.rightArrowKey.isPressed) x += 1f;
        if (Keyboard.current.upArrowKey.isPressed)    z += 1f;
        if (Keyboard.current.downArrowKey.isPressed)  z -= 1f;

        Vector3 dir = (transform.right * x + transform.forward * z);

        if (dir.sqrMagnitude > 0f)
        {
            // normalize
            dir = dir.normalized;
            transform.position += dir * speed * Time.deltaTime;
        }

        Vector3 p = transform.position;
        p.y = fixedHeight;
        p.x = Mathf.Clamp(p.x, minX, maxX);
        p.z = Mathf.Clamp(p.z, minZ, maxZ);
        transform.position = p;
    }
}
