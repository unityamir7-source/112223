using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// این کدهای پلیر ماست
/// </summary>
public class Player : MonoBehaviour
{
    public int Speed = 10;
    public Animator Animator; 
    public GameObject[] Hp;
   public static int Hpint = 3;
    public GameObject Panelbakht;
    //
    public GameObject Lunh;
    public GameObject Tir;
    public int Mapunmber;
 //   public Animator Takht;//
    //
    public GameObject Panelpals;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
       
        if (Hpint > 3)
        {
            Hpint = 3;
        }
        switch (Hpint)
        {
            case 3:
                Hp[2].SetActive(true);
                Hp[1].SetActive(true);
                Hp[0].SetActive(true);
                break;
            case 2:
                Hp[2].SetActive(false);
                Hp[1].SetActive(true);
                Hp[0].SetActive(true);
                break; ;
            case 1:
                Hp[2].SetActive(false);
                Hp[1].SetActive(false);
                Hp[0].SetActive(true);
                break;
            case 0:
                Hp[2].SetActive(false);
                Hp[1].SetActive(false);
                Hp[0].SetActive(false);
                Panelbakht.SetActive(true);
                break;
        }
     
        if (Input.GetKey(KeyCode.A))
        {

            transform.Translate(0, 0, Speed * Time.deltaTime);
            Animator.Play("Rah");
            transform.rotation = Quaternion.Euler(0, -180, 0);

        }
        if (Input.GetKey(KeyCode.D))
        {

            transform.Translate(0, 0, Speed * Time.deltaTime);
            Animator.Play("Rah");
            transform.rotation = Quaternion.Euler(0, 0, 0);


        }
        if (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.LeftShift))
        {

            transform.Translate(0, 0, 30 * Time.deltaTime);
            Animator.Play("Rah");
            transform.rotation = Quaternion.Euler(0, 180, 0);


        }
        if (Input.GetKey(KeyCode.D) && Input.GetKey(KeyCode.LeftShift))
        {

            transform.Translate(0, 0, 30 * Time.deltaTime);
            Animator.Play("Rah");
            transform.rotation = Quaternion.Euler(0, 0, 0);


        }
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            gameObject.GetComponent<Rigidbody>().velocity = new Vector3(0, 5, 0);
            Animator.Play("Jump");

        }
        if (Input.GetMouseButtonDown(0)) 
        {
            Instantiate(Tir, Lunh.transform.position, transform.rotation);
            Animator.Play("Shlic");
        }
    }
    public void Stop()
    {
        Time.timeScale = 0;
        Panelpals.SetActive(true);
    }
    public void Startpanel()
    {
        Time.timeScale = 1;
        Panelpals.SetActive(false);
    }
    public void Tkrar(int a)
    {
        Hpint = 3;
        SceneManager.LoadScene(a);
        Panelbakht.SetActive(false);    
    }
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Tir")
        {
            Lod.Numbermap = Mapunmber;
            Lod.Numbermap = 2;
            PlayerPrefs.SetInt("Map", Lod.Numbermap);
            PlayerPrefs.Save();
            SceneManager.LoadScene(Mapunmber);
        }
        if (collision.gameObject.tag == "Bo")
        {
            Hpint--;
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Tpmap")
        {
           
            SceneManager.LoadScene(Mapunmber);

        }
        if (other.gameObject.tag == "Bo")
        {
            Hpint--;
        } 
        if (other.gameObject.tag == "Jo")
        {
          gameObject.GetComponent<Rigidbody>().velocity =new Vector3(0, 10, 0);
        }
    }
}
