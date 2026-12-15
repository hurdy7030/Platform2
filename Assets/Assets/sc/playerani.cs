using UnityEngine;
using UnityEngine.InputSystem;

public class playerani : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private playerbehav player;
    private SpriteRenderer spriteRenderer;
    private InputAction moveInput;
    private string currentState;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        moveInput = InputSystem.actions.FindAction("Move", throwIfNotFound: true);
    }

    private void Update()
    {
        // check if on ground or not
        bool onGround = Physics2D.OverlapCircle(player.groundcheck.position, player.checksize, player.groundLayer);
        float horizontal = moveInput.ReadValue<Vector2>().x;

        // filp chr sprite based on input
        if (horizontal != 0)
        {
            spriteRenderer.flipX = horizontal < 0;
        }

        // if on air play jumpani first
        if (!onGround)
        {
            PlayState("Base Layer.Jump");
        }
        else if (Mathf.Abs(horizontal) > 0f)
        {
            PlayState("Base Layer.Walk_ani");
        }
        else
        {
            PlayState("Base Layer.Idle_ani");
        }
    }

    private void PlayState(string state)
    {
        // play first frame when change state
        if (currentState != state)
        {
            animator.Play(state, 0, 0f);
            currentState = state;
        }
    }
}
