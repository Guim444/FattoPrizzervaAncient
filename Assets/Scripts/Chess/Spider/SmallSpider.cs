using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmallSpider : MonoBehaviour
{
    //number random to move the spider 
    private int numRandom;
    //Movement of the spider
    [SerializeField]
    float moveSpeed;
    //Sprider is moving or not
    bool isMoving;

    Vector3 spiderInicial;
    //random 1-4
    int rand;

    //Crear Variable INT y fución que limite el mapa para no salir

    // Start is called before the first frame update
    void Start()
    {
        isMoving = false;
        SpiderMovement();
        spiderInicial = transform.localPosition;
        //StartCoroutine("Move");
    }

    // Update is called once per frame
    void Update()
    {
    }

    /*
     *  Movemente of the spider
     */
    public void SpiderMovement()
    {
        int randVelocity = GenerateNumberRandom(1, 3);
        //Debug.Log("rand: " + rand);
        MoveRandom(randVelocity);

    }


    /**
     *  Generate the number retated to the movement of the spider
    */
    public int GenerateNumberRandom(int min, int max)
    {
        numRandom = Random.Range(min, max);
        return numRandom;
    }


    public void MoveRandom(int randVelocity)
    {
        //1 o 2 dependiendo la velocidad
        //StartCoroutine("MoveSmallSpider0", randVelocity);
        //1 o 2 o 3 o 4       

        //1 o 3

        StartCoroutine(MoveSmallSpider(randVelocity,rand));

    }


    //se ejecute la animacion de andar cuando se este moviendo
    //cuando pare vuelva a idle





    IEnumerator MoveSmallSpider(int randVelocity,int rand)
    {

        while (true)
        {

            if (randVelocity == 1)
            {

                //Debug.Log("ARAÑAS PEQUEÑAS LENTAS");
                rand = Random.Range(1, 5);

                if (rand == 1)
                    {
                       // Debug.Log("1-");

                        //hacia alante
                        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + 0.45f);
                        //destino: (spider.z +1)

                        if (transform.localPosition.z >= (spiderInicial.z + 1))
                        {
                            spiderInicial = transform.localPosition;
                            StopCoroutine("MoveSmallSpider");
                        }
                    }
                    else if (rand == 2)
                    {
                    // Debug.Log("2-");

                    //hacia la derecha
                    transform.localPosition = new Vector3(transform.localPosition.x + 0.45f, transform.localPosition.y, transform.localPosition.z);
                        //destino: (spider.x +1)
                        if (transform.localPosition.x >= (spiderInicial.x + 1))
                        {
                            spiderInicial = transform.localPosition;
                            //yield break;
                            StopCoroutine("MoveSmallSpider");
                        }
                    }
                    else if (rand == 3)
                    {
                    //  Debug.Log("3-");

                         //hacia la izquierda
                         transform.localPosition = new Vector3(transform.localPosition.x - 0.45f, transform.localPosition.y, transform.localPosition.z);
                        //destino: (spider.x -1)
                        if (transform.localPosition.x <= (spiderInicial.x - 1))
                        {
                            spiderInicial = transform.localPosition;
                            StopCoroutine("MoveSmallSpider");
                        }
                    }
                    else
                    {
                        // Debug.Log("4-");

                        //hacia atras                                                             
                        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z - 0.45f);
                        //destino: (spider.z -1)
                        if (transform.localPosition.z <= (spiderInicial.z - 1))
                        {
                            //asignar la posicion actual en la que se encuentra la araña a la posición modificada (spider)
                            spiderInicial = transform.localPosition;
                            StopCoroutine("MoveSmallSpider");
                        }
                    }

            }   //ARAÑAS PEQUEÑAS RAPIDAS
            else if (randVelocity == 2)
                    {
                        //Debug.Log("ARAÑAS PEQUEÑAS RAPIDAS");

                        rand = Random.Range(1, 5);

                        if (rand == 1)
                            {
                           // Debug.Log("1+");

                            //hacia alante
                            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + 0.95f);
                            //destino: (spider.z +1)

                            if (transform.localPosition.z >= (spiderInicial.z + 1))
                            {
                                spiderInicial = transform.localPosition;
                                StopCoroutine("MoveSmallSpider");
                            }
                        }
                        else if (rand == 2)
                        {
                            //Debug.Log("2+");

                            //hacia la derecha
                            transform.localPosition = new Vector3(transform.localPosition.x + 0.95f, transform.localPosition.y, transform.localPosition.z);
                            //destino: (spider.x +1)
                            if (transform.localPosition.x >= (spiderInicial.x + 1))
                            {
                                spiderInicial = transform.localPosition;
                                StopCoroutine("MoveSmallSpider");
                            }
                        }
                        else if (rand == 3)
                        {
                            //Debug.Log("3+");

                            //hacia la izquierda
                            transform.localPosition = new Vector3(transform.localPosition.x - 0.95f, transform.localPosition.y, transform.localPosition.z);
                            //destino: (spider.x -1)
                            if (transform.localPosition.x <= (spiderInicial.x - 1))
                            {
                                spiderInicial = transform.localPosition;
                                StopCoroutine("MoveSmallSpider");
                            }
                        }
                        else
                        {
                            //Debug.Log("4+");

                            //hacia atras                                                             
                            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z - 0.95f);
                            //destino: (spider.z -1)
                            if (transform.localPosition.z <= (spiderInicial.z - 1))
                            {
                                //asignar la posicion actual en la que se encuentra la araña a la posición modificada (spider)
                                spiderInicial = transform.localPosition;
                                StopCoroutine("MoveSmallSpider");
                            }
                        }

            }

            yield return new WaitForSeconds(0.1f);

        }


    }
}
