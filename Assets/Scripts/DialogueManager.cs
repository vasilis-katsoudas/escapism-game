
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public GameObject IntroDialogue;
    public GameObject EvilWizardDialogue;
    public GameObject TreeDialogue;
    public GameObject RevealDialogue;
    public GameObject EndDialogue;
    
    void Start()
    {
        EvilWizardDialogue.SetActive(false);
        TreeDialogue.SetActive(false);
        RevealDialogue.SetActive(false);
        EndDialogue.SetActive(false);
    }

    private void Update()
    {
       
    }

    //activate dialogue box
    public void StartDialogue(string dialogueBoxName)
    {
        
        ActivateDialogueBox(dialogueBoxName);
        
    }

    void ActivateDialogueBox(string dialogueBoxName)
    {
        // Activate the specific dialogue box based on its name
        switch (dialogueBoxName)
        {
            case "IntroDialogue":
                IntroDialogue.SetActive(true);
                break;
            case "EvilWizardDialogue":
                EvilWizardDialogue.SetActive(true);
                break;
            case "TreeDialogue":
                TreeDialogue.SetActive(true);
                break;
            case "RevealDialogue":
                RevealDialogue.SetActive(true);
                break;
            case "EndDialogue":
                EndDialogue.SetActive(true);
                break;
        }
    }
}