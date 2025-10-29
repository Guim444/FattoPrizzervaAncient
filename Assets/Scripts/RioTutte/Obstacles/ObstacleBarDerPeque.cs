using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleBarDerPeque : MonoBehaviour
{
    [SerializeField]private RioTutteMainScript mainScript;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemie") && mainScript.animator.GetCurrentAnimatorStateInfo(0).IsName("Damage"))
        {
            mainScript.animator.SetTrigger("Fall");
        }

    }
}
