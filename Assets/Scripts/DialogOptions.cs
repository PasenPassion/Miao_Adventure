using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogOptions : MonoBehaviour
{
    public PeddleGame gameController;
    public Text questionText;
    public List<Button> buttons;
    int trueChoice = 0;
    void Start()
    {
        foreach (Transform child in transform)
        {
            if (child.GetComponent<Button>())
            {
                buttons.Add(child.GetComponent<Button>());
            }
        }
    }
    public void setContent(TextAsset textAsset)
    {
        foreach (var button in buttons)
        {
            button.gameObject.SetActive(false);
        }
        var content = textAsset.text.Split('|');
        trueChoice = int.Parse(content[1]);
        var options = content[0].Split(':');
        var question = options[0];
        questionText.text = question;
        for (int i = 0; i < options.Length - 1; i++)
        {
            buttons[i].GetComponentInChildren<Text>().text = options[i + 1];
            buttons[i].gameObject.SetActive(true);
        }
    }
    public void choose(int choice)
    {
        if (choice == trueChoice)
        {
            gameController.makeChoice(true);
        }
        else
        {
            gameController.makeChoice(false);
        }
    }
}
