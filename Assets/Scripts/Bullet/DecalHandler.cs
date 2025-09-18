using UnityEngine;

public static class DecalHandler
{
    private static GameObject decalParent;
    private static Material decalMaterial;

    static DecalHandler()
    {
        CreateDecalParent();
        CreateDecalMaterial();
    }

    static void CreateDecalParent()
    {
        decalParent = new GameObject("DecalMarkers");
    }

    static void CreateDecalMaterial()
    {
        Shader shader = Shader.Find("Custom/DecalMark");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        decalMaterial = new Material(shader);
        decalMaterial.SetColor("_Color", new Color(0.8f, 0.1f, 0.1f, 0.8f));
    }

    public static void LeaveDecal(RaycastHit hit)
    {
        GameObject decal = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Object.DestroyImmediate(decal.GetComponent<Collider>());

        decal.transform.SetParent(decalParent.transform);
        decal.name = "BulletHole";

        decal.transform.position = hit.point + hit.normal * 0.01f;
        decal.transform.rotation = Quaternion.LookRotation(-hit.normal);

        float size = Random.Range(0.08f, 0.15f);
        decal.transform.localScale = Vector3.one * size;

        decal.GetComponent<Renderer>().material = decalMaterial;
        decal.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        CleanupOldDecals();
    }

    static void CleanupOldDecals()
    {
        if (decalParent.transform.childCount > 50)
        {
            for (int i = 0; i < 10; i++)
            {
                if (decalParent.transform.childCount > 0)
                    Object.DestroyImmediate(decalParent.transform.GetChild(0).gameObject);
            }
        }
    }

    public static void SetDecalColor(Color color)
    {
        if (decalMaterial != null)
            decalMaterial.SetColor("_Color", color);
    }

    public static void ClearAllDecals()
    {
        if (decalParent != null)
        {
            foreach (Transform child in decalParent.transform)
                Object.DestroyImmediate(child.gameObject);
        }
    }
}
