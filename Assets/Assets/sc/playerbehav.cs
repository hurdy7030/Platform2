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

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Spike")
        {
            mybody.position = spawnpoint;
        }
    }

    private static float Curve(float t, float curve)
    {
        if (Mathf.Abs(curve) < 0.0001f)
            return t;
        return (Mathf.Exp(t * curve) - 1f) / (Mathf.Exp(curve) - 1f);
    }

    void FixedUpdate()
    {
        onGround = Physics2D.OverlapCircle(groundcheck.position, checksize, groundLayer);
        
        LastOnGroundTime -= Time.fixedDeltaTime;
        if (onGround)
        {
            LastOnGroundTime = coyoteTime;
        }
        
        bool hasInput = Mathf.Abs(inputForce.x) > 0.01f;
        float targetSpeed;
        if (hasInput)
        {
            targetSpeed = inputForce.x * speed;
        }
        else
        {
            targetSpeed = 0f;
        }
        float speedDif = targetSpeed - mybody.linearVelocityX;

        float direction;
        if (hasInput)
        {
            direction = Mathf.Sign(inputForce.x);
        }
        else
        {
            direction = 0f;
        }
        if (direction != previousDirection)
        {
            progress = 0f;
            previousDirection = direction;
        }

        float accelRate;
        float curve;
        if (hasInput)
        {
            accelRate = acceleration;
            curve = curvature;
        }
        else
        {
            accelRate = deceleration;
            curve = decurvature;
        }

        if (!onGround)
        {
            if (hasInput)
            {
                accelRate *= airAcceleration;
            }
            else
            {
                accelRate *= airDeceleration;
            }
        }

        
        float step = accelRate * Time.fixedDeltaTime;
        if (progress < 1f && speed > 0f)
        {
            float next = Mathf.Min(1f, progress + step / speed);
            step = speed * (Curve(next, curve) - Curve(progress, curve));
            progress = next;
        }

        
        mybody.linearVelocityX += Mathf.Clamp(speedDif, -step, step);

        if (Jump && LastOnGroundTime > 0)
        {
            mybody.linearVelocityY = jumpPower;
            LastOnGroundTime = 0f;
        }
        Jump = false;
    }
}
