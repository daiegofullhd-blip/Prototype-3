using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputAction jumpAction;
    public float jumpForce = 10f;
    public float gravityModifier = 1.5f;
    public bool isOnGround = true;
    public bool gameOver = false;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    public AudioClip jumpSound;
    public AudioClip crashSound;
    public GameOverUI gameOverUI;

    private Rigidbody playerRb;
    private Animator playerAnim;
    private AudioSource playerAudio;
    private Vector3 originalGravity;

    private void Awake()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
        originalGravity = Physics.gravity;
        Physics.gravity = new Vector3(originalGravity.x, originalGravity.y * gravityModifier, originalGravity.z);
    }

    private void OnEnable()
    {
        if (jumpAction.bindings.Count == 0)
            jumpAction.AddBinding("<Keyboard>/space");
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        jumpAction.Disable();
    }

    private void OnDestroy()
    {
        Physics.gravity = originalGravity;
    }

    void Start()
    {
        playerAnim.SetFloat("Speed_f", 1f);
        if (dirtParticle != null) dirtParticle.Play();
    }

    void Update()
    {
        bool jumpRequested = jumpAction.WasPressedThisFrame();
        if (Keyboard.current != null) jumpRequested |= Keyboard.current.spaceKey.wasPressedThisFrame;

        if (jumpRequested && isOnGround && !gameOver)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
            playerAnim.SetTrigger("Jump_trig");
            if (dirtParticle != null) dirtParticle.Stop();
            if (jumpSound != null) playerAudio.PlayOneShot(jumpSound, 1f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            if (!gameOver && dirtParticle != null) dirtParticle.Play();
        }
        else if (collision.gameObject.CompareTag("Obstacle") && !gameOver)
        {
            gameOver = true;
            Debug.Log("Game Over!");
            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);
            if (explosionParticle != null) explosionParticle.Play();
            if (dirtParticle != null) dirtParticle.Stop();
            if (crashSound != null) playerAudio.PlayOneShot(crashSound, 1f);
            if (gameOverUI != null) gameOverUI.Show();
        }
    }
}
