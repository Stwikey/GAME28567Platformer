using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;


public class PlayerController : MonoBehaviour
{
    //component variable
    public Rigidbody2D rb2D;
    public Collider2D col;

    //movement variables
    public float accelerationTime = 0.25f;
    public float decelerationTime = 0.15f;
    public float acceleration;
    public float deceleration;
    public float maxSpeed = 5f;
    public Vector2 playerInput;
    public Vector2 velocity;

    //jumping variables
    public float apexTime = 1f;
    public float apexHeight = 5f;
    public float gravity;
    public float jumpVelocity;
    public float terminalVelocity = -10f;

    public float coyoteTime = 1f;
    public float timer = 0f;


    //visual variables
    public bool isLeft = true;
    public bool isJumping = false;
    public Action OnStateChanged;
    public CharacterState CurrentState { get; private set; }

    //dashing variables
    public bool isDashing;
    public float dashSpeed = 5f;
    public float dashTimer = 0.5f;
    public float dashT = 0f;
    public float cooldownTimer = 1f;
    public float cooldownT;
    public bool canDash = true;
    Vector2 dashDirection;

    //ground check variables
    public float groundOffset;
    public CompositeCollider2D groundCol;
    Vector2 groundEnd;
    public float groundDist = 1f;
    Vector2 start;
    RaycastHit2D leftGroundRay;
    RaycastHit2D rightGroundRay;
    public float offset = 0.65f;

    //linecast wall jumping variables
    Vector2 wallStart;
    Vector2 wallEnd;
    public float playerOffset = 1f;
    RaycastHit2D bottomwallRay;
    RaycastHit2D topwallRay;
    public float wallOffset = 1f;
    public float topOffset;
    public float bottomOffset;
    public bool isWalljumping;
    Vector2 wallJumpDirection;
    public float walljumpboostX;
    public float walljumpboostY;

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
            //set dash direction
            dashDirection = new Vector2(1, 0);
            canDash = false;
            isDashing = true;
        }

        //player is dashing up
        if(Keyboard.current.spaceKey.wasPressedThisFrame && Keyboard.current.upArrowKey.isPressed && canDash){
            //set dash direction
            dashDirection = new Vector2(0, 1);
            canDash = false;
            isDashing = true;
        }

        //player is dashing down
        if(Keyboard.current.spaceKey.wasPressedThisFrame && Keyboard.current.downArrowKey.isPressed && canDash){
            //set dash direction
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

        //player is wall jumping
        if(Keyboard.current.upArrowKey.isPressed && Keyboard.current.rightArrowKey.isPressed){
            wallJumpDirection = new Vector2(1f, 0f);
            isWalljumping = true;
        }

        if(Keyboard.current.upArrowKey.isPressed && Keyboard.current.leftArrowKey.isPressed){
            wallJumpDirection = new Vector2(-1f, 0f);
            isWalljumping = true;
        }

        //update player movement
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

        }else{//decelerate the player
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
            timer = 0;//reset the coyote time if grounded
        }

        //player is jumping
        if(isJumping){
            velocity.y = jumpVelocity;//make the player go up
            isJumping = false;
        }

        //player is dashing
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

        //creating the middle point of the start of the linecast
        wallStart = (Vector2)transform.position;
        wallStart.x += wallJumpDirection.x*playerOffset;
        
        //creating the middle point of the end of the linecast
        wallEnd = (Vector2)transform.position;
        wallEnd.x += wallJumpDirection.x*wallOffset;

        //starting point of the top line
        Vector2 wallStartTop = wallStart;
        wallStartTop.y += topOffset;

        //starting point of the bottom line
        Vector2 wallStartBottom = wallStart;
        wallStartBottom.y += bottomOffset;

        //ending point of the top line
        Vector2 wallEndTop = wallEnd;
        wallEndTop.y += topOffset;

        //ending point of the bottom line
        Vector2 wallEndBottom = wallEnd;
        wallEndBottom.y += bottomOffset;

        //top line linecast
        topwallRay = Physics2D.Linecast(wallStartTop, wallEndTop);

        //bottom line linecast
        bottomwallRay = Physics2D.Linecast(wallStartBottom, wallEndBottom);
        
        //drawing the lines
        Debug.DrawLine(wallStartTop, wallEndTop, Color.blue);
        Debug.DrawLine(wallStartBottom, wallEndBottom, Color.blue);

        //checks if any of the linecasts hit a wall
        if((topwallRay.collider == groundCol || bottomwallRay.collider == groundCol) && isWalljumping){
            //boost the player
            velocity.y = walljumpboostY;
            velocity.x = walljumpboostX * -wallJumpDirection.x;
            //set walljumping to be false
            isWalljumping = false;
        }else{
            isWalljumping = false;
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
        start.y -= offset;
        groundEnd = (Vector2)transform.position;
        groundEnd.y -= groundDist;

        //creating points for the two linecasts
        Vector2 startLeftGround = start;
        startLeftGround.x -= groundOffset;
        Vector2 startRightGround = start;
        startRightGround.x += groundOffset;
        Vector2 endLeftGround = groundEnd;
        endLeftGround.x -= groundOffset;
        Vector2 endRightGround = groundEnd;
        endRightGround.x += groundOffset;

        //left linecast
        leftGroundRay = Physics2D.Linecast(startLeftGround, endLeftGround);
        //right linecast
        rightGroundRay = Physics2D.Linecast(startRightGround, endRightGround);

        //drawing linecasts for debugging
        Debug.DrawLine(startLeftGround, endLeftGround, Color.red);
        Debug.DrawLine(startRightGround, endRightGround, Color.red);

        //checks if player is touching ground
        if(leftGroundRay.collider == groundCol || rightGroundRay.collider == groundCol){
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
