using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UI : MonoBehaviour
{
    private PlayerController player;
    public Text healthText;
    public Image healthBar;
    private bool paused = false;
    public GameObject Camera;
    private AudioSource audSource;
    public AudioClip select;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player Character").GetComponent<PlayerController>();
        audSource = Camera.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        healthBar.rectTransform.localPosition = new Vector3(healthBar.rectTransform.rect.width * (player.currentHealth / player.maxHealth) - healthBar.rectTransform.rect.width, 0, 0);
        healthText.text = Mathf.Ceil(player.currentHealth).ToString() + "/" + player.maxHealth.ToString();

        if (Input.GetButtonDown("Pause"))
            Pause();
    }
    
    public void Resume()
    { Pause(); }
    public void Options() 
    { SceneManager.LoadScene(1, LoadSceneMode.Additive); }

    public void Quit() {
        SceneManager.LoadScene(0);
    }
    
    private void Pause()
    {
        paused = !paused;
        if (paused)
        {
            Time.timeScale = 0;
            transform.Find("Pause UI").gameObject.SetActive(true);
            Camera.GetComponent<AudioSource>().Pause();
            Camera.transform.Find("Pause Music").GetComponent<AudioSource>().Play();
        } else {
            Time.timeScale = 1;
            transform.Find("Pause UI").gameObject.SetActive(false);
            Camera.GetComponent<AudioSource>().Play();
            Camera.transform.Find("Pause Music").GetComponent<AudioSource>().Stop();
        }
    }
}
