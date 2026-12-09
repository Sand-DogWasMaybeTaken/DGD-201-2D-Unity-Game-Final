using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    //variables
    public int hitpoints;
    public bool hitcooldown;
    public Rigidbody2D rb;
    public float movespeed = 8f;
    private Vector2 movedirection;
    public InputActionReference move;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        movedirection = move.action.ReadValue<Vector2>();
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(x: movedirection.x * movespeed, y: movedirection.y * movespeed);
    }
}
