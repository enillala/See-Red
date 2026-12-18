using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public GameObject Projectile;
    void Update()
    {
        if (Input.GetKeyDown("g"))
        {
            Debug.DrawRay(transform.position, transform.up * 100f, Color.red, 1f);
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.up, out hit, 100f))
            {
                Debug.Log("Hit!");

                if (hit.transform.gameObject.CompareTag("Enemy"))
                {
                    Destroy(gameObject);
                    hit.transform.gameObject.GetComponent<spectredeath>().TakeDamage(5);
                }
                if (hit.transform.gameObject.CompareTag("Eye"))
                {
                    Destroy(gameObject);
                }
            }
        }

    }
}
