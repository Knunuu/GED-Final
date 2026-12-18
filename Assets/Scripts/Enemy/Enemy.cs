using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    private float moveDistance = 0.5f;
    private float moveInterval = 1f;

    public virtual void Start()
    {
        StartCoroutine(Move());
    }

    private IEnumerator Move()
    {
        while(true)
        {
            yield return new WaitForSeconds(moveInterval);

            transform.position = transform.position - new Vector3(0f, moveDistance, 0f);
        }
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            Player.Instance.TakeDamage();
            Destroy(gameObject);
        }

        if (collider.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
