using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArañaGrande : MonoBehaviour
{
    //number random to move the spider 
    private int numRandom;
    //Rigidbody rbSpider;
    //Movement of the spider
    [SerializeField]
    float moveSpeed;
    //Sprider is moving or not
    bool isMoving;

    //public float speed;
    Vector3 spiderInicial;

    //Crear Variable INT y fución que limite el mapa para no salir


    // Start is called before the first frame update
    void Start()
    {
        isMoving = false;
        //SpiderMovement();
        spiderInicial = transform.localPosition;
        //Debug.Log("spider inicial localPos: " + spiderInicial);
        //Debug.Log("t p s " + transform.position);

        //StartCoroutine("Move");
    }

    // Update is called once per frame
    void Update()
    {
        /*
        if (spiderInicial.z >= -3.13f) {
            Debug.Log("1 limite z -3.13 " + spiderInicial.z);
        }

        if (spiderInicial.x  >= -3.64f) {
            Debug.Log("2 limite x <= -3.64 " + spiderInicial.x);
        }

        if (spiderInicial.x <= -11.17f) {
            Debug.Log("3 limite x > -11.7 " + spiderInicial.x);
        }

        if (spiderInicial.z  <= -13.8f) {
            Debug.Log("4 limite z > -13.8 " + spiderInicial.z);
        }
        */
    }


    /**
     *  Generate the number retated to the movement of the spider
     */
    public int GenerateNumberRandom(int min, int max)
    {
        numRandom = Random.Range(min, max);
        return numRandom;
    }


    public void MoveRandom()
    {
        StartCoroutine("MoveBigSpider");

    }

    //arreglar la araña
    //se ejecute la animacion de andar cuando se este moviendo
    //cuando pare vuelva a idle
    //prefabs
    //nidos de arañas pequeñas

    IEnumerator MoveBigSpider()
    {
        int rand = GenerateNumberRandom(1, 5);

        while (true)
        {

            if (rand == 1)
            {

                // Debug.Log("1");
                //if (spiderInicial.z + 1 <= -5)

                if (spiderInicial.z + 1 <= -5) //4
                                              // if (spiderInicial.z + 1  <= -3.13f)
                {
                    //hacia alante
                    transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + 0.1f);
                    //destino: (spider.z +1)

                    if (transform.localPosition.z >= (spiderInicial.z + 1))
                    {
                        spiderInicial.z = transform.localPosition.z;
                        //yield break;
                        StopCoroutine("MoveBigSpider");
                    }

                }
                else
                {
                    Debug.Log("limite 1, pos z: "+ spiderInicial.z);
                    StartCoroutine("MoveBigSpider");
                }
            }
            else if (rand == 2)
            {
                //if (spiderInicial.x +1 <= -3.64f)
                if (spiderInicial.x + 1 <= -5)
                    {
                    //Debug.Log("2");

                    //hacia la derecha
                    transform.localPosition = new Vector3(transform.localPosition.x + 0.1f, transform.localPosition.y, transform.localPosition.z);
                    //destino: (spider.x +1)
                    if (transform.localPosition.x >= (spiderInicial.x + 1))
                    {
                        spiderInicial.x = transform.localPosition.x;
                        //yield break;
                        StopCoroutine("MoveBigSpider");
                    }
                }
                else
                {
                    Debug.Log("limite 2, pos x: " + spiderInicial.x);
                    StartCoroutine("MoveBigSpider");
                    //-3.7    -3.7 <= -3.64  noooo
                }

            }
            else if (rand == 3)
            {
                if (spiderInicial.x - 1 >= -10)
                //if (spiderInicial.x -1 >= -11.17f)
                {
                    //Debug.Log("3");

                    //hacia la izquierda
                    transform.localPosition = new Vector3(transform.localPosition.x - 0.1f, transform.localPosition.y, transform.localPosition.z);
                    //destino: (spider.x -1)
                    //Debug.Log("tr l pos x: " + transform.localPosition.x);
                    //Debug.Log("spiderIni x "+ (spiderInicial.x -1));
                    if (transform.localPosition.x <= (spiderInicial.x - 1 ))
                    {
                         spiderInicial.x = transform.localPosition.x;
                        //yield break;
                        StopCoroutine("MoveBigSpider");
                    }
                }
                else
                {
                    Debug.Log("limite 3, pos x: " + spiderInicial.x);
                    StartCoroutine("MoveBigSpider");
                    //-10.42     -10.42 > -11.17 siiiiiii  menos 11.12
                }
            }
            else
            {
                //if (spiderInicial.z -1 >= -13.8f)
                if (spiderInicial.z - 1 >= -10)
                {
                    //Debug.Log("4");

                    //hacia atras                                                             
                    transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z - 0.1f);
                    //destino: (spider.z -1)
                 
                    //cuando has llegado a la siguiente posicion
                    if (transform.localPosition.z <= (spiderInicial.z - 1))
                    {
                        //asignar la posicion actual en la que se encuentra la araña a la posición modificada (spider)
                        spiderInicial.z = transform.localPosition.z;
                        //yield break;
                        StopCoroutine("MoveBigSpider");
                    }

                }
                else
                {
                    Debug.Log("limite 4, pos z: " + spiderInicial.z);
                    StartCoroutine("MoveBigSpider");

                }

            }
            yield return new WaitForSeconds(0.01f);
            //Debug.Log("stoppp and smell the roses");
        }
    }


    /*
 IEnumerator MoveBigSpider()
 {
     int rand = GenerateNumberRandom(1, 5);

     while (true)
     {
         if (rand == 1)
         {
             // Debug.Log("1");

             //if (spiderInicial.z + 1 <= -5)
             if (transform.localPosition.z  <= -3.13f)
             {
                 //hacia alante
                 transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + 0.1f);
                 //destino: (spider.z +1)

                 if (transform.localPosition.z >= (spiderInicial.z + 1))
                 {
                     spiderInicial = transform.localPosition;
                     //yield break;
                     StopCoroutine("MoveBigSpider");
                 }


             }
             else
             {
                 Debug.Log("limite 1, pos z: "+ transform.localPosition.z);
                 StartCoroutine("MoveBigSpider");
             }
         }
         else if (rand == 2)
         {
             //if (spiderInicial.x + 1 <= -5)
             if (transform.localPosition.x  <= -3.64f)
             {
                 //Debug.Log("2");

                 //hacia la derecha

                 transform.localPosition = new Vector3(transform.localPosition.x + 0.1f, transform.localPosition.y, transform.localPosition.z);

                 //destino: (spider.x +1)

                    if (transform.localPosition.x >= (spiderInicial.x + 1))
                    {
                        spiderInicial = transform.localPosition;
                        //yield break;
                        StopCoroutine("MoveBigSpider");
                     }


             }
             else
             {
                 Debug.Log("limite 2, pos x: "+ transform.localPosition.x);
                 StartCoroutine("MoveBigSpider");
             }

         }
         else if (rand == 3)
         {
             //if (spiderInicial.x - 1 >= -10)
             if (transform.localPosition.x <= -11.17f)
             {
                 //Debug.Log("3");

                 //hacia la izquierda
                 transform.localPosition = new Vector3(transform.localPosition.x - 0.1f, transform.localPosition.y, transform.localPosition.z);
                 //destino: (spider.x -1)

                 if (transform.localPosition.x <= (spiderInicial.x - 1))
                 {
                     spiderInicial = transform.localPosition;
                     // yield break;
                     StopCoroutine("MoveBigSpider");
                 }


             }
             else
             {
                 Debug.Log("limite 3, pos x: "+transform.localPosition.x);
                 StartCoroutine("MoveBigSpider");
             }
         }
         else
         {

             //if (spiderInicial.z - 1 >= -10)
             if (transform.localPosition.z >= -13.8f)
             {
                 //Debug.Log("4");

                 //hacia atras                                                             
                 transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z - 0.1f);
                 //destino: (spider.z -1)

                 if (transform.localPosition.z <= (spiderInicial.z - 1))
                 {
                     //asignar la posicion actual en la que se encuentra la araña a la posición modificada (spider)
                     spiderInicial = transform.localPosition;
                     // yield break;
                     StopCoroutine("MoveBigSpider");
                 }

             }
             else
             {
                 Debug.Log("limite 4, pos z: "+ transform.localPosition.z);
                 StartCoroutine("MoveBigSpider");
             }

         }
         yield return new WaitForSeconds(0.01f);
         //Debug.Log("stoppp and smell the roses");
     }
 }
  */

    /*
    IEnumerator MoveBigSpider222()
    {
        int rand = GenerateNumberRandom(1, 5);

        while (true)
        {

            if (rand == 1)
            {

                // Debug.Log("1");
                if (spiderInicial.z + 1 <= -5)
                {
                    //hacia alante
                    transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + 0.1f);
                    //destino: (spider.z +1)

                    if (transform.localPosition.z >= (spiderInicial.z + 1))
                    {
                        spiderInicial = transform.localPosition;
                        //yield break;
                        StopCoroutine("MoveBigSpider");
                    }

                }
                else
                {
                    Debug.Log("limite 1");
                    StartCoroutine("MoveBigSpider");
                }
            }
            else if (rand == 2)
            {
                if (spiderInicial.x + 1 <= -5)
                {
                    //Debug.Log("2");

                    //hacia la derecha
                    transform.localPosition = new Vector3(transform.localPosition.x + 0.1f, transform.localPosition.y, transform.localPosition.z);
                    //destino: (spider.x +1)
                    if (transform.localPosition.x >= (spiderInicial.x + 1))
                    {
                        spiderInicial = transform.localPosition;
                        //yield break;
                        StopCoroutine("MoveBigSpider");
                    }

                }
                else
                {
                    Debug.Log("limite 2");
                    StartCoroutine("MoveBigSpider");
                }

            }
            else if (rand == 3)
            {
                if (spiderInicial.x - 1 >= -10)
                {
                    //Debug.Log("3");

                    //hacia la izquierda
                    transform.localPosition = new Vector3(transform.localPosition.x - 0.1f, transform.localPosition.y, transform.localPosition.z);
                    //destino: (spider.x -1)
                    if (transform.localPosition.x <= (spiderInicial.x - 1))
                    {
                        spiderInicial = transform.localPosition;
                        // yield break;
                        StopCoroutine("MoveBigSpider");
                    }
                }
                else
                {
                    Debug.Log("limite 3");
                    StartCoroutine("MoveBigSpider");
                }
            }
            else
            {

                if (spiderInicial.z - 1 >= -10)
                {
                    //Debug.Log("4");

                    //hacia atras                                                             
                    transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z - 0.1f);
                    //destino: (spider.z -1)
                    if (transform.localPosition.z <= (spiderInicial.z - 1))
                    {
                        //asignar la posicion actual en la que se encuentra la araña a la posición modificada (spider)
                        spiderInicial = transform.localPosition;
                        // yield break;
                        StopCoroutine("MoveBigSpider");
                    }

                }
                else
                {
                    Debug.Log("limite 4");
                    StartCoroutine("MoveBigSpider");
                  
                }

            }
            yield return new WaitForSeconds(0.01f);
            //Debug.Log("stoppp and smell the roses");
        }
    }



    /*
    IEnumerator MoveSpiderr(int rand)
    {
        float num = 0;
        num++;

        if (rand == 1)
        {
            //hacia alante
            //transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z - 1);
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z - (num));
        }
        else if (rand == 2)
        {
            //hacia la derecha
            //transform.localPosition = new Vector3(transform.localPosition.x + 1, transform.localPosition.y, transform.localPosition.z - 1);
            transform.localPosition = new Vector3(transform.localPosition.x + 1, transform.localPosition.y, transform.localPosition.z - (num));
        }
        else if (rand == 3)
        {
            //hacia la izquierda
            //transform.localPosition = new Vector3(transform.localPosition.x - 1, transform.localPosition.y, transform.localPosition.z - 1);
            transform.localPosition = new Vector3(transform.localPosition.x - 1, transform.localPosition.y, transform.localPosition.z - (num));
        }
        else
        {
            //hacia atras
            //transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + 1);
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + (num));
        }

        yield return new WaitForSeconds(3f);
        StopCoroutine("MoveSpider");

    }


    public void MoveRandom1(int rand)
    {
        if (rand == 1)
        {
            //hacia alante
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z - 1);
        }
        else if (rand == 2)
        {
            //hacia la derecha
            transform.localPosition = new Vector3(transform.localPosition.x + 1, transform.localPosition.y, transform.localPosition.z - 1);
        }
        else if (rand == 3)
        {
            //hacia la izquierda
            transform.localPosition = new Vector3(transform.localPosition.x - 1, transform.localPosition.y, transform.localPosition.z - 1);

        }
        else
        {
            //hacia atras
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + 1);
        }


    }
     */



    /*
     * 
 CORRUTINA 
 
    IEnumerator Move()
    {

        Spider generatorNumber = new Spider();
        //int rand = generatorNumber.GenerateNumberRandom(1, 5);
        //A CAPON
        int rand = 1;
        int randd = 2;
        Debug.Log("rand: " + rand);
        

        if (rand == 1)
        {
            //eje z
            ///transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, speed * Time.deltaTime);
            //transform.Translate(Vector3.forward * Time.deltaTime);
            transform.Translate(Vector3.forward * Time.deltaTime * moveSpeed);
            Debug.Log("a");
        }
        else if (rand == 2)
        {
            //hacia la derecha
            //rbSpider.velocity = new Vector3(transform.localPosition.x * moveSpeed, transform.localPosition.y, transform.localPosition.z);

            //rbSpider.velocity = new Vector3(0, 0, transform.localPosition.z * moveSpeed);
            float step = moveSpeed * Time.deltaTime; // calculate distance to move
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, target.localPosition, step);

            Debug.Log("b");
        }
        else if (rand == 3)
        {
            //hacia abajo
            //rbSpider.velocity = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z * (-moveSpeed));
            rbSpider.velocity = new Vector3(0, 0, transform.localPosition.z * (-moveSpeed));
            Debug.Log("c");
        }
        else
        {
            //hacia la izquierda
            //rbSpider.velocity = new Vector3(transform.localPosition.x * (-moveSpeed), transform.localPosition.y, transform.localPosition.z);
            rbSpider.velocity = new Vector3(transform.localPosition.x * (-moveSpeed), 0, 0);  //1
            Debug.Log("d");
        }

        yield return new WaitForSeconds(3.1f);
        StopCoroutine("Move");
    }
    */

}
