using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MoveScript : BaseState
{
    #region VARIABLES
    private float speed = 0;
    private float distanceWithCamera = 0;
    private float verticalSpeed = 0;
    [SerializeField] private float gravity = 15;

    private bool onGround = true;

    public Vector3 toMove = Vector3.zero;
    public Vector3 lastDirection = Vector3.forward;

    private SpriteRenderer spriteRenderer;



    private CharacterController characterController;

    private GameObject myCamera;

    #endregion

    // Start is called before the first frame update
    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        myCamera = Camera.main.gameObject;
        distanceWithCamera = myCamera.transform.position.y - player.gameObject.transform.position.y;
        gravity = player.gravity;
    }

    private void Start()
    {
        spriteRenderer = player.children.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player.currentState != PlayerScript.State.INSIDEPLANT && player.currentState != PlayerScript.State.FLYINGKICK
            && player.currentState != PlayerScript.State.JUMPING && player.currentState != PlayerScript.State.PLANNING &&
            player.currentState != PlayerScript.State.AEREOPUNCH)
            CheckGravity();
        else
        {
            verticalSpeed = 0;
            onGround = false;
        }
    }

    public void MoveCameraUpLayer(Vector3 _position)
    {
        myCamera.gameObject.transform.position = new Vector3(myCamera.transform.position.x, _position.y + distanceWithCamera, myCamera.transform.position.z);

    }

    private void CheckGravity()
    {
        verticalSpeed -= gravity * Time.deltaTime;
        CollisionFlags collisionFlags = characterController.Move(new Vector3(0, verticalSpeed, 0) * Time.deltaTime);
        if ((collisionFlags & CollisionFlags.Below) != 0)
        {
            onGround = true;
        }
        else
            onGround = false;
        if (onGround)
            verticalSpeed = 0;
    }

    public override void Enter()
    {
        if (FindObjectOfType<RioTutteMainScript>().phase == 1)
            FindObjectOfType<CanvasPlayerScript>().charactersFaces[1].GetComponent<Image>().sprite = FindObjectOfType<CanvasPlayerScript>().rioTutteFaces[5];
        else if(FindObjectOfType<RioTutteMainScript>().phase == 2)
            FindObjectOfType<CanvasPlayerScript>().charactersFaces[1].GetComponent<Image>().sprite = FindObjectOfType<CanvasPlayerScript>().rioTutteFaces[1];
        else if (FindObjectOfType<RioTutteMainScript>().phase == 3)
            FindObjectOfType<CanvasPlayerScript>().charactersFaces[1].GetComponent<Image>().sprite = FindObjectOfType<CanvasPlayerScript>().rioTutteFaces[6];
        else if (FindObjectOfType<RioTutteMainScript>().phase == 4)
            FindObjectOfType<CanvasPlayerScript>().charactersFaces[1].GetComponent<Image>().sprite = FindObjectOfType<CanvasPlayerScript>().rioTutteFaces[4];
        player.currentTimeState = 0;
        speed = player.GetSpeed();
    }

    public override void Execute()
    {
        speed = player.GetSpeed();
        toMove = Vector3.zero;
        if (Input.GetKey(player.upKey) || Input.GetAxis("JoyVertical") > 0)
        {
            toMove += myCamera.transform.up;
            player.anim.SetBool("UpWalk?", true);
        }
        if (Input.GetKey(player.downKey) || Input.GetAxis("JoyVertical") < 0)
        {
            toMove -= myCamera.transform.up;
            player.anim.SetBool("UpWalk?", false);
        }
        if (Input.GetKey(player.rightKey) || Input.GetAxis("JoyHorizontal") > 0)
        {
            toMove += myCamera.transform.right;
            spriteRenderer.flipX = false;
        }
        if (Input.GetKey(player.leftKey) || Input.GetAxis("JoyHorizontal") < 0)
        {
            toMove -= myCamera.transform.right;
            spriteRenderer.flipX = true;

        }

        toMove = new Vector3(toMove.x, 0, toMove.z);
        toMove.Normalize();
        if (toMove.magnitude > 0)
        {
            lastDirection = toMove;
            //gameObject.transform.rotation = Quaternion.LookRotation(gameObject.transform.forward, toMove);

        }
        speed = player.ChangeSpeed(speed);
        player.toMove = toMove;
        CollisionFlags collisionFlags = characterController.Move(toMove * Time.deltaTime * speed);
    }
    public IEnumerator ZeroSpeed()
    {
        float i = 0;
        player.normalSpeed = 0;
        while (true)
        {
            i += Time.deltaTime;
            print(i);
            if (i >= 2)
            {
                player.normalSpeed = 5;
                yield break;
            }
            yield return new WaitForSeconds(0.01f);
                
        }
    }

    public override void Exit()
    {
    }
}
