using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Player ship controller with movement, banking, shield, weapon slots, and PowerUp absorption (Chapters 31 & 32).
/// </summary>
public class Hero : MonoBehaviour
{
    static public Hero S { get; private set; }

    [Header("Inscribed")]
    public float speed = 30f;
    public float rollMult = -45f;
    public float pitchMult = 30f;
    public GameObject projectilePrefab;
    public float projectileSpeed = 40f;
    public Weapon[] weapons;

    [Header("Dynamic")]
    [Range(0, 4)]
    [SerializeField]
    private float _shieldLevel = 1f;

    [Tooltip("This field holds a reference to the last triggering GameObject")]
    private GameObject lastTriggerGo = null;

    public delegate void WeaponFireDelegate();
    public event WeaponFireDelegate fireEvent;

    void Awake()
    {
        if (S == null)
        {
            S = this;
        }
        else
        {
            Debug.LogError("Hero.Awake() - Attempted to assign second Hero.S!");
        }
    }

    void Start()
    {
        ClearWeapons();
        if (weapons != null && weapons.Length > 0 && weapons[0] != null)
        {
            weapons[0].SetType(eWeaponType.blaster);
        }
    }

    void Update()
    {
        float hAxis = 0f;
        float vAxis = 0f;
        bool fireHeld = false;

#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) hAxis -= 1f;
            if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) hAxis += 1f;
            if (kb.downArrowKey.isPressed || kb.sKey.isPressed) vAxis -= 1f;
            if (kb.upArrowKey.isPressed || kb.wKey.isPressed) vAxis += 1f;
            fireHeld = kb.spaceKey.isPressed || kb.jKey.isPressed || kb.enterKey.isPressed;
        }
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.isPressed)
        {
            fireHeld = true;
        }
#else
        hAxis = Input.GetAxis("Horizontal");
        vAxis = Input.GetAxis("Vertical");
        fireHeld = Input.GetAxis("Jump") == 1 || Input.GetKey(KeyCode.Space);
#endif

        Vector3 pos = transform.position;
        pos.x += hAxis * speed * Time.deltaTime;
        pos.y += vAxis * speed * Time.deltaTime;
        transform.position = pos;

        transform.rotation = Quaternion.Euler(vAxis * pitchMult, hAxis * rollMult, 0f);

        if (fireHeld && fireEvent != null)
        {
            fireEvent();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Transform rootT = other.gameObject.transform.root;
        GameObject go = rootT.gameObject;

        if (go == lastTriggerGo) return;
        lastTriggerGo = go;

        Enemy enemy = go.GetComponent<Enemy>();
        PowerUp pUp = go.GetComponent<PowerUp>();

        if (enemy != null)
        {
            shieldLevel--;
            Destroy(go);
            SoundFX.PlayExplosion();
        }
        else if (pUp != null)
        {
            AbsorbPowerUp(pUp);
        }
        else
        {
            Debug.LogWarning("Shield trigger hit by non-Enemy: " + go.name);
        }
    }

    public void AbsorbPowerUp(PowerUp pUp)
    {
        SoundFX.PlayPowerUp();
        switch (pUp.type)
        {
            case eWeaponType.shield:
                shieldLevel++;
                break;

            default:
                if (weapons != null && weapons.Length > 0 && pUp.type == weapons[0].type)
                {
                    Weapon weap = GetEmptyWeaponSlot();
                    if (weap != null)
                    {
                        weap.SetType(pUp.type);
                    }
                }
                else
                {
                    ClearWeapons();
                    if (weapons != null && weapons.Length > 0 && weapons[0] != null)
                    {
                        weapons[0].SetType(pUp.type);
                    }
                }
                break;
        }
        pUp.AbsorbedBy(this.gameObject);
    }

    public float shieldLevel
    {
        get { return _shieldLevel; }
        private set
        {
            _shieldLevel = Mathf.Min(value, 4f);
            if (value < 0f)
            {
                Destroy(this.gameObject);
                Main.HERO_DIED();
            }
        }
    }

    public eWeaponType GetActiveWeaponType()
    {
        if (weapons != null && weapons.Length > 0 && weapons[0] != null)
        {
            return weapons[0].type;
        }
        return eWeaponType.none;
    }

    public int GetActiveWeaponCount()
    {
        if (weapons == null) return 0;
        int count = 0;
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null && weapons[i].type != eWeaponType.none) count++;
        }
        return count;
    }

    Weapon GetEmptyWeaponSlot()
    {
        if (weapons == null) return null;
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null && weapons[i].type == eWeaponType.none)
            {
                return weapons[i];
            }
        }
        return null;
    }

    void ClearWeapons()
    {
        if (weapons == null) return;
        foreach (Weapon w in weapons)
        {
            if (w != null) w.SetType(eWeaponType.none);
        }
    }
}
