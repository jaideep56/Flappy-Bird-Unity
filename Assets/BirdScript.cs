using UnityEngine;
using UnityEngine.AI;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D rb;
    public float jumpForce = 8f ;
    void Start()
    {
       rb = GetComponent<Rigidbody2D>();

    }

    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = Vector2.up * jumpForce ;
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        FindFirstObjectByType<GameManager>().GameOver();
        Debug.Log("Game Over!");
    }
}
