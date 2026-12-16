using UnityEngine;

public class EnemyController : MonoBehaviour
{

    //movement variables
    Vector2 velocity;
    Vector2 direction;
    public float speed;
    public float speedBoost = 1;
    public Rigidbody2D rb2D;
   
    //linecast variables
    RaycastHit2D colliderRay;
    public CompositeCollider2D groundCol;
    public Collider2D playerCol;
    Vector2 start;
    Vector2 groundEnd;
    public float groundDist = 2f;

    //sprite
    public SpriteRenderer bodyRenderer;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        velocity = new Vector2(0f, 0f);
        direction = new Vector2(-1f, 0f);

    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate(){

        //start position of line of sight is the enemy position
        start = (Vector2)transform.position;

        //range to detect ground
        groundEnd = (Vector2)transform.position;
        
        //enemy is facing left
        if(direction.x < 0){
            groundEnd.x -= groundDist;
        }else{//enemy is facing right
            groundEnd.x += groundDist;
        }

        //detect collisions with ground
        colliderRay = Physics2D.Linecast(start, groundEnd);
        Debug.DrawLine(start, groundEnd, Color.green);

        //checks if enemy is near the ground
        if(colliderRay.collider == groundCol){
            //flip the direction
            direction.x *= -1;
            //flip the player sprite visuals
            transform.Rotate(0f, 0f, 180f);
            //reset enemy speed
            speedBoost = 1;
            //reset enemy color
            bodyRenderer.color = Color.white;

        }else if(colliderRay.collider == playerCol){//checks if enemy sees the player
            //speed up the enemy
            speedBoost = 2f;
            //turn the enemy red
            bodyRenderer.color = Color.red;
        }else{
            //reset enemy speed
            speedBoost = 1;
            //reset enemy color
            bodyRenderer.color = Color.white;

        }
        
        //moving the enemy
        velocity = speed * direction * speedBoost;
        rb2D.linearVelocity = velocity;


    }
}
