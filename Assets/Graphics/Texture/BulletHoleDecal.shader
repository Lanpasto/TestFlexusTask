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
                // Отримуємо колір декалю
                fixed4 decal = tex2D(_DecalTex, i.uv);
                
                // Отримуємо колір фону
                fixed4 background = tex2D(_BackgroundTex, i.uv);
                
                // Якщо альфа декалю дуже мала - повертаємо прозорість
                if (decal.a < 0.05)
                {
                    return fixed4(0, 0, 0, 0); // Повністю прозорий
                }
                
                // Плавне змішування кольорів
                // Декаль затемнює фон пропорційно своїй альфі
                fixed3 darkenedBackground = background.rgb * (1.0 - _DecalStrength);
                fixed3 finalColor = lerp(background.rgb, darkenedBackground, decal.a);
                
                // Додаємо колір самого декалю (якщо він не чорний)
                finalColor = lerp(finalColor, decal.rgb, decal.a * 0.3);
                
                // Альфа виходу - це альфа декалю, але з м'яким переходом
                float finalAlpha = decal.a;
                
                // М'який перехід біля країв
                float edgeFade = smoothstep(0.0, 0.1, decal.a);
                finalAlpha *= edgeFade;
                
                return fixed4(finalColor, finalAlpha);
            }
            ENDCG
        }
    }
}