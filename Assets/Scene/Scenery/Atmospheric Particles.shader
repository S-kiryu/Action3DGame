Shader "SouksLike/Atmospheric Particles"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        _Leaf ("Leaf Shape", Range(0,1)) = 0
        _SoftDepth ("Soft Intersection Distance", Range(.02,1)) = .2
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _Leaf, _SoftDepth;
            CBUFFER_END

            struct Attributes
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float depth : TEXCOORD1;
                half fog : TEXCOORD2;
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.position = TransformObjectToHClip(input.position.xyz);
                output.depth = -TransformWorldToView(TransformObjectToWorld(input.position.xyz)).z;
                output.fog = ComputeFogFactor(output.position.z);
                output.uv = input.uv * 2.0 - 1.0;
                output.color = input.color * _Tint;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half radial = saturate(1.0h - dot(input.uv, input.uv));
                half leaf = 1.0h - smoothstep(.69h, .91h, abs(input.uv.x) * 1.85h + abs(input.uv.y));
                float opaqueDepth = LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(input.position)), _ZBufferParams);
                half softness = saturate((opaqueDepth - input.depth) / _SoftDepth);
                half vein = lerp(1.0h, .8h + .2h * smoothstep(.04h, .15h, abs(input.uv.x)), _Leaf);
                half alpha = input.color.a * lerp(radial * radial, leaf, _Leaf) * softness;
                return half4(MixFog(input.color.rgb * vein, input.fog), alpha);
            }
            ENDHLSL
        }
    }
}
