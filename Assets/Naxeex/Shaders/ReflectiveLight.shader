Shader "Naxeex/ReflectiveLight" {
    Properties {
        [NoScaleOffset] _MainTex ("MainTex", 2D) = "white" {}
        [NoScaleOffset] _Cube ("Cube", Cube) = "_Skybox" {}
        [NoScaleOffset] _Reflect ("Reflect (r - reflect, g - Emission)", 2D) = "black" {}
        _ReflectIntensity ("ReflectIntensity", Range(0, 1)) = 1
        [Toggle(ENABLE_LM)] _EnableLM ("Enable LM?", Float) = 0
        [NoScaleOffset] _LM ("lightmap", 2D) = "white" {}
        [Toggle(ENABLE_EM)] _EnableE ("Enable Emit?", Float) = 0
        _DinamicShadowMin ("Hide Dinamic shadow min", Range(0, 1)) = 0.4
    }
    
    CGINCLUDE
    
    #include "UnityCG.cginc"
    #include "AutoLight.cginc"
    #include "UnityLightingCommon.cginc"
    
    #define SHADOW_COLOR  fixed3(0.3803922, 0.4431373, 0.572549)
    #define SHADOW_INTENSITY 0.5
    
    inline float FadeShadows (float3 worldPos, float attenuation) {
        float viewZ = dot(_WorldSpaceCameraPos - worldPos, UNITY_MATRIX_V[2].xyz);
        float shadowFadeDistance = UnityComputeShadowFadeDistance(worldPos, viewZ);
        float shadowFade = UnityComputeShadowFade(shadowFadeDistance);
        attenuation = saturate(attenuation + shadowFade);
        return attenuation;
    }
            
    #pragma shader_feature ENABLE_LM
    #pragma shader_feature ENABLE_EM
    #define USING_FOG (defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2))
    #define USING_SHADOW (defined(SHADOWS_SCREEN))

    // Variables
    sampler2D _MainTex;
    samplerCUBE _Cube;
    sampler2D _Reflect;
    float _ReflectIntensity;
    sampler2D _LM;
    float _DinamicShadowMin;
    float _Wrap;
    float4 _AmbientColor;
    float4 _Color;

    // Attributes
    struct VertexInput
    {
        float4 vertex : POSITION;
        float3 normal : NORMAL;
        float2 texcoord0 : TEXCOORD0;

        #if ENABLE_LM
        float2 texcoord1 : TEXCOORD1;
        #endif
    };

    struct VertexOutput
    {
        float4 pos : SV_POSITION;
        float2 uv[2] : TEXCOORD0; // 0 - _MainTex UV, 1 - _LM UV
        
        float3 refl : TEXCOORD2;

        UNITY_FOG_COORDS(3)

        SHADOW_COORDS(4)
        float4 wPosMaxNdotL : TEXCOORD5;
    };

    VertexOutput vert(VertexInput v)
    {
        VertexOutput o = (VertexOutput)0;

        o.pos = UnityObjectToClipPos(v.vertex);

        o.uv[0] = v.texcoord0;

        #if ENABLE_LM
        o.uv[1] = v.texcoord1;
        #endif

        // calculate world space reflection vector
        float3 viewDir = WorldSpaceViewDir(v.vertex);
        float3 worldN = UnityObjectToWorldNormal(v.normal);
        o.refl.xyz = reflect(-viewDir, worldN);

        #if USING_FOG
        UNITY_TRANSFER_FOG(o,o.pos);
        #endif

        #if USING_SHADOW
        TRANSFER_SHADOW(o)
        o.wPosMaxNdotL.xyz = mul(unity_ObjectToWorld, v.vertex);
        o.wPosMaxNdotL.w = max(0, dot(worldN, _WorldSpaceLightPos0.xyz));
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

            #pragma multi_compile _ SHADOWS_SCREEN
            #pragma multi_compile_fog

            float4 frag(VertexOutput i) : SV_Target {
                
                float2 uv = i.uv[0];
                
                #if ENABLE_LM
                float2 uvLM = i.uv[1];
                #endif           

                float3 _MainTex_var = tex2D(_MainTex,uv).rgb;
                
                float2 _Mask = tex2D(_Reflect,uv).rg;

                float _Reflect_var = _Mask.r;

                float3 refColor = texCUBE(_Cube, i.refl).rgb;

                #if ENABLE_LM
                float3 _LM_var = tex2D(_LM,uvLM).rgb;
                #endif       
                #if ENABLE_EM
                float _EM_var = _Mask.g;
                #endif         

                float3 color = _MainTex_var;

                #if ENABLE_LM
                color *= _LM_var;
                #endif

                #if USING_SHADOW
                float3 worldPos = i.wPosMaxNdotL.xyz;
                float maxNdotL = i.wPosMaxNdotL.w;

                float attenuation = SHADOW_ATTENUATION(i);
                attenuation = FadeShadows(worldPos, attenuation);
                float shadow = (1 - attenuation);

                shadow = min(shadow, SHADOW_INTENSITY);

                #if ENABLE_LM
                float minLM = smoothstep(_DinamicShadowMin, 1, _LM_var);
                color = lerp (color, SHADOW_COLOR * color, shadow * maxNdotL * minLM);
                #else
                color = lerp (color, SHADOW_COLOR * color, shadow * maxNdotL);
                #endif
                #endif

                color *= (_LightColor0.w);
                float reflectIntensity = _Reflect_var * _ReflectIntensity;
                color += refColor * reflectIntensity;
                
                #if ENABLE_EM
                color = lerp(color, _MainTex_var, _EM_var);
                #endif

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

            #pragma multi_compile _ SHADOWS_SCREEN
            #pragma multi_compile_fog

            float4 frag(VertexOutput i) : SV_Target {
                
                float2 uv = i.uv[0];
                
                #if ENABLE_LM
                float2 uvLM = i.uv[1];
                #endif           

                float3 _MainTex_var = tex2D(_MainTex,uv).rgb;
                
                float2 _Mask = tex2D(_Reflect,uv).rg;

                float _Reflect_var = _Mask.r;

                float3 refColor = texCUBE(_Cube, i.refl).rgb;

                #if ENABLE_LM
                float3 _LM_var = tex2D(_LM,uvLM).rgb;
                #endif       
                #if ENABLE_EM
                float _EM_var = _Mask.g;
                #endif         

                float3 color = _MainTex_var;

                #if ENABLE_LM
                color *= _LM_var;
                #endif

                #if USING_SHADOW
                float3 worldPos = i.wPosMaxNdotL.xyz;
                float maxNdotL = i.wPosMaxNdotL.w;

                float attenuation = SHADOW_ATTENUATION(i);
                attenuation = FadeShadows(worldPos, attenuation);
                float shadow = (1 - attenuation);

                shadow = min(shadow, SHADOW_INTENSITY);

                #if ENABLE_LM
                float minLM = smoothstep(_DinamicShadowMin, 1, _LM_var);
                color = lerp (color, SHADOW_COLOR * color, shadow * maxNdotL * minLM);
                #else
                color = lerp (color, SHADOW_COLOR * color, shadow * maxNdotL);
                #endif
                #endif

                color *= (_LightColor0.w);
                float reflectIntensity = _Reflect_var * _ReflectIntensity;
                color += refColor * reflectIntensity;
                
                #if ENABLE_EM
                color = lerp(color, _MainTex_var, _EM_var);
                #endif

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
                
                float2 _Mask = tex2D(_Reflect,uv).rg;

                float2 _Reflect_var = _Mask.r;

                float3 refColor = texCUBE(_Cube, i.refl).rgb;

                #if ENABLE_LM
                float3 _LM_var = tex2D(_LM,uvLM).rgb;
                #endif
                #if ENABLE_EM
                float _EM_var = _Mask.g;
                #endif

                float3 color = _MainTex_var;

                #if ENABLE_LM
                color *= _LM_var;
                #endif

                color *= (_LightColor0.w);
                
                float reflectIntensity = _Reflect_var * _ReflectIntensity;
                color += refColor * reflectIntensity;
                
                #if ENABLE_EM
                color = lerp(color, _MainTex_var, _EM_var);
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