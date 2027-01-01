using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private InputAction tapAction;
    private Rigidbody2D myRb;
    [SerializeField] float jumpForce;
    private GameManager gm;
    [SerializeField] private AudioClip tapClip;
    [SerializeField] private AudioClip crashClip;
    [SerializeField] private AudioClip pointClip;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tapAction = InputSystem.actions.FindAction("Tap");
        tapAction.performed += TapAction_performed;
        myRb = GetComponent<Rigidbody2D>();
        gm = FindAnyObjectByType<GameManager>();
    }

    private void TapAction_performed(InputAction.CallbackContext obj)
    {
        if(gm.GameRunning == false)
        {
            gm.StartGame();
            myRb.gravityScale = 1;
        }
        else
        {
            myRb.linearVelocity = Vector2.zero;
            myRb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
            
        }
        AudioSource.PlayClipAtPoint(tapClip, transform.position);
    }

    // Update is called once per frame
   public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "Hazard")
        {
AudioSource.PlayClipAtPoint(crashClip, Camera.main.transform.position);
        gm.GameRunning = false;
        gm.endGame();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.CompareTag("Score Box"))
    {
        gm.AddScore();
    }
    else if (collision.CompareTag("Star"))
    {
        AudioSource.PlayClipAtPoint(pointClip, Camera.main.transform.position);
        Destroy(collision.gameObject);
    }
}
    public void OnDestroy()
    {
        tapAction.performed -= TapAction_performed;
    }
}