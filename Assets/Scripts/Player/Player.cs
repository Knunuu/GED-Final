using UnityEngine;
using System;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }
    public event Action PlayerDeath;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage()
    {
        Death();
    }

    private void Death()
    {
        Debug.Log("Player Died");
        //death animation

        PlayerDeath?.Invoke();
    }
}
