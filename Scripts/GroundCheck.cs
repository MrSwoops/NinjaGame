using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    public PlayerController pc;
    private AI Al;
    private int groundCount = 0;
    // Start is called before the first frame update
    void Start()
    {
        if (pc == null) {
            Al = transform.parent.gameObject.GetComponent<AI>();
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check for ground
        if (pc != null)
        {
            if (other.gameObject.layer == 3 && (other.gameObject.transform.position.y < transform.position.y))
            {
                pc.isGrounded = true;
                groundCount += 1;
            }
            if (other.transform.tag == "Car" && (other.gameObject.transform.position.y < transform.position.y))
                transform.parent.transform.parent.transform.parent = other.transform;
            else
                transform.parent.transform.parent.transform.parent = null;
        }
        else if (other.gameObject.layer == 3 && (other.gameObject.transform.position.y < transform.position.y))
        {
            Al.isGrounded = true;
            groundCount += 1;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Check for ground
        if (other.gameObject.layer == 3 && (other.gameObject.transform.position.y < transform.position.y))
        {
            groundCount -= 1;
            if ((pc != null) && (groundCount == 0))
                pc.isGrounded = false;
            else if (groundCount == 0)
                Al.isGrounded = false;
        }
    }
}
