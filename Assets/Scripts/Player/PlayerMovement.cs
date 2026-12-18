using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
   [SerializeField] private float moveSpeed = 3f;
   [SerializeField] private float horizontalBounds = 7.5f;

    private void Update()
    {
        float input = Input.GetAxis("Horizontal");
        Vector3 direction = new Vector3(input, 0f, 0f);
        transform.Translate(direction  * moveSpeed * Time.deltaTime);
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, -horizontalBounds, horizontalBounds), transform.position.y, transform.position.z);
    }
}
