// A photo with round corners for the bento menu. Unity's own menu drawing makes photos pale in this project (linear colours); this one keeps them true.
Shader "Hidden/House/Photo"
{
    Properties { _MainTex ("Photo", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue" = "Overlay" "RenderType" = "Transparent" } ZTest Always ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _Part, _Size, _Tint;      // part of the photo that is shown; width, height, corner radius in pixels
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert (float4 vertex : POSITION, float2 uv : TEXCOORD0) { v2f o; o.pos = UnityObjectToClipPos(vertex); o.uv = uv; return o; }
            fixed4 frag (v2f i) : SV_Target
            {
                float2 p = abs((i.uv - _Part.xy) / _Part.zw - 0.5) * _Size.xy, q = max(p - (_Size.xy * 0.5 - _Size.z), 0);
                fixed4 c = tex2D(_MainTex, i.uv); return fixed4(c.rgb, c.a * _Tint.a * saturate(_Size.z - length(q) + 0.5));
            }
            ENDCG
        }
    }
}
