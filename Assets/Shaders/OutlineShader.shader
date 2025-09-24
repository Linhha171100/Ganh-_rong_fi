Shader "Custom/CharacterOutline"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Main Color", Color) = (1,1,1,1)
        _OutlineColor ("Outline Color", Color) = (0,0.5,1,1)
        _OutlineWidth ("Outline Width", Range(0.001, 0.05)) = 0.005
        _OutlinePower ("Outline Power", Range(0, 2)) = 1.0
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200
        
        // Pass 1: Render outline
        Pass
        {
            Name "OUTLINE"
            Tags { "LightMode" = "Always" }
            
            Cull Front
            ZWrite On
            ZTest LEqual
            ColorMask RGB
            Blend SrcAlpha OneMinusSrcAlpha
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };
            
            struct v2f
            {
                float4 pos : SV_POSITION;
                fixed4 color : COLOR;
            };
            
            float _OutlineWidth;
            fixed4 _OutlineColor;
            float _OutlinePower;
            
            v2f vert(appdata v)
            {
                v2f o;
                
                // Chuyển vertex và normal sang world space
                float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
                float3 worldNormal = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));
                
                // Mở rộng vertex theo hướng normal
                worldPos.xyz += worldNormal * _OutlineWidth;
                
                // Chuyển về clip space
                o.pos = mul(UNITY_MATRIX_VP, worldPos);
                
                // Thiết lập màu outline
                o.color = _OutlineColor;
                o.color.a *= _OutlinePower;
                
                return o;
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                return i.color;
            }
            ENDCG
        }
        
        // Pass 2: Render normal object
        Pass
        {
            Name "BASE"
            Tags { "LightMode" = "ForwardBase" }
            
            Cull Back
            ZWrite On
            ZTest LEqual
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
                SHADOW_COORDS(3)
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                TRANSFER_SHADOW(o);
                return o;
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                // Sample texture
                fixed4 texColor = tex2D(_MainTex, i.uv);
                fixed4 col = texColor * _Color;
                
                // Calculate lighting
                float3 worldNormal = normalize(i.worldNormal);
                float3 worldLight = normalize(_WorldSpaceLightPos0.xyz);
                
                // Diffuse lighting
                float NdotL = max(0, dot(worldNormal, worldLight));
                fixed3 diffuse = _LightColor0.rgb * NdotL;
                
                // Apply shadow
                fixed shadow = SHADOW_ATTENUATION(i);
                diffuse *= shadow;
                
                // Add ambient
                fixed3 ambient = ShadeSH9(half4(worldNormal, 1));
                
                // Final color
                col.rgb *= (diffuse + ambient);
                
                return col;
            }
            ENDCG
        }
    }
    
    Fallback "Diffuse"
}