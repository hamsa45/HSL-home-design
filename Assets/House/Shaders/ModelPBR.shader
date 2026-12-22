// Downloaded models: colour, normal, roughness, metal and leaf cut-out maps, both sides drawn.
Shader "Indiramma/Model PBR"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
        _MainTex ("Colour", 2D) = "white" {}
        [Normal] _BumpMap ("Normal", 2D) = "bump" {}
        _RoughTex ("Roughness", 2D) = "gray" {}
        _MetalTex ("Metal", 2D) = "black" {}
        _AlphaTex ("Opacity", 2D) = "white" {}
        _Cutoff ("Cutoff", Range(0,1)) = 0.4
    }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Cull Off
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows alphatest:_Cutoff addshadow
        #pragma target 3.0
        sampler2D _MainTex, _BumpMap, _RoughTex, _MetalTex, _AlphaTex; fixed4 _Color;
        struct Input { float2 uv_MainTex; float facing : VFACE; };
        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float2 uv = IN.uv_MainTex;
            o.Albedo = tex2D(_MainTex, uv).rgb * _Color.rgb;
            o.Alpha = tex2D(_AlphaTex, uv).r;
            o.Smoothness = 1 - tex2D(_RoughTex, uv).r;
            o.Metallic = tex2D(_MetalTex, uv).r;
            o.Normal = UnpackNormal(tex2D(_BumpMap, uv));
            o.Normal.z *= IN.facing > 0 ? 1 : -1;
        }
        ENDCG
    }
    FallBack "Transparent/Cutout/Diffuse"
}
