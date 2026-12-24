using UnityEngine;
using TMPro;

public class DialogueNPC : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public string[] lines;
    private int currentIndex = 0;
    private bool isPlayerNear = false;
    private Walk playerWalk;
    

     public void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            isPlayerNear = true;
            dialogueText.text = "Нажми Е чтобы поговорить";
            playerWalk = other.GetComponent<Walk>();
        }
    }

    public void OnTriggerExit2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            isPlayerNear = false;
            dialogueText.text = "";
            currentIndex = 0;
        }
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E)){
            if (currentIndex < lines.Length) {
                dialogueText.text = lines[currentIndex];
                currentIndex++;
                if (playerWalk != null) playerWalk.DontWalk();
            }else {
                dialogueText.text = "";
                currentIndex = 0;
                if (playerWalk != null) playerWalk.CanWalk();
            }}
    }
}
