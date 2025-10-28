using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RopeSimulation : MonoBehaviour
{
    public Transform startPoint; // Điểm đầu dây
    public Transform endPoint;   // Điểm cuối dây
    public int segmentCount = 10; // Số lượng đoạn của dây
    public float ropeSag = 2f;    // Độ chùng của dây

    private LineRenderer lineRenderer;
    private List<Vector3> ropePositions = new List<Vector3>();

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = segmentCount;
    }

    void Update()
    {
        UpdateRope();
    }

    void UpdateRope()
    {
        ropePositions.Clear();

        Vector3 start = startPoint.position;
        Vector3 end = endPoint.position;

        // Tạo các điểm theo nội suy tuyến tính
        for (int i = 0; i < segmentCount; i++)
        {
            float t = i / (float)(segmentCount - 1); // Giá trị từ 0 -> 1
            Vector3 interpolatedPoint = Vector3.Lerp(start, end, t);

            // Thêm độ chùng (sag) vào vị trí Y của dây
            float sagFactor = Mathf.Sin(t * Mathf.PI) * ropeSag;
            interpolatedPoint.y -= sagFactor;

            ropePositions.Add(interpolatedPoint);
        }

        // Cập nhật LineRenderer
        lineRenderer.SetPositions(ropePositions.ToArray());
    }
}