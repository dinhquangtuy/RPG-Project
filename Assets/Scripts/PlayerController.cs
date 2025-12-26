using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour {
    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;

    [SerializeField] private Transform attackPoint;
    private float rangeAttackPoint = 0.2f;
    [SerializeField] private LayerMask enemyLayer;

    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpForce = 5f;

    float playerInput;
    bool isGround;
    bool isAttacking;

    void Start() {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update() {
        playerInput = Input.GetAxisRaw("Horizontal");

        // Flip
        if (playerInput < 0) {
            transform.localScale = new Vector3(-1, 1, 1);
        } else if (playerInput > 0) {
            transform.localScale = new Vector3(1, 1, 1);

        }

        anim.SetBool("isRunning", Mathf.Abs(playerInput) > 0.01f);

        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && isGround) {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGround = false;
            anim.SetBool("isGround", false);
            anim.SetTrigger("isJump");
        }

        // Attack
        if (Input.GetKeyDown(KeyCode.J) && !isAttacking) {
            isAttacking = true;
            anim.SetTrigger("Attack");
            anim.SetBool("isAttack", isAttacking);
        }
    }

    void FixedUpdate() {
        rb.velocity = new Vector2(playerInput * moveSpeed, rb.velocity.y);
    }

    void Attack() {
        int damage = Random.Range(20, 26);
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, rangeAttackPoint, enemyLayer);
        foreach (Collider2D target in enemies) {
            Health health = target.GetComponent<Health>();
            if (health != null) {
                health.TakeDamage(damage);
            }
        }
    }
    void EndAttack() {
        isAttacking = false;
        anim.SetBool("isAttack", isAttacking);
    }

    void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, rangeAttackPoint);
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("Ground")) {
            isGround = true;
            anim.SetBool("isGround", true);
        }
    }

    void OnCollisionExit2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("Ground")) {
            isGround = false;
            anim.SetBool("isGround", false);
        }
    }
}
