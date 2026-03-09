using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonController : MonoBehaviour
{
    public BoxCollider hitBox;
    public BoxCollider hitBox2;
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
        StartCoroutine(Reanimate());
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if ((Al.attackCycle && !cycleStarted) && (!firstAttack && !secondAttack)) { StartCoroutine(Attack()); }
        Al.anim.SetBool("Attack", firstAttack);
        Al.anim.SetBool("Attack2", secondAttack);
        HealthManager();
    }

    private void HealthManager() {
        if ((Al.isHit && ((Al.health > 0) || !Al.isGrounded)) && Al.InPlay())
        {
            SetDefault();
            StartCoroutine(Stuned());
        }
        else if ((Al.health <= 0) && (!Al.isDead) && Al.isGrounded) {
            SetDefault();
            StartCoroutine(Die());
        }
    }
    private void SetDefault(){
        StopAllCoroutines();
        firstAttack = false;
        secondAttack = false;
        cycleStarted = false;
        hitBox.enabled = false;
        hitBox2.enabled = false;
        Al.isHit = false;
        Al.playing = false;
    }
    // Invincibility Frames and stun lock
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
        yield return new WaitForSeconds(Random.Range(2f, 3f));
        if ((transform.parent != null) && ((transform.parent.gameObject.name == "Lich") || (transform.parent.gameObject.name == "Lich(Clone)"))) {
            LichController lichController = transform.parent.Find("Lich Enemy").GetComponent<LichController>();
            if (!lichController.Al.isDead)
            { StartCoroutine(Reanimate()); }
            else 
            {
                StartCoroutine(Al.Delete());
                lichController.summons -= 1;
            }
        }
        else
        { StartCoroutine(Al.Delete()); }
    }
    private IEnumerator Reanimate()
    {
        Al.gameObject.layer = 0;
        Al.anim.SetBool("Reanimate", true);
        hitBox.enabled = false;
        hitBox2.enabled = false;
        Al.health = health;
        Al.playing = false;
        Al.anim.SetBool("IsDead", false);
        yield return new WaitForSeconds(0.75f);
        Al.anim.SetBool("Reanimate", false);
        Al.hurtBox.GetComponent<HurtBoxScript>().takeHit = false;
        Al.playing = true;
        Al.isDead = false;
        Al.canMove = true;
    }


    private IEnumerator Attack()
    {
        firstAttack = true;
        cycleStarted = true;
        Al.canMove = false;
        yield return new WaitForSeconds(0.6f);
        hitBox.enabled = true;
        yield return new WaitForSeconds(0.1f);
        hitBox.enabled = false;
        yield return new WaitForSeconds(0.1f);
        Al.canMove = true;
        StartCoroutine(DecideSecondAttack());    
        firstAttack = false;    
    }
    private IEnumerator DecideSecondAttack()
    {
        yield return new WaitForSeconds(Random.Range(0.0f, 0.5f));
        if (Random.value > 0.4f)
        {
            if (Al.InRange()) {  StartCoroutine(SecondAttack()); } else { cycleStarted = false; Al.attackCycle = false; }
        } else { cycleStarted = false; Al.attackCycle = false; Al.SetSpeed(); }
    }
    private IEnumerator SecondAttack()
    {
        secondAttack = true;
        Al.canMove = false;
        yield return new WaitForSeconds(0.25f);            
        hitBox2.enabled = true;
        yield return new WaitForSeconds(0.15f);
        hitBox2.enabled = false;
        yield return new WaitForSeconds(0.05f);
        Al.canMove = true;
        Al.attackCycle = false;
        cycleStarted = false;
        secondAttack = false;
        Al.SetSpeed();
    }
}