using UnityEngine;

public class TowerRangeVisualizer : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public int segments = 72;
    public float lineWidth = 0.035f;
    public Color rangeColor = new Color(0.2f, 0.8f, 1f, 0.35f);

    private Material runtimeMaterial;

    private void Awake()
    {
        EnsureLineRenderer();
        Hide();
    }

    public void ShowRange(float range)
    {
        EnsureLineRenderer();
        DrawCircle(Mathf.Max(0f, range));
        lineRenderer.enabled = true;
    }

    public void Hide()
    {
        EnsureLineRenderer();
        lineRenderer.enabled = false;
    }

    private void EnsureLineRenderer()
    {
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }

        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        if (runtimeMaterial == null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            runtimeMaterial = new Material(shader != null ? shader : Shader.Find("Unlit/Color"));
        }

        lineRenderer.sharedMaterial = runtimeMaterial;
        lineRenderer.useWorldSpace = false;
        lineRenderer.loop = true;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.startColor = rangeColor;
        lineRenderer.endColor = rangeColor;
        lineRenderer.sortingOrder = 40;
    }

    private void DrawCircle(float radius)
    {
        int count = Mathf.Max(12, segments);
        lineRenderer.positionCount = count;

        for (int i = 0; i < count; i++)
        {
            float angle = i / (float)count * Mathf.PI * 2f;
            lineRenderer.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f));
        }
    }
}
