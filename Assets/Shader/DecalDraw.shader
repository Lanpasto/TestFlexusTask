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
            
            fixed4 frag (v2f i) : SV_Target
            {
                // Відстань від поточного піксела до точки попадання
                float2 hitUV = _HitUV.xy;
                float2 diff = i.uv - hitUV;
                
                // Враховуємо aspect ratio якщо потрібно
                // diff.y *= _ScreenParams.y / _ScreenParams.x;
                
                float dist = length(diff);
                
                // Створюємо круглу декаль з м'яким краєм
                float decal = 1.0 - smoothstep(_Size * 0.5, _Size, dist);
                
                // Додаткова перевірка для точності
                if (dist > _Size) discard;
                
                // Повертаємо колір з альфою
                return fixed4(_Color.rgb, _Color.a * decal);
            }
            ENDCG
        }
    }
}