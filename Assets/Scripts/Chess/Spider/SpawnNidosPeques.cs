using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnNidosPeques : MonoBehaviour
{
    [Space(7)]
    //intervalo de tiempo
    [Range(0.01f, 3)]
    public float interval;
    [Space(10)]
    //arañas peques
    public GameObject[] prefab;
    [Space(10)]
    //gama de colores 
    public Gradient objectColor;
    [Space(10)]
    float radio;


    // Start is called before the first frame update
    void Start()
    {

        //llama al metodo spawn 
         InvokeRepeating("Spawn", 0.955f, interval);

    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, 1);
    }

    //spawne enemigos
    void Spawn()
    {
        //Posición aleatoria 
        radio = 6;
        Vector2 positionIncircle = Random.insideUnitCircle;
        Vector3 objectPosition =
            new Vector3(positionIncircle.x * radio, 1,
                positionIncircle.y * radio);


        //Spawn Object
        GameObject spawnedObject =
            Instantiate(prefab[Random.Range(0, prefab.Length)],
                objectPosition, Quaternion.identity);


        //Renderer
        MeshRenderer renderer = spawnedObject.GetComponent<MeshRenderer>();
        if (renderer == null)
            renderer = spawnedObject.GetComponentInChildren<MeshRenderer>();

        renderer.material.color =
            objectColor.Evaluate(Random.value);



    }
}
