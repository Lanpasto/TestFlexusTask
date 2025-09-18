Shader "Custom/DecalDraw"
{
    Properties
    {
        _HitUV ("Hit UV", Vector) = (0.5, 0.5, 0, 0)
        _Size ("Size", Range(0.01, 1.0)) = 0.1
        _Color ("Color", Color) = (0, 0, 0, 1)
    }
    
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off
            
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
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };
            
            float4 _HitUV;
            float _Size;
            fixed4 _Color;
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
          sampler2D _MainTex;

fixed4 frag (v2f i) : SV_Target
{
    fixed4 baseCol = tex2D(_MainTex, i.uv); // старий RenderTexture
    float2 hitUV = _HitUV.xy;
    float2 diff = i.uv - hitUV;
    float dist = length(diff);
    float decal = 1.0 - smoothstep(_Size * 0.5, _Size, dist);
    if (dist > _Size) return baseCol;
    fixed4 newColor = fixed4(_Color.rgb, _Color.a * decal);
    return lerp(baseCol, newColor, newColor.a);
}

            ENDCG
        }
    }
}