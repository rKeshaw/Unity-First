using UnityEngine;
using GLTFast;
using GLTFast.Loading;
using System.IO;

public class GLBModelDisplay : MonoBehaviour
{
    [Header("GLB Model")]
    public string glbFilePath = "model_draco.glb"; 
    
    [Header("Display Settings")]
    public float rotationSpeed = 30f; // Degrees per second
    public bool autoRotate = true;
    public Vector3 modelScale = Vector3.one;
    public Vector3 modelRotationOffset = Vector3.zero;
    
    private GameObject loadedModel;
    
    async void Start()
    {
        await LoadDracoGLBModel();
    }
    
    private async System.Threading.Tasks.Task LoadDracoGLBModel()
    {
        string fullPath = Path.Combine(Application.streamingAssetsPath, glbFilePath);
        
        if (!File.Exists(fullPath))
        {
            Debug.LogError($"GLB file not found at: {fullPath}");
            return;
        }
        
        try
        {
            var gltf = new GltfImport();
            
            bool success = await gltf.Load(fullPath);
            
            if (success)
            {
                loadedModel = new GameObject("GLB_Model");
                loadedModel.transform.SetParent(transform);
                loadedModel.transform.localPosition = Vector3.zero;
                
                var instantiator = new GameObjectInstantiator(gltf, loadedModel.transform);
                success = await gltf.InstantiateMainSceneAsync(instantiator);
                
                if (success)
                {
                    Debug.Log("Draco-compressed GLB model loaded successfully!");
                    
                    loadedModel.transform.localScale = modelScale;
                    loadedModel.transform.localEulerAngles = modelRotationOffset;
                    
                    Vector3 pos = loadedModel.transform.localPosition;
                    pos.y = 0.8f; 
                    loadedModel.transform.localPosition = pos;
                }
                else
                {
                    Debug.LogError("Failed to instantiate GLB model");
                }
            }
            else
            {
                Debug.LogError($"Failed to load GLB file from: {fullPath}");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error loading Draco GLB: {e.Message}\n{e.StackTrace}");
        }
    }
    
    void Update()
    {
        if (autoRotate && loadedModel != null)
        {
            loadedModel.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
        }
    }
}