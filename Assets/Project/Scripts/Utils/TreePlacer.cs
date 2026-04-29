using UnityEngine;
using UnityEngine.ProBuilder;
using System.Collections.Generic;

public class ProBuilderTreePlacer : MonoBehaviour
{
    Vector3 GetFaceNormal(ProBuilderMesh mesh, Face face)
    {
        var positions = mesh.positions;

        int a = face.distinctIndexes[0];
        int b = face.distinctIndexes[1];
        int c = face.distinctIndexes[2];

        Vector3 p0 = positions[a];
        Vector3 p1 = positions[b];
        Vector3 p2 = positions[c];

        Vector3 normal = Vector3.Cross(p1 - p0, p2 - p0).normalized;

        return mesh.transform.TransformDirection(normal).normalized;
    }

    private List<Vector3> spawnedPositions = new List<Vector3>();
    public ProBuilderMesh proBuilderHill;
    public GameObject treePrefab;
    public int treeCount = 30;
    [Header("树缩放范围")]
    public float minHeight = 20f;
    public float maxHeight = 50f;
    [Header("生成容器")]
    public Transform treeParent;
    
    
    bool IsTooClose(Vector3 pos, float minDistance)
    {
        foreach (var p in spawnedPositions)
        {
            if (Vector3.Distance(p, pos) < minDistance)
                return true;
        }
        return false;
    }
    [ContextMenu("在ProBuilder表面生成树（只朝上）")]
    void SpawnOnProBuilderSurface()
    {
        Random.InitState(System.DateTime.Now.Millisecond);
        if (treeParent == null)
        {
            GameObject parentObj = new GameObject("TreeContainer");
            treeParent = parentObj.transform;
        }
        if (proBuilderHill == null || treePrefab == null) return;
        spawnedPositions.Clear();
        proBuilderHill.ToMesh();
        proBuilderHill.Refresh();
        
        var positions = proBuilderHill.positions;
        var faces = proBuilderHill.faces;

        if (faces == null || faces.Count == 0) return;

        // 先筛选“朝上”的面
        List<Face> upwardFaces = new List<Face>();

        foreach (var face in faces)
        {
            if (face == null || face.distinctIndexes == null || face.distinctIndexes.Count == 0)
                continue;

            Vector3 normal = GetFaceNormal(proBuilderHill, face);

            float dot = Vector3.Dot(normal, Vector3.up);

            // 👉 只要“接近朝上”的面（可调阈值）
            if (dot > 0.7f)
            {
                upwardFaces.Add(face);
            }
        }

        if (upwardFaces.Count == 0)
        {
            Debug.LogWarning("没有找到朝上的面（可能坡太陡或阈值太高）");
            return;
        }
        System.Random rng = new System.Random();
        for (int i = 0; i < treeCount; i++)
        {
            Face face = upwardFaces[rng.Next(upwardFaces.Count)];

            Vector3 localPos = GetRandomPointInFace(face, positions);
            Vector3 worldCenter = proBuilderHill.transform.TransformPoint(localPos);

            Vector3 normal = GetFaceNormal(proBuilderHill, face);

            // 防止叠树
            float minDistance = 3f;
            if (IsTooClose(worldCenter, minDistance))
                continue;

            spawnedPositions.Add(worldCenter);

            GameObject tree = Instantiate(treePrefab, worldCenter, Quaternion.identity, treeParent);

            tree.transform.rotation = Quaternion.FromToRotation(Vector3.up, normal);

            float height = Random.Range(minHeight, maxHeight);
            tree.transform.localScale = Vector3.one * height;
        }
    }
    Vector3 GetRandomPointInFace(Face face, IList<Vector3> positions)
    {
        int i0 = face.distinctIndexes[0];
        int i1 = face.distinctIndexes[1];
        int i2 = face.distinctIndexes[2];

        Vector3 v0 = positions[i0];
        Vector3 v1 = positions[i1];
        Vector3 v2 = positions[i2];

        float r1 = Random.value;
        float r2 = Random.value;

        if (r1 + r2 > 1f)
        {
            r1 = 1f - r1;
            r2 = 1f - r2;
        }

        return v0 + r1 * (v1 - v0) + r2 * (v2 - v0);
    }

}