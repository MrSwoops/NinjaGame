using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamController : MonoBehaviour
{
    public Transform player;

    [HideInInspector]
    public float xleftlock;
    [HideInInspector]
    public float xrightlock;
    [HideInInspector]
    public bool disable = false;
    [HideInInspector]
    public bool unmatched = false;
    // Start is called before the first frame update
    void Start()
    {
        xleftlock = 0;
        xrightlock = 20000000000;
    }

    // Update is called once per frame
    void Update()
    {
        if (player.position.x <= xleftlock)
        {
            transform.localPosition = new Vector3(xleftlock, transform.position.y, transform.position.z);
            unmatched = true;
        }
        else if (player.position.x >= xrightlock)
        {
            transform.localPosition = new Vector3(xrightlock, transform.position.y, transform.position.z);
            unmatched = true;
        }
        else if (!disable)
        {
            transform.localPosition = new Vector3(player.position.x, transform.position.y, transform.position.z);
            unmatched = false;
        }
    }
    
}
