Shader "Custom/ProjectileDecal"
{
    Properties
    {
        _MainTex ("Base (Unused)", 2D) = "white" {}
        _HitUV ("Hit UV", Vector) = (0,0,0,0)
        _Size ("Decal Size", Float) = 0.05
        _Color ("Decal Color", Color) = (0,0,0,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            ZTest Always Cull Off ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _HitUV;
            float _Size;
            float4 _Color;

            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                float2 diff = uv - _HitUV.xy;
                float dist = length(diff);

                if (dist < _Size)
                {
                    // Просте плавне коло
                    float alpha = smoothstep(_Size, 0, dist);
                    fixed4 current = tex2D(_MainTex, uv);
                    return lerp(current, _Color, alpha);
                }

                return tex2D(_MainTex, uv);
            }
            ENDCG
        }
    }
}
