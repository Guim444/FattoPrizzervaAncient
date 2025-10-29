using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantaCatapulta : MonoBehaviour
{
    private PlayerScript player;
    private PunchFly punchFly;
    private bool inSide = false;
    private bool pulsed = false;
    private Vector3 direction;
    public float rotationSpeed = 60;
    public float minSpeed = 60;
    public float maxSpeed = 720;
    public float dividendo = 5;
    public float maxTime = 5;
    [SerializeField] private bool autoMove = false;
    private Vector3 aumentCatapult = Vector3.zero;
    private bool lastPulsed = true;
    private int lessPulsed = 0;
    private int numPulsed = 0;
    [SerializeField] private KeyCode upKey = KeyCode.W;
    [SerializeField] private KeyCode downKey = KeyCode.S;
    [SerializeField] private KeyCode rightKey = KeyCode.D;
    [SerializeField] private KeyCode leftKey = KeyCode.A;


    private bool axisFireUsed = false;

    private GameObject myCamera;
    //private Animation animation;
    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        rotationSpeed = minSpeed;
        direction = gameObject.transform.right;
        myCamera = Camera.main.gameObject;
        //animation = GetComponent<Animation>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {


        if (inSide)
        {
            CheckKeys();

        }
    }

    private void CheckKeys()
    {
        /*if (autoMove)
        {

            player.currentTimeState += Time.deltaTime;
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            if (rotationSpeed < maxSpeed)
                rotationSpeed += Time.deltaTime * rotationSpeed / dividendo;
            else if (rotationSpeed > maxSpeed)
                rotationSpeed = maxSpeed;

            direction = gameObject.transform.rotation.eulerAngles;
            float diference = (direction.y / 90f) - Mathf.RoundToInt(direction.y / 90f);
            if (diference <= 0.01f && (pulsed || player.currentTimeState >= maxTime))
            {
                int forward = Mathf.RoundToInt(direction.y / 90f);
                switch (forward)
                {
                    case 1:
                        direction = new Vector3(1, 0, 0);
                        break;
                    case 2:
                        direction = new Vector3(0, 0, -1);
                        break;
                    case 3:
                        direction = new Vector3(-1, 0, 0);
                        break;
                    case 4:
                    case 0:
                        direction = new Vector3(0, 0, 1);
                        break;
                }
                print(direction);
                ExitPlant();
            }

            if ((Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetAxis("Punch") != 0) && rotationSpeed >= maxSpeed - maxSpeed / 10)
                pulsed = true;
        }
        if
        {*/
        if (Input.GetKey(upKey) || Input.GetAxis("JoyVertical") > 0)
        {
            if (aumentCatapult.z <= 25)
                aumentCatapult = new Vector3(0, 0, aumentCatapult.z - 0.1f);
            animator.SetFloat("Impulse", aumentCatapult.z);
            if (!lastPulsed)
                numPulsed++;
            else
            {
                lessPulsed++;
                if (lessPulsed > 3)
                    numPulsed = 0;
            }
            lastPulsed = true;
        }
        else if (Input.GetKey(downKey) || Input.GetAxis("JoyVertical") < 0)
        {
            if (aumentCatapult.z >= 0)
                aumentCatapult = new Vector3(0, 0, aumentCatapult.z + 0.5f);
            animator.SetFloat("Impulse", aumentCatapult.z);
            if (!lastPulsed)
                numPulsed++;
            else
            {
                lessPulsed++;
                if (lessPulsed > 3)
                    numPulsed = 0;
            }

            lastPulsed = true;
        }

        if (Input.GetKey(rightKey) || Input.GetAxis("JoyHorizontal") > 0)
        {
            aumentCatapult = new Vector3(aumentCatapult.x + 0.5f, 0, 0);
            animator.SetFloat("Giro", aumentCatapult.x);
            if (lastPulsed)
                numPulsed++;
            else
            {
                lessPulsed++;
                if (lessPulsed > 3)
                    numPulsed = 0;
            }

            lastPulsed = false;
        }
        else if (Input.GetKey(leftKey) || Input.GetAxis("JoyHorizontal") < 0)
        {
            aumentCatapult = new Vector3(aumentCatapult.x - 0.1f, 0, 0);
            animator.SetFloat("Giro", aumentCatapult.x);
            if (lastPulsed)
                numPulsed++;
            else
            {
                lessPulsed++;
                if (lessPulsed > 3)
                    numPulsed = 0;
            }

            lastPulsed = false;
        }

        if (aumentCatapult.magnitude > 25)
        {
            //direction = -aumentCatapult.normalized;
            direction = new Vector3(0, 0, aumentCatapult.z / 5);
            ExitPlant();
        }

        if (numPulsed > 5)
        {
            autoMove = true;
            //animation.Play();
        }

        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            /* int forward = Mathf.RoundToInt(transform.rotation.y / 90f);
             switch (forward)
             {
                 case 1:
                     direction = new Vector3(1, 0, 0);
                     break;
                 case 2:
                     direction = new Vector3(0, 0, -1);
                     break;
                 case 3:
                     direction = new Vector3(-1, 0, 0);
                     break;
                 case 4:
                 case 0:
                     direction = new Vector3(0, 0, 1);
                     break;
             }*/

            direction = new Vector3(1, 0, 0);
            print(direction);
            ExitPlant();
        }
        // }
    }

    public void EnterInThePlant(PlayerScript _player)
    {
        _player.anim.SetTrigger("EnterPlant");
        FindObjectOfType<CanvasPlayerScript>().SetCanvas(1);
        animator.SetBool("IsGiro", true);
        player = _player;
        StartCoroutine(animationFinished(0));
    }

    IEnumerator animationFinished(int i)
    {
        yield return new WaitForSeconds(0.3f);
        while (true)
        {
            if (!player.anim.GetCurrentAnimatorStateInfo(0).IsName("EnterPlant") && i == 0)
            {
                punchFly = player.punchFly.GetComponent<PunchFly>();
                player.gameObject.GetComponent<PunchFly>().enabled = false;
                player.gameObject.SetActive(false);
                rotationSpeed = minSpeed;
                player.currentTimeState = 0;
                autoMove = false;
                lastPulsed = true;
                numPulsed = 0;
                aumentCatapult.z = 0;
                animator.SetFloat("Impulse", 0);
                inSide = true;
                pulsed = false;
                yield break;
            }
            else if (!player.anim.GetCurrentAnimatorStateInfo(0).IsName("ExitPlant") && i == 1)
            {
                player.gameObject.transform.position = new Vector3(gameObject.transform.position.x, player.gameObject.transform.position.y, gameObject.transform.position.z) + direction;
                player.gameObject.GetComponent<PunchFly>().enabled = true;
                punchFly.StartFlyKick(direction, player.normalSpeed * animator.GetFloat("Impulse") / 5);
                player.gameObject.SetActive(true);
                player.anim.SetTrigger("ExitPlant");
                yield break;
            }

            yield return new WaitForSeconds(0.01f);
        }
    }
    public void ExitPlant(bool _killPlant = false)
    {
        animator.SetBool("IsGiro", false);
        aumentCatapult = Vector3.zero;
        FindObjectOfType<CanvasPlayerScript>().SetCanvas(3);
        if (_killPlant)
        {
            if (player == null) return;

            player.gameObject.transform.position = new Vector3(gameObject.transform.position.x, player.gameObject.transform.position.y, gameObject.transform.position.z);
            player.gameObject.GetComponent<CharacterController>().enabled = true;
            player.gameObject.SetActive(true);
            player.anim.SetTrigger("ExpulsionPlanta");
        }
        else
        {
            StartCoroutine(animationFinished(1));
        }
        inSide = false;


    }
}
