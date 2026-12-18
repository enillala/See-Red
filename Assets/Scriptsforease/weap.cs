using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class weap : MonoBehaviour
{
    public GameObject Projectile;
    public Transform ProjectileSpawn;
    public float ProjectileVelocity = 30f;
    public float ProjectilePrefablifetime = 3f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("g"))
        {
            GameObject proj = Instantiate(Projectile,
                ProjectileSpawn.position, Quaternion.identity);

            proj.GetComponent<Rigidbody>()
                .AddForce(ProjectileSpawn.forward.normalized*ProjectileVelocity, ForceMode.Impulse);
            StartCoroutine(DestroyProjAfterTime(proj, ProjectilePrefablifetime));

        }

    }        private IEnumerator DestroyProjAfterTime(GameObject proj,float delay) 
    {
        yield return new WaitForSeconds(delay);
        Destroy(proj);
    
    }
    
}
