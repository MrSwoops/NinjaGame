using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private AudioSource audSource;
    // Start is called before the first frame update
    void Start()
    {
        //Time.timeScale = 1;
        audSource = GameObject.Find("Main Camera").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Play()
    {
        SceneManager.LoadScene(1);
    }

    public void Quit() {
        StartCoroutine(Quiting());
    }
    private IEnumerator Quiting()
    {
        yield return new WaitForSeconds(1.5f);
        Application.Quit();
    }
}
