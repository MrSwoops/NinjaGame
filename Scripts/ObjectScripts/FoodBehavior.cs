using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodBehavior : MonoBehaviour
{
    private Rigidbody rigidBody;
    public float PercentToHeal;
    // Start is called before the first frame update
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        rigidBody.velocity = new Vector3(Random.Range(-0.5f, 0.5f), 3, Random.Range(-0.5f, 0.5f));
        StartCoroutine(Spoil());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            pc.currentHealth += PercentToHeal * pc.maxHealth;
            Destroy(transform.gameObject);
        }
    }
    private IEnumerator Spoil() {
        yield return new WaitForSeconds(7.0f);
        SpriteRenderer SR = GetComponent<SpriteRenderer>();
        for (int i = 0; i < 5; i++)
        {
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

        Destroy(transform.gameObject);
    }
}
