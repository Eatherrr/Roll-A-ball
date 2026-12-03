using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed = 10;

    private Rigidbody rb;
    private float movementX;
    private float movementY;
    
    private int count;
    private int pickupsCollected;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    private GameManager gameManager;
    private bool gameEnded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        gameManager = FindFirstObjectByType<GameManager>();
        count = 0;
        pickupsCollected = 0;
        gameEnded = false;
        SetCountText();
        winTextObject.SetActive(false);
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!gameEnded && other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            pickupsCollected = pickupsCollected + 1;
            SetCountText();
        }
    }

    void SetCountText()
    {
        countText.text = "SCORE: " + count.ToString("D3") + "\nPICKUPS: " + pickupsCollected + " / 12";
        if (pickupsCollected >= 12 && !gameEnded)
        {
            gameEnded = true;
            gameManager.EndGame(true, count);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (gameEnded)
        {
            return;
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            gameEnded = true;
            gameManager.EndGame(false, count);
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Bumper"))
        {
            rb.AddForce(collision.contacts[0].normal * speed, ForceMode.Impulse);
            count = count + 2;
            SetCountText();
        }
    }



}