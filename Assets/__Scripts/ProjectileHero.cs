using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Player projectile fired by Hero weapons (Chapters 31 & 32).
/// </summary>
[RequireComponent(typeof(BoundsCheck))]
public class ProjectileHero : MonoBehaviour
{
    private BoundsCheck bndCheck;
    private Renderer rend;

    [Header("Dynamic")]
    public Rigidbody rigid;
    [SerializeField]
    private eWeaponType _type;
    public float waveDir = 0f;

    private float birthTime;
    private float x0;

    public eWeaponType type
    {
        get { return _type; }
        set { SetType(value); }
    }

    void Awake()
    {
        bndCheck = GetComponent<BoundsCheck>();
        rend = GetComponent<Renderer>();
        rigid = GetComponent<Rigidbody>();
    }

    void Start()
    {
        birthTime = Time.time;
        x0 = transform.position.x;
    }

    void Update()
    {
        if (bndCheck.LocIs(BoundsCheck.eScreenLocs.offUp) ||
            bndCheck.LocIs(BoundsCheck.eScreenLocs.offDown) ||
            bndCheck.LocIs(BoundsCheck.eScreenLocs.offLeft) ||
            bndCheck.LocIs(BoundsCheck.eScreenLocs.offRight))
        {
            Destroy(gameObject);
            return;
        }

        // Phaser sinusoidal wave motion
        if (_type == eWeaponType.phaser && waveDir != 0f)
        {
            float age = Time.time - birthTime;
            Vector3 p = transform.position;
            p.x = x0 + Mathf.Sin(age * 16f) * 2.5f * waveDir;
            transform.position = p;
        }
    }

    public void SetType(eWeaponType eType)
    {
        _type = eType;
        WeaponDefinition def = Main.GET_WEAPON_DEFINITION(_type);
        if (rend != null)
        {
            Utils.SetMaterialColor(rend.material, def.projectileColor);
        }
    }

    public Vector3 vel
    {
        get { return rigid.linearVelocity; }
        set { rigid.linearVelocity = value; }
    }
}
