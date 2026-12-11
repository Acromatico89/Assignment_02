using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed = 1.5f;
    public int damage = 30;
    public float timeBetweenAttacks = 2.0f;

    public bool blinkAfterDeath = true;
    public float blinkDuration = 1.0f;
    public float blinkInterval = 0.1f;

    private static string PlayerTag = "Player";
    private static string IdleState = "EnemyIdle";
    private static string PunchState = "EnemyPunch";
    private static string HurtState = "EnemyHurt";
    private static string DieState = "EnemyDie";

    private Rigidbody2D rb;
    private Animator animator;
    private Health health;
    private SpriteRenderer sr;
    private PlayerController player;

    private float originalScaleX = 0;
    private bool playerInRange = false;
    private bool isAttacking = false;
    private bool isHurt = false;
    private bool isDead = false;

    private Coroutine attackCoroutine;
    private Coroutine hurtCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();
        sr = GetComponent<SpriteRenderer>();

        if (rb == null || animator == null || health == null)
        {
            Debug.LogError(gameObject.name + " is missing Rigidbody2D, Animator or Health");
            enabled = false;
            return;
        }

        if (timeBetweenAttacks < 0) timeBetweenAttacks = 0;
        if (blinkInterval <= 0) blinkInterval = 0.1f;

        originalScaleX = transform.localScale.x;
    }

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag(PlayerTag);
        if (playerObject != null)
            player = playerObject.GetComponent<PlayerController>();

        if (player == null)
            Debug.LogError(gameObject.name + ": can't find the player, check the Player tag");
    }

    void Update()
    {
        if (isDead) return;

        if (!isAttacking && !isHurt)
            UtilityFunctions.PlayAnimation(animator, IdleState);
    }

    void FixedUpdate()
    {
        if (!CanChase()) return;

        Vector2 direction = ((Vector2)player.transform.position - rb.position).normalized;
        UtilityFunctions.FaceDirection(transform, direction.x, originalScaleX);
        rb.MovePosition(rb.position + Time.fixedDeltaTime * speed * direction);
    }

    bool CanChase()
    {
        if (isDead || isHurt || isAttacking || playerInRange) return false;
        if (player == null || player.IsDead()) return false;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver()) return false;
        return true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger || !other.CompareTag(PlayerTag)) return;

        playerInRange = true;
        StartAttack();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.isTrigger || !other.CompareTag(PlayerTag)) return;

        playerInRange = false;
        StopAttack();
    }

    void StartAttack()
    {
        if (attackCoroutine != null || isHurt || isDead) return;

        attackCoroutine = StartCoroutine(Attack());
    }

    void StopAttack()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        isAttacking = false;
    }

    IEnumerator Attack()
    {
        while (playerInRange && player != null && !player.IsDead())
        {
            yield return new WaitForSeconds(timeBetweenAttacks);

            if (player.IsDead()) break;

            isAttacking = true;
            FacePlayer();
            animator.Play(PunchState, 0, 0f);
            yield return null;

            while (!UtilityFunctions.IsAnimationFinished(animator, PunchState))
                yield return null;

            if (playerInRange)
                player.TakeHit(damage);

            isAttacking = false;
        }

        attackCoroutine = null;
    }

    public void TakeHit(int damageAmount)
    {
        if (isDead) return;

        health.TakeDamage(damageAmount);

        // getting hurt cancels the attack and resets the timer
        StopAttack();

        if (health.IsDead())
        {
            Die();
            return;
        }

        if (hurtCoroutine != null)
            StopCoroutine(hurtCoroutine);

        hurtCoroutine = StartCoroutine(Hurt());
    }

    IEnumerator Hurt()
    {
        isHurt = true;
        animator.Play(HurtState, 0, 0f);
        yield return null;

        while (!UtilityFunctions.IsAnimationFinished(animator, HurtState))
            yield return null;

        isHurt = false;
        hurtCoroutine = null;

        if (playerInRange)
            StartAttack();
    }

    void Die()
    {
        isDead = true;
        isHurt = false;

        if (hurtCoroutine != null)
        {
            StopCoroutine(hurtCoroutine);
            hurtCoroutine = null;
        }

        if (GameManager.Instance != null)
            GameManager.Instance.PlayerWon();

        StartCoroutine(DieAndDisappear());
    }

    IEnumerator DieAndDisappear()
    {
        animator.Play(DieState, 0, 0f);
        yield return null;

        while (!UtilityFunctions.IsAnimationFinished(animator, DieState))
            yield return null;

        // bonus - blink for a second and disappear
        if (!blinkAfterDeath || sr == null) yield break;

        float timer = 0f;
        while (timer < blinkDuration)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(blinkInterval);
            timer += blinkInterval;
        }

        Destroy(gameObject);
    }

    void FacePlayer()
    {
        if (player == null) return;

        float directionX = player.transform.position.x - transform.position.x;
        UtilityFunctions.FaceDirection(transform, directionX, originalScaleX);
    }
}
