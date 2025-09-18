Shader "Custom/SimpleDecal"
{
    Properties
    {
        _MainTex ("Decal Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (0,0,0,1)
        _Alpha ("Alpha Multiplier", Range(0,1)) = 1.0
    }
    
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        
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
            
            sampler2D _MainTex;
            fixed4 _Color;
            float _Alpha;
            
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                // Отримуємо колір з текстури
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;
                
                // Застосовуємо множник альфи
                col.a *= _Alpha;
                
                // М'який перехід на краях
                float2 center = i.uv - 0.5;
                float dist = length(center);
                float edgeFade = 1.0 - smoothstep(0.4, 0.5, dist);
                col.a *= edgeFade;
                
                return col;
            }
            ENDCG
        }
    }
}