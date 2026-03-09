using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelStruct : MonoBehaviour
{
    public static int level = 1;

    public GameObject[] chunkPrefabs;
    public GameObject[] area;
    private GameObject player;
    public GameObject activeArea;
    private float enemies;
    
    private GameObject[] chunk;
    private GameObject[] areas;
    int chunksToGenerate;

    public GameObject mainCamera;
    private CamController camScript;
    private AudioSource audSorce;
    public AudioClip proceedSound;
    public Image proceedImage;
    public Text results;
    private bool gameEnded = false;
    
    public GameObject leftWall;
    public float leftWallPosition;

    private int areasCleared = 0;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player Character");
        audSorce = mainCamera.GetComponent<AudioSource>();
        camScript = mainCamera.GetComponent<CamController>();
        chunksToGenerate = 3;
        chunk = new GameObject[chunksToGenerate];
        areas = new GameObject[chunksToGenerate];
        GenerateChunks();
    }

    // Update is called once per frame
    void Update()
    {
        CheckArea();
        MatchCamera();
        if (((areasCleared == chunksToGenerate) || player.GetComponent<PlayerController>().dead) && !gameEnded) {
            StartCoroutine(EndLevel());
            gameEnded = true;
        }
    }
    private void GenerateChunks() {
        // Decide how many chunks
        float lowerBound = (7 + Mathf.Log(Mathf.Pow(level, 2)) + (-2 / level));
        float upperBound = (10 + Mathf.Log(Mathf.Pow(level, 2)) + (-2 / level));
        chunksToGenerate = (int)Random.Range(lowerBound, upperBound);
        chunk = new GameObject[chunksToGenerate];
        areas = new GameObject[chunksToGenerate];

        // Next decide which chunks to use
        for (int i = 0; i < chunksToGenerate; i++) {
            int chunkToUse = Random.Range(0, chunkPrefabs.Length);
            Debug.Log(chunkPrefabs.Length);
            Debug.Log(chunkToUse);
            chunk[i] = chunkPrefabs[chunkToUse];
            Debug.Log(chunksToGenerate);
        }
        // Populate the chunks being used
        for (int i = 0; i < chunksToGenerate; i++) {
            if (i == 0)
            {
                // First Zone
                chunk[i] = Instantiate(chunk[i], new Vector3(-20.9f, -0.9201231f, 8.023272f), Quaternion.Euler(0f, 0f, 0f), transform);
                // create "area"
                        //CREATE AT 23.31, 1.01, -8.023272 as a child. un bebe
                areas[i] = Instantiate(area[Random.Range(0, area.Length)], new Vector3(chunk[i].transform.position.x + 23.31f, chunk[i].transform.position.y + 0.9201231f, chunk[i].transform.position.z - 8.023272f),
                Quaternion.Euler(0f, 0f, 0f), chunk[i].transform);
                areas[i].transform.Find("Left Wall").gameObject.transform.localPosition = new Vector3(-0.46f, 0.0f, 0.0f);
            } else if (i == chunksToGenerate - 1) {
                // Final Zone(s), change subtrahend to accomidate more boss fights
                chunk[i] = Instantiate(chunk[i], new Vector3((chunk[i - 1].transform.position.x + 21.61313f), -0.9201231f, 8.023272f),
                Quaternion.Euler(0f, 0f, 0f), transform);
                areas[i] = Instantiate(area[area.Length - 1], new Vector3(chunk[i].transform.position.x + 23.31f, chunk[i].transform.position.y + 0.9201231f, chunk[i].transform.position.z - 8.023272f),
                Quaternion.Euler(0f, 0f, 0f), chunk[i].transform);
            } else {
                // Everything Between
                chunk[i] = Instantiate(chunk[i], new Vector3((chunk[i-1].transform.position.x + 21.61313f), -0.9201231f, 8.023272f),
                Quaternion.Euler(0f, 0f, 0f), transform);
                // Create "area"
                areas[i] = Instantiate(area[Random.Range(0, area.Length - 1)], new Vector3(chunk[i].transform.position.x + 23.31f, chunk[i].transform.position.y + 0.9201231f, chunk[i].transform.position.z - 8.023272f),
                Quaternion.Euler(0f, 0f, 0f), chunk[i].transform);
            }
        }
    }
    
    private void CheckArea() {
        
        for (int i = 0; i < chunksToGenerate; i++)
        {
            leftWall = areas[i].transform.Find("Left Wall").gameObject;
            if (!leftWall.GetComponent<BoxCollider>().enabled && (player.transform.position.x > (leftWall.transform.position.x + 1f)))
            {
                activeArea = areas[i];
                leftWallPosition = leftWall.transform.position.x;
                camScript.xrightlock = areas[i].transform.Find("Right Wall").gameObject.transform.position.x - 2.26f; ;
                enemies = activeArea.transform.Find("Enemies").transform.childCount;
                leftWall.GetComponent<BoxCollider>().enabled = true;
                SpawnEnemies();
            }
        }
        if (activeArea != null) {
            enemies = activeArea.transform.Find("Enemies").transform.childCount;
            if (player.transform.position.x > (leftWallPosition + 2.26f))
            {
                camScript.xleftlock = leftWallPosition + 2.26f;
            }
            // If all enemies are killed, proceed
            if (enemies == 0) {
                activeArea.transform.Find("Right Wall").GetComponent<BoxCollider>().enabled = false;
                if (camScript.unmatched) {
                    camScript.disable = true;
                }
                camScript.xrightlock = player.transform.position.x + 100;
                areasCleared += 1;
                if (areasCleared != chunksToGenerate) { 
                    StartCoroutine(Proceed());
                }
                activeArea = null;
            }
            
        }
    }
    private void MatchCamera() {
        if (camScript.disable)
        {
            if ((mainCamera.transform.position.x >= (player.transform.position.x - 0.1f)) && (mainCamera.transform.position.x <= (player.transform.position.x + 0.5f)))
            {
                mainCamera.GetComponent<Transform>().position = new Vector3(player.transform.position.x, mainCamera.transform.position.y, mainCamera.transform.position.z);
                camScript.disable = false;
            }
            else if (mainCamera.transform.position.x > player.transform.position.x)
            {
                mainCamera.GetComponent<Transform>().position = new Vector3(mainCamera.transform.position.x - 0.2f, mainCamera.transform.position.y, mainCamera.transform.position.z);
            }
            else if (mainCamera.transform.position.x < player.transform.position.x)
            {
                mainCamera.GetComponent<Transform>().position = new Vector3(mainCamera.transform.position.x + 0.2f, mainCamera.transform.position.y, mainCamera.transform.position.z);
            }
        }
    }
    private IEnumerator Proceed() {
        for (int i = 0; i < 4; i++)
        {
            audSorce.PlayOneShot(proceedSound, 0.7f);
            proceedImage.enabled = true;
            yield return new WaitForSeconds(0.25f);
            proceedImage.enabled = false;
            yield return new WaitForSeconds(0.25f);
        }
    }

    private void SpawnEnemies() {
        for (int i = 0; i < enemies; i++)
        {
            EnemySpawner spawner = activeArea.transform.Find("Enemies").transform.GetChild(i).GetComponent<EnemySpawner>();
            StartCoroutine(spawner.SpawnEnemy());
            
        }
    }
    private IEnumerator EndLevel()
    {
        if (!player.GetComponent<PlayerController>().dead) {
            results.enabled = true;
            results.text = "LEVEL CLEAR" + "\n" + "BLOCKS SAVED: " + level;
            yield return new WaitForSeconds(5.0f);
            results.enabled = false;
            level += 1;
            SceneManager.LoadScene(1);
        } else { 
            results.text = "GAME OVER" + "\n" + "YOU SAVED " + (level - 1) + " BLOCKS";
            results.enabled = true;
            yield return new WaitForSeconds(5.0f);
            level = 1;
            SceneManager.LoadScene(0);
        }
    }
}
