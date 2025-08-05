using UnityEngine;

[RequireComponent(typeof(Renderer), typeof(MeshFilter))]
public class BacklightEffect : MonoBehaviour
{
    [SerializeField] private Material outlineMaterial;
    [SerializeField] private float outlineScaleFactor = 1.1f;

    [Space(10)]
    [SerializeField] private Renderer objectRenderer;
    [SerializeField] private MeshFilter _objectMeshFilter;

    private Renderer outlineRenderer;

    private bool isHighlighted = false;

    private void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        CreateOutline();
        outlineRenderer.enabled = false;
    }

    private void CreateOutline()
    {
        GameObject outlineObject = new GameObject("Outline");
        outlineObject.transform.SetParent(transform);
        outlineObject.transform.localPosition = Vector3.zero;
        outlineObject.transform.localRotation = Quaternion.identity;
        outlineObject.transform.localScale = Vector3.one * outlineScaleFactor;

        outlineRenderer = outlineObject.AddComponent<MeshRenderer>();
        MeshFilter outlineFilter = outlineObject.AddComponent<MeshFilter>();
        outlineFilter.mesh = _objectMeshFilter.mesh;

        outlineRenderer.material = new Material(outlineMaterial);
        outlineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        outlineRenderer.receiveShadows = false;
    }

    public void SetHighlight(bool highlight)
    {
        if (outlineRenderer != null)
        {
            outlineRenderer.enabled = highlight;
            isHighlighted = highlight;
        }
    }

    public bool IsHighlighted => isHighlighted;
}