using UnityEngine;
using UnityEngine.InputSystem;

public class playerbehav : MonoBehaviour
{
    [Header("Movement（水平移动）")]
    // 最大水平速度，加速和松键减速的平均速率（每秒改变的速度）。
    [Min(0f)] public float speed = 10f;
    [Min(0f)] public float acceleration = 10f;
    [Min(0f)] public float deceleration = 20f;

    [Header("Air Control（空中控制）")]
    // 空中分别缩放加速和减速，0 表示不改变水平速度，1 表示与地面相同。
    [Range(0f, 1f)] public float airAcceleration = 0.6f;
    [Range(0f, 1f)] public float airDeceleration = 0.3f;

    [Header("Movement Curve（移动曲线）")]
    // 分别控制有输入和松键时的曲线形状，正值先慢后快，负值先快后慢。
    public float curvature = 1f;
    public float decurvature = -1f;

    [Header("Jump（跳跃）")]
    public float jumpPower;

    [Header("Ground Detection（地面检测）")]
    public Transform groundcheck;
    public float checksize;
    public LayerMask groundLayer;

    [Header("References（组件引用）")]
    public Rigidbody2D mybody;

    private Vector2 spawnpoint;
    private InputAction moveInput;

    private Vector2 inputForce;
    // 记录曲线进度和上次输入方向，转向或松键时重新计时。
    private float progress;
    private float previousDirection;

    private InputAction JumpInput;
    private bool Jump;
    private bool onGround;

  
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

    // 沿用原来的指数曲线，曲率为零时改用直线，避免除以零。
    private static float Curve(float t, float curve)
    {
        if (Mathf.Abs(curve) < 0.0001f)
            return t;
        return (Mathf.Exp(t * curve) - 1f) / (Mathf.Exp(curve) - 1f);
    }

    void FixedUpdate()
    {
        // 先判断是否落地，再选择本次物理更新的移动倍率。
        onGround = Physics2D.OverlapCircle(groundcheck.position, checksize, groundLayer);

        // 输入决定目标速度，速度差决定往哪个方向调整，松键时目标为零。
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

        // 起步、转向或松键只重置曲线，保留刚体当前的水平速度。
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

        // 有输入时向目标速度加速，松键时减速，空中使用各自的倍率。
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

        // 用曲线前后两点的差计算本次允许改变的速度，避免转向时瞬间反向。
        float step = accelRate * Time.fixedDeltaTime;
        if (progress < 1f && speed > 0f)
        {
            float next = Mathf.Min(1f, progress + step / speed);
            step = speed * (Curve(next, curve) - Curve(progress, curve));
            progress = next;
        }

        // 曲线结束后若仍有速度差（例如从满速反向），继续匀速调整，直到达到目标。
        mybody.linearVelocityX += Mathf.Clamp(speedDif, -step, step);

        if (Jump && onGround)
        {
            mybody.linearVelocityY = jumpPower;
        }
        Jump = false;
    }
}
