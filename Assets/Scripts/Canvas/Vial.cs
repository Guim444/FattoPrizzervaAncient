using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Vial : MonoBehaviour
{
    public Animator anim;
    public float n;
    public int animationMoment;
    void Start()
    {
    }


    public void AnimateOnSliderValue(float i)
    {
        n = i;
        anim.SetFloat("Norm", i / 100);

    }

    IEnumerator RecoverVial()
    {
        while (true)
        {
            if (n == 100)
                yield break;
            n = n + 1f;

            anim.SetFloat("Norm", n / 100);
            yield return new WaitForSeconds(0.01f);
        }
    }
}
