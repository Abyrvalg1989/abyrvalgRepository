// 11/14/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

Shader "Custom/AnimeStyleShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _OutlineColor ("Outline Color", Color) = (0,0,0,1)
        _OutlineThickness ("Outline Thickness", Range(0.001, 0.01)) = 0.005
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Lambert

        sampler2D _MainTex;
        fixed4 _OutlineColor;
        float _OutlineThickness;

        struct Input
        {
            float2 uv_MainTex;
        };

        void surf (Input IN, inout SurfaceOutput o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
            
            // Convert to grayscale for anime-style shading
            fixed gray = dot(c.rgb, float3(0.3, 0.59, 0.11));
            c.rgb = float3(gray, gray, gray);

            // Apply outline effect
            float2 dx = float2(_OutlineThickness, 0);
            float2 dy = float2(0, _OutlineThickness);
            fixed4 edge = tex2D(_MainTex, IN.uv_MainTex + dx) +
                          tex2D(_MainTex, IN.uv_MainTex - dx) +
                          tex2D(_MainTex, IN.uv_MainTex + dy) +
                          tex2D(_MainTex, IN.uv_MainTex - dy);
            fixed outline = step(0.5, edge.r);
            c.rgb = lerp(c.rgb, _OutlineColor.rgb, outline);

            o.Albedo = c.rgb;
            o.Alpha = c.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}