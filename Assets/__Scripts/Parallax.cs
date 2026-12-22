using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Scrolls two Starfield panels vertically with horizontal parallax tied to the Hero ship (Chapter 32).
/// </summary>
public class Parallax : MonoBehaviour
{
    [Header("Inscribed")]
    public Transform playerTrans;
    public Transform[] panels;
    [Tooltip("Speed at which the panels move in Y")]
    public float scrollSpeed = -30f;
    [Tooltip("motionMult controls how much panels react to player movement")]
    public float motionMult = 0.25f;

    private float panelHt;
    private float depth;

    void Start()
    {
        if (panels == null || panels.Length < 2) return;

        panelHt = panels[0].localScale.y;
        depth = panels[0].position.z;

        panels[0].position = new Vector3(0f, 0f, depth);
        panels[1].position = new Vector3(0f, panelHt, depth);
    }

    void Update()
    {
        if (panels == null || panels.Length < 2) return;

        float tY = Time.time * scrollSpeed % panelHt + (panelHt * 0.5f);
        float tX = 0f;

        if (playerTrans != null)
        {
            tX = -playerTrans.position.x * motionMult;
        }

        panels[0].position = new Vector3(tX, tY, depth);
        if (tY >= 0f)
        {
            panels[1].position = new Vector3(tX, tY - panelHt, depth);
        }
        else
        {
            panels[1].position = new Vector3(tX, tY + panelHt, depth);
        }
    }
}
