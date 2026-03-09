using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NeonLights : MonoBehaviour
{
    public Light lights;
    public MeshRenderer mesh;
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
            yield return new WaitForSeconds(Random.Range(5f, 30f));
            lights.enabled = false;
            mesh.enabled = false;
            yield return new WaitForSeconds(Random.Range(0.01f, 0.1f));
            lights.enabled = true;
            mesh.enabled = true;
            yield return new WaitForSeconds(Random.Range(0.01f, 0.1f));
            lights.enabled = false;
            mesh.enabled = false;
            yield return new WaitForSeconds(Random.Range(0.01f, 0.1f));
            lights.enabled = true;
            mesh.enabled = true;
        }
    }
}
