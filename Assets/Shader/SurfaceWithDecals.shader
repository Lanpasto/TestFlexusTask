Shader "Custom/SurfaceWithDecals"
{
    Properties
    {
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _DecalTexture ("Decal Texture", 2D) = "clear" {}
        _Color ("Color", Color) = (1,1,1,1)
        _Metallic ("Metallic", Range(0,1)) = 0.0
        _Smoothness ("Smoothness", Range(0,1)) = 0.5
        _DecalStrength ("Decal Strength", Range(0,1)) = 1.0
        _NormalMap ("Normal Map", 2D) = "bump" {}
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        
        sampler2D _MainTex;
        sampler2D _DecalTexture;
        sampler2D _NormalMap;
        
        struct Input
        {
            float2 uv_MainTex;
        };
        
        half _Smoothness;
        half _Metallic;
        half _DecalStrength;
        fixed4 _Color;
        
        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // Основна текстура
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            
            // Декалі з альфа-каналом
            fixed4 decal = tex2D(_DecalTexture, IN.uv_MainTex);
            
            // Змішуємо основну текстуру з декалями використовуючи альфа
            float decalAlpha = decal.a * _DecalStrength;
            o.Albedo = lerp(c.rgb, decal.rgb, decalAlpha);
            
            // Нормальна мапа
            fixed3 normal = UnpackNormal(tex2D(_NormalMap, IN.uv_MainTex));
            o.Normal = normal;
            
            o.Metallic = _Metallic;
            o.Smoothness = _Smoothness;
            o.Alpha = c.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}