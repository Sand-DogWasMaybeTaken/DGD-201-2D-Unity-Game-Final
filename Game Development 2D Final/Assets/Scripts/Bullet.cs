using UnityEngine;

public class Bullet : MonoBehaviour
{
    //variables
    public Rigidbody2D rb;
    public Vector2 direction;
    public float speed = 10f;
    private int decaytimer = 30;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector2(0, rb.transform.position.y + speed);
        if (decaytimer < 1)
        {
            Destroy(gameObject);
        }
    }
    private void FixedUpdate()
    {
        decaytimer -= 1;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
