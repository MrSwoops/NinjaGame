using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossController : MonoBehaviour
{
    public BoxCollider hitBox;
    public BoxCollider hitBox2;
    public BoxCollider startUpBox;
    public AI Al;

    // Attack
    private bool firstAttack = false;
    private bool secondAttack = false;
    private bool cycleStarted = false;

    public Sprite dead;


    // Ai needs these
    public float health;
    public float xrange;
    public float zrange;
    public float moveSpeed;
    public float actionDelayUpperBound;
    public float actionDelayLowerBound;




    // Start is called before the first frame update
    void Start()
    {
        Al.xrange = xrange;
        Al.zrange = zrange;
        Al.initialSpeed = moveSpeed;
        Al.lowerBound = actionDelayLowerBound;
        Al.upperBound = actionDelayUpperBound;
        Al.dead = dead;
    }

    // Update is called once per frame
    void Update()
    {
        HealthManager();
    }

    private void HealthManager() {
        if ((Al.isHit && ((Al.health > 0) || !Al.isGrounded)) && Al.InPlay())
        {
            SetDefault();
            StartCoroutine(Stunned());
        }
        else if ((Al.health <= 0) && (!Al.isDead) && Al.isGrounded)
        {
            SetDefault();
            StartCoroutine(Die());
        }
    }
    //Resets enemy to it's idle state
    private void SetDefault() {
        StopAllCoroutines();
        hitBox.enabled = false;
        hitBox2.enabled = false;
        startUpBox.enabled = false;
    }

    private IEnumerator Stunned() {

        yield return new WaitForSeconds(0.0f);
        Al.attackCycle = false;
    }

    private IEnumerator Die()
    {

        yield return new WaitForSeconds(0.0f);

    }
}
