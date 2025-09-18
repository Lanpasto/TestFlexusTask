Shader "Custom/AnimatedTrajectoryLine"
{
    Properties
    {
        _StartColor ("Start Color", Color) = (1,0.2,0,1)
        _EndColor ("End Color", Color) = (1,1,0,0.2)
        _Speed ("Animation Speed", Range(0.5, 10)) = 3
        _DashLength ("Dash Length", Range(0.1, 2)) = 0.5
        _Glow ("Glow Intensity", Range(0, 10)) = 3
        _Brightness ("Brightness", Range(0, 5)) = 1.5
    }
    
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Overlay+1" }
        LOD 100
        
        Blend SrcAlpha One // Additive blending для свічення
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
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float worldPos : TEXCOORD1;
            };
            
            fixed4 _StartColor;
            fixed4 _EndColor;
            float _Speed;
            float _DashLength;
            float _Glow;
            float _Brightness;
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldPos = length(mul(unity_ObjectToWorld, v.vertex).xyz);
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                // Анімовані дашики
                float dashPattern = sin((i.uv.x * 10 + _Time.y * _Speed) / _DashLength) * 0.5 + 0.5;
                dashPattern = pow(dashPattern, 3); // різкіші переходи
                
                // Градієнт по довжині
                fixed4 color = lerp(_StartColor, _EndColor, i.uv.x);
                
                // М'яке згасання по краях
                float edgeFade = 1.0 - pow(abs(i.uv.y - 0.5) * 2.0, 1.5);
                
                // Пульсуюче свічення
                float pulse = sin(_Time.y * _Speed * 2) * 0.3 + 0.7;
                
                // Комбінуємо всі ефекти
                color.rgb *= _Glow * _Brightness * pulse;
                color.a *= edgeFade * dashPattern;
                
                return color;
            }
            ENDCG
        }
    }
}