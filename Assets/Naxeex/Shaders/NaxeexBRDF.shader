Shader "Naxeex/NaxeexBRDF"
{
    Properties
    {
        _MainTex ("Albedo (RGB)", 2D) = "white" { }
        [NoScaleOffset] [HideInInspector] _Cube ("Reflection Cubemap", Cube) = "_Skybox" { }
        [HideInInspector] _StaticReflectionIntensity("Static Reflection Intensity", Float) = 1
        [HideInInspector] _CubeReflectionMin("Cube Reflection Min", Float) = 0.05
        [HideInInspector] _DiffColor ("Main Color For Replace", Color) = (1, 1, 1, 1)
        [HideInInspector] _DiffColor1 ("Second Color For Replace", Color) = (1, 1, 1, 1)
        [HideInInspector] _ColorVar0 ("Color 0",Color)=(0, 0, 0, 1)
        [HideInInspector] _ColorVar1 ("Color 1",Color)=(0, 0, 0, 1)
        [NoScaleOffset] _BRDFTex ("NdotL NdotH (RGBA)",2D)="white" { }
        [NoScaleOffset] _MaskTex ("MASK (R - Main Color G - Second Color, B - Gloss, A - Reflect)",2D)="black" { }
        
        [HideInInspector] _HeatAmount("Heat Effect Amount", Range(0, 1)) = 0
        
        [HideInInspector] _FreezeTex("Freeze Effect Texture",2D) = "black" {}
        [HideInInspector] _FreezeAmount("Freeze Effect Amount", Range(0, 1)) = 0
        [HideInInspector] _FreezeDiffMin("Freeze Diffuse min", Range(0, 1)) = 0.25
        
        [HideInInspector] _UVOffsetX ("UV Offset X", Float) = 0 
        [HideInInspector] _UVOffsetY ("UV Offset Y", Float) = 0 
    }
    
    CGINCLUDE
            #include "UnityLightingCommon.cginc"
    ENDCG
    
    SubShader
    {   
        LOD 900
        Tags
            {
                "RenderType" = "Opaque"
                "Queue"="Geometry+10"
                "LightMode" = "ForwardBase"
                "PassFlags" = "OnlyDirectional"
                "PerformanceChecks" = "false"
            }
        UsePass "Hidden/Naxeex/NaxeexBRDF_Ultra/BASE"
        UsePass "VertexLit/SHADOWCASTER"
    }

    SubShader
    {   
        LOD 800
        Tags
            {
                "RenderType" = "Opaque"
                "Queue"="Geometry+10"
                "LightMode" = "ForwardBase"
                "PassFlags" = "OnlyDirectional"
                "PerformanceChecks" = "false"
            }
        UsePass "Hidden/Naxeex/NaxeexBRDF_High/BASE"
    }

    SubShader
    {   
        Tags
            {
                "RenderType" = "Opaque"
                "Queue"="Geometry+10"
                "LightMode" = "ForwardBase"
                "PassFlags" = "OnlyDirectional"
                "PerformanceChecks" = "false"
                "ForceNoShadowCasting" = "true"
            }

        LOD 700
        UsePass "Hidden/Naxeex/NaxeexBRDF_Mid/BASE"
    }

    SubShader
    {
        Tags
            {
                "RenderType" = "Opaque"
                "Queue"="Geometry+10"
                "LightMode" = "ForwardBase"
                "PassFlags" = "OnlyDirectional"
                "PerformanceChecks" = "false"
                "ForceNoShadowCasting" = "true"
            }

        LOD 600
        UsePass "Hidden/Naxeex/NaxeexBRDF_Low/BASE"
    }

    FallBack "Unlit/Texture"
    CustomEditor "Naxeex.Shaders.Editor.NaxeexBRDFShaderGUI"
}