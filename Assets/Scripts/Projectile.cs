using UnityEngine;

public class Projectile : MonoBehaviour
{
    private bool isPlayerTeam = true;
    [SerializeField] private float moveSpeed = 3.5f;
    private float moveDirection = 0f;
    Vector3 direction;

    private void Update()
    {
        transform.Translate(direction  * moveSpeed * Time.deltaTime);
    }

    public void Initialize(bool team)
    {
        isPlayerTeam = team;

        if (isPlayerTeam)
        {
            moveDirection = 1f;
        }
        else
        {
            moveDirection = -1f;
        }

        direction = new Vector3(0f, moveDirection, 0f);
    }

    private void OnTriggerEnter(Collider collider)
    {

        if (collider.gameObject.CompareTag("Player") && !isPlayerTeam)
        {
            //player loses life
            Debug.Log("Player got hit");
            gameObject.SetActive(false);
        }

        if (collider.gameObject.CompareTag("Enemy") && isPlayerTeam)
        {
            Destroy(collider.gameObject);
            gameObject.SetActive(false);
        }

        if (collider.gameObject.CompareTag("Ground"))
        {
            gameObject.SetActive(false);
        }
    }
}
