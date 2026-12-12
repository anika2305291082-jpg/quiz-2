using UnityEngine;

// 3-ta view: Isometric, Top-Down, Third-Person.
// C ba V chaple pora-por bodlay. 1 / 2 / 3 chaple shorashori.
public class CameraRig : MonoBehaviour
{
    public enum ViewMode { Isometric, TopDown, ThirdPerson }
    public ViewMode mode = ViewMode.Isometric;

    Vector3 center;
    float size = 8f;
    Transform target;

    public void Setup(Vector3 levelCenter, float levelSize, Transform follow)
    {
        center = levelCenter;
        size = levelSize;
        target = follow;

        var cam = GetComponent<Camera>();
        cam.orthographic = false;
        cam.fieldOfView = 40f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.13f, 0.10f, 0.08f);

        Vector3 p; Quaternion r;
        Desired(out p, out r);
        transform.SetPositionAndRotation(p, r); // notun level-e shorashori boshe jabe
    }

    void Update()
    {
        if (GameInput.Down(KeyCode.C) || GameInput.Down(KeyCode.V)) mode = (ViewMode)(((int)mode + 1) % 3);
        if (GameInput.Down(KeyCode.Alpha1)) mode = ViewMode.Isometric;
        if (GameInput.Down(KeyCode.Alpha2)) mode = ViewMode.TopDown;
        if (GameInput.Down(KeyCode.Alpha3)) mode = ViewMode.ThirdPerson;

        Vector3 p; Quaternion r;
        Desired(out p, out r);

        float k = 1f - Mathf.Exp(-7f * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, p, k);
        transform.rotation = Quaternion.Slerp(transform.rotation, r, k);
    }

    void Desired(out Vector3 pos, out Quaternion rot)
    {
        switch (mode)
        {
            case ViewMode.TopDown:
            {
                pos = center + Vector3.up * size * 1.45f;
                rot = Quaternion.LookRotation(Vector3.down, Vector3.forward);
                break;
            }
            case ViewMode.ThirdPerson:
            {
                Vector3 t = target != null ? target.position : center;
                pos = t + new Vector3(0f, 3.4f, -3.8f);
                rot = Quaternion.LookRotation((t + Vector3.up * 0.5f) - pos);
                break;
            }
            default: // Isometric
            {
                pos = center + new Vector3(-1f, 1.15f, -1f).normalized * size * 1.5f;
                rot = Quaternion.LookRotation(center - pos);
                break;
            }
        }
    }
}
