using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Enemy_3 follows a multi-point Bezier curve across the screen (Chapter 32).
/// </summary>
public class Enemy_3 : Enemy
{
    [Header("Enemy_3 Inscribed Fields")]
    public float lifeTime = 5f;
    public Vector2 midpointYRange = new Vector2(1.5f, 3f);
    [Tooltip("If true, the Bezier points & path are drawn in the Scene pane.")]
    public bool drawDebugInfo = false;

    [Header("Enemy_3 Private Fields")]
    [SerializeField]
    private Vector3[] points;
    [SerializeField]
    private float birthTime;

    void Start()
    {
        points = new Vector3[3];
        points[0] = pos;

        float xMin = -bndCheck.camWidth + bndCheck.radius;
        float xMax = bndCheck.camWidth - bndCheck.radius;

        points[1] = Vector3.zero;
        points[1].x = Random.Range(xMin, xMax);
        float midYMult = Random.Range(midpointYRange[0], midpointYRange[1]);
        points[1].y = -bndCheck.camHeight * midYMult;

        points[2] = Vector3.zero;
        points[2].y = pos.y;
        points[2].x = Random.Range(xMin, xMax);

        birthTime = Time.time;

        if (drawDebugInfo) DrawDebug();
    }

    public override void Move()
    {
        float u = (Time.time - birthTime) / lifeTime;

        if (u > 1f)
        {
            Destroy(this.gameObject);
            return;
        }

        transform.rotation = Quaternion.Euler(u * 180f, 0f, 0f);
        u = u - 0.1f * Mathf.Sin(u * Mathf.PI * 2f);
        pos = Utils.Bezier(u, points);
    }

    void DrawDebug()
    {
        Debug.DrawLine(points[0], points[1], Color.cyan, lifeTime);
        Debug.DrawLine(points[1], points[2], Color.yellow, lifeTime);
    }
}
