using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstaclePhase2 : MonoBehaviour
{
    private bool roto = false;

    public void Chocado()
    {
        if (!roto)
        {
            roto = true;
            if (this.name == "SacoGrande")
            {
                GetComponent<Animator>().SetTrigger("Move");
                switch (FindObjectOfType<RioTutteMainScript>().phase)
                {
                    case 2:
                    case 3:
                    case 4:
                        FindObjectOfType<RioTuttePhase2>().timeStun = 4;
                        break;
                }
            }
            else
                switch (FindObjectOfType<RioTutteMainScript>().phase)
                {
                    case 2:
                    case 3:
                    case 4:
                        FindObjectOfType<RioTuttePhase2>().timeStun = 15;
                        break;
                }
        }
    }

    public bool GetRoto()
    {
        return roto;
    }
}
