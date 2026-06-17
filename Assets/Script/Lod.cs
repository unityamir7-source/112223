using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Lod : MonoBehaviour
{
    public GameObject Mino, Name, Steng, Lodmap; 
    public static int Numbermap = 1;
    // Start is called before the first frame update
    void Start()
    {
        
        Numbermap = PlayerPrefs.GetInt("Map",Numbermap);
    }

    // Update is called once per frame
    void Update()
    {
        if (Numbermap <= 0)
        {
            Numbermap = 1;
        }
        print(Numbermap);
    }
    public void Togame(int a)
    {if (Numbermap >= a)
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(a);
        }
    }
    public void Tolod()
    {
        Time.timeScale = 1;
        Mino.SetActive(false);
        Name.SetActive(false);
        Steng.SetActive(false);
        Lodmap.SetActive(true);
    }
    public void Menomtd()
    {
        Time.timeScale = 1;
        Mino.SetActive(true);
        Name.SetActive(false);
        Steng.SetActive(false);
        Lodmap.SetActive(false);
    } 
    public void Nammtod()
    {
        Time.timeScale = 1;
        Mino.SetActive(false);
        Name.SetActive(true);
        Steng.SetActive(false);
        Lodmap.SetActive(false);

    }
    public void Stengmtod()
    {
        Time.timeScale = 1;
        Mino.SetActive(false);
        Name.SetActive(false);
        Steng.SetActive(true);
        Lodmap.SetActive(false);

    }
   
    public void Exit()
    {
        Application.Quit();
    }
}
