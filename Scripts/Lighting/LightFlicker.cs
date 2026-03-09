using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    
    public Light lights;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Flicker());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator Flicker()
    {
        while (true)
        {
            lights.intensity = Random.Range(0.5f, 1.01f);
            

            // wait between 1-5 seconds for a new skyscraper to spawn
            yield return new WaitForSeconds(Random.Range(0.01f, 0.2f));
        }
    }
}
