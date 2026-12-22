using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Flashes all materials on an Enemy red briefly when hit by a ProjectileHero (Chapter 32).
/// </summary>
[DisallowMultipleComponent]
public class BlinkColorOnHit : MonoBehaviour
{
    private static float blinkDuration = 0.1f;
    private static Color blinkColor = Color.red;

    [Header("Dynamic")]
    public bool showingColor = false;
    public float blinkCompleteTime;
    public bool ignoreOnCollisionEnter = false;

    private Material[] materials;
    private Color[] originalColors;
    private BoundsCheck bndCheck;

    void Awake()
    {
        bndCheck = GetComponentInParent<BoundsCheck>();
        materials = Utils.GetAllMaterials(gameObject);
        originalColors = new Color[materials.Length];
        for (int i = 0; i < materials.Length; i++)
        {
            originalColors[i] = Utils.GetMaterialColor(materials[i]);
        }
    }

    void Update()
    {
        if (showingColor && Time.time > blinkCompleteTime)
        {
            RevertColors();
        }
    }

    void OnCollisionEnter(Collision coll)
    {
        if (ignoreOnCollisionEnter) return;
        ProjectileHero p = coll.gameObject.GetComponent<ProjectileHero>();
        if (p != null)
        {
            if (bndCheck != null && !bndCheck.isOnScreen)
            {
                return;
            }
            SetColors();
        }
    }

    public void SetColors()
    {
        if (materials == null) return;
        foreach (Material m in materials)
        {
            Utils.SetMaterialColor(m, blinkColor);
        }
        showingColor = true;
        blinkCompleteTime = Time.time + blinkDuration;
    }

    public void RevertColors()
    {
        if (materials == null || originalColors == null) return;
        for (int i = 0; i < materials.Length; i++)
        {
            Utils.SetMaterialColor(materials[i], originalColors[i]);
        }
        showingColor = false;
    }
}
