Shader "VinetreeSoft/UVBrush" 
//{
//	Properties
//	{
//		_MainTex("Main Texture", 2D) = "white" {}
//		_PaintMap("PaintMap", 2D) = "white" {} // texture to paint on
//	}
 
//	SubShader
//	{
//		Tags{ "RenderType" = "Opaque" "LightMode" = "ForwardBase" }
 
//		Pass
//		{
//			Lighting Off
 
//			CGPROGRAM
 
//			#pragma vertex vert
//			#pragma fragment frag
 
//			#include "UnityCG.cginc"
//			#include "AutoLight.cginc"
 
//			struct v2f 
//			{
//				float4 pos : SV_POSITION;
//				float2 uv0 : TEXCOORD0;
//				float2 uv1 : TEXCOORD1;
//			};
 
//			struct appdata 
//			{
//				float4 vertex : POSITION;
//				float2 texcoord : TEXCOORD0;
//				float2 texcoord1 : TEXCOORD1;
//			};
 
//			sampler2D _PaintMap;
//			sampler2D _MainTex;
//			float4 _MainTex_ST;
//			v2f vert(appdata v) 
//			{
//				v2f o;
 
//				o.pos = UnityObjectToClipPos(v.vertex);
//				o.uv0 = TRANSFORM_TEX(v.texcoord, _MainTex);
 
//				o.uv1 = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;// lightmap uvs
 
//				return o;
//			}
 
//			half4 frag(v2f o) : COLOR
//			{
//				half4 main_color = tex2D(_MainTex, o.uv0); // main texture
//				half4 paint = (tex2D(_PaintMap, o.uv1)); // painted on texture
//				main_color *= paint; // add paint to main;
//				return main_color;
//			}
//			ENDCG
//		}
//	}
//}

//Shader "VinetreeSoft/UVBrush"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off
 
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
                float4 worldPos : TEXCOORD1;
            };
 
            sampler2D _MainTex;
            float4 _MainTex_ST;
 
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = float4(v.uv.x-0.5, -v.uv.y+0.5, 0, 0.5);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }
 
            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = tex2D(_MainTex, i.uv);
                return col;
                // return t.xxxx;
            }
            ENDCG
        }
    }
}


//{
//    Properties
//    {
//        _MainTex ("Texture", 2D) = "white" {}
//        _BrushColor("Brush color", Color) = (1,.5,.5,1)
//        _BrushSize("Brush size", Float) = 1
//        [HideInInspector]
//        _BrushPos ("Brush pos", Vector) = (0, 0, 0, 0)
//    }

//    SubShader
//    {
//        Tags { "RenderType"="Opaque" }
//        Cull Off
 
//        Pass
//        {
//            CGPROGRAM
//            #pragma vertex vert
//            #pragma fragment frag
 
//            #include "UnityCG.cginc"
 
//            struct appdata
//            {
//                float4 vertex : POSITION;
//                float2 uv : TEXCOORD0;
//            };
 
//            struct v2f
//            {
//                float2 uv : TEXCOORD0;
//                float4 vertex : SV_POSITION;
//                float4 worldPos : TEXCOORD1;
//            };
 
//            sampler2D _MainTex;
//            float4 _MainTex_ST;
//            float4 _BrushPos;
//            fixed4 _BrushColor;
//            float _BrushSize;
 
//            v2f vert (appdata v)
//            {
//                v2f o;
//                o.vertex = float4(v.uv.x-0.5, -v.uv.y+0.5, 0, 0.5);
//                o.worldPos = mul(unity_ObjectToWorld, v.vertex);
//                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
//                return o;
//            }
 
//            fixed4 frag (v2f i) : SV_Target
//            {
//                // sample the texture
//                fixed4 col = tex2D(_MainTex, i.uv);
//                float dist = distance(i.worldPos, float4(_BrushPos.xyz, 1));
//                fixed t = smoothstep(0,_BrushSize,dist);
//                col = lerp(_BrushColor, col, t);
//                return col;
//                // return t.xxxx;
//            }
//            ENDCG
//        }
//    }
//}