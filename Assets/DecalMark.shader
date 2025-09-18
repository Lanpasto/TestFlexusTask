
        Shader "Custom/DecalMark"
        {
            Properties
            {
                _Color ("Color", Color) = (0.8, 0.1, 0.1, 1)
                _Size ("Size", Range(0.01, 0.5)) = 0.1
            }
            
            SubShader
            {
                Tags { "Queue"="Transparent" "RenderType"="Transparent" }
                Blend SrcAlpha OneMinusSrcAlpha
                ZWrite Off
                Offset -1, -1
                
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
                    
                    fixed4 _Color;
                    
                    v2f vert(appdata v)
                    {
                        v2f o;
                        o.pos = UnityObjectToClipPos(v.vertex);
                        o.uv = v.uv;
                        return o;
                    }
                    
                    fixed4 frag(v2f i) : SV_Target
                    {
                        float2 center = i.uv - 0.5;
                        float dist = length(center);
                        
                        float circle = 1.0 - smoothstep(0.3, 0.5, dist);
                        float hole = smoothstep(0.1, 0.2, dist);
                        
                        float alpha = circle * hole;
                        
                        return fixed4(_Color.rgb, alpha * _Color.a);
                    }
                    ENDCG
                }
            }
        }