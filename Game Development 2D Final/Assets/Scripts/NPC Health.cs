using UnityEngine;

public class NPCHealth : MonoBehaviour
{
    //variables
    public float hp = 10f;
    public Rigidbody2D rb;
    public AudioSource hitSound;
    public AudioSource deathSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (hp < 1)
        {
            deathSound.Play();
            Destroy(gameObject);
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerProjectile"))
        {
            hitSound.Play();
            hp--;
        }
    }
}
