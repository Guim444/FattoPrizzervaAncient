using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VialRiottute : MonoBehaviour
{
    public Animator anim;
    public int animationMoment;
    float i = 100;

    private void Start()
    {
        StartCoroutine(AnimateOnSliderValue());
    }
    IEnumerator AnimateOnSliderValue()
    {
        while (true)
        {
            i = i - 0.01f;
            anim.SetFloat("Norm", i);
            yield return new WaitForSeconds(1);
        }

    }
}
