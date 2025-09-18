Shader "Custom/DecalBlend"
{
    Properties
    {
        _BackgroundTex ("Background Texture", 2D) = "white" {}
        _DecalTex ("Decal Texture", 2D) = "white" {}
        _DecalStrength ("Decal Strength", Range(0,1)) = 0.8
    }
    
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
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
            
            sampler2D _BackgroundTex;
            sampler2D _DecalTex;
            float _DecalStrength;
            
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
          fixed4 frag(v2f i) : SV_Target
{
    fixed4 background = tex2D(_BackgroundTex, i.uv);
    fixed4 decal = tex2D(_DecalTex, i.uv);
    
    // Жорсткіша перевірка - майже чорний = немає геометрії
   if (background.r > 0.9 && background.g < 0.1 && background.b > 0.9) // Магента
    return fixed4(0, 0, 0, 0);
    
    // АБО використай альфа канал
    if (background.a < 0.5)
        return fixed4(0, 0, 0, 0);
    
    float decalStrength = decal.a;
    fixed3 decalColor = fixed3(1, 1, 1);
    
    return fixed4(decalColor, decalStrength);
}
            ENDCG
        }
    }
}