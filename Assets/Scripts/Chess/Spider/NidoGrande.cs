//23-11-2019

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NidoGrande : MonoBehaviour
{
    //gameObject de la araña grande
    public GameObject arañaGrandota;

    // Start is called before the first frame update

    void Start()
    {
        //comienza la corrutina (ver abajo)
        StartCoroutine("ArañaGrandota");
        //desactivo la araña grande
        //arañaGrandota.SetActive(false); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    IEnumerator ArañaGrandota()
    {
        //espera 3.3 seg   
        yield return new WaitForSeconds(3.3f);
        //destruye el huevo para instanciar la araña grande
        Destroy(gameObject);
        //instanciar la araña grande
        Instantiate(arañaGrandota, transform.localPosition, transform.localRotation);
        //activo araña
        //arañaGrandota.SetActive(true);
    }
}
