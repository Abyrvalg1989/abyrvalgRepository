Shader "Naxeex/Animated/UnlitTextureWithFogUV"
{
    Properties
    {
	    _SpeedX ("Speed X Animation", Float) = 0
	    _SpeedY ("Speed Y Animation", Float) = 0
        _MainTex ("Texture", 2D) = "white" { }
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
        }
        LOD 800

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            #pragma multi_compile_fog

            #define USING_FOG (defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)) 

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;

                UNITY_FOG_COORDS(1)
            };

            float _SpeedX;
            float _SpeedY;
            sampler2D _MainTex;
            float4 _MainTex_ST;

            v2f vert(appdata v)
            {
                v2f o = (v2f)0;
                v.uv.x  += _SpeedX * _Time.y;
                v.uv.y  += _SpeedY * _Time.y;
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);

                // Finish transforming the vetex by applying the projection matrix
                o.vertex = UnityObjectToClipPos(v.vertex);
                
                #if USING_FOG
                UNITY_TRANSFER_FOG(o,o.vertex);
                #endif

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {                
                fixed4 col = tex2D(_MainTex, i.uv);

                #if USING_FOG
                UNITY_APPLY_FOG(i.fogCoord, col.rgb);
                #endif

                return col;
            }
            ENDCG
        }
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
        }
        LOD 600

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag		

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            float _SpeedX;
            float _SpeedY;
            sampler2D _MainTex;
            float4 _MainTex_ST;

            v2f vert(appdata v)
            {
                v2f o = (v2f)0;
                // Finish transforming the vetex by applying the projection matrix
                o.vertex = UnityObjectToClipPos(v.vertex);
                v.uv.x  += _SpeedX * _Time.y;
                v.uv.y  += _SpeedY * _Time.y;
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                return col;
            }
            ENDCG
        }
    }
}