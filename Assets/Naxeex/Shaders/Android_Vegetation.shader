Shader "Naxeex/Android/Vegetation" {
    Properties {
        _AtlasVegetationRGBA ("AtlasVegetation (RGBA)", 2D) = "white" {}
        _AlphaCutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
        _Turbulence ("Turbulence", Float ) = 0

        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2 //"Back"
    }
    
    CGINCLUDE
    
            #include "UnityCG.cginc"
            #include "AutoLight.cginc"
            #include "UnityLightingCommon.cginc"
            #pragma target 2.0
        
            uniform sampler2D _AtlasVegetationRGBA; uniform float4 _AtlasVegetationRGBA_ST;

            uniform float _AlphaCutoff;
            uniform float _Turbulence;
    ENDCG
    
    SubShader {
        LOD 900
        Tags {
            "Queue"="AlphaTest"
            "RenderType"="TransparentCutout"
        }
        
        Cull[_Cull]
        
        Pass {
            Name "FORWARD"
            Tags {
                "LightMode"="ForwardBase"
            }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            
            struct VertexInput {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
                float2 texcoord0 : TEXCOORD0;
            };
            
            struct VertexOutput {
                float4 pos : SV_POSITION;
                float2 uv0 : TEXCOORD0;
                float3 light : TEXCOORD1;
                UNITY_FOG_COORDS(2)
            };
            
            VertexOutput vert (VertexInput v) {
                VertexOutput o = (VertexOutput)0;
                o.uv0 = TRANSFORM_TEX(v.texcoord0, _AtlasVegetationRGBA);
                float4 vertex = v.vertex;
                float softness = v.color.g;
                float time = _Time.y;
                float3 worldPos = mul(unity_ObjectToWorld, vertex);
                float2 seed = worldPos.xy;
                
                float2 node_2002_skew = seed + float2(0.2127, 0.2127) + 0.3713 * seed;
                float2 node_2002_rnd = 4.789 * sin(489.123 * (node_2002_skew));
                float node_2002 = 20.0 * frac(node_2002_rnd.x * node_2002_rnd.y * (1 + node_2002_skew.x));
                vertex.xyz += (softness * sin(time * node_2002) * (_Turbulence.xxx * v.normal));
                float3 normal = normalize(UnityObjectToWorldNormal(v.normal));
                float NdotL = dot(normal, _WorldSpaceLightPos0.xyz);
                float wrap = saturate(NdotL);
                o.light = (wrap * _LightColor0.rgb + unity_AmbientSky.rgb);
                o.pos = UnityObjectToClipPos( vertex );
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            
            float4 frag(VertexOutput i) : SV_Target {
                float4 _AtlasVegetationRGBA_var = tex2D(_AtlasVegetationRGBA, i.uv0);
                clip(_AtlasVegetationRGBA_var.a - _AlphaCutoff);
                                
                float3 finalColor = _AtlasVegetationRGBA_var.rgb;
                float4 finalRGBA = fixed4(finalColor * i.light, 1);
                UNITY_APPLY_FOG(i.fogCoord, finalRGBA);
                return finalRGBA;
            }
            ENDCG
        }
        
        Pass {
            Name "ShadowCaster"
            Tags {
                "LightMode"="ShadowCaster"
            }
            
            ZWrite On ZTest LEqual Cull Off
            Offset 1, 1
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma fragmentoption ARB_precision_hint_fastest
            #pragma multi_compile_shadowcaster
            
            struct VertexInput {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
                float2 texcoord0 : TEXCOORD0;
            };
            
            struct VertexOutput {
                V2F_SHADOW_CASTER;
                float2 uv0 : TEXCOORD1;
            };
            
            VertexOutput vert (VertexInput v) {
                VertexOutput o = (VertexOutput)0;
                o.uv0 = TRANSFORM_TEX(v.texcoord0, _AtlasVegetationRGBA);
                float4 vertex = v.vertex;
                float softness = v.color.g;
                float time = _Time.y;
                float3 worldPos = mul(unity_ObjectToWorld, vertex);
                float2 seed = worldPos.xy;
                
                float2 node_2002_skew = seed + float2(0.2127, 0.2127) + 0.3713 * seed;
                float2 node_2002_rnd = 4.789 * sin(489.123 * (node_2002_skew));
                float node_2002 = 20.0 * frac(node_2002_rnd.x * node_2002_rnd.y * (1 + node_2002_skew.x));
                vertex.xyz += (softness * sin(time * node_2002) * (_Turbulence.xxx * v.normal));
                o.pos = UnityObjectToClipPos( vertex );
                v.vertex = vertex;
                TRANSFER_SHADOW_CASTER(o)
                return o;
            }
            
            float4 frag(VertexOutput i) : SV_Target {
                float4 _AtlasVegetationRGBA_var = tex2D(_AtlasVegetationRGBA, i.uv0);
                clip(_AtlasVegetationRGBA_var.a - _AlphaCutoff);
                SHADOW_CASTER_FRAGMENT(i)
            }
            ENDCG
        }
    }
    
    SubShader {
        LOD 800
        Tags {
            "Queue"="AlphaTest"
            "RenderType"="TransparentCutout"
            "ForceNoShadowCasting" = "true"
        }
        
        Cull[_Cull]
        
        Pass {
            Name "FORWARD"
            Tags {
                "LightMode"="ForwardBase"
            }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            
            struct VertexInput {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
                float2 texcoord0 : TEXCOORD0;
            };
            
            struct VertexOutput {
                float4 pos : SV_POSITION;
                float2 uv0 : TEXCOORD0;
                float3 light : TEXCOORD1;
                UNITY_FOG_COORDS(2)
            };
            
            VertexOutput vert (VertexInput v) {
                VertexOutput o = (VertexOutput)0;
                o.uv0 = TRANSFORM_TEX(v.texcoord0, _AtlasVegetationRGBA);
                float4 vertex = v.vertex;
                float softness = v.color.g;
                float time = _Time.y;
                float3 worldPos = mul(unity_ObjectToWorld, vertex);
                float2 seed = worldPos.xy;
                
                float2 node_2002_skew = seed + float2(0.2127, 0.2127) + 0.3713 * seed;
                float2 node_2002_rnd = 4.789 * sin(489.123 * (node_2002_skew));
                float node_2002 = 20.0 * frac(node_2002_rnd.x * node_2002_rnd.y * (1 + node_2002_skew.x));
                vertex.xyz += (softness * sin(time * node_2002) * (_Turbulence.xxx * v.normal));
                float3 normal = normalize(UnityObjectToWorldNormal(v.normal));
                float NdotL = dot(normal, _WorldSpaceLightPos0.xyz);
                float wrap = saturate((NdotL));
                o.light = (wrap.xxx * _LightColor0.rgb + unity_AmbientSky.rgb);
                o.pos = UnityObjectToClipPos( vertex );
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            
            float4 frag(VertexOutput i) : SV_Target {
                float4 _AtlasVegetationRGBA_var = tex2D(_AtlasVegetationRGBA, i.uv0);
                clip(_AtlasVegetationRGBA_var.a - _AlphaCutoff);
                                
                float3 finalColor = _AtlasVegetationRGBA_var.rgb;
                float4 finalRGBA = fixed4(finalColor * i.light, 1);
                UNITY_APPLY_FOG(i.fogCoord, finalRGBA);
                return finalRGBA;
            }
            ENDCG
        }
    }
    
    SubShader {
        LOD 700
        Tags {
            "Queue"="AlphaTest"
            "RenderType"="TransparentCutout"
            "ForceNoShadowCasting" = "true"
        }
        
        Cull[_Cull]
        Pass {
            Name "FORWARD"
            Tags {
                "LightMode"="ForwardBase"
            }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            struct VertexInput {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 texcoord0 : TEXCOORD0;
            };
            
            struct VertexOutput {
                float4 pos : SV_POSITION;
                float2 uv0 : TEXCOORD0;
                float3 light : TEXCOORD1;
            };
            
            VertexOutput vert (VertexInput v) {
                VertexOutput o = (VertexOutput)0;
                o.uv0 = TRANSFORM_TEX(v.texcoord0, _AtlasVegetationRGBA);
                float4 vertex = v.vertex;
                float3 normal = normalize(UnityObjectToWorldNormal(v.normal));
                float NdotL = dot(normal, _WorldSpaceLightPos0.xyz);
                float wrap = saturate((NdotL));
                o.light = (wrap.xxx * _LightColor0.rgb + unity_AmbientSky.rgb);
                o.pos = UnityObjectToClipPos( vertex );
                return o;
            }
            
            float4 frag(VertexOutput i) : SV_Target {
                float4 _AtlasVegetationRGBA_var = tex2D(_AtlasVegetationRGBA, i.uv0);
                clip(_AtlasVegetationRGBA_var.a - _AlphaCutoff);
                                
                float3 finalColor = _AtlasVegetationRGBA_var.rgb;
                float4 finalRGBA = fixed4(finalColor * i.light, 1);
                return finalRGBA;
            }
            ENDCG
        }
    }
    
    SubShader {
        LOD 600
        Tags {
            "Queue"="AlphaTest"
            "RenderType"="TransparentCutout"
            "ForceNoShadowCasting" = "true"
        }
        
        Cull[_Cull]
        Pass {
            Name "FORWARD"
            Tags {
                "LightMode"="ForwardBase"
            }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            struct VertexInput {
                float4 vertex : POSITION;
                float2 texcoord0 : TEXCOORD0;
            };
            
            struct VertexOutput {
                float4 pos : SV_POSITION;
                float2 uv0 : TEXCOORD0;
            };
            VertexOutput vert (VertexInput v) {
                VertexOutput o = (VertexOutput)0;
                o.uv0 = TRANSFORM_TEX(v.texcoord0, _AtlasVegetationRGBA);
                
                o.pos = UnityObjectToClipPos( v.vertex );
                return o;
            }
            float4 frag(VertexOutput i) : SV_Target {
                float4 _AtlasVegetationRGBA_var = tex2D(_AtlasVegetationRGBA, i.uv0);
                clip(_AtlasVegetationRGBA_var.a - _AlphaCutoff);
                                
                float3 finalColor = _AtlasVegetationRGBA_var.rgb;
                fixed4 finalRGBA = fixed4(finalColor,1);
                return finalRGBA;
            }
            ENDCG
        }
    }
    FallBack "Unlit/Texture"
}
