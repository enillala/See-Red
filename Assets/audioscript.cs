using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class audioscript : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] AudioSource src;
    [SerializeField] AudioClip shootSound, pressSound, releaseSound; // Start is called before the first frame update
    void Start()
    {
        src = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("g"))
        {
            src.clip = pressSound;
            src.Play();
            AudioSource.PlayClipAtPoint(pressSound, transform.position, 1f);
            Debug.Log(" shoot");

        }
        else if (Input.GetKeyUp("g"))
        {
            src.clip = releaseSound;
            src.Play();
            AudioSource.PlayClipAtPoint(releaseSound, transform.position, 1f);
            Debug.Log("  stop shoot");
        }
        }
    }
