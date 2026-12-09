using UnityEngine;
using UnityEngine.Splines;

public class SplineTubeMove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private SplineContainer splineContainer;
    private float climbSpeed = 3f;
    private string TubeTag = "Tube";

    private Rigidbody2D rb;
    private float progress = 0f;
    private bool onTube = false;
    private float savedGravity;

    void Start()
     {
        rb = GetComponent<Rigidbody2D>();
        savedGravity = rb.gravityScale;
    }

    void OnCollisionEnter2D(Collider2D other)
    {
        if (other.CompareTag(TubeTag))
        {
            onTube = true;
		Debug.Log("BOOM");
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(TubeTag))
        {
            onTube = false;
            rb.gravityScale = savedGravity;
        }
    }

    void Update()
    {
        
    }

}   

