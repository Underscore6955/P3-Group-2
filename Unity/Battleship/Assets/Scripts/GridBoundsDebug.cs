using UnityEngine;

public class GridBoundsDebug : MonoBehaviour
{
    void Update()
    {
        Renderer[] renderers =
            GetComponentsInChildren<Renderer>();

        foreach (Renderer r in renderers)
        {
            r.forceRenderingOff = false;
        }
    }

    void OnDrawGizmos()
    {
        Renderer[] renderers =
            GetComponentsInChildren<Renderer>();

        foreach (Renderer r in renderers)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(
                r.bounds.center,
                r.bounds.size
            );
        }
    }
}