using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasketBehavior : MonoBehaviour
{
    public BoxCollider hurtBox;
    public GameObject self;

    public GameObject[] food;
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
        if (other.CompareTag("HitBox"))
        {
            SpawnItem();
            Destroy(self);
        }
    }
    void SpawnItem() {
        if (Random.value > 0.40f) {
            Instantiate(food[Random.Range(0, food.Length)], new Vector3(transform.position.x, transform.position.y, transform.position.z),
                Quaternion.Euler(0f, 0f, 0f));
        }
    }
}
