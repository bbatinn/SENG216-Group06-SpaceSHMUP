using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Weapon types available to the Hero and PowerUps (Chapter 32).
/// </summary>
public enum eWeaponType
{
    none,       // The default / no weapon
    blaster,    // A simple blaster
    spread,     // Multiple shots simultaneously
    phaser,     // Shots that move in waves
    missile,    // Homing missiles
    laser,      // Damage over time
    shield      // Raise shieldLevel
}

/// <summary>
/// Configurable weapon definition shown in the Inspector on Main.
/// </summary>
[System.Serializable]
public class WeaponDefinition
{
    public eWeaponType type = eWeaponType.none;
    [Tooltip("Letter to show on the PowerUp Cube")]
    public string letter;
    [Tooltip("Color of PowerUp Cube")]
    public Color powerUpColor = Color.white;
    [Tooltip("Prefab of Weapon model that is attached to the Player Ship")]
    public GameObject weaponModelPrefab;
    [Tooltip("Prefab of projectile that is fired")]
    public GameObject projectilePrefab;
    [Tooltip("Color of the Projectile that is fired")]
    public Color projectileColor = Color.white;
    [Tooltip("Damage caused when a single Projectile hits an Enemy")]
    public float damageOnHit = 1f;
    [Tooltip("Damage caused per second by the Laser")]
    public float damagePerSec = 0f;
    [Tooltip("Seconds to delay between shots")]
    public float delayBetweenShots = 0.2f;
    [Tooltip("Velocity of individual Projectiles")]
    public float velocity = 50f;
}

/// <summary>
/// Individual weapon slot attached to the Hero ship (Chapter 32).
/// </summary>
public class Weapon : MonoBehaviour
{
    static public Transform PROJECTILE_ANCHOR;

    [Header("Dynamic")]
    [SerializeField]
    private eWeaponType _type = eWeaponType.none;
    public WeaponDefinition def;
    public float nextShotTime;

    private GameObject weaponModel;
    private Transform shotPointTrans;

    void Start()
    {
        if (PROJECTILE_ANCHOR == null)
        {
            GameObject go = new GameObject("_ProjectileAnchor");
            PROJECTILE_ANCHOR = go.transform;
        }

        Transform sp = transform.Find("ShotPoint");
        if (sp == null)
        {
            GameObject spGo = new GameObject("ShotPoint");
            spGo.transform.SetParent(transform, false);
            spGo.transform.localPosition = new Vector3(0f, 1.0f, 0f);
            sp = spGo.transform;
        }
        shotPointTrans = sp;

        SetType(_type);

        Hero hero = GetComponentInParent<Hero>();
        if (hero != null) hero.fireEvent += Fire;
    }

    void OnDestroy()
    {
        Hero hero = GetComponentInParent<Hero>();
        if (hero != null) hero.fireEvent -= Fire;
    }

    public eWeaponType type
    {
        get { return _type; }
        set { SetType(value); }
    }

    public void SetType(eWeaponType wt)
    {
        _type = wt;
        if (type == eWeaponType.none)
        {
            this.gameObject.SetActive(false);
            return;
        }
        else
        {
            this.gameObject.SetActive(true);
        }

        def = Main.GET_WEAPON_DEFINITION(_type);

        if (weaponModel != null) Destroy(weaponModel);
        if (def.weaponModelPrefab != null)
        {
            weaponModel = Instantiate<GameObject>(def.weaponModelPrefab, transform);
            weaponModel.transform.localPosition = Vector3.zero;
            weaponModel.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            weaponModel.transform.localScale = Vector3.one * 0.012f;
        }

        // Tint collar if present
        Transform collar = transform.Find("Collar");
        if (collar != null)
        {
            Renderer r = collar.GetComponent<Renderer>();
            if (r != null) Utils.SetMaterialColor(r.material, def.powerUpColor);
        }

        nextShotTime = 0f;
    }

    private void Fire()
    {
        if (!gameObject.activeInHierarchy) return;
        if (Time.time < nextShotTime) return;

        ProjectileHero p;
        Vector3 vel = Vector3.up * def.velocity;

        switch (type)
        {
            case eWeaponType.blaster:
                p = MakeProjectile();
                p.vel = vel;
                SoundFX.PlayShoot(1.0f);
                break;

            case eWeaponType.spread:
                p = MakeProjectile();
                p.vel = vel;
                p = MakeProjectile();
                p.transform.rotation = Quaternion.AngleAxis(10f, Vector3.back);
                p.vel = p.transform.rotation * vel;
                p = MakeProjectile();
                p.transform.rotation = Quaternion.AngleAxis(-10f, Vector3.back);
                p.vel = p.transform.rotation * vel;
                SoundFX.PlayShoot(1.15f);
                break;

            case eWeaponType.phaser:
                p = MakeProjectile();
                p.vel = vel;
                p.waveDir = 1f;
                p = MakeProjectile();
                p.vel = vel;
                p.waveDir = -1f;
                SoundFX.PlayShoot(1.35f);
                break;
        }
    }

    private ProjectileHero MakeProjectile()
    {
        GameObject go = Instantiate<GameObject>(def.projectilePrefab, PROJECTILE_ANCHOR);
        ProjectileHero p = go.GetComponent<ProjectileHero>();

        Vector3 pos = shotPointTrans != null ? shotPointTrans.position : transform.position;
        pos.z = 0f;
        p.transform.position = pos;

        p.type = type;
        nextShotTime = Time.time + def.delayBetweenShots;
        return p;
    }
}
