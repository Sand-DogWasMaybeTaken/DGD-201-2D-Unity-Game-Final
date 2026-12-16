using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    //variables
    public int hitpoints;
    public bool hitcooldown;
    public int hitTime;
    public Rigidbody2D rb;
    public SpriteRenderer color;
    public float movespeed = 8f;
    private Vector2 movedirection;
    public InputActionReference move;
    public GameManager gameManager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        color = GetComponent<SpriteRenderer>();
        hitpoints = 10;
        hitcooldown = false;
    }

    // Update is called once per frame
    void Update()
    {
        movedirection = move.action.ReadValue<Vector2>();
        //When hit cooldown is done, make it so that the player can get hit again.
        if (hitTime < 1)
        {
            color.color = Color.white;
            hitcooldown = false;
            movespeed = 8f;
        }
        hitTime--;
        gameManager.healthdisplay = hitpoints;
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(x: movedirection.x * movespeed, y: movedirection.y * movespeed);
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("NPC"))
        {
            if (hitcooldown == false)
            {
                color.color = Color.red;
                hitcooldown = true;
                hitpoints--;
                hitTime = 1200;
                movespeed = 12f;
            }
        }
    }
}
