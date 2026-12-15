using UnityEngine;
using UnityEngine.InputSystem;

public class playerbehav : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 10f;
    public float acceleration = 10f;
    public float deceleration = 20f;

    [Header("Air Control")]
    public float airAcceleration = 0.6f;
    public float airDeceleration = 0.3f;

    [Header("Movement Curve")]
    public float curvature = 1f;
    public float decurvature = -1f;

    [Header("Jump")]
    public float jumpPower;

    [Header("Ground Detection")]
    public Transform groundcheck;
    public float checksize;
    public LayerMask groundLayer;

    [Header("References")]
    public Rigidbody2D mybody;

    private Vector2 spawnpoint;
    private InputAction moveInput;

    private Vector2 inputForce;
    private float progress;
    private float previousDirection;

    private InputAction JumpInput;
    private bool Jump;
    private bool onGround;

    [HideInInspector] 
    public float coyoteTime = 0.1f;

    private float LastOnGroundTime;

    //save spawn point and read input
    void Start()
    {
        spawnpoint = mybody.position;
        moveInput = InputSystem.actions.FindAction("move");
        JumpInput = InputSystem.actions.FindAction("Jump");
    }
    
    void Update()
    {
        inputForce = moveInput.ReadValue<Vector2>();

        if (JumpInput.WasPressedThisFrame())
            Jump = true;
    }
    
    void FixedUpdate()
    {
        GroundCheck();
        Move();
        CanJump();
    }

    // Check the ground and update coyote time.
    void GroundCheck()
    {
        onGround = Physics2D.OverlapCircle(groundcheck.position, checksize, groundLayer);

        if (onGround)
            LastOnGroundTime = coyoteTime;
        else
            LastOnGroundTime -= Time.fixedDeltaTime;
    }

    // Speed up or slow down based on horizontal input.
    void Move()
    {
        float targetSpeed;
        float direction;
        float accelRate;
        float curve;

        if (Mathf.Abs(inputForce.x) > 0f)
        {
            targetSpeed = inputForce.x * speed;
            direction = Mathf.Sign(inputForce.x);
            accelRate = acceleration;
            curve = curvature;

            if (!onGround)
                accelRate *= airAcceleration;
        }
        else
        {
            targetSpeed = 0f;
            direction = 0f;
            accelRate = deceleration;
            curve = decurvature;

            if (!onGround)
                accelRate *= airDeceleration;
        }

        // Restart the curve when the input direction changes
        if (direction != previousDirection)
        {
            progress = 0f;
            previousDirection = direction;
        }

        float step = accelRate * Time.fixedDeltaTime;
        if (progress < 1f && speed > 0f)
        {
            float next = Mathf.Min(1f, progress + step / speed);
            step = speed * (Curve(next, curve) - Curve(progress, curve));
            progress = next;
        }

        float speedDif = targetSpeed - mybody.linearVelocityX;
        mybody.linearVelocityX += Mathf.Clamp(speedDif, -step, step);
    }

    // curve calculate
    float Curve(float t, float curve)
    {
        if (Mathf.Abs(curve) < 0.0001f)
            return t;

        return (Mathf.Exp(t * curve) - 1f) / (Mathf.Exp(curve) - 1f);
    }

    // coyotetime
    void CanJump()
    {
        if (Jump && LastOnGroundTime > 0f)
        {
            mybody.linearVelocityY = jumpPower;
            LastOnGroundTime = 0f;
        }

        Jump = false;
    }

    // Return to the spawn point when entering the trigger.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "respawn")
            mybody.position = spawnpoint;
    }
}
