// 인원에 맞춘 그림(CrewArt): 밑그림 위에 겹 하나를 자리(_Rect)에 얹는다.
// 겹은 그림 도구에서 만든 것이라 선형 색공간에서 그냥 섞으면 그림자가 옅어진다 — 감마 값으로 바꿔 섞고 되돌린다.
Shader "Hidden/ApoGirl/CrewComposite"
{
    Properties
    {
        _MainTex ("Ground", 2D) = "black" {}
        _Layer ("Layer", 2D) = "black" {}
        _Rect ("Rect (0~1, y up)", Vector) = (0, 0, 1, 1)
    }

    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _Layer;
            float4 _Rect;

            float3 ToGamma(float3 c)
            {
            #ifdef UNITY_COLORSPACE_GAMMA
                return c;
            #else
                return float3(LinearToGammaSpaceExact(c.r), LinearToGammaSpaceExact(c.g), LinearToGammaSpaceExact(c.b));
            #endif
            }

            float3 FromGamma(float3 c)
            {
            #ifdef UNITY_COLORSPACE_GAMMA
                return c;
            #else
                return float3(GammaToLinearSpaceExact(c.r), GammaToLinearSpaceExact(c.g), GammaToLinearSpaceExact(c.b));
            #endif
            }

            float4 frag(v2f_img i) : SV_Target
            {
                float3 ground = tex2D(_MainTex, i.uv).rgb;
                float2 p = (i.uv - _Rect.xy) / _Rect.zw;
                float4 layer = tex2D(_Layer, saturate(p));
                float2 inside = step(0, p) * step(p, 1);
                float alpha = layer.a * inside.x * inside.y;
                return float4(FromGamma(lerp(ToGamma(ground), ToGamma(layer.rgb), alpha)), 1);
            }
            ENDHLSL
        }
    }
}
