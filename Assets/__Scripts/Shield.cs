using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Displays the Hero's shield level and rotates the shield sphere continuously (Chapter 31).
/// </summary>
public class Shield : MonoBehaviour
{
    [Header("Inscribed")]
    public float rotationsPerSecond = 0.1f;

    [Header("Dynamic")]
    public int levelShown = 0;

    private Material mat;

    void Start()
    {
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            mat = rend.material;
        }
    }

    void Update()
    {
        if (Hero.S == null) return;

        int currLevel = Mathf.FloorToInt(Hero.S.shieldLevel);
        if (levelShown != currLevel)
        {
            levelShown = currLevel;
            if (mat != null)
            {
                Vector2 offset = new Vector2(0.2f * levelShown, 0f);
                if (mat.HasProperty("_BaseMap"))
                {
                    mat.SetTextureOffset("_BaseMap", offset);
                }
                else
                {
                    mat.mainTextureOffset = offset;
                }

                // Also tint subtly by shield strength for crisp visibility
                Color[] levelColors = new Color[]
                {
                    new Color(0.2f, 0.2f, 0.2f, 0.0f),
                    new Color(0.2f, 0.7f, 1.0f, 0.35f),
                    new Color(0.2f, 0.95f, 0.6f, 0.42f),
                    new Color(1.0f, 0.85f, 0.2f, 0.48f),
                    new Color(0.95f, 0.35f, 1.0f, 0.55f)
                };
                int idx = Mathf.Clamp(levelShown, 0, levelColors.Length - 1);
                Utils.SetMaterialColor(mat, levelColors[idx]);
            }
        }

        float rZ = -(rotationsPerSecond * Time.time * 360f) % 360f;
        transform.rotation = Quaternion.Euler(0f, 0f, rZ);
    }
}
