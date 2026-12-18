using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spectredeath : MonoBehaviour
{

    public float health = 10f;

    public void TakeDamage(float damage)
    {
        health -= damage;
        Debug.Log("Enemy health: " + health);
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
