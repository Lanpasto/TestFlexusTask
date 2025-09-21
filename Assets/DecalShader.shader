
        Shader "Custom/DecalShader"
        {
            Properties
            {
                _MainTex ("Texture", 2D) = "white" {}
                _DecalColor ("Color", Color) = (0.7, 0.2, 0.1, 1)
                _DecalSize ("Size", Float) = 0.2
            }
            
            SubShader
            {
                Tags { "RenderType"="Opaque" }
                
                Pass
                {
                    CGPROGRAM
                    #pragma vertex vert
                    #pragma fragment frag
                    #include "UnityCG.cginc"
                    
                    struct appdata
                    {
                        float4 vertex : POSITION;
                        float3 normal : NORMAL;
                        float2 uv : TEXCOORD0;
                    };
                    
                    struct v2f
                    {
                        float4 pos : SV_POSITION;
                        float3 worldPos : TEXCOORD0;
                        float3 worldNormal : TEXCOORD1;
                        float2 uv : TEXCOORD2;
                    };
                    
                    sampler2D _MainTex;
                    fixed4 _DecalColor;
                    float _DecalSize;
                    
                    uniform float4 _DecalPositions[20];
                    uniform float4 _DecalNormals[20]; 
                    uniform int _DecalCount;
                    
                    v2f vert(appdata v)
                    {
                        v2f o;
                        o.pos = UnityObjectToClipPos(v.vertex);
                        o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                        o.worldNormal = UnityObjectToWorldNormal(v.normal);
                        o.uv = v.uv;
                        return o;
                    }
                    
                    fixed4 frag(v2f i) : SV_Target
                    {
                        fixed4 texColor = tex2D(_MainTex, i.uv);
                        fixed4 finalColor = texColor;
                        
                        for(int d = 0; d < _DecalCount && d < 20; d++)
                        {
                            float3 decalPos = _DecalPositions[d].xyz;
                            float3 decalNormal = _DecalNormals[d].xyz;
                            
                            float3 toDecal = i.worldPos - decalPos;
                            float dist = length(toDecal);
                            
                            if(dist < _DecalSize)
                            {
                                float normalDot = dot(i.worldNormal, decalNormal);
                                
                                if(normalDot > 0.3)
                                {
                                    float falloff = 1.0 - (dist / _DecalSize);
                                    falloff = smoothstep(0.0, 1.0, falloff);
                                    falloff *= normalDot;
                                    
                                    finalColor.rgb = lerp(finalColor.rgb, _DecalColor.rgb, falloff * 0.6);
                                }
                            }
                        }
                        
                        return finalColor;
                    }
                    ENDCG
                }
            }
        }