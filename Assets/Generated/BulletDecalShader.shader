
        Shader "Custom/BulletDecals"
        {
            Properties
            {
                _MainTex ("Texture", 2D) = "white" {}
                _DecalColor ("Decal Color", Color) = (1,0,0,1)
                _DecalSize ("Decal Size", Range(0.01, 1.0)) = 0.1
                _FadeDistance ("Fade Distance", Range(0.1, 10.0)) = 2.0
            }
            
            SubShader
            {
                Tags { "RenderType"="Opaque" }
                LOD 100
                
                Pass
                {
                    CGPROGRAM
                    #pragma vertex vert
                    #pragma fragment frag
                    #pragma multi_compile_instancing
                    #include "UnityCG.cginc"
                    
                    struct appdata
                    {
                        float4 vertex : POSITION;
                        float2 uv : TEXCOORD0;
                        UNITY_VERTEX_INPUT_INSTANCE_ID
                    };
                    
                    struct v2f
                    {
                        float2 uv : TEXCOORD0;
                        float4 vertex : SV_POSITION;
                        float3 worldPos : TEXCOORD1;
                        UNITY_VERTEX_INPUT_INSTANCE_ID
                    };
                    
                    sampler2D _MainTex;
                    float4 _MainTex_ST;
                    fixed4 _DecalColor;
                    float _DecalSize;
                    float _FadeDistance;
                    
                    uniform float4 _DecalPositions[50];
                    uniform float4 _DecalNormals[50];
                    uniform int _DecalCount;
                    
                    v2f vert (appdata v)
                    {
                        v2f o;
                        UNITY_SETUP_INSTANCE_ID(v);
                        UNITY_TRANSFER_INSTANCE_ID(v, o);
                        
                        o.vertex = UnityObjectToClipPos(v.vertex);
                        o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                        o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                        return o;
                    }
                    
                    fixed4 frag (v2f i) : SV_Target
                    {
                        UNITY_SETUP_INSTANCE_ID(i);
                        
                        fixed4 col = tex2D(_MainTex, i.uv);
                        
                        for(int d = 0; d < _DecalCount && d < 50; d++)
                        {
                            float3 decalPos = _DecalPositions[d].xyz;
                            float3 decalNormal = _DecalNormals[d].xyz;
                            
                            float3 toDecal = i.worldPos - decalPos;
                            float distance = length(toDecal);
                            
                            if(distance < _DecalSize)
                            {
                                float normalDot = dot(normalize(toDecal), decalNormal);
                                if(normalDot > -0.5)
                                {
                                    float intensity = 1.0 - (distance / _DecalSize);
                                    intensity = smoothstep(0.0, 1.0, intensity);
                                    
                                    float fade = 1.0 - saturate(distance / _FadeDistance);
                                    intensity *= fade;
                                    
                                    col = lerp(col, _DecalColor, intensity * _DecalColor.a);
                                }
                            }
                        }
                        
                        return col;
                    }
                    ENDCG
                }
            }
        }