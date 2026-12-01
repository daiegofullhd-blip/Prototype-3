using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    public bool gameOver;

    public float floatForce;
    public float maxHeight = 15f;
    public float groundBounceForce = 7f;
    [SerializeField] private float gravityModifier = 1.5f;
    private Rigidbody playerRb;

    public InputAction floatAction;

    public ParticleSystem explosionParticle;
    public ParticleSystem fireworksParticle;

    private AudioSource playerAudio;
    public AudioClip moneySound;
    public AudioClip explodeSound;
    public AudioClip bounceSound;
    private Vector3 originalGravity;

    private void Awake()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAudio = GetComponent<AudioSource>();
        originalGravity = Physics.gravity;
        Physics.gravity = new Vector3(originalGravity.x, originalGravity.y * gravityModifier, originalGravity.z);
    }

    private void OnEnable()
    {
        if (floatAction.bindings.Count == 0) floatAction.AddBinding("<Keyboard>/space");
        floatAction.Enable();
    }

    private void OnDisable()
    {
        floatAction.Disable();
    }

    private void OnDestroy()
    {
        Physics.gravity = originalGravity;
    }


    // Start is called before the first frame update
    void Start()
    {
        // Apply a small upward force at the start of the game
        playerRb.AddForce(Vector3.up * 5, ForceMode.Impulse);

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (transform.position.y >= maxHeight && playerRb.linearVelocity.y > 0f)
        {
            playerRb.position = new Vector3(playerRb.position.x, maxHeight, playerRb.position.z);
            Vector3 velocity = playerRb.linearVelocity;
            velocity.y = 0f;
            playerRb.linearVelocity = velocity;
        }

        // While space is pressed and player is low enough, float up
        bool isFloating = floatAction.IsPressed() || (Keyboard.current != null && Keyboard.current.spaceKey.isPressed);
        if (isFloating && transform.position.y < maxHeight && !gameOver)
        {
            playerRb.AddForce(Vector3.up * floatForce);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        // if player collides with bomb, explode and set gameOver to true
        if (other.gameObject.CompareTag("Bomb") && !gameOver)
        {
            explosionParticle.Play();
            playerAudio.PlayOneShot(explodeSound, 1.0f);
            gameOver = true;
            Debug.Log("Game Over!");
            Destroy(other.gameObject);
        } 

        // if player collides with money, fireworks
        else if (other.gameObject.CompareTag("Money") && !gameOver)
        {
            fireworksParticle.Play();
            playerAudio.PlayOneShot(moneySound, 1.0f);
            Destroy(other.gameObject);

        }
        else if (other.gameObject.CompareTag("Ground") && !gameOver)
        {
            playerRb.AddForce(Vector3.up * groundBounceForce, ForceMode.Impulse);
            if (bounceSound != null) playerAudio.PlayOneShot(bounceSound, 1f);
        }

    }

}
