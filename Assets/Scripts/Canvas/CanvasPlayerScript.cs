using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CanvasPlayerScript : MonoBehaviour
{
    [SerializeField] private PlayerScript player;
    [SerializeField] private Image progresBarStamina;
    [SerializeField] private Image progresBarStaminaToRecover;

    [SerializeField] private Image progresBarAdrenalina;

    [SerializeField] private Image progresBarLife;

    [SerializeField] private GameObject[] canvas;

    [SerializeField] private SpriteRenderer smashButtom;

    [SerializeField] private SpriteRenderer sprintIndicator;


    public GameObject[] charactersFaces;
    public Sprite[] protaFaces;
    public Sprite[] rioTutteFaces;
    public Sprite[] cloverFaces;
    public Sprite[] deciiseFaces;


    public Color[] intensidadSprint;

    public bool isMove;






    public void ChangeStamina()
    {
        progresBarStamina.fillAmount = player.stamina.Stamina / player.stamina.MaxStamina;
        progresBarStaminaToRecover.fillAmount = (player.stamina.Stamina + player.stamina.CurrentRegenStamina) / player.stamina.MaxStamina;
        if (player.gameObject.GetComponent<StaminaScript>().Stamina < player.gameObject.GetComponent<StaminaScript>().MaxStamina / 1.5f && player.gameObject.GetComponent<StaminaScript>().Stamina > player.gameObject.GetComponent<StaminaScript>().MaxStamina / 2.5f)

            charactersFaces[0].GetComponent<Image>().sprite = protaFaces[1];

        else if (player.gameObject.GetComponent<StaminaScript>().Stamina <= player.gameObject.GetComponent<StaminaScript>().MaxStamina/2.5f)

            charactersFaces[0].GetComponent<Image>().sprite = protaFaces[2];
        else
            charactersFaces[0].GetComponent<Image>().sprite = protaFaces[0];
    }

    public void ChangeLife()
    {
        progresBarLife.fillAmount = (player.GetLife() / 100f);
    }

    public void ChangeAdrenalina()
    {
        progresBarAdrenalina.fillAmount = player.adrenalina.Adrenalina / player.adrenalina.MaxAdrenalina;
    }

    public void ShowAdrenalina(bool _show)
    {
        progresBarStamina.enabled = !_show;
        progresBarStaminaToRecover.enabled = !_show;
        progresBarAdrenalina.enabled = _show;
    }

    public void SmashButtomActive(bool _active)
    {
        switch (_active)
        {
            case true:
                smashButtom.color = new Color(1, 1, 1, 1);
                break;
            case false:
                smashButtom.color = new Color(1, 1, 1, 0.5f);
                break;
        }
    }
    public void IntensiSprint(int i)
    {
        sprintIndicator.color = intensidadSprint[i];
    }
    public void SetCanvas(int i)
    {
        if (isMove == false)
            switch (i)
            {
                case 0:
                    canvas[0].SetActive(true);
                    canvas[1].SetActive(false);
                    canvas[2].SetActive(false);
                    canvas[3].SetActive(false);
                    canvas[4].SetActive(false);
                    break;
                case 1:
                    canvas[0].SetActive(false);
                    canvas[1].SetActive(true);
                    canvas[2].SetActive(false);
                    canvas[3].SetActive(false);
                    canvas[4].SetActive(false);
                    break;
                case 2:
                    canvas[0].SetActive(false);
                    canvas[1].SetActive(false);
                    canvas[2].SetActive(true);
                    canvas[3].SetActive(false);
                    canvas[4].SetActive(false);
                    break;
                case 3:
                    canvas[0].SetActive(false);
                    canvas[1].SetActive(false);
                    canvas[2].SetActive(false);
                    canvas[3].SetActive(true);
                    canvas[4].SetActive(false);
                    break;
                case 4:
                    canvas[0].SetActive(false);
                    canvas[1].SetActive(false);
                    canvas[2].SetActive(false);
                    canvas[3].SetActive(false);
                    canvas[4].SetActive(true);
                    break;
            }
        else
        {

            canvas[0].SetActive(true);
            canvas[1].SetActive(false);
            canvas[2].SetActive(false);
            canvas[3].SetActive(false);
            canvas[4].SetActive(false);
        }

    }

}
