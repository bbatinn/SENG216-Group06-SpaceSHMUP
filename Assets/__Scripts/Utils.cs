using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Utility functions for Space SHMUP (Bezier interpolation and material helpers).
/// Based on Chapter 32 of Introduction to Game Design, Prototyping, and Development (3rd Ed.).
/// </summary>
public static class Utils
{
    /// <summary>
    /// Evaluates a Bezier curve of arbitrary degree at parameter u in [0, 1].
    /// </summary>
    public static Vector3 Bezier(float u, params Vector3[] points)
    {
        Vector3[,] vArr = new Vector3[points.Length, points.Length];
        int r = points.Length - 1;
        for (int c = 0; c < points.Length; c++)
        {
            vArr[r, c] = points[c];
        }

        for (r--; r >= 0; r--)
        {
            for (int c = 0; c <= r; c++)
            {
                vArr[r, c] = Vector3.LerpUnclamped(vArr[r + 1, c], vArr[r + 1, c + 1], u);
            }
        }

        return vArr[0, 0];
    }

    /// <summary>
    /// Returns a list of all Material instances on this GameObject and its children.
    /// </summary>
    public static Material[] GetAllMaterials(GameObject go)
    {
        Renderer[] rends = go.GetComponentsInChildren<Renderer>();
        Material[] mats = new Material[rends.Length];
        for (int i = 0; i < rends.Length; i++)
        {
            mats[i] = rends[i].material;
        }
        return mats;
    }

    public static Color GetMaterialColor(Material mat)
    {
        if (mat == null) return Color.white;
        if (mat.HasProperty("_BaseColor")) return mat.GetColor("_BaseColor");
        if (mat.HasProperty("_Color")) return mat.GetColor("_Color");
        return Color.white;
    }

    public static void SetMaterialColor(Material mat, Color col)
    {
        if (mat == null) return;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", col);
    }
}
