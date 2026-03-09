using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerController : MonoBehaviour
{
    [HideInInspector]
    public float currentHealth;
    public float maxHealth;
    public bool dead;
    public Sprite death;
    // Movement
    public LayerMask ground;
    private bool canMove = true;
    public float moveSpeed;
    private Rigidbody rigidBody;
    public float jumpSpeed;
    [HideInInspector]
    public bool isGrounded;
    [HideInInspector]
    public bool airHit;

    // Meele Attack
    private bool isAttacking = false;
    private bool isAttacking2 = false;
    private bool freshAttack = true;

    //Hit Boxes
    public BoxCollider footBox;
    public BoxCollider swordBox;
    public AttackCheck attCheck;
    public BoxCollider hurtBox;
    private bool isHit;

    // Animation Stuff
    private Animator anim;

    // Debug
    public AnimationClip clip;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(clip.length);
        rigidBody = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        swordBox.enabled = false;
        currentHealth = maxHealth;
        dead = false;
    }
    // Update is called once per frame
    void Update()
    {
        if ((!isGrounded && attCheck.colliding) && (isAttacking || isAttacking2)) 
        { rigidBody.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation; airHit = true; }
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            if (!isAttacking)
            {
                rigidBody.velocity = new Vector3(rigidBody.velocity.x, jumpSpeed, rigidBody.velocity.z);
            }
        }
        if (Input.GetButtonDown("Attack"))
        {
            if (!isAttacking && (freshAttack))
            {
                isAttacking = true;
                freshAttack = false;
                StartCoroutine(Attack());
            }
            else if ((!isAttacking && !isAttacking2) && !freshAttack)
            {
                isAttacking2 = true;
                StartCoroutine(Attack2());
            }
        }
    }
    void FixedUpdate()
    {
        anim.SetFloat("Speed", (Mathf.Abs(rigidBody.velocity.x) + Mathf.Abs(rigidBody.velocity.z)));
        anim.SetFloat("vSpeed", rigidBody.velocity.y);
        anim.SetBool("isGrounded", isGrounded);
        anim.SetBool("isAttacking", isAttacking);
        anim.SetBool("isAttacking2", isAttacking2);
        Movement();
        HealthManager();
    }
    private void HealthManager()
    {
        if (currentHealth > maxHealth) { currentHealth = maxHealth; }
        if (hurtBox.GetComponent<HurtBoxScript>().takeHit == true)
        {
            if ((currentHealth != 0) || (currentHealth !< 0))
            {
                currentHealth -= hurtBox.GetComponent<HurtBoxScript>().damageTaken;
            }
            isHit = true;
            hurtBox.GetComponent<HurtBoxScript>().takeHit = false;
        }
        if (isHit && (currentHealth > 0))
        {
            SetDefault();
            StartCoroutine(Stuned());
        }
        if ((currentHealth <= 0) && (!dead))
        {
            SetDefault();
            StartCoroutine(Die());
        }
    }
    private IEnumerator Die()
    {
        isHit = false;
        dead = true;
        anim.SetBool("IsDead", true);
        yield return new WaitForSeconds(0.5f);
        GetComponent<SpriteRenderer>().sprite = death;
        anim.enabled = false;
    }
    private IEnumerator Stuned()
    {
        anim.SetBool("IsHit", true);
        yield return new WaitForSeconds(0.25f);
        yield return new WaitForSeconds(0.11f);
        anim.SetBool("IsHit", false);
        canMove = true;
    }
    private void SetDefault()
    {
        StopAllCoroutines();
        isAttacking = false;
        isAttacking2 = false;
        freshAttack = true;
        swordBox.enabled = false;
        anim.SetBool("IsHit", false);
        isHit = false;
        canMove = false;
        rigidBody.constraints = RigidbodyConstraints.FreezeRotation;
    }
    void Movement()
    {
        if (canMove)
        {
            if (Input.GetButton("Left")){
                transform.localScale = new Vector3(-1f, 1f, 1f);
                rigidBody.velocity = new Vector3(-moveSpeed, rigidBody.velocity.y, rigidBody.velocity.z);}
            if (Input.GetButton("Right")){
                transform.localScale = new Vector3(1f, 1f, 1f);
                rigidBody.velocity = new Vector3(moveSpeed, rigidBody.velocity.y, rigidBody.velocity.z);}
            if (Input.GetButton("Up"))
            { rigidBody.velocity = new Vector3(rigidBody.velocity.x, rigidBody.velocity.y, moveSpeed / 1.2f); }
            if (Input.GetButton("Down"))
            { rigidBody.velocity = new Vector3(rigidBody.velocity.x, rigidBody.velocity.y, -moveSpeed / 1.2f); }
        }
    }
    IEnumerator Attack()
    {
        canMove = false;
        yield return new WaitForSeconds(0.3f);
            swordBox.enabled = true;
            if (Input.GetButton("Attack") && isGrounded)
            {
                isAttacking2 = true;
            }
        yield return new WaitForSeconds(0.2f);
            if (Input.GetButton("Attack") && isGrounded)
            {
                isAttacking2 = true;
            }
            isAttacking = false;
            swordBox.enabled = false;
            if (isAttacking2) {
                StartCoroutine(Attack2());
            } else { canMove = true; isAttacking2 = false;  }
        yield return new WaitForSeconds(0.25f);
            if (!isAttacking2) { freshAttack = true; rigidBody.constraints = RigidbodyConstraints.FreezeRotation; airHit = false; }
    }
    IEnumerator Attack2()
    {
        canMove = false;
        yield return new WaitForSeconds(0.3f);
        swordBox.enabled = true;
        yield return new WaitForSeconds(0.15f);
        isAttacking2 = false;
        swordBox.enabled = false;
        canMove = true;
        freshAttack = true;
        yield return new WaitForSeconds(0.25f);
        if (!isAttacking) { rigidBody.constraints = RigidbodyConstraints.FreezeRotation; airHit = false; }
    }
}
