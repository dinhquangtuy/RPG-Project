using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : Health {

    private Animator anim;
    void Start() {
        maxHealth = 100;
        base.Start();
        anim = GetComponent<Animator>();
    }
    public override void TakeDamage(int damage) {
        base.TakeDamage(damage);
        Debug.Log("- " + damage + " HP, HP con lai: " + currentHealth);
        if (currentHealth > 0) {
            anim.SetTrigger("Hurt");
        }
    }

    protected override void Die() {
        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 0.3f);
    }
}
