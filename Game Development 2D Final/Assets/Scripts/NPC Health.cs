using Unity.VisualScripting;
using UnityEngine;

public class NPCHealth : MonoBehaviour
{
    //variables
    public float hp = 10f;
    public Rigidbody2D rb;
    public BoxCollider2D hitbox;
    public SpriteRenderer sprite;
    //position variables
    public Vector2 target;
    public Vector2 currentPos;
    public float speed;
   // Sound Variables
    public AudioSource hitSound;
    public AudioSource deathSound;
   // Bool Variables
    public bool deathSndplyed;
    public bool isDead;
  
    public GameObject player;
    public GameManager gameManager;

    private int corpseTimer = 2000;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        hitbox = GetComponent<BoxCollider2D>();
        isDead = false;
        deathSndplyed = false;
        player = GameObject.Find("Player");
        gameManager = GameManager.instance;
        speed = 6f;
    }

    // Update is called once per frame
    void Update()
    {
        //when the npc dies, play a death sound, change color to red, and make it so that it stops moving.
        if (hp < 1)
        {
            isDead = true;
            hitbox.isTrigger = true;
            rb.bodyType = RigidbodyType2D.Static;
            if (deathSndplyed == false)
            {
                deathSndplyed = true;
                deathSound.Play();
                gameManager.score++;
                gameObject.transform.tag = "Untagged";
            }
            sprite.color = Color.red;
        }
        //destroys itself after a few seconds from being dead
        if (isDead == true)
        {
            corpseTimer--;
            if (corpseTimer < 1)
            {
                Destroy(gameObject);
            }
        }else
        {
            target = player.transform.position;
            transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
        }
        
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        //when hit by a projectile lose hitpoints
        if (collision.CompareTag("PlayerProjectile"))
        {
            if (isDead == false)
            {
                hitSound.Play(); // Play a hitsound
                hp--;
                Destroy(collision.gameObject);
            }
        }
    }
}
