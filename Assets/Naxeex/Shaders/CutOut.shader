Shader "Naxeex/CutOut" {
    Properties {
        _MainTex ("MainTex", 2D) = "white" {}
        _Cutoff ("Alpha cutoff", Range(0,1)) = 0.5
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2 //"Back"
        _OffsetFactor("Offset Factor", Float) = 0
        _OffsetUnits("Offset Units", Float) = 0
    }
    
    CGINCLUDE
    
            #include "UnityCG.cginc"
            #include "AutoLight.cginc"
            #include "UnityLightingCommon.cginc"
            #pragma target 2.0
    ENDCG
    
    SubShader {
        Tags {
            "Queue"="AlphaTest"
            "RenderType"="TransparentCutout"
        }
        LOD 900
        Cull[_Cull]
        Offset [_OffsetFactor], [_OffsetUnits]
        
        Pass {
            Name "FORWARD"
            Tags {
                "LightMode"="Always"
            }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #define USING_FOG (defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2))

            uniform sampler2D _MainTex; uniform float4 _MainTex_ST;

            struct VertexInput {
                UNITY_VERTEX_INPUT_INSTANCE_ID
                float4 vertex : POSITION;
                float2 texcoord0 : TEXCOORD0;
            };

            struct VertexOutput {
                float4 pos : SV_POSITION;
                float2 uv0 : TEXCOORD0;

                UNITY_FOG_COORDS(1)
            };
            
            float _Cutoff;

            VertexOutput vert (VertexInput v) {
                VertexOutput o = (VertexOutput)0;
                UNITY_SETUP_INSTANCE_ID(v);
                o.uv0 = v.texcoord0;
                o.pos = UnityObjectToClipPos( v.vertex );
                
                #if USING_FOG
                UNITY_TRANSFER_FOG(o,o.pos);
                #endif

                return o;
            }
            
            float4 frag(VertexOutput i) : SV_Target {
                float4 _MainTex_var = tex2D(_MainTex,TRANSFORM_TEX(i.uv0, _MainTex));
                clip(_MainTex_var.a - _Cutoff);
                float3 emissive = _MainTex_var.rgb;
                float3 finalColor = emissive * _LightColor0.w;
                float4 finalRGBA = float4(finalColor, 1);

                #if USING_FOG
                UNITY_APPLY_FOG(i.fogCoord, finalRGBA.rgb);
                #endif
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
            #pragma multi_compile_instancing
            #pragma multi_compile_shadowcaster
            
            struct VertexInput {
                UNITY_VERTEX_INPUT_INSTANCE_ID
                float4 vertex : POSITION;
                float2 texcoord0 : TEXCOORD0;
            };
            
            struct VertexOutput {
                V2F_SHADOW_CASTER;
                float2 uv0 : TEXCOORD1;
            };
            
            uniform sampler2D _MainTex; uniform float4 _MainTex_ST;
            float _Cutoff;
            
            VertexOutput vert (VertexInput v) {
                VertexOutput o = (VertexOutput)0;
                UNITY_SETUP_INSTANCE_ID(v);
                o.uv0 = TRANSFORM_TEX(v.texcoord0, _MainTex);
                o.pos = UnityObjectToClipPos( v.vertex );
                TRANSFER_SHADOW_CASTER(o)
                return o;
            }
            
            float4 frag(VertexOutput i) : SV_Target {
                float4 color = tex2D(_MainTex, i.uv0);
                clip(color.a - _Cutoff);
                SHADOW_CASTER_FRAGMENT(i)
            }
            ENDCG
        }
    }

    SubShader {
        Tags {
            "Queue"="AlphaTest"
            "RenderType"="TransparentCutout"
            "ForceNoShadowCasting" = "true"
        }
        LOD 800
        Cull[_Cull]
        Offset [_OffsetFactor], [_OffsetUnits]
        
        Pass {
            Name "FORWARD"
            Tags {
                "LightMode"="Always"
            }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #define USING_FOG (defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2))

            uniform sampler2D _MainTex; uniform float4 _MainTex_ST;

            struct VertexInput {
                UNITY_VERTEX_INPUT_INSTANCE_ID
                float4 vertex : POSITION;
                float2 texcoord0 : TEXCOORD0;
            };

            struct VertexOutput {
                float4 pos : SV_POSITION;
                float2 uv0 : TEXCOORD0;

                UNITY_FOG_COORDS(1)
            };
            
            float _Cutoff;

            VertexOutput vert (VertexInput v) {
                VertexOutput o = (VertexOutput)0;
                UNITY_SETUP_INSTANCE_ID(v);
                o.uv0 = v.texcoord0;
                o.pos = UnityObjectToClipPos( v.vertex );
                
                #if USING_FOG
                UNITY_TRANSFER_FOG(o,o.pos);
                #endif

                return o;
            }
            
            float4 frag(VertexOutput i) : SV_Target {
                float4 _MainTex_var = tex2D(_MainTex,TRANSFORM_TEX(i.uv0, _MainTex));
                clip(_MainTex_var.a - _Cutoff);
                float3 emissive = _MainTex_var.rgb;
                float3 finalColor = emissive * _LightColor0.w;
                
                float4 finalRGBA = float4(finalColor,1);

                #if USING_FOG
                UNITY_APPLY_FOG(i.fogCoord, finalRGBA.rgb);
                #endif
                return finalRGBA;
            }
            ENDCG
        }
    }
    
    SubShader {
        Tags {
            "Queue"="AlphaTest"
            "RenderType"="TransparentCutout"
            "ForceNoShadowCasting" = "true"
        }
        LOD 700
        Cull[_Cull]
        Offset [_OffsetFactor], [_OffsetUnits]
        
        Pass {
            Name "FORWARD"
            Tags {
                "LightMode"="Always"
            }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"
            
            uniform sampler2D _MainTex; uniform float4 _MainTex_ST;

            struct VertexInput {
                UNITY_VERTEX_INPUT_INSTANCE_ID
                float4 vertex : POSITION;
                float2 texcoord0 : TEXCOORD0;
            };

            struct VertexOutput {
                float4 pos : SV_POSITION;
                float2 uv0 : TEXCOORD0;
            };
            
            float _Cutoff;

            VertexOutput vert (VertexInput v) {
                VertexOutput o = (VertexOutput)0;
                UNITY_SETUP_INSTANCE_ID(v);
                o.uv0 = v.texcoord0;
                o.pos = UnityObjectToClipPos( v.vertex );
                return o;
            }
            
            float4 frag(VertexOutput i) : SV_Target {
                float4 _MainTex_var = tex2D(_MainTex,TRANSFORM_TEX(i.uv0, _MainTex));
                clip(_MainTex_var.a - _Cutoff);
                float3 emissive = _MainTex_var.rgb;
                float3 finalColor = emissive * _LightColor0.w;
                
                float4 finalRGBA = float4(finalColor,1);
                return finalRGBA;
            }
            ENDCG
        }
    }

    SubShader {
        Tags {
            "Queue"="AlphaTest"
            "RenderType"="TransparentCutout"
            "ForceNoShadowCasting" = "true"
        }
        LOD 600
        Cull[_Cull]
        Offset [_OffsetFactor], [_OffsetUnits]
        
        Pass {
            Name "FORWARD"
            Tags {
                "LightMode"="Always"
            }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"
            
            uniform sampler2D _MainTex; uniform float4 _MainTex_ST;

            struct VertexInput {
                UNITY_VERTEX_INPUT_INSTANCE_ID
                float4 vertex : POSITION;
                float2 texcoord0 : TEXCOORD0;
            };

            struct VertexOutput {
                float4 pos : SV_POSITION;
                float2 uv0 : TEXCOORD0;
            };
            
            float _Cutoff;

            VertexOutput vert (VertexInput v) {
                VertexOutput o = (VertexOutput)0;
                UNITY_SETUP_INSTANCE_ID(v);
                o.uv0 = v.texcoord0;
                o.pos = UnityObjectToClipPos( v.vertex );
                return o;
            }
            
            float4 frag(VertexOutput i) : SV_Target {
                float4 _MainTex_var = tex2D(_MainTex,TRANSFORM_TEX(i.uv0, _MainTex));
                clip(_MainTex_var.a - _Cutoff);
                float3 emissive = _MainTex_var.rgb;
                float3 finalColor = emissive;
                
                float4 finalRGBA = float4(finalColor,1);
                return finalRGBA;
            }
            ENDCG
        }
    }
    FallBack "Unlit/Texture"
}
