using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Enemy_1 moves in a sine wave pattern as it descends (Chapter 32).
/// </summary>
public class Enemy_1 : Enemy
{
    [Header("Enemy_1 Inscribed Fields")]
    [Tooltip("# of seconds for a full sine wave")]
    public float waveFrequency = 2f;
    [Tooltip("Sine wave width in meters")]
    public float waveWidth = 4f;
    [Tooltip("Amount the ship will roll left and right with the sine wave")]
    public float waveRotY = 45f;

    private float x0;
    private float birthTime;

    void Start()
    {
        x0 = pos.x;
        birthTime = Time.time;
    }

    public override void Move()
    {
        Vector3 tempPos = pos;
        float age = Time.time - birthTime;
        float theta = Mathf.PI * 2f * age / waveFrequency;
        float sin = Mathf.Sin(theta);
        tempPos.x = x0 + waveWidth * sin;
        pos = tempPos;

        Vector3 rot = new Vector3(0f, sin * waveRotY, 0f);
        this.transform.rotation = Quaternion.Euler(rot);

        base.Move();
    }
}
