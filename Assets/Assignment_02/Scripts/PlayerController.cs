using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 3.0f;

    private static string IdleState = "PlayerIdle";
    private static string WalkState = "PlayerWalk";
    private static string PunchState = "PlayerPunch";

    private Rigidbody2D rb;
    private Animator animator;
    private Health health;

    private Vector2 movement = Vector2.zero;
    private float originalScaleX = 0;
    private bool isPunching = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();

        if (rb == null || animator == null || health == null)
        {
            Debug.LogError("Player is missing Rigidbody2D, Animator or Health");
            enabled = false;
            return;
        }

        originalScaleX = transform.localScale.x;
    }

    void Update()
    {
        movement = Vector2.zero;

        if (!CanMove())
        {
            if (!isPunching)
                UtilityFunctions.PlayAnimation(animator, IdleState);
            return;
        }

        if (isPunching || Keyboard.current == null || Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartCoroutine(Punch());
            return;
        }

        movement += Keyboard.current.dKey.value * Vector2.right;
        movement += Keyboard.current.aKey.value * Vector2.left;
        movement += Keyboard.current.wKey.value * Vector2.up;
        movement += Keyboard.current.sKey.value * Vector2.down;
        movement = movement.normalized;

        if (movement.sqrMagnitude > 0)
        {
            UtilityFunctions.FaceDirection(transform, movement.x, originalScaleX);
            UtilityFunctions.PlayAnimation(animator, WalkState);
        }
        else
        {
            UtilityFunctions.PlayAnimation(animator, IdleState);
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + Time.fixedDeltaTime * speed * movement);
    }

    IEnumerator Punch()
    {
        isPunching = true;
        animator.Play(PunchState, 0, 0f);
        yield return null; // wait a frame so the animator is already in the punch state

        while (!UtilityFunctions.IsAnimationFinished(animator, PunchState))
            yield return null;

        isPunching = false;
    }

    public void TakeHit(int damage)
    {
        if (IsDead()) return;

        health.TakeDamage(damage);

        if (health.IsDead() && GameManager.Instance != null)
            GameManager.Instance.PlayerLost();
    }

    public bool IsDead()
    {
        return health == null || health.IsDead();
    }

    bool CanMove()
    {
        if (health.IsDead()) return false;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver()) return false;
        return true;
    }
}
