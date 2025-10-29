using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantaTierra : MonoBehaviour
{
    private PlayerScript player;
    private bool inSide = false;
    public float forceJump = 50f;
    public Vector3 direction = Vector3.forward;
    public bool planningPlant = false;

    private void OnTriggerEnter(Collider other)
    {
        FindObjectOfType<CanvasPlayerScript>().SmashButtomActive(true);
        if (other.gameObject.tag == "Player" && !inSide)
        {
            player = other.gameObject.GetComponent<PlayerScript>();
            player.SetPlantaTierra(this);
            inSide = true;
            if (gameObject.name == "Planta_salto_salto_bueno")
                player.StartJump();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        FindObjectOfType<CanvasPlayerScript>().SmashButtomActive(false);
        if (other.gameObject.tag == "Player" && inSide)
        {
            player = other.gameObject.GetComponent<PlayerScript>();
            player.anim.SetBool("Jumping",true);
            player.SetPlantaTierra(null);
                player.anim.SetBool("Planning", true);
            player = null;
            inSide = false;

            if (gameObject.GetComponent<Animator>() != null)
                gameObject.GetComponent<Animator>().SetTrigger("S_mediano");
        }
    }
}
