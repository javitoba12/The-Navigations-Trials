Shader "Custom/URP/SobelPostProcessOutline"
{
    Properties
    {
        _OutlineColor ("Outline Color", Color) = (0.04, 0.05, 0.08, 1)
        _Thickness ("Thickness (px)", Range(0.5, 3.0)) = 1.0
        _DepthSensitivity ("Depth Sensitivity", Range(0.1, 25.0)) = 6.0
        _NormalSensitivity ("Normal Sensitivity", Range(0.1, 12.0)) = 2.0
        _EdgeThreshold ("Edge Threshold", Range(0.05, 1.0)) = 0.35
        _FadeStart ("Depth Fade Start", Float) = 35.0
        _FadeEnd ("Depth Fade End", Float) = 130.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }

        ZWrite Off
        Cull Off

        Pass
        {
            Name "SobelOutlinePass"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"

            float4 _OutlineColor;
            float  _Thickness;
            float  _DepthSensitivity;
            float  _NormalSensitivity;
            float  _EdgeThreshold;
            float  _FadeStart;
            float  _FadeEnd;

            float SampleEyeDepth(float2 uv)
            {
                return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
            }

            float3 SampleViewNormal(float2 uv)
            {
                return normalize(SampleSceneNormals(uv));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;
                float2 texel = _BlitTexture_TexelSize.xy * _Thickness;

                // Offsets 3x3
                float2 offsets[9] = {
                    float2(-texel.x,  texel.y), float2(0,  texel.y), float2(texel.x,  texel.y),
                    float2(-texel.x,  0.0),      float2(0,  0.0),     float2(texel.x,  0.0),
                    float2(-texel.x, -texel.y), float2(0, -texel.y), float2(texel.x, -texel.y)
                };

                // Pesos Sobel Gx y Gy
                float gx[9] = { -1, 0, 1,  -2, 0, 2,  -1, 0, 1 };
                float gy[9] = {  1, 2, 1,   0, 0, 0,  -1,-2,-1 };

                float  depthGx = 0.0, depthGy = 0.0;
                float3 normGx  = 0.0, normGy  = 0.0;

                [unroll]
                for (int i = 0; i < 9; i++)
                {
                    float2 sampleUV = uv + offsets[i];

                    float d = SampleEyeDepth(sampleUV);
                    depthGx += d * gx[i];
                    depthGy += d * gy[i];

                    float3 n = SampleViewNormal(sampleUV);
                    normGx += n * gx[i];
                    normGy += n * gy[i];
                }

                float centerDepth = SampleEyeDepth(uv);

                // Normalización por distancia para estabilizar bordes lejanos
                float depthMag = sqrt(depthGx * depthGx + depthGy * depthGy);
                float depthNorm = saturate((depthMag / max(centerDepth * 0.08, 1e-4)) * _DepthSensitivity * 0.25);

                float normalMag = sqrt(dot(normGx, normGx) + dot(normGy, normGy));
                float normalEdge = saturate(normalMag * _NormalSensitivity * 0.25);

                float edge = max(depthNorm, normalEdge);
                edge = smoothstep(_EdgeThreshold, _EdgeThreshold + 0.35, edge);

                // Atenuación con la distancia (evita ruido en el horizonte)
                float fade = 1.0 - smoothstep(_FadeStart, _FadeEnd, centerDepth);
                edge *= fade;

                half4 sceneColor = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                return lerp(sceneColor, _OutlineColor, edge * _OutlineColor.a);
            }
            ENDHLSL
        }
    }
}