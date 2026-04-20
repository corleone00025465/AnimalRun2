using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class Player1 : MonoBehaviour
{
    public Text tex;
    public int i = 0;
    int s = 1;
    public AudioClip clip;
    public AudioSource AudioSource;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("b"))
        {
            i = i + 1;
            tex.text = i.ToString();
            Destroy(other.gameObject);
            AudioSource.PlayOneShot(clip);
        }
        if (other.CompareTag("a"))
        {
            i = i - 1;
            tex.text = i.ToString();
            Destroy(other.gameObject);
        }
        if (other.CompareTag("ps"))
        {
            SceneManager.LoadScene("start 1");
        }



    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
