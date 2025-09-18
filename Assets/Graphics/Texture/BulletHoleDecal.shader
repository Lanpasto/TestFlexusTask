Shader "Custom/DecalBlend"
{
    Properties
    {
        _BackgroundTex ("Background Texture", 2D) = "white" {}
        _DecalTex ("Decal Texture", 2D) = "white" {}
        _DecalStrength ("Decal Strength", Range(0,1)) = 0.8
        _DecalPos ("Decal Position", Vector) = (0,0,0,0)
        _DecalSize ("Decal Size", Float) = 0.5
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
            float4 _DecalPos;
            float _DecalSize;
            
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
                
                // КЛЮЧОВЕ: якщо альфа декалю 0 - повертаємо повністю прозорий піксель
                if (decal.a < 0.01)
                {
                    discard; // Або return fixed4(0,0,0,0);
                }
                
                // Отримуємо колір фону тільки там де є декаль
                fixed4 background = tex2D(_BackgroundTex, i.uv);
                
                // Змішуємо: фон затемнюємо пропорційно до альфи декалю
                fixed3 darkened = background.rgb * (1.0 - decal.a * _DecalStrength);
                fixed3 final = lerp(background.rgb, darkened, decal.a);
                
                // ВАЖЛИВО: альфа виходу = альфа декалю (не фону!)
                return fixed4(final, decal.a);
            }
            ENDCG
        }
    }
}