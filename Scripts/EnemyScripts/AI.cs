using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI : MonoBehaviour
{
    // self
    public GameObject self;
    [HideInInspector]
    public float initialSpeed;
    private float moveSpeed;
    private Rigidbody rigidBody;

    // detects player
    public bool detectsPlayer = false;
    public GameObject player;

    // AI Movement
    // How close it will get to the player
    [HideInInspector]
    public float xrange;
    [HideInInspector]
    public float zrange;
    // Making the magic happen
    private bool notLoitering = true;
    private bool loitering = true;
    private Vector3 movement;
    private bool move;
    private bool backingOff = false;
        // checking
    public bool inRangeX = false;
    public bool inRangeZ = false;
    [HideInInspector]
    public bool canMove = true;
    [HideInInspector]
    public bool isGrounded = false;

    // AI Attack
    private bool makingDecision = false;
    [HideInInspector]
    public bool attackCycle = false;
    [HideInInspector]
    public float lowerBound;
    [HideInInspector]
    public float upperBound;


    [HideInInspector]
    public bool playing = true;

    // Health Manager
    //[HideInInspector]
    public float health;
    [HideInInspector]
    public bool isDead = false;
    [HideInInspector]
    public bool isHit = false;
    public GameObject hurtBox;
    [HideInInspector]
    public Sprite dead;
    //private bool isHit = false;

    // Animation
    [HideInInspector]
    public Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        
        player = GameObject.Find("Player Character");
        self = transform.parent.gameObject.transform.parent.gameObject;
        rigidBody = self.GetComponent<Rigidbody>();
        anim = self.GetComponent<Animator>();
        moveSpeed = initialSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        if (isGrounded) { anim.SetFloat("Speed", (Mathf.Abs(rigidBody.velocity.x) + Mathf.Abs(rigidBody.velocity.z))); }
        else { anim.SetFloat("Speed", 0.0f); }

        if (InPlay())
        {
            HealthManager();
            // Orientation Behavior
            if (canMove) { SetRotation(); }
            
            if (detectsPlayer && !InRange())
            { GetInRange(); }
            else if (notLoitering) { StartCoroutine(Loiter()); }

            // Enables loitering and backing off
            if (move)
            {
                rigidBody.velocity = movement;
            }
            // When in range, decide what to do
            if ((InRange() && detectsPlayer) && (!makingDecision && (!attackCycle && !backingOff))) { StartCoroutine(Decision()); }
        }
    }
    private void HealthManager() {
        if (hurtBox.GetComponent<HurtBoxScript>().takeHit == true) {
            health -= hurtBox.GetComponent<HurtBoxScript>().damageTaken;
            anim.SetBool("IsHit", false);
            isHit = true;
            backingOff = false;
            canMove = false;
            move = false;
            SetSpeed();
            hurtBox.GetComponent<HurtBoxScript>().takeHit = false;
        }
    }
    
    public bool InPlay() {
        if (playing && !isDead) { return true; } else { return false; }
    }
    private void SetRotation() {
        if ((InPlay() && detectsPlayer) || !InPlay()) {
            if ((self.transform.position.x < (player.transform.position.x)) && self.transform.localScale != new Vector3(1f, 1f, 1f)) { self.transform.localScale = new Vector3(1f, 1f, 1f); }
            else if ((self.transform.position.x > (player.transform.position.x)) && self.transform.localScale != new Vector3(-1f, 1f, 1f)) { self.transform.localScale = new Vector3(-1f, 1f, 1f); }
        }
    }
    public void SetSpeed() {
        float val = Random.value;
        if (val > 0.85f)
            moveSpeed = initialSpeed + 0.15f;
        else if (val < 0.15f)
            moveSpeed = initialSpeed - 0.15f;
        else
            moveSpeed = initialSpeed;
    }
    // If the AI detects the player, get within range to attack
    void GetInRange()
    {
        if (canMove)
        {
            // X Movement
            if (self.transform.position.x < (player.transform.position.x - xrange))
            { rigidBody.velocity = new Vector3(moveSpeed, rigidBody.velocity.y, rigidBody.velocity.z); }
            else if (self.transform.position.x > (player.transform.position.x + xrange))
            { rigidBody.velocity = new Vector3(-moveSpeed, rigidBody.velocity.y, rigidBody.velocity.z); }

            // Z Movement
            if (self.transform.position.z < (player.transform.position.z - zrange))
            { rigidBody.velocity = new Vector3(rigidBody.velocity.x, rigidBody.velocity.y, (moveSpeed / 1.2f)); }
            else if (self.transform.position.z > (player.transform.position.z + zrange))
            {  rigidBody.velocity = new Vector3(rigidBody.velocity.x, rigidBody.velocity.y, (-moveSpeed / 1.2f)); }
        }
    }
    // Check if in range of the player
    public bool InRange() {
        // Determine if in x range
        if ((self.transform.position.x < (player.transform.position.x + (xrange + 0.2f))) &&
        (self.transform.position.x > (player.transform.position.x - (xrange + 0.2f))))
        { inRangeX = true; } else { inRangeX = false; }

        // Determine if in z range
        if ((self.transform.position.z > (player.transform.position.z - zrange)) && (self.transform.position.z < (player.transform.position.z + zrange)))
        { inRangeZ = true; } else { inRangeZ = false; }

        if ((inRangeX && inRangeZ) && InPlay()) { return true; } else { return false; }
    }

    // What the AI does when non persuing the player
    private IEnumerator Loiter()
    {
        int dontGetTooExcited= 0;
        while (loitering)
        {
            notLoitering = false;
            float loiterTimer;
            loiterTimer = Random.Range(1f, 4f);
            float x = Random.Range(-0.5f, 0.5f);
            if ((Random.value > 0.5f) && (dontGetTooExcited != 2)){
                move = true;
                if (x >= 0) { self.transform.localScale = new Vector3(1f, 1f, 1f); }
                else { self.transform.localScale = new Vector3(-1f, 1f, 1f); }
                movement = new Vector3(x, rigidBody.velocity.y, Random.Range(-0.3f, 0.3f));
                dontGetTooExcited += 1;
            } else { move = false; dontGetTooExcited = 0; }
            yield return new WaitForSeconds(loiterTimer);
        }
    }
    // Menacing Chad Aura Scares Off An Enemy
    private IEnumerator BackOff()
    {
        backingOff = true;
        float z;
        if (Random.value > 0.5)
            z = Random.Range(0.1f, 0.5f);
        else
            z = Random.Range(-0.1f, -0.5f);
        if (self.transform.position.x > (player.transform.position.x))
        { movement = new Vector3(moveSpeed - 0.3f, rigidBody.velocity.y, z); }
        else if (self.transform.position.x < (player.transform.position.x))
        { movement = new Vector3(-moveSpeed + 0.3f, rigidBody.velocity.y, z); }
        move = true;
        yield return new WaitForSeconds(1.2f);
        backingOff = false;
        move = false;
        SetSpeed();
    }
        // Randomly decide how long to wait before attacking
    private IEnumerator Decision()
    {
        makingDecision = true;
        if (Random.value > 0.8)
        {
            // Back off
            StartCoroutine(BackOff());
        }
        else
        {
            
            yield return new WaitForSeconds(Random.Range(lowerBound, upperBound));
            if (InRange() && isGrounded) { attackCycle = true; } 
            else { attackCycle = false; }
            
        }
        makingDecision = false;
    }
    public IEnumerator Delete()
    {
        SpriteRenderer SR = self.GetComponent<SpriteRenderer>();
        SR.sprite = dead;
        anim.enabled = false;
        for (int i = 0; i < 5; i++) {
            yield return new WaitForSeconds(0.2f);
            SR.enabled = false;
            yield return new WaitForSeconds(0.2f);
            SR.enabled = true;
        }
        for (int i = 0; i < 4; i++)
        {
            yield return new WaitForSeconds(0.07f);
            SR.enabled = false;
            yield return new WaitForSeconds(0.07f);
            SR.enabled = true;
        }
        if (self.GetComponent<LichController>() == null)
        { Destroy(self); }
        else { SR.enabled = false; }
    }

    // Spot the player
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            detectsPlayer = true;
            loitering = false;
            move = false;
        }
    }

    // Player escapes vision
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            detectsPlayer = false;
            loitering = true;
            notLoitering = true;
        }
    }

}
