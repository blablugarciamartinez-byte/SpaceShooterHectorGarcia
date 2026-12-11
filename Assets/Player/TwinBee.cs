using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] GameObject bombPrefab; // bomba inicial
    [SerializeField] int bombAmmo;
    [SerializeField] Transform shotPosition;

    [Header("Input Actions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference bomb;

    [Header("Stats")]
    [SerializeField] bombTypes currentBombType = bombTypes.Missile;
    [SerializeField] int lives = 3;
    private GameObject currentBombPrefab; // prefab de la bomba actual

    private float minX, maxX, minY, maxY; // límites de la cámara

    [Header("Sounds")]
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip bombSound;
    private AudioSource audioSource;



    public enum bombTypes
    {
        Missile, DropBomb
    }



    private void Awake()
    {
        currentBombPrefab = bombPrefab;
    }

    private void OnEnable()
    {
        move.action.Enable();
        shoot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shoot.action.started += OnShot;
        bomb.action.started += OnBomb;
    }

    

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        lives = GameInstance.Instance.GetLives();
        bombAmmo = GameInstance.Instance.GetAmmo();
        Camera cam = Camera.main;
        Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));

        minX = bottomLeft.x;
        maxX = topRight.x;
        minY = bottomLeft.y;
        maxY = topRight.y;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;

        if (mustShot)
        {
            mustShot = false;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
            audioSource.PlayOneShot(shootSound);
        }
        transform.position += (Vector3)(rawMovement * 10f) * Time.deltaTime;

        if (mustBomb)
        {
            if (bombAmmo > 0)
            {
                Instantiate(currentBombPrefab, shotPosition.position, Quaternion.identity);
                audioSource.PlayOneShot(bombSound);
                bombAmmo -= 1;
                GameInstance.Instance.SetAmmo(bombAmmo);
            }
            mustBomb = false;
        }
    }

    private void OnDisable()
    {
        move.action.Disable();
        shoot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shoot.action.started -= OnShot;
        bomb.action.started -= OnBomb;
    }

    bool mustShot = false;
    private void OnShot(InputAction.CallbackContext context)
    {
        mustShot = true;
    }

    bool mustBomb;
    private void OnBomb(InputAction.CallbackContext context)
    {
        mustBomb = true;
    }

    Vector2 rawMovement;
    private void OnMove(InputAction.CallbackContext context)
    {
        rawMovement = context.ReadValue<Vector2>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        switch (collision.gameObject.tag)
        {
            case "Enemy":
                lives--;
                audioSource.PlayOneShot(hitSound);
                GameInstance.Instance.SetLives(lives);
                if (lives <= 0)
                {
                    GameInstance.Instance.GameOver();
                    Destroy(gameObject);
                }
                break;
            case "PickUp":
                Pickup pickUp = collision.GetComponent<Pickup>();
                if (pickUp != null)
                {
                    PickUpBomb(pickUp.type, pickUp.prefab);
                    
                }
                if (pickUp == null)
                {
                    break;
                }
                break;
        }
    }

    public void PickUpBomb(bombTypes type, GameObject prefab)
    {
        if (currentBombType == type)
        {
            bombAmmo += 5;
        }
        else
        {
            currentBombType = type;
            currentBombPrefab = prefab;
            bombAmmo = 5;
        }

        GameInstance.Instance.SetAmmo(bombAmmo);
    }
}
