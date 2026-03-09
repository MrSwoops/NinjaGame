using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LichController : MonoBehaviour
{
    public GameObject skeleton;


    public AI Al;

    private bool summoning = false;
    public Sprite dead;

    // Ai needs these
    public float health;
    public int summonMax;
    public float moveSpeed;
    [HideInInspector]
    public int summons = 0;
    public float actionDelayUpperBound;
    public float actionDelayLowerBound;
    public float xrange;
    public float zrange;
    // Start is called before the first frame update
    void Start()
    {
        Al.xrange = xrange;
        Al.zrange = zrange;
        Al.initialSpeed = moveSpeed;
        Al.lowerBound = actionDelayLowerBound;
        Al.upperBound = actionDelayUpperBound;
        Al.health = health;
        Al.playing = true;
        Al.isDead = false;
        Al.canMove = true;
        Al.dead = dead;
        //Debug
        //Instantiate(Object original, Vector3 position, Quaternion rotation, Transform parent);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if ((Al.attackCycle && !summoning) && (summons < summonMax)) { StartCoroutine(Summon()); }
        Al.anim.SetBool("Summon", summoning);
        HealthManager();
    }
    private void HealthManager()
    {
        if ((Al.isHit && ((Al.health > 0) || !Al.isGrounded)) && Al.InPlay())
        {
            SetDefault();
            StartCoroutine(Stuned());
        }
        else if ((Al.health <= 0) && (!Al.isDead) && Al.isGrounded)
        {
            SetDefault();
            StartCoroutine(Die());
        }
        if (Al.isDead && (summons <= 0)) {
            StartCoroutine(Delete());
        }
    }
    private void SetDefault()
    {
        StopAllCoroutines();
        summoning = false;
        Al.isHit = false;
        Al.playing = false;
    }
    private IEnumerator Delete()
    {
        yield return new WaitForSeconds(5f);
        Destroy(transform.parent.gameObject);
    }
    private IEnumerator Stuned()
    {
        Al.anim.SetBool("IsHit", true);
        yield return new WaitForSeconds(0.25f);
        Al.playing = true;
        yield return new WaitForSeconds(0.11f);
        Al.anim.SetBool("IsHit", false);
        Al.attackCycle = false;
        Al.canMove = true;
    }

    private IEnumerator Die()
    {
        Al.gameObject.layer = 10;
        Al.isHit = false;
        Al.isDead = true;
        Al.anim.SetBool("IsDead", true);
        yield return new WaitForSeconds(1.8f);
        StartCoroutine(Al.Delete());
    }
    private IEnumerator Summon()
    {
        summoning = true;
        Al.canMove = false;
        yield return new WaitForSeconds(0.2f);
        if (transform.localScale.x < 0)
        {
            Instantiate(skeleton, new Vector3(transform.position.x - 0.5f, transform.position.y, transform.position.z), new Quaternion(0.0f, 0.0f, 0.0f, 0.0f), transform.parent.gameObject.transform);
        }
        else 
        { 
            Instantiate(skeleton, new Vector3(transform.position.x + 0.5f, transform.position.y, transform.position.z), new Quaternion(0.0f, 0.0f, 0.0f, 0.0f), transform.parent.gameObject.transform); 
        }
        summons += 1;
        yield return new WaitForSeconds(0.75f);
        summoning = false;
        Al.canMove = true;
        Al.attackCycle = false;
    }
}
