using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour{

    public Text text;
    public string[] lines;
    public float textSpeed; // texts per second
    public AudioClip[] sounds;

    private int index;

    private void Start()
    {
        text.text = string.Empty;
        StartDialogue();
    }

    public void Continue()
    {
        if (text.text == lines[index])
        {
            NextLine();
        }
        else
        {
            StopAllCoroutines();
            text.text = lines[index];
        }
    }

    private void StartDialogue()
    {
        index = 0;
        StartCoroutine(TypeLine());
    }

    private IEnumerator TypeLine()
    {
        //play random sound i put in
        AudioClip clip = sounds[UnityEngine.Random.Range(0, sounds.Length)];
        SoundManager.Instance.PlaySound(clip);

        foreach (char c in lines[index].ToCharArray())
        {
            text.text += c;
            yield return new WaitForSeconds(1/textSpeed);
        }
    }

    void NextLine()
    {
        if(index < lines.Length - 1) 
        {
            index++;
            text.text = string.Empty;
            StartCoroutine (TypeLine());
        }
        else
        {
            CloseDialogue();
        }
    }

    public void CloseDialogue()
    {
        StopAllCoroutines();
        text.text = lines[index];

        //no more lines? CLOSE
        UIManager.main.SetHoveringState(false);
        gameObject.SetActive(false);
    }
}
