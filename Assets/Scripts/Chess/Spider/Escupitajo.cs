using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Escupitajo : MonoBehaviour
{

    Vector3 escupitajoInicial;
    bool primeraVez;
    public GameObject goNido;

    // Start is called before the first frame update
    void Start()
    {
        escupitajoInicial = transform.localPosition;
        StartCoroutine("Escupitar");
        primeraVez = true;
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator Escupitar()
    {
        while (true) {
            if (primeraVez) {
                yield return new WaitForSeconds(0.499f);
                primeraVez = false;
            }
           
            transform.localPosition = new Vector3(transform.localPosition.x , transform.localPosition.y, transform.localPosition.z - 0.1f );
            yield return new WaitForSeconds(0.01f);
        }


    }

    private void OnTriggerEnter(Collider other)
    {

        //destruye el escupitajo
        Destroy(gameObject);
       //instancia el huevo 
        Vector3 vc3 = new Vector3(transform.position.x, transform.position.y, transform.position.z+0.75f);  
        Instantiate(goNido, vc3 , transform.localRotation);
    }

}


