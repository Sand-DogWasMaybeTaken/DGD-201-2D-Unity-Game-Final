using UnityEngine;
using UnityEngine.InputSystem;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shootSound = GetComponent<AudioSource>();
        waveStart = true;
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
            Instantiate(npc, new Vector2(Random.Range(-10, 10),Random.Range(-5, 5)), npc.transform.rotation);
        }
    }
    
}
