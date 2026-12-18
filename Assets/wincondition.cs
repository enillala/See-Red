using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class wincondition : MonoBehaviour
{
    // Start is called before the first frame update
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
           Destroy(gameObject);
            UnityEngine.SceneManagement.SceneManager.LoadScene("Level 2");
            
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
