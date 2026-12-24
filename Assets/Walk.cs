using JetBrains.Annotations;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using TMPro;
public class Walk : MonoBehaviour
{
    public float speed = 4f;
    SpriteRenderer sr;
    public Sprite walkSprite;
    public Sprite idleSprite;
    public bool isMoving = false;
    private bool canMove = true;
    
    public void DontWalk() {
    canMove = false;
    sr.sprite = idleSprite;
    }

    public void CanWalk() {
        canMove = true;
    }

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!canMove) return;
        isMoving = false;
        if (Input.GetKey(KeyCode.W)){
            transform.position += Vector3.up * speed * Time.deltaTime;
            isMoving = true;
        } if (Input.GetKey(KeyCode.A)){
            transform.position += Vector3.left * speed * Time.deltaTime;
            sr.flipX = true;
            isMoving = true;
        } if (Input.GetKey(KeyCode.D)){
            transform.position += Vector3.right * speed * Time.deltaTime;
            sr.flipX = false;
            isMoving = true;
        } if (Input.GetKey(KeyCode.S)){
            transform.position += Vector3.down * speed * Time.deltaTime;
            isMoving = true;
        } if (isMoving == true){
            sr.sprite = walkSprite;
        } if (isMoving == false){
            sr.sprite = idleSprite;
        }


    }
}
