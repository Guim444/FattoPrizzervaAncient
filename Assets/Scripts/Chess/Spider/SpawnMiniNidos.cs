using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnMiniNidos : MonoBehaviour
{
    [Space(7)]
    //intervalo de tiempo
    [Range(0.01f, 3)]
    public float interval;
    [Space(10)]
    //arañas peques guardadas en un array (en el inspector se puede añadir tantos
    //nidos como queramos
    public GameObject[] prefabNidosPeques;
    [Space(10)]
    //gama de colores para aplicarselo a los mini nidos 
    //public Gradient objectColor;
    //[Space(10)]
    //radio por el cual se spawnean los nidos
    float radio;


    // Start is called before the first frame update
    void Start()
    {

        //llama al metodo spawn 
        // InvokeRepeating("Spawn", 0.955f, interval);
        Spawn();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /*
    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, 1);
    }
    */

    //spawne enemigos
    void Spawn()
    {
        //Posición aleatoria 
        radio = 7;
        Vector2 positionIncircle = Random.insideUnitCircle;
        Vector3 objectPosition =
            new Vector3(positionIncircle.x * radio, 1,
                positionIncircle.y * radio);


        //Spawn Objects (nidos pequeños)
        /*
        GameObject spawnedObject =
            Instantiate(prefabNidosPeques[Random.Range(0, prefabNidosPeques.Length)],
                objectPosition, Quaternion.identity);
        */


        //recorrer todos los prebsNidosPeques para instanciarlos
        for (int i=0 ; i < prefabNidosPeques.Length; i++)
        {
            Instantiate(prefabNidosPeques[i], transform.localPosition, Quaternion.identity);      
        }


        //Renderer
        /*
        MeshRenderer renderer = spawnedObject[].GetComponent<MeshRenderer>();
        if (renderer == null)
            renderer = spawnedObject.GetComponentInChildren<MeshRenderer>();
        */


        //aplica gama de colores
        //renderer.material.color =
        //  objectColor.Evaluate(Random.value);



    }
}
