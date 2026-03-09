using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyToSpawn;
    public float spawnDelay = 0.0f;

    private bool spawned = false;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (spawned && (transform.childCount == 0))
        { Destroy(transform.gameObject); }
    }

    public IEnumerator SpawnEnemy() {
        yield return new WaitForSeconds(spawnDelay);
        Instantiate(enemyToSpawn, new Vector3(transform.position.x, transform.position.y + 0.25f, transform.position.z),
                    Quaternion.Euler(0f, 0f, 0f), transform);
        spawned = true;
    }
}
