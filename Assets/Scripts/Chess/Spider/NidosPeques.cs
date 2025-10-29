//23-11-2019

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NidosPeques : MonoBehaviour
{
    //gameObject de la araña pequeña
    public GameObject arañaPeque;


    // Start is called before the first frame update
    void Start()
    {
        //comienza la corrutina (ver abajo)
        StartCoroutine("ArañaPeque");       

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
    IEnumerator ArañaPeque()
    {
        //espera 5 seg
        yield return new WaitForSeconds(5.0f);
        //se destruye el huevo pequeño
        Destroy(gameObject);
        //se instancia la araña pequeña
        Instantiate(arañaPeque, transform.localPosition, transform.localRotation);
    }
}
