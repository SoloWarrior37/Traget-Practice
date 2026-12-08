using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f; //how fast the player is able to move
    public Rigidbody2D rb; //holds the rigidbody
    public GameManager gM; //references the gameManager script

    private void Start()
    {
        //references rigidbody attached to player
        rb = GetComponent<Rigidbody2D>();

        //Gets the gameManager script from firsst object in the heirarchy with the gamecontroller tag
        gM = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        //Initialising horizontal movement to 0
        float moveInput = 0f;

        //checking if the A key is pressed
        if (Input.GetKey(KeyCode.A))
        {
            moveInput = -1f; //sets movement upwards
        }

        //checks if 'D' is pressed
        else if (Input.GetKey(KeyCode.D))
        {
            moveInput = 1f; //sets movement downwards
        }

        //Creates a new volecity vector based on the input and speed
        Vector2 newVelocity = new Vector2(rb.linearVelocity.x, moveInput * speed);

        //assigning the velocity to our rigidbody for movement
        rb.linearVelocity = newVelocity;
    }
}
