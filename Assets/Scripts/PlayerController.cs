using UnityEngine;

public class PlayerController : MonoBehaviour {
    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;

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
        if (playerInput < 0) sr.flipX = true;
        else if (playerInput > 0) sr.flipX = false;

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

    void EndAttack() {
        isAttacking = false;
        anim.SetBool("isAttack", isAttacking);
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
