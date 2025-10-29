using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Nido : MonoBehaviour
{

    public GameObject arañaPeque;


    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine("ArañaPeque");       

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator ArañaPeque()
    {

        yield return new WaitForSeconds(6.3f);
        //se destruye el huevo
        Destroy(gameObject);
        //arañaPeque.SetActive(true);
        //se instancia la araña pequeña
        Instantiate(arañaPeque, transform.position, transform.rotation);
    }
}
