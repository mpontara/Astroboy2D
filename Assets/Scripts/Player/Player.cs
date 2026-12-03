using UnityEngine;

public class Player : MonoBehaviour
{

    public Rigidbody2D myRigidbody2D;
    public Vector2 friction = new Vector2(.1f, 0);
    public float speed;
    public float forceJump = 2f;

    private void Update()
    {
      HandleMovement();
      HandleJump();
    }

    private void HandleMovement()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            //myRigidbody2D.MovePosition(myRigidbody2D.position - velocity * Time.deltaTime);
            myRigidbody2D.linearVelocity = new Vector2(-speed, myRigidbody2D.position.y);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            //myRigidbody2D.MovePosition(myRigidbody2D.position + velocity * Time.deltaTime);
            myRigidbody2D.linearVelocity = new Vector2(speed, myRigidbody2D.position.y);
        }

        if(myRigidbody2D.linearVelocity.x > 0)
        {
            myRigidbody2D.linearVelocity += friction; 
        }
        else if(myRigidbody2D.linearVelocity.x < 0)
        {
            myRigidbody2D.linearVelocity -= friction; 
        }

    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //myRigidbody2D.MovePosition(myRigidbody2D.position - velocity * Time.deltaTime);
            myRigidbody2D.linearVelocity = Vector2.up * forceJump;  
        }

    }

}
