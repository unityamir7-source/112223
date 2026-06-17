using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Anmicod : MonoBehaviour
{
   
    public GameObject Playerg; 
    public bool Stop = false; 
    public int Hp = 2;
    public GameObject[] Hpg;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Stop == false)
        {
            gameObject.transform.LookAt(Playerg.transform.position);
            transform.Translate(0, 0, 1 * Time.deltaTime);
        }
        if (Hp <= 0)
        {
            Destroy(gameObject);
        }
        switch (Hp)
        {
            case 2:
                Hpg[0].SetActive(true);
                Hpg[1].SetActive(true);
                break;
            case 1:
                Hpg[0].SetActive(false);
                Hpg[1].SetActive(true);
               
                break;
            case 0:
                Hpg[0].SetActive(false);
                Hpg[1].SetActive(false);
                Destroy(gameObject);
                break;
           
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Playe")
        {
            Stop = true;
            Player.Hpint--;

        }
        if (other.gameObject.tag == "Tir")
        {
            Hp--;
        }
    }
    public void OnTriggerExit(Collider other)
    {
      
        if (other.gameObject.tag == "Playe")
        {
            Stop = false;
        } 
       
    }
  
}
