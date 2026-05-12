using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    public DialogueManager dialogueManager;
    public TreePayment treePayment;
    private GameObject player;
    private GameObject evilWizard;
    private GameObject tree;
    private GameObject otherself;
    private GameObject void1;
    public GameObject endingButton;
    
    private bool bossDialogueTriggered = false;
    private bool treeDialogueTriggered = false;
    private bool revealDialogueTriggered = false;
    private bool endDialogueTriggered = false;
    

    public GameObject titleScreen;
    public GameObject mainGame;

    [SerializeField] private TextMeshProUGUI gemText, healthPotionText, manaPotionText, staminaPotionText;

    public int gems { get; private set; }
    public int gemsCount;
    
    void Start()
    {
        if (instance == null) instance = this;
        gems = 0;

        player = GameObject.FindGameObjectWithTag("Player");
        evilWizard = GameObject.FindGameObjectWithTag("Boss");
        tree = GameObject.FindGameObjectWithTag("WisdomTree");
        otherself = GameObject.FindGameObjectWithTag("Otherself");
        void1 = GameObject.FindGameObjectWithTag("Void");
        
        treePayment.DeactivateTreeShop();
        otherself.SetActive(false);

        StartIntroDialogue();
        endingButton.SetActive(false);
    }

    void Update()
    {
        //check the distance between the player and the boss, etc.
        float distanceToBoss = Vector3.Distance(player.transform.position, evilWizard.transform.position);

        //set a distance threshold for boss, tree and end dialogue
        float bossDialogueDistanceThreshold = 5f;

        float distanceToTree = Vector3.Distance(player.transform.position, tree.transform.position);

        float treeDialogueDistanceThreshold = 5f;

        float distanceToVoid = Vector3.Distance(player.transform.position, void1.transform.position);

        //trigger boss dialogue when the player is close to the boss
        if (distanceToBoss < bossDialogueDistanceThreshold && !bossDialogueTriggered)
        {
            TriggerBossDialogue();
            bossDialogueTriggered = true;
        }

        //trigger tree dialogue when the player is close to the tree
        if (distanceToTree < treeDialogueDistanceThreshold && !treeDialogueTriggered)
        {
            TriggerTreeDialogue();
            treeDialogueTriggered = true;
        }

        //trigger the tree deal
        if (distanceToTree < treeDialogueDistanceThreshold && treeDialogueTriggered && Input.GetKeyDown(KeyCode.Space)){
            TriggerTreeDeal();
        }

        //transform evil wizard and start dialogue
        if (evilWizard.GetComponent<Boss>().status() == false)
        {
            otherself.SetActive(true);
            if (revealDialogueTriggered == false)
            {
                TriggerRevealDialogue();
                evilWizard.SetActive(false);
                revealDialogueTriggered = true; 
            }
        }

        //trigger the final dialogue in the void
        if (distanceToVoid < 30f && !endDialogueTriggered)
        {
            TriggerEndDialogue();
            endingButton.SetActive(true);
            endDialogueTriggered = true;
        }

    }

    private void Awake()
    {
        //ensure only one instance of GameManager exists
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    //add gems to total
    public void AddGems(int amount)
    {
        gemsCount += amount;
        UpdateGemsUI();
    }

    //pay to tree
    public void Pay(int amount)
    {
        gemsCount -= amount;
        UpdateGemsUI();
    }

    public int ShowGems()
    {
        return gemsCount;
    }

    private void UpdateGemsUI()
    {
        gemText.text = "" + gemsCount;
    }

    //start dialogues
    void StartIntroDialogue()
    {
        dialogueManager.StartDialogue("IntroDialogue");
    }

    void TriggerBossDialogue()
    {
        dialogueManager.StartDialogue("EvilWizardDialogue");
    }

    void TriggerTreeDialogue()
    {
        dialogueManager.StartDialogue("TreeDialogue");
    }

    void TriggerTreeDeal()
    {
        treePayment.ActivateTreeShop();
    }

    void TriggerRevealDialogue()
    {
        dialogueManager.StartDialogue("RevealDialogue");
    }

    void TriggerEndDialogue()
    {
        dialogueManager.StartDialogue("EndDialogue");
    }

    public void GameOver()
    {
        Debug.Log("Game Over");
        ReloadScene();
    }

    void ReloadScene()
    {
        //reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void StartNewGame()
    {
        //logic to start a new game
        SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
