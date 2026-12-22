using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Enemy_2 flies diagonally across the screen with sinusoidal easing (Chapter 32).
/// </summary>
public class Enemy_2 : Enemy
{
    [Header("Enemy_2 Inscribed Fields")]
    public float lifeTime = 10f;
    [Tooltip("Determines how much the Sine wave will ease the interpolation")]
    public float sinEccentricity = 0.6f;
    public AnimationCurve rotCurve;

    [Header("Enemy_2 Private Fields")]
    [SerializeField] private float birthTime;
    [SerializeField] private Vector3 p0, p1;

    private Quaternion baseRotation;

    void Start()
    {
        p0 = Vector3.zero;
        p0.x = -bndCheck.camWidth - bndCheck.radius;
        p0.y = Random.Range(-bndCheck.camHeight, bndCheck.camHeight);

        p1 = Vector3.zero;
        p1.x = bndCheck.camWidth + bndCheck.radius;
        p1.y = Random.Range(-bndCheck.camHeight, bndCheck.camHeight);

        if (Random.value > 0.5f)
        {
            p0.x *= -1f;
            p1.x *= -1f;
        }

        birthTime = Time.time;

        transform.position = p0;
        transform.LookAt(p1, Vector3.back);
        baseRotation = transform.rotation;

        if (rotCurve == null || rotCurve.length == 0)
        {
            rotCurve = new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(0.5f, 180f),
                new Keyframe(1f, 360f)
            );
        }
    }

    public override void Move()
    {
        float u = (Time.time - birthTime) / lifeTime;

        if (u > 1f)
        {
            Destroy(this.gameObject);
            return;
        }

        float shipRot = rotCurve.Evaluate(u) * 360f;
        transform.rotation = baseRotation * Quaternion.Euler(-shipRot, 0f, 0f);

        u = u + sinEccentricity * (Mathf.Sin(u * Mathf.PI * 2f));
        pos = (1f - u) * p0 + u * p1;
    }
}
