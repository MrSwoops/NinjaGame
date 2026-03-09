using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CarSpawner : MonoBehaviour
{
    public Transform player;
    public GameObject[] cars;
    public Image warningImage;
    public AudioSource audSource;
    public AudioClip warningSound;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(SpawnCars());
    }

    // Update is called once per frame
    void Update()
    {
        if (player.localPosition.z >= 1.8f)
        {
            transform.localPosition = new Vector3(player.localPosition.x - 10, transform.position.y, 1.8f);
        }
        else
        {
            transform.localPosition = new Vector3(player.localPosition.x - 10, transform.position.y, player.localPosition.z);
        }
    }
    private IEnumerator SpawnCars() {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(10.0f, 30.0f));
            warningImage.enabled = true;
            audSource.PlayOneShot(warningSound, 0.7f);
            yield return new WaitForSeconds(0.25f);
            warningImage.enabled = false;
            yield return new WaitForSeconds(0.25f);
            warningImage.enabled = true;
            audSource.PlayOneShot(warningSound, 0.7f);
            yield return new WaitForSeconds(0.25f);
            warningImage.enabled = false;
            yield return new WaitForSeconds(0.25f);
            warningImage.enabled = true;
            audSource.PlayOneShot(warningSound, 0.7f);
            yield return new WaitForSeconds(0.25f);
            warningImage.enabled = false;
            Instantiate(cars[Random.Range(0, cars.Length)], new Vector3(transform.position.x, transform.position.y, transform.position.z),
                Quaternion.Euler(0f, 90f, 0f));
            yield return new WaitForSeconds(0.25f);
            warningImage.enabled = true;
            audSource.PlayOneShot(warningSound, 0.7f);
            yield return new WaitForSeconds(0.25f);
            warningImage.enabled = false;

        }

    }
    
}
