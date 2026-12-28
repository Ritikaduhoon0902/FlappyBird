using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
   private Rigidbody2D rb;
   [SerializeField] private float jumpForce = 5f;
   [SerializeField] private AudioSource audioSource;
   [SerializeField] private AudioClip flapClip;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        if (Time.timeScale > 0 && Input.GetKeyDown(KeyCode.Space)) {
            rb.linearVelocityY= jumpForce;
            audioSource.PlayOneShot(flapClip);

        }
    }
}
