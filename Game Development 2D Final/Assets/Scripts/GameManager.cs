using JetBrains.Annotations;
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    //variables
    public static GameManager instance;
    public GameObject playerObject;

    public AudioSource shootSound;

    public GameObject projectile;
    public InputActionReference fire;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shootSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (fire.action.WasPressedThisFrame())
        {
            shootSound.Play();
            SpawnBullet();
        }
    }

    public void SpawnBullet()
    {
        Instantiate(projectile, new Vector2(x: playerObject.transform.position.x, y: playerObject.transform.position.y), projectile.transform.rotation);
    }
}
