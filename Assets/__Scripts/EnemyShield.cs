using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Destructible shield part on Enemy_4 (Chapter 32).
/// Protects inner shields/hull until its own health reaches 0.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(BlinkColorOnHit))]
public class EnemyShield : MonoBehaviour
{
    [Header("Inscribed")]
    public float health = 10f;

    private List<EnemyShield> protectors = new List<EnemyShield>();
    private BlinkColorOnHit blinker;

    void Start()
    {
        blinker = GetComponent<BlinkColorOnHit>();
        if (blinker != null)
        {
            blinker.ignoreOnCollisionEnter = true;
        }

        if (transform.parent == null) return;
        EnemyShield shieldParent = transform.parent.GetComponent<EnemyShield>();
        if (shieldParent != null)
        {
            shieldParent.AddProtector(this);
        }
    }

    public void AddProtector(EnemyShield shieldChild)
    {
        protectors.Add(shieldChild);
    }

    public bool isActive
    {
        get { return gameObject.activeInHierarchy; }
        private set { gameObject.SetActive(value); }
    }

    public float TakeDamage(float dmg)
    {
        foreach (EnemyShield es in protectors)
        {
            if (es != null && es.isActive)
            {
                dmg = es.TakeDamage(dmg);
                if (dmg <= 0f) return 0f;
            }
        }

        if (blinker != null) blinker.SetColors();

        health -= dmg;
        if (health <= 0f)
        {
            isActive = false;
            return -health;
        }

        return 0f;
    }
}
