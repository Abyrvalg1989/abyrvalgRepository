Shader "Naxeex/ReflectiveLight low" {
    Properties {
        [NoScaleOffset] _MainTex ("MainTex", 2D) = "white" {}
        [Toggle(ENABLE_LM)] _EnableLM ("Enable LM?", Float) = 0
        [NoScaleOffset] _LM ("lightmap", 2D) = "white" {}
    }
    
    CGINCLUDE
    
    #include "UnityCG.cginc"
    #include "AutoLight.cginc"
    #include "UnityLightingCommon.cginc"
            
    #pragma shader_feature ENABLE_LM
    #define USING_FOG (defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2))
    #define USING_SHADOW (defined(SHADOWS_SCREEN))

    // Variables
    sampler2D _MainTex;
    sampler2D _LM;

    // Attributes
    struct VertexInput
    {
        float4 vertex : POSITION;
        float2 texcoord0 : TEXCOORD0;

        #if ENABLE_LM
        float2 texcoord1 : TEXCOORD1;
        #endif
    };

    struct VertexOutput
    {
        float4 pos : SV_POSITION;
        float2 uv[2] : TEXCOORD0; // 0 - _MainTex UV, 1 - _LM UV

        UNITY_FOG_COORDS(2)

        SHADOW_COORDS(3)
    };

    VertexOutput vert(VertexInput v)
    {
        VertexOutput o = (VertexOutput)0;

        o.pos = UnityObjectToClipPos(v.vertex);

        o.uv[0] = v.texcoord0;

        #if ENABLE_LM
        o.uv[1] = v.texcoord1;
        #endif

        #if USING_FOG
        UNITY_TRANSFER_FOG(o,o.pos);
        #endif

        return o;
    }

    ENDCG
    
    SubShader {
        Tags {
                "RenderType"="Opaque"
                "LightMode"="ForwardBase"
            }
        LOD 900
        Pass {
            Name "FORWARD"
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma fragmentoption ARB_precision_hint_fastest
            
            #pragma multi_compile_fog

            float4 frag(VertexOutput i) : SV_Target {
                
                float2 uv = i.uv[0];
                
                #if ENABLE_LM
                float2 uvLM = i.uv[1];
                #endif           

                float3 _MainTex_var = tex2D(_MainTex,uv).rgb;

                #if ENABLE_LM
                float3 _LM_var = tex2D(_LM,uvLM).rgb;
                #endif

                float3 color = _MainTex_var;

                #if ENABLE_LM
                color *= _LM_var;
                #endif

                color *= (_LightColor0.w);

                #if USING_FOG
                UNITY_APPLY_FOG(i.fogCoord, color);
                #endif

                return fixed4(color, 1);
            }
            ENDCG
        }
        
        UsePass "VertexLit/SHADOWCASTER"
    }
    
    SubShader {
        Tags {
                "RenderType"="Opaque"
                "LightMode"="ForwardBase"
                "ForceNoShadowCasting" = "true"
            }
        LOD 800
        Pass {
            Name "FORWARD"
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma fragmentoption ARB_precision_hint_fastest
            #pragma multi_compile_fog

            float4 frag(VertexOutput i) : SV_Target {
                
                float2 uv = i.uv[0];
                
                #if ENABLE_LM
                float2 uvLM = i.uv[1];
                #endif           

                float3 _MainTex_var = tex2D(_MainTex,uv).rgb;

                #if ENABLE_LM
                float3 _LM_var = tex2D(_LM,uvLM).rgb;
                #endif       

                float3 color = _MainTex_var;

                #if ENABLE_LM
                color *= _LM_var;
                #endif

                color *= (_LightColor0.w);

                #if USING_FOG
                UNITY_APPLY_FOG(i.fogCoord, color);
                #endif

                return fixed4(color, 1);
            }
            ENDCG
        }
    }

    SubShader {
        Tags {
                "RenderType"="Opaque"
                "LightMode"="ForwardBase"
                "ForceNoShadowCasting" = "true"
            }
        LOD 700
        Pass {
            Name "FORWARD"
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma fragmentoption ARB_precision_hint_fastest

            float4 frag(VertexOutput i) : SV_Target {
                
                float2 uv = i.uv[0];
                
                #if ENABLE_LM
                float2 uvLM = i.uv[1];
                #endif

                float3 _MainTex_var = tex2D(_MainTex,uv).rgb;

                #if ENABLE_LM
                float3 _LM_var = tex2D(_LM,uvLM).rgb;
                #endif
                

                float3 color = _MainTex_var;

                #if ENABLE_LM
                color *= _LM_var;
                #endif

                color *= (_LightColor0.w);
                

                return fixed4(color, 1);
            }
            ENDCG
        }
    }
    SubShader {
        Tags {
                "RenderType"="Opaque"
                "LightMode"="ForwardBase"
                "ForceNoShadowCasting" = "true"
            }
        LOD 600
        Pass {
            Name "FORWARD"
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma fragmentoption ARB_precision_hint_fastest

            float4 frag(VertexOutput i) : SV_Target {
                
                float2 uv = i.uv[0];
                
                #if ENABLE_LM
                float2 uvLM = i.uv[1];
                #endif

                float3 _MainTex_var = tex2D(_MainTex,uv).rgb;

                #if ENABLE_LM
                float3 _LM_var = tex2D(_LM,uvLM).rgb;
                #endif

                float3 color = _MainTex_var;

                #if ENABLE_LM
                color *= _LM_var;
                #endif

                return fixed4(color, 1);
            }
            ENDCG
        }
    }
    FallBack "Unlit/Texture"
}