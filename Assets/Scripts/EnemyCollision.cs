using UnityEngine;



public class Enemy : MonoBehaviour

{

    public float moveSpeed = 2f;       // How fast the enemy moves

    public float changeDirectionTime = 2f; // How often it picks a new direction



    private Vector2 moveDirection;     // Current direction of movement

    private float timer;



    void Start()

    {

        // Start with a random movement direction

        PickRandomDirection();

    }



    void Update()

    {

        // Move the enemy in its current direction

        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);



        // Countdown until it changes direction again

        timer -= Time.deltaTime;

        if (timer <= 0f)

        {

            PickRandomDirection();

        }

    }



    void PickRandomDirection()

    {

        // Choose a random direction (left, right, up, down, diagonal)

        moveDirection = Random.insideUnitCircle.normalized;

        timer = changeDirectionTime;

    }



    private void OnCollisionEnter2D(Collision2D collision)

    {

        // If the enemy collides with the Player, destroy the Player

        if (collision.gameObject.CompareTag("Player"))

        {

            Destroy(collision.gameObject);

            Debug.Log("Player destroyed by enemy!");

        }

    }

}