using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HurtBoxScript : MonoBehaviour
{
    [HideInInspector]
    public float damageTaken = 0f;
    [HideInInspector]
    public bool takeHit;

    private GameObject enemy;
    private bool doAirNockBack = false;
    private Rigidbody player;
    private float weight = 0;
    private float chary;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void StartAirNockBack(Rigidbody p) {
        enemy = transform.parent.transform.parent.gameObject;
        player = p; //fixes issue where enemy flips around player when they turn
        chary = p.gameObject.transform.position.y;
        StopAllCoroutines();
        StartCoroutine(AirNockBack());
    }

    private IEnumerator AirNockBack()
    {
        if (!doAirNockBack) {
            doAirNockBack = true;
            enemy.GetComponent<Rigidbody>().mass = 0.75f;
            enemy.transform.position = new Vector3(enemy.transform.position.x, chary, enemy.transform.position.z);
        }
        if (player.gameObject.transform.localScale.x > 0)
        {
            enemy.GetComponent<Rigidbody>().velocity = new Vector3(player.velocity.x + weight, player.velocity.y + (3.0f + weight), player.velocity.z);
        }
        else
        {
            enemy.GetComponent<Rigidbody>().velocity = new Vector3(player.velocity.x - weight, player.velocity.y + (3.0f + weight), player.velocity.z);
        }
        weight -= 0.25f;
        yield return new WaitForSeconds(0.75f);
        weight = 0.0f;
        doAirNockBack = false;
        enemy.GetComponent<Rigidbody>().mass = 1.0f;
    }
}
