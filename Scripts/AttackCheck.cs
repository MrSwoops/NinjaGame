using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackCheck : MonoBehaviour
{
    public bool colliding = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("HurtBox") && (other.gameObject.layer == 7 )) { colliding = true; }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("HurtBox") && (other.gameObject.layer == 7)) { colliding = false; }
    }
}
