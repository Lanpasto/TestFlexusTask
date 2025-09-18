using UnityEngine;

public class ProjectileDecalHandler : MonoBehaviour
{
    [Header("Decal Settings")]
    public Camera decalCamera;
    public RenderTexture backgroundRT;  // Для захоплення фону
    public RenderTexture finalRT;       // Для фінального результату
    public Material decalBlendMaterial; // Материал для змішування
    public Texture2D bulletHoleTexture; // Текстура сліду кулі
    public float decalSize = 0.5f;
    public LayerMask decalLayers = -1;  // На яких шарах робити декалі

    void Start()
    {
        // Налаштування камери для декалів
        if (decalCamera)
        {
            decalCamera.orthographic = true;
            decalCamera.nearClipPlane = 0.01f;
            decalCamera.farClipPlane = 1f;
            decalCamera.depth = -100; // Низький пріоритет
            decalCamera.cullingMask = decalLayers;
            decalCamera.clearFlags = CameraClearFlags.Color;
            decalCamera.backgroundColor = Color.clear;
        }

        // Перевірка RenderTexture
        if (backgroundRT == null)
        {
            backgroundRT = new RenderTexture(512, 512, 16);
            backgroundRT.format = RenderTextureFormat.ARGB32;
        }

        if (finalRT == null)
        {
            finalRT = new RenderTexture(512, 512, 16);
            finalRT.format = RenderTextureFormat.ARGB32;
        }
    }

    public void DrawDecal(Vector3 worldPos, Vector3 normal)
    {
        if (!decalCamera || !backgroundRT || !finalRT || !decalBlendMaterial || !bulletHoleTexture)
        {
            Debug.LogWarning("DecalHandler: Missing components!");
            return;
        }

        // КРОК 1: Захоплюємо фон (поверхню) де буде декаль
        CaptureBackground(worldPos, normal);

        // КРОК 2: Змішуємо фон з декалем
        BlendDecalWithBackground();

        // КРОК 3: Створюємо quad з результатом
        CreateDecalQuad(worldPos, normal);
    }

    private void CaptureBackground(Vector3 worldPos, Vector3 normal)
    {
        // Позиціонуємо камеру для захоплення фону
        decalCamera.transform.position = worldPos + normal * 0.5f;
        decalCamera.transform.rotation = Quaternion.LookRotation(-normal);
        decalCamera.orthographicSize = decalSize;
        decalCamera.targetTexture = backgroundRT;

        // Захоплюємо тільки те що в зоні декалю
        decalCamera.Render();
    }

    private void BlendDecalWithBackground()
    {
        // Налаштовуємо параметри для shader'а змішування
        decalBlendMaterial.SetTexture("_BackgroundTex", backgroundRT);
        decalBlendMaterial.SetTexture("_DecalTex", bulletHoleTexture);
        decalBlendMaterial.SetFloat("_DecalStrength", 0.8f);

        // Змішуємо фон + декаль = фінальний результат
        Graphics.Blit(backgroundRT, finalRT, decalBlendMaterial);
    }

    private void CreateDecalQuad(Vector3 worldPos, Vector3 normal)
    {
        // Створюємо quad для відображення результату
        GameObject decalQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        decalQuad.name = "BulletDecal";

        // Позиціювання quad'а
        decalQuad.transform.position = worldPos + normal * 0.001f;
        decalQuad.transform.rotation = Quaternion.LookRotation(-normal);
        decalQuad.transform.localScale = Vector3.one * decalSize;

        // Створюємо унікальний матеріал для цього декалю
        Material decalMat = new Material(Shader.Find("Unlit/Transparent"));
        decalMat.mainTexture = finalRT;
        decalMat.color = Color.white;

        // Застосовуємо матеріал
        Renderer renderer = decalQuad.GetComponent<Renderer>();
        renderer.material = decalMat;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        // Видаляємо collider
        DestroyImmediate(decalQuad.GetComponent<Collider>());

        // Додаємо компонент для автоматичного видалення
        DecalLifetime lifetime = decalQuad.AddComponent<DecalLifetime>();
        lifetime.lifetime = 30f;
    }

    // Альтернативний метод - проекція декалю безпосередньо на об'єкт
    public void DrawProjectedDecal(Vector3 worldPos, Vector3 normal, GameObject targetObject)
    {
        if (!targetObject) return;

        Renderer targetRenderer = targetObject.GetComponent<Renderer>();
        if (!targetRenderer) return;

        // Захоплюємо поточну текстуру об'єкта
        Texture originalTexture = targetRenderer.material.mainTexture;

        if (originalTexture == null) return;

        // Створюємо RenderTexture з розміром оригінальної текстури
        RenderTexture modifiedTexture = new RenderTexture(originalTexture.width, originalTexture.height, 0);
        
        // Копіюємо оригінальну текстуру
        Graphics.Blit(originalTexture, modifiedTexture);

        // Налаштовуємо параметри для накладання декалю
        decalBlendMaterial.SetTexture("_BackgroundTex", originalTexture);
        decalBlendMaterial.SetTexture("_DecalTex", bulletHoleTexture);
        decalBlendMaterial.SetVector("_DecalPos", targetObject.transform.InverseTransformPoint(worldPos));
        decalBlendMaterial.SetFloat("_DecalSize", decalSize);

        // Застосовуємо декаль
        Graphics.Blit(originalTexture, modifiedTexture, decalBlendMaterial);

        // Створюємо новий матеріал з модифікованою текстурою
        Material newMaterial = new Material(targetRenderer.material);
        newMaterial.mainTexture = modifiedTexture;
        targetRenderer.material = newMaterial;
    }
}
