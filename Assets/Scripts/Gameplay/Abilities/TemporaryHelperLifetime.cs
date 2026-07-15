using UnityEngine;

public class TemporaryHelperLifetime : MonoBehaviour
{
    public float lifetime = 15f;

    private void Start()
    {
        Destroy(gameObject, Mathf.Max(0.1f, lifetime));
    }
}
