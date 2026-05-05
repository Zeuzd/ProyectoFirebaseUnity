using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 10f;

    public float minX = -9f;
    public float maxX = 1f;

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");

        // Movimiento
        transform.Translate(Vector3.right * moveX * speed * Time.deltaTime);

        //  Limitar posición
        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);

        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
}