using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : Health {
    void Start() {
        maxHealth = 200;
        base.Start();
    }

    protected override void Die() {
        base.Die();
    }
}
