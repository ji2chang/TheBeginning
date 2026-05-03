using UnityEngine;
using System.Collections.Generic;

public class FrustumOcclusionManager : MonoBehaviour
{
    [Header("设置")]
    public LayerMask environmentLayer;     // Environment层
    public float updateInterval = 0.1f;    // 更新间隔（秒），0.1=每秒10次
    public float maxOcclusionDistance = 20f; // 最大遮挡检测距离
    
    [Header("透明度设置")]
    [Range(0, 1)]
    public float transparentAlpha = 0.3f;   // 被遮挡时的透明度（0=全透明，1=不透明）
    [Range(0, 1)]
    public float opaqueAlpha = 1f;          // 未被遮挡时的透明度
    
    [Header("调试")]
    public bool showDebugLogs = false;       // 是否显示调试信息
    public bool drawDebugRays = false;       // 是否绘制调试射线（Scene视图可见）
    
    private Camera mainCamera;
    private List<Renderer> allEnvironmentObjects = new List<Renderer>();
    private Dictionary<Renderer, Material> originalMaterials = new Dictionary<Renderer, Material>();
    private Dictionary<Renderer, float> originalAlphas = new Dictionary<Renderer, float>();
    private float timer;
    
    void Start()
    {
        // 获取主摄像机
        mainCamera = GetComponent<Camera>();
        if (mainCamera == null)
            mainCamera = Camera.main;
        
        if (mainCamera == null)
        {
            Debug.LogError("FrustumOcclusionManager: 找不到摄像机！请将脚本挂载到摄像机上或确保场景中有MainCamera");
            return;
        }
        
        // 查找所有Environment层的物体
        FindAllEnvironmentObjects();
        
        if (showDebugLogs)
            Debug.Log($"找到 {allEnvironmentObjects.Count} 个Environment层物体");
    }
    
