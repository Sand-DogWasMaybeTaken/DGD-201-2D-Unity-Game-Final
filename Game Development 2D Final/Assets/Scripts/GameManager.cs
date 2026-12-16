using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //variables
    public static GameManager instance;
    public GameObject playerObject;

    public AudioSource shootSound;
    //Game Object Variables
    public GameObject projectile;
    public GameObject npc;
    public InputActionReference fire;
    //NPC count
    public int wave;
    public int waveTimer = 3200;
    public bool waveStart;
    public int NPCamount;
    private int NPCspawnamount;

    public int score;

    //Text Variables
    public TextMeshProUGUI healthText;
    public int healthdisplay;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI enemycountText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerObject = GameObject.Find("Player");
        shootSound = GetComponent<AudioSource>();
        waveStart = true;
        score = 0;
        healthdisplay = 9999;
    }

    // Update is called once per frame
    void Update()
    {
        NPCspawnamount = NPCamount * wave;
        waveTimer--;
        if (waveTimer == 0)
        {
            waveTimer = 3200;
            wave++;
            waveStart = true;
        }
        //when you press the fire button, shoot a projectile
        if (fire.action.WasPressedThisFrame())
        {
            shootSound.Play();
            SpawnBullet();
        }
        //spawn npcs
        if (waveStart == true)
        {
            waveStart = false;
            SpawnNPC(NPCspawnamount);
        }
        enemycountText.text = "Enemies Spawn Amount: " + NPCspawnamount;
        scoreText.text = "Score: " + score;
        healthText.text = "HP: " + healthdisplay;
        if (healthdisplay == 0)
        {
            SceneManager.LoadScene("Game Over");
        }

    }

    public void SpawnBullet()
    {
        //spawn a bullet from the player
        Instantiate(projectile, new Vector2(x: playerObject.transform.position.x, y: playerObject.transform.position.y), projectile.transform.rotation);
    }

    public void SpawnNPC(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Instantiate(npc, new Vector2(Random.Range(-10, 10),Random.Range(1, 5)), npc.transform.rotation);
        }
    }
    
}
