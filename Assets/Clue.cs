using UnityEngine;
using TMPro;

public class Clue : MonoBehaviour
{

    public TextMeshProUGUI dialogueText;
    public string[] lines;
    private bool isPlayerNear = false;
    private int currentIndex = 0;
    private Walk playerWalk;

    public void OnTriggerEnter2D(Collider2D other){
        if (other.CompareTag("Player")){
            isPlayerNear = true;
            dialogueText.text = "нажми E";
            playerWalk = other.GetComponent<Walk>();
        }
    }

    void OnTriggerExit2D(Collider2D other){
        if (other.CompareTag("Player")){
            isPlayerNear = false;
            dialogueText.text = "";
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