    void FindAllEnvironmentObjects()
    {
        allEnvironmentObjects.Clear();
        
        // 方法1：通过Layer查找（推荐）
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj.layer == LayerMask.NameToLayer("Environment"))
            {
                Renderer renderer = obj.GetComponent<Renderer>();
                if (renderer != null)
                {
                    allEnvironmentObjects.Add(renderer);
                    
                    // 保存原始材质和透明度
                    if (!originalMaterials.ContainsKey(renderer))
                    {
                        originalMaterials[renderer] = renderer.material;
                        
                        // 尝试读取原始透明度（如果是透明材质）
                        if (renderer.material.HasProperty("_Alpha"))
                            originalAlphas[renderer] = renderer.material.GetFloat("_Alpha");
                        else if (renderer.material.HasProperty("_Color"))
                            originalAlphas[renderer] = renderer.material.color.a;
                        else
                            originalAlphas[renderer] = opaqueAlpha;
                    }
                }
            }
        }
    }
    
    void Update()
    {
        if (mainCamera == null) return;
        
        timer += Time.deltaTime;
        if (timer < updateInterval) return;
        timer = 0;
        
        // 执行遮挡检测
        UpdateOcclusion();
    }
    
    void UpdateOcclusion()
    {
        // 1. 获取摄像机视锥体平面
        Plane[] frustumPlanes = GeometryUtility.CalculateFrustumPlanes(mainCamera);
        
        // 2. 找出视野内的物体
        List<Renderer> visibleObjects = new List<Renderer>();
        
        foreach (Renderer obj in allEnvironmentObjects)
        {
            if (obj == null) continue;
            
            // 检查物体是否在视野内
            if (GeometryUtility.TestPlanesAABB(frustumPlanes, obj.bounds))
            {
                // 额外检查距离
                float distance = Vector3.Distance(mainCamera.transform.position, obj.bounds.center);
                if (distance <= maxOcclusionDistance)
                {
                    visibleObjects.Add(obj);
                }
                else if (distance > maxOcclusionDistance)
                {
                    // 太远的物体恢复不透明
                    SetObjectAlpha(obj, opaqueAlpha);
                }
            }
            else
            {
                // 不在视野内的物体恢复不透明
                SetObjectAlpha(obj, opaqueAlpha);
            }
        }
        
        if (showDebugLogs)
            Debug.Log($"视野内有 {visibleObjects.Count} 个物体，正在进行遮挡检测...");
        
        // 3. 对视野内的每个物体进行射线检测
        foreach (Renderer obj in visibleObjects)
        {
            CheckSingleOcclusion(obj);
        }
    }
    
    void CheckSingleOcclusion(Renderer targetRenderer)
    {
        if (targetRenderer == null) return;
        
        // 获取物体的中心点（或使用多个点进行检测）
        Vector3 objectCenter = targetRenderer.bounds.center;
        Vector3 cameraPosition = mainCamera.transform.position;
        Vector3 direction = (objectCenter - cameraPosition).normalized;
        float distance = Vector3.Distance(cameraPosition, objectCenter);
        
        // 从摄像机向物体发射射线
        RaycastHit hit;
        if (Physics.Raycast(cameraPosition, direction, out hit, distance + 0.5f, environmentLayer))
        {
            // 射线击中的物体
            Renderer hitRenderer = hit.collider.GetComponent<Renderer>();
            
            if (hitRenderer == targetRenderer)
            {
                // 当前物体被遮挡（是射线第一个碰到的物体）
                // 注意：这里需要判断是否有其他物体挡在前面
                // 更精确的做法是发射多条射线，这里简化处理
                if (!IsObjectVisible(targetRenderer, cameraPosition))
                {
                    // 被遮挡，变透明
                    SetObjectAlpha(targetRenderer, transparentAlpha);
                    if (drawDebugRays)
                        Debug.DrawRay(cameraPosition, direction * distance, Color.red, 0.1f);
                }
                else
                {
                    // 不被遮挡，恢复不透明
                    SetObjectAlpha(targetRenderer, opaqueAlpha);
                    if (drawDebugRays)
                        Debug.DrawRay(cameraPosition, direction * distance, Color.green, 0.1f);
                }
            }
            else
            {
                // 有其他物体挡在中间
                // 检查目标物体是否在射线路径上
                float hitDistance = hit.distance;
                float targetDistance = Vector3.Distance(cameraPosition, objectCenter);
                
                if (targetDistance > hitDistance)
                {
                    // 有物体挡在目标物体前面
                    SetObjectAlpha(targetRenderer, transparentAlpha);
                    if (drawDebugRays)
                        Debug.DrawRay(cameraPosition, direction * distance, Color.yellow, 0.1f);
                }
                else
                {
                    SetObjectAlpha(targetRenderer, opaqueAlpha);
                }
            }
        }
        else
        {
            // 没有击中任何物体，说明物体可见
            SetObjectAlpha(targetRenderer, opaqueAlpha);
            if (drawDebugRays)
                Debug.DrawRay(cameraPosition, direction * distance, Color.green, 0.1f);
        }
    }
    
    bool IsObjectVisible(Renderer renderer, Vector3 cameraPosition)
    {
        // 使用多个点进行检测，提高精度
        Vector3[] checkPoints = {
            renderer.bounds.center,
            renderer.bounds.min,
            renderer.bounds.max,
            new Vector3(renderer.bounds.center.x, renderer.bounds.max.y, renderer.bounds.center.z),
            new Vector3(renderer.bounds.center.x, renderer.bounds.min.y, renderer.bounds.center.z)
        };
        
        int visibleCount = 0;
        foreach (Vector3 point in checkPoints)
        {
            Vector3 direction = (point - cameraPosition).normalized;
            float distance = Vector3.Distance(cameraPosition, point);
            
            RaycastHit hit;
            if (!Physics.Raycast(cameraPosition, direction, out hit, distance, environmentLayer))
            {
                visibleCount++;
            }
            else if (hit.collider.GetComponent<Renderer>() == renderer)
            {
                visibleCount++;
            }
        }
        
        // 超过3个点可见就算可见
        return visibleCount >= 3;
    }
    
    void SetObjectAlpha(Renderer renderer, float alpha)
    {
        if (renderer == null) return;
        
        Material mat = renderer.material;
        if (mat == null) return;
        
        // 尝试不同的属性名
        if (mat.HasProperty("_Alpha"))
        {
            mat.SetFloat("_Alpha", alpha);
        }
        else if (mat.HasProperty("_Color"))
        {
            Color color = mat.color;
            color.a = alpha;
            mat.color = color;
        }
        else if (mat.HasProperty("_BaseColor")) // URP
        {
            Color color = mat.GetColor("_BaseColor");
            color.a = alpha;
            mat.SetColor("_BaseColor", color);
        }
    }
    
    // 手动刷新物体列表（如果运行时动态添加了Environment物体）
    public void RefreshEnvironmentObjects()
    {
        FindAllEnvironmentObjects();
        if (showDebugLogs)
            Debug.Log($"已刷新物体列表，当前共 {allEnvironmentObjects.Count} 个物体");
    }
    
    void OnDestroy()
    {
        // 清理：恢复所有物体的原始透明度
        foreach (var kvp in originalMaterials)
        {
            if (kvp.Key != null)
            {
                SetObjectAlpha(kvp.Key, originalAlphas[kvp.Key]);
            }
        }
    }
}