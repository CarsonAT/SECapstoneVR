using UnityEditor;
using UnityEngine;

public static class SnapSelectedToGrid
{
    [MenuItem("Tools/Snap Selected To Grid %#g")]
    static void Snap()
    {
        float size = 5f;

        var anchor = Selection.activeTransform;
        if (anchor == null)
        {
            Debug.LogWarning("Click one tile LAST so it is the active (anchor) tile.");
            return;
        }

        Vector3 anchorCenter = GetCenter(anchor);
        var tiles = Selection.GetTransforms(SelectionMode.TopLevel);
        int moved = 0, big = 0;

        foreach (var t in tiles)
        {
            if (t == anchor) continue;
            if (t.GetComponentInChildren<Renderer>() == null) continue;

            Vector3 offset = GetCenter(t) - anchorCenter;
            float dx = Mathf.Round(offset.x / size) * size - offset.x;
            float dz = Mathf.Round(offset.z / size) * size - offset.z;

            if (Mathf.Abs(dx) > 1f || Mathf.Abs(dz) > 1f) big++;

            Undo.RecordObject(t, "Snap Tiles");
            t.position += new Vector3(dx, 0f, dz);
            moved++;
        }
        Debug.Log($"Snapped {moved} tiles. {big} moved more than 1 unit (check those).");
    }

    static Vector3 GetCenter(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>();
        Bounds b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b.center;
    }
}