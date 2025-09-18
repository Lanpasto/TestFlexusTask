Shader "Custom/WiggleProjectile"
{
    Properties
    {
        _Color ("Color", Color) = (1,0.5,0,1)
        _EmissionColor ("Emission Color", Color) = (1,0.3,0,1)
        _EmissionIntensity ("Emission Intensity", Range(0, 10)) = 3
        
        [Header(Wiggle Settings)]
        _WiggleSpeed ("Wiggle Speed", Range(0.1, 20)) = 8
        _WiggleAmount ("Wiggle Amount", Range(0, 1)) = 0.15
        _NoiseScale ("Noise Scale", Range(0.1, 10)) = 2
        _TimeOffset ("Time Offset", Range(0, 100)) = 0
        
        [Header(Pulsing)]
        _PulseSpeed ("Pulse Speed", Range(0, 10)) = 4
        _PulseIntensity ("Pulse Intensity", Range(0, 3)) = 1.5
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200
        
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };
            
            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float wiggleIntensity : TEXCOORD3;
            };
            
            fixed4 _Color;
            fixed4 _EmissionColor;
            float _EmissionIntensity;
            float _WiggleSpeed;
            float _WiggleAmount;
            float _NoiseScale;
            float _TimeOffset;
            float _PulseSpeed;
            float _PulseIntensity;
            
            float random(float3 pos)
            {
                return frac(sin(dot(pos, float3(12.9898, 78.233, 45.164))) * 43758.5453);
            }
            
            float noise(float3 pos)
            {
                float3 i = floor(pos);
                float3 f = frac(pos);
                f = f * f * (3.0 - 2.0 * f); 
                float a = random(i);
                float b = random(i + float3(1,0,0));
                float c = random(i + float3(0,1,0));
                float d = random(i + float3(1,1,0));
                float e = random(i + float3(0,0,1));
                float f2 = random(i + float3(1,0,1));
                float g = random(i + float3(0,1,1));
                float h = random(i + float3(1,1,1));
                return lerp(lerp(lerp(a,b,f.x), lerp(c,d,f.x), f.y),
                           lerp(lerp(e,f2,f.x), lerp(g,h,f.x), f.y), f.z);
            }
            
            v2f vert (appdata v)
            {
                v2f o;
                float3 vertexSeed = v.vertex.xyz * _NoiseScale + _TimeOffset;
                float time = _Time.y * _WiggleSpeed;
                float noiseX = noise(vertexSeed + float3(time, 0, 0)) * 2 - 1;
                float noiseY = noise(vertexSeed + float3(0, time, 0)) * 2 - 1;
                float noiseZ = noise(vertexSeed + float3(0, 0, time)) * 2 - 1;
                float3 wiggleOffset = float3(noiseX, noiseY, noiseZ) * _WiggleAmount;
                v.vertex.xyz += wiggleOffset;
                o.wiggleIntensity = length(wiggleOffset) / _WiggleAmount;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.uv = v.uv;
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = _Color;
                float3 normal = normalize(i.worldNormal);
                float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                float NdotL = max(0, dot(normal, lightDir));
                col.rgb *= NdotL * _LightColor0.rgb + UNITY_LIGHTMODEL_AMBIENT.rgb;
                float pulse = sin(_Time.y * _PulseSpeed) * 0.5 + 0.5;
                pulse = pow(pulse, 2); 
                float3 emission = _EmissionColor.rgb * _EmissionIntensity;
                emission *= pulse * _PulseIntensity;
                emission *= (1 + i.wiggleIntensity);
                col.rgb += emission;
                return col;
            }
            ENDCG
        }
    }
    
    FallBack "Diffuse"
}