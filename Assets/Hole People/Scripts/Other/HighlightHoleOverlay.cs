using UnityEngine;

public class HighlightHoleOverlay : MonoBehaviour
{
    public Camera mainCam;
    public Material mat;
    public Transform hole; // Hole 3D trên grid

    [Range(0f, 1f)] public float holeRadius = 0.08f;
    public float feather = 0.05f;
    public Color dimColor = new Color(0, 0, 0, 0.6f);

    void Update()
    {
        if (!hole || !mat || !mainCam) return;

        // chuyển world -> viewport (0..1)
        Vector3 vp = mainCam.WorldToViewportPoint(hole.position);

        // Nếu hole nằm trước camera
        if (vp.z > 0f)
            mat.SetVector("_HolePos", new Vector4(vp.x, vp.y, 0, 0));
        else
            mat.SetVector("_HolePos", new Vector4(-1f, -1f, 0, 0)); // ẩn

        mat.SetFloat("_HoleRadius", holeRadius);
        mat.SetFloat("_Feather", feather);
        mat.SetColor("_DimColor", dimColor);
    }

    public void EnableDim(bool enable)
    {
        var img = GetComponent<UnityEngine.UI.RawImage>();
        if (img) img.enabled = enable;
    }
}
