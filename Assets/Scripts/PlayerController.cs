using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;


public class PlayerController : MonoBehaviour
{
    public float maxSpeed = 5f;
    public Vector2 playerInput;
    public Vector2 velocity;
    public Rigidbody2D rb2D;
    public Collider2D col;
    public List<Collider2D> colliders = new List<Collider2D>();
    public float accelerationTime = 0.25f;
    public float decelerationTime = 0.15f;
    public float acceleration;
    public float deceleration;

    public float apexTime = 1f;
    public float apexHeight = 5f;
    public float gravity;
    public float jumpVelocity;
    public float terminalVelocity = -10f;

    public bool isLeft = true;
    public bool isJumping = false;

    public float coyoteTime = 1f;
    public float timer = 0f;

    public Action OnStateChanged;
    public CharacterState CurrentState { get; private set; }

    public bool isDashing;

    public float dashSpeed = 5f;

    public float dashTimer = 0.5f;
    public float dashT = 0f;

    public float cooldownTimer = 1f;
    public float cooldownT;

    public bool canDash = true;


    Vector2 dashDirection;
    public CompositeCollider2D groundCol;
    Vector2 groundEnd;
    public float groundDist = 1f;
    Vector2 start;
    RaycastHit2D colliderRay;







    public enum FacingDirection
    {
        left, right
    }

    public enum CharacterState
    {
        idle, walking, jumping, falling, dead
    }


    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        gravity = -2*apexHeight/((apexTime)*(apexTime));
        jumpVelocity = 2*apexHeight/apexTime;
        acceleration = maxSpeed/accelerationTime;
        deceleration = maxSpeed/decelerationTime;

        ChangeState(CharacterState.idle);
    }

    void Update()
    {
        if (CurrentState == CharacterState.dead) return;

        playerInput = new Vector2();

        // The input from the player needs to be determined and
        // then passed in the to the MovementUpdate which should
        // manage the actual movement of the character.

        //player moving right
        if(Keyboard.current.rightArrowKey.isPressed){
            playerInput.x += 1;
        }
        //player moving left
        else if(Keyboard.current.leftArrowKey.isPressed){
            playerInput.x += -1;
        }

        //player is jumping
        if(Keyboard.current.upArrowKey.isPressed && (IsGrounded() || timer <= coyoteTime)){
            isJumping = true;
            timer = 999f;
        }

        //player is dashing left
        if(Keyboard.current.spaceKey.wasPressedThisFrame && Keyboard.current.leftArrowKey.isPressed && canDash){
            //set dash direction
            dashDirection = new Vector2(-1, 0);

            //player cannot dash again
            canDash = false;

            //player is currently dashing
            isDashing = true;
        }

        //player is dashing right
        if(Keyboard.current.spaceKey.wasPressedThisFrame && Keyboard.current.rightArrowKey.isPressed && canDash){
            dashDirection = new Vector2(1, 0);
            canDash = false;
            isDashing = true;
        }

        //player is dashing right
        if(Keyboard.current.spaceKey.wasPressedThisFrame && Keyboard.current.upArrowKey.isPressed && canDash){
            dashDirection = new Vector2(0, 1);
            canDash = false;
            isDashing = true;
        }

        //player is dashing right
        if(Keyboard.current.spaceKey.wasPressedThisFrame && Keyboard.current.downArrowKey.isPressed && canDash){
            dashDirection = new Vector2(0, -1);
            canDash = false;
            isDashing = true;
        }
        
        //dash cooldown timer
        if(!canDash){
            //increase the timer
            cooldownT += Time.deltaTime;

            //if the cooldown is over, players can dash again
            if(cooldownT > cooldownTimer){
                cooldownT = 0;
                canDash = true;
            }
        }

        MovementUpdate(playerInput);
        UpdateCharacterState();



    }

    private void UpdateCharacterState()
    {
        if (!isJumping && IsGrounded())
        {
            if (velocity.x != 0) ChangeState(CharacterState.walking);
            else ChangeState(CharacterState.idle);
        }
    }


    private void MovementUpdate(Vector2 playerInput)
    {
        //move the player horizontally
        if(playerInput.x != 0){
            velocity.x += acceleration * playerInput.x * Time.deltaTime;
            velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);

        }else{
            velocity.x = Mathf.MoveTowards(velocity.x, 0, deceleration * Time.deltaTime);
        }
        //rb2D.AddForce(speed * (Vector3)playerInput);

    }

    private void FixedUpdate(){
        //gravity
        if(!IsGrounded() && !isDashing){
            velocity.y += gravity * Time.fixedDeltaTime;
            velocity.y = Mathf.Clamp(velocity.y, terminalVelocity, velocity.y);
            timer += Time.fixedDeltaTime; //increase the time

            if (velocity.y > 0)
                ChangeState(CharacterState.jumping);
            else if (velocity.y < 0)
                ChangeState(CharacterState.falling);

        }else{
            velocity.y = 0f;
            timer = 0;//reset the time if grounded
        }

        if(isJumping){
            velocity.y = jumpVelocity;
            isJumping = false;
        }

        if(isDashing){
            //increase movemnet velocity
            velocity = dashDirection * dashSpeed;

            //increase the timer
            dashT += Time.fixedDeltaTime;

            //reached the timer
            if(dashT > dashTimer){
                dashT = 0;
                isDashing = false;//turn off dashing
            }
        }


        //player moves
        rb2D.linearVelocity = velocity;

        
    }

    public bool IsWalking()
    {
        return CurrentState == CharacterState.walking;



    }
    public bool IsGrounded()
    {
        start = (Vector2)transform.position;
        start.y -= 0.65f;
        groundEnd = (Vector2)transform.position;
        groundEnd.y -= groundDist;

        colliderRay = Physics2D.Linecast(start, groundEnd);
        Debug.DrawLine(start, groundEnd, Color.red);

        Debug.Log(colliderRay.collider);

        if(colliderRay.collider == groundCol){
            Debug.Log("yup");
            return true;
        }else{
            return false;
        }



    }

    public FacingDirection GetFacingDirection()
    {
        //stores last direction of player
        if(playerInput.x == -1){
            isLeft = true;
        }
        if (playerInput.x == 1){
            isLeft = false;
        }

        //flips the player to the correct direction
        if(isLeft){
            return FacingDirection.left;
        }else{
            return FacingDirection.right;
        }
    }
    
    private void ChangeState(CharacterState state)
    {
        if (CurrentState == state) return;

        //print(Enum.GetName(typeof(CharacterState), state));
        CurrentState = state;
        OnStateChanged?.Invoke();
    }

}
