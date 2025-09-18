using UnityEngine;

namespace Bullet.Decal
{
    public class ProjectileDecalHandler : MonoBehaviour
    {
        private static readonly int MainTex = Shader.PropertyToID("_MainTex");
        private static readonly int Color1 = Shader.PropertyToID("_Color");
        private static readonly int Alpha = Shader.PropertyToID("_Alpha");
        private static readonly int BackgroundTex = Shader.PropertyToID("_BackgroundTex");
        private static readonly int DecalTex = Shader.PropertyToID("_DecalTex");

        [Header("Decal Settings")] [SerializeField]
        private Camera decalCamera;

        [SerializeField] private RenderTexture backgroundRT;
        [SerializeField] private RenderTexture finalRT;
        [SerializeField] private Material decalBlendMaterial;
        [SerializeField] private Texture2D bulletHoleTexture;
        [SerializeField] private float decalSize = 0.5f;
        [SerializeField] private LayerMask decalLayers = -1;

        void Start()
        {
            if (decalCamera)
            {
                decalCamera.orthographic = true;
                decalCamera.nearClipPlane = 0.01f;
                decalCamera.farClipPlane = 1f;
                decalCamera.depth = -100;
                decalCamera.cullingMask = decalLayers;
                decalCamera.clearFlags = CameraClearFlags.Color;
                decalCamera.backgroundColor = Color.magenta;
            }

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

            CaptureBackground(worldPos, normal);

            BlendDecalWithBackground();

            DrawSimpleDecal(worldPos, normal);
        }

        private void CaptureBackground(Vector3 worldPos, Vector3 normal)
        {
            RenderTexture.active = backgroundRT;
            GL.Clear(true, true, Color.black);
            RenderTexture.active = null;

            decalCamera.transform.position = worldPos + normal * 0.5f;
            decalCamera.transform.rotation = Quaternion.LookRotation(-normal);
            decalCamera.orthographicSize = decalSize;
            decalCamera.targetTexture = backgroundRT;
            decalCamera.Render();
        }

        private void BlendDecalWithBackground()
        {
            RenderTexture.active = finalRT;
            GL.Clear(true, true, Color.clear);
            RenderTexture.active = null;

            decalBlendMaterial.SetTexture(BackgroundTex, backgroundRT);
            decalBlendMaterial.SetTexture(DecalTex, bulletHoleTexture);
            Graphics.Blit(backgroundRT, finalRT, decalBlendMaterial);
        }

        private void DrawSimpleDecal(Vector3 worldPos, Vector3 normal)
        {
            if (!bulletHoleTexture) return;

            GameObject decalQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            decalQuad.name = "SimpleDecal";

            decalQuad.transform.position = worldPos + normal * 0.001f;
            decalQuad.transform.rotation = Quaternion.LookRotation(-normal);
            decalQuad.transform.localScale = Vector3.one * decalSize;

            RenderTexture decalRT = new RenderTexture(finalRT.width, finalRT.height, finalRT.depth);
            Graphics.Blit(finalRT, decalRT); 

            Material decalMat = new Material(Shader.Find("Custom/SimpleDecal"));
            decalMat.SetTexture(MainTex, decalRT);
            decalMat.SetColor(Color1, new Color(0, 0, 0, 1));
            decalMat.SetFloat(Alpha, 0.8f);

            Renderer renderer = decalQuad.GetComponent<Renderer>();
            renderer.material = decalMat;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            DestroyImmediate(decalQuad.GetComponent<Collider>());

            DecalLifetime lifetime = decalQuad.AddComponent<DecalLifetime>();
            lifetime.lifetime = 30f;

            decalCamera.targetTexture = null;
        }

    }
}