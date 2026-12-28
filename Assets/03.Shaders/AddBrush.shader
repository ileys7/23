Shader "VinetreeSoft/AddBrush"
{
    Properties 
    {
        _MainTex ("Texture", any) = "" {}
        _WetTex ("Texture Wet", any)  = "black" {}
        _Strength ("Strength", Float) = 1
        _WetTexUV ("WetTexUV", Vector) = (0,0,0,0)
        _WetTexRatio ("WetTexRatio", Float) = 0
    }

    CGINCLUDE
    #pragma vertex vert
    #pragma fragment frag
    #pragma target 2.0

    #include "UnityCG.cginc"

    struct appdata_t {
        float4 vertex : POSITION;
        fixed4 color : COLOR;
        float2 texcoord : TEXCOORD0;
        UNITY_VERTEX_INPUT_INSTANCE_ID
    };

    struct v2f {
        float4 vertex : SV_POSITION;
        fixed4 color : COLOR;
        float2 texcoord : TEXCOORD0;
        UNITY_VERTEX_OUTPUT_STEREO
    };

    sampler2D _MainTex;
    uniform float4 _MainTex_ST;
    sampler2D _WetTex;
    uniform float4 _WetTex_ST;
    float _Strength;
    float2 _WetTexUV;
    float _WetTexRatio;

    v2f vert (appdata_t v)
    {
        v2f o;
        UNITY_SETUP_INSTANCE_ID(v);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
        o.vertex = UnityObjectToClipPos(v.vertex);
        o.color = v.color;
        o.texcoord = TRANSFORM_TEX(v.texcoord,_MainTex);
        return o;
    }

    fixed4 frag (v2f i) : SV_Target
    {
        fixed4 wet = tex2D(_WetTex, _WetTexUV + i.texcoord * _WetTexRatio);
        fixed4 albedo = tex2D(_MainTex, i.texcoord);

        _Strength *= 0.2;

        return fixed4(albedo.rgb, albedo.a * saturate(_Strength + (wet.r * _Strength)));
     
        //return float4(albedo.rgb, albedo.a * saturate(_Strength));// +wet.r * _Strength));
        //return tex2D(_MainTex, i.texcoord) * 0.5f * i.color;
        //return tex2D(_MainTex, i.texcoord) * (i.color * (_Strength + wet.r));
        //return tex2D(_MainTex, i.texcoord) * i.color * (_Strength + wet.r);
        //return 2.0f * tex2D(_MainTex, i.texcoord) * i.color;
    }
    ENDCG

    SubShader {

        Tags { "RenderType"="Overlay" }

        Lighting Off
        Blend SrcAlpha OneMinusSrcAlpha, One One
        Cull Off
        ZWrite Off
        ZTest Always

        Pass {
            CGPROGRAM
            ENDCG
        }
    }

    SubShader {

        Tags { "RenderType"="Overlay" }

        Lighting Off
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        ZTest Always

        Pass {
            CGPROGRAM
            ENDCG
        }
    }

    Fallback off
}