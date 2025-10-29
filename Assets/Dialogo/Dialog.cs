using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dialog : MonoBehaviour
{

    public Button button;
    public GameObject dialogBox;
    public DialogStates[] dialogStates;
    public GameObject[] answerBox;
    public Sprite[] states;
    // Start is called before the first frame update
    void Start()
    {
        dialogBox.GetComponentInChildren<Text>().text = dialogStates[0].dialog;
        for (int i = 0; i < 4; i++)
            answerBox[i].SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void NextDialog()
    {

    }

    public void Finish()
    {

    }

}

[System.Serializable]
public class DialogStates
{
    public string dialog;
    public Answers[] answers;
    public Image moment;
    public int nextDialogNumber;
}


[System.Serializable]
public class Answers
{
    public string Answer;
    public Button button;
    public int nextDialogNumber;
    public int evento;
}
