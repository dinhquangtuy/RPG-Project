using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour {
    public int maxHealth;
    protected int currentHealth;
    protected virtual void Start() {
        currentHealth = maxHealth;
    }

    public virtual void TakeDamage(int damage) {
        currentHealth -= damage;
        if (currentHealth <= 0) {
            currentHealth = 0;
            Die();
        }
    }

    protected virtual void Die() {
        Destroy(gameObject);
    }
}
