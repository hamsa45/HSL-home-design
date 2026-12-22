// Real-size materials for box-built houses: the texture is laid in world metres, so it never stretches.
// Optional tiles: size + grout in metres; every tile shows a different part of the stone, like real vitrified tiles.
Shader "Indiramma/World PBR"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
        _MainTex ("Colour", 2D) = "white" {}
        [Normal] _BumpMap ("Normal", 2D) = "bump" {}
        _RoughTex ("Roughness", 2D) = "gray" {}
        _Size ("Texture size (m)", Float) = 1
        _Rot ("Turn grain 90 deg", Float) = 0
        _Bump ("Normal strength", Float) = 1
        _Smooth ("Max smoothness", Range(0,1)) = 0.8
        _RoughAmt ("Use roughness map", Range(0,1)) = 1
        _Metallic ("Metallic", Range(0,1)) = 0
        _Paint ("Paint: texture only as light/dark detail", Range(0,1)) = 0
        _Mean ("Average brightness of texture (linear)", Float) = 0.5
        _Tile ("Tile x, y, grout, offset row (m)", Vector) = (0,0,0,0)
        _Origin ("Tile origin x, y, z (m)", Vector) = (0,0,0,0)
        _Grout ("Grout colour", Color) = (0.6,0.58,0.55,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.5
        sampler2D _MainTex, _BumpMap, _RoughTex;
        fixed4 _Color, _Grout; float4 _Tile, _Origin;
        float _Size, _Rot, _Bump, _Smooth, _RoughAmt, _Metallic, _Paint, _Mean;
        struct Input { float3 worldPos; float3 worldNormal; INTERNAL_DATA };

        float2 hash2(float2 p) { return frac(sin(float2(dot(p, float2(127.1,311.7)), dot(p, float2(269.5,183.3)))) * 43758.5453); }

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float3 N = normalize(WorldNormalVector(IN, float3(0,0,1)));
            float3 T = WorldNormalVector(IN, float3(1,0,0)), B = WorldNormalVector(IN, float3(0,1,0));
            float3 a = abs(N), p = IN.worldPos - _Origin.xyz, U, V; float2 uv;
            if (a.y > a.x && a.y > a.z) { uv = p.xz; U = float3(1,0,0); V = float3(0,0,1); }
            else if (a.x > a.z)         { uv = p.zy; U = float3(0,0,1); V = float3(0,1,0); }
            else                        { uv = p.xy; U = float3(1,0,0); V = float3(0,1,0); }

            float grout = 0; float2 shift = 0; float tone = 1;
            if (_Tile.x > 0)
            {
                float2 g = uv / _Tile.xy;
                g.x += _Tile.w * fmod(abs(floor(g.y)), 2);
                float2 id = floor(g), f = (g - id) * _Tile.xy;
                float2 d = min(f, _Tile.xy - f);
                float w = max(fwidth(uv.x), fwidth(uv.y));
                float e = min(d.x, d.y);
                grout = (1 - smoothstep(_Tile.z * 0.5, _Tile.z * 0.5 + max(w, 0.0004), e)) * saturate(_Tile.z / max(w, 1e-5));
                float2 h = hash2(id + 3.7);
                shift = h * 7.0; tone = 0.97 + 0.06 * h.x;
            }
            float2 q = _Rot > 0.5 ? uv.yx : uv;
            float2 dx = ddx(q) / _Size, dy = ddy(q) / _Size;
            q = q / _Size + shift;
            fixed4 c = tex2Dgrad(_MainTex, q, dx, dy);
            float lum = dot(c.rgb, float3(0.3,0.59,0.11)) / max(_Mean, 0.01);
            float3 col = lerp(c.rgb, lerp(1, lum, 0.6).xxx, _Paint) * _Color.rgb * tone;
            float rough = lerp(0, tex2Dgrad(_RoughTex, q, dx, dy).r, _RoughAmt);
            float3 n = UnpackNormal(tex2Dgrad(_BumpMap, q, dx, dy));
            n.xy *= _Bump * (1 - grout);
            float3 u2 = _Rot > 0.5 ? V : U, v2 = _Rot > 0.5 ? U : V;
            float3 wn = normalize(N + u2 * n.x + v2 * n.y);

            o.Albedo = lerp(col, _Grout.rgb, grout);
            o.Metallic = _Metallic;
            o.Smoothness = lerp(_Smooth * (1 - rough), 0.15, grout);
            o.Normal = normalize(float3(dot(T, wn), dot(B, wn), dot(N, wn)));
        }
        ENDCG
    }
    FallBack "Diffuse"
}
