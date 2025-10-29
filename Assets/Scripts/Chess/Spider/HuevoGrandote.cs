using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HuevoGrandote : MonoBehaviour
{
  
    public GameObject arañaGrandota;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine("ArañaGrandota");
   
        arañaGrandota.SetActive(false); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    IEnumerator ArañaGrandota() {
         //espera 3.3 seg   
         yield return new WaitForSeconds(3.3f);
       
         Destroy(gameObject);
         
         
         arañaGrandota.SetActive(true);
    }
}
