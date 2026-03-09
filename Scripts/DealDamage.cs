using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DealDamage : MonoBehaviour
{
    public float damage;

    //Nockback Settings
    public bool dealNockback;
    public float force;
    private float x;
    private float y;
    private float z;

    private bool Nockback = false;
    
    private Rigidbody obstacle;

    private Rigidbody player;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Nockback) {
            obstacle.velocity = new Vector3(x, y, z);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if ((transform.gameObject.name == "Player Sword HitBox") && (other.CompareTag("HurtBox") && other.gameObject.layer == 7))
        {
            if (transform.parent.transform.parent.GetComponent<PlayerController>().airHit && other.gameObject.layer != 10) {
                other.transform.GetComponent<HurtBoxScript>().StartAirNockBack(transform.parent.transform.parent.gameObject.GetComponent<Rigidbody>());
            }
        }
        if (other.CompareTag("HurtBox") && (gameObject.layer != other.gameObject.layer))
        {
            other.GetComponent<HurtBoxScript>().damageTaken = damage;
            other.GetComponent<HurtBoxScript>().takeHit = true;
            if (dealNockback) {
                obstacle = other.transform.parent.transform.parent.GetComponent<Rigidbody>();
                if (other.transform.position.x > transform.position.x)
                    { x = 5f * force; }
                else
                    { x = -5f * force; }
                y = 3f;
                StartCoroutine(NockBack());
            }

        }
    }
    private IEnumerator NockBack() {
        
        // Creat Nockback
        if (Random.value > 0.5f)
            z = 2.5f * force;
        else
            z = -2.5f * force;
        Nockback = true;
        yield return new WaitForSeconds(0.25f);
        Nockback = false;
    }
}
