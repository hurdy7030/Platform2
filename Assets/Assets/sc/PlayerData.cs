using UnityEngine;

public class PlayerData : MonoBehaviour
{
    [Header("Movement")]
    [Min(0.01f)] public float runMaxSpeed = 9.5f;
    public float runAcceleration = 9.5f;
    public float runDecceleration = 9.5f;

    [Header("Air Control")]
    [Range(0f, 1f)] public float accelInAir = 1f;
    [Range(0f, 1f)] public float deccelInAir = 1f;
    public bool doConserveMomentum = false;

    [Header("Gravity")]
    public float fallGravityMult = 2f;
    public float maxFallSpeed = 18f;
    public float fastFallGravityMult = 1f;
    public float maxFastFallSpeed = 20f;

    [Header("Jump")]
    public float jumpHeight = 6.5f;
    [Min(0.01f)] public float jumpTimeToApex = 0.5f;
    public float jumpCutGravityMult = 3.5f;

    [Header("Jump Apex")]
    [Range(0f, 1f)] public float jumpHangGravityMult = 1f;
    public float jumpHangTimeThreshold = 0f;
    public float jumpHangAccelerationMult = 1f;
    public float jumpHangMaxSpeedMult = 1f;

    [Header("Jump Assistance")]
    [Range(0.01f, 0.5f)] public float coyoteTime = 0.2f;
    [Range(0.01f, 0.5f)] public float jumpInputBufferTime = 0.2f;

    [Header("Wall Jump")]
    public Vector2 wallJumpForce = new Vector2(8.5f, 20f);
    [Range(0f, 1f)] public float wallJumpRunLerp = 0.075f;
    [Range(0f, 1.5f)] public float wallJumpTime = 0.3f;
    public bool doTurnOnWallJump = false;

    [Header("Wall Slide")]
    public float slideSpeed = -12f;
    public float slideAccel = 12f;

    public float gravityStrength => -2f * jumpHeight / (jumpTimeToApex * jumpTimeToApex);
    public float gravityScale => gravityStrength / Physics2D.gravity.y;
    public float jumpForce => Mathf.Abs(gravityStrength) * jumpTimeToApex;
    public float runAccelAmount => 50f * runAcceleration / runMaxSpeed;
    public float runDeccelAmount => 50f * runDecceleration / runMaxSpeed;

    private void OnValidate()
    {
        runAcceleration = Mathf.Clamp(runAcceleration, 0.01f, runMaxSpeed);
        runDecceleration = Mathf.Clamp(runDecceleration, 0.01f, runMaxSpeed);
    }
}
