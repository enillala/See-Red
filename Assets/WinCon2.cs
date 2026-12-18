using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinCon2 : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            UnityEngine.SceneManagement.SceneManager.LoadScene("Win");

        }
    }
}
