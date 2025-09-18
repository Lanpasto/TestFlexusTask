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
        string shaderCode = @"
        Shader ""Custom/DecalMark""
        {
            Properties
            {
                _Color (""Color"", Color) = (0.8, 0.1, 0.1, 1)
                _Size (""Size"", Range(0.01, 0.5)) = 0.1
            }
            
            SubShader
            {
                Tags { ""Queue""=""Transparent"" ""RenderType""=""Transparent"" }
                Blend SrcAlpha OneMinusSrcAlpha
                ZWrite Off
                Offset -1, -1
                
                Pass
                {
                    CGPROGRAM
                    #pragma vertex vert
                    #pragma fragment frag
                    #include ""UnityCG.cginc""
                    
                    struct appdata
                    {
                        float4 vertex : POSITION;
                        float2 uv : TEXCOORD0;
                    };
                    
                    struct v2f
                    {
                        float4 pos : SV_POSITION;
                        float2 uv : TEXCOORD0;
                    };
                    
                    fixed4 _Color;
                    
                    v2f vert(appdata v)
                    {
                        v2f o;
                        o.pos = UnityObjectToClipPos(v.vertex);
                        o.uv = v.uv;
                        return o;
                    }
                    
                    fixed4 frag(v2f i) : SV_Target
                    {
                        float2 center = i.uv - 0.5;
                        float dist = length(center);
                        
                        float circle = 1.0 - smoothstep(0.3, 0.5, dist);
                        float hole = smoothstep(0.1, 0.2, dist);
                        
                        float alpha = circle * hole;
                        
                        return fixed4(_Color.rgb, alpha * _Color.a);
                    }
                    ENDCG
                }
            }
        }";
        
        CreateShaderFile(shaderCode);
        
        Shader shader = Shader.Find("Custom/DecalMark");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");
            
        decalMaterial = new Material(shader);
        decalMaterial.SetColor("_Color", new Color(0.8f, 0.1f, 0.1f, 0.8f));
    }
    
    static void CreateShaderFile(string code)
    {
        #if UNITY_EDITOR
        string path = "Assets/DecalMark.shader";
        System.IO.File.WriteAllText(path, code);
        UnityEditor.AssetDatabase.ImportAsset(path);
        UnityEditor.AssetDatabase.Refresh();
        #endif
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