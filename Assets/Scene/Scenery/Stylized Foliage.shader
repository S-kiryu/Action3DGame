Shader "SouksLike/Stylized Foliage"
{
    Properties
    {
        [MainTexture] _MainTex ("Albedo", 2D) = "white" {}
        _OpacityTex ("Opacity Mask", 2D) = "white" {}
        [MainColor] _Color ("Tint", Color) = (1,1,1,1)
        _RootTint ("Root Tint", Color) = (1,1,1,1)
        _GradientHeight ("Root to Tip Height", Float) = 1
        _GradientStart ("Root Tint Start", Float) = 0
        _UseAlbedoAlpha ("Use Texture Alpha", Range(0,1)) = 1
        _Cutoff ("Alpha Cutoff", Range(0,1)) = .33
        _UpLight ("Up-facing Light Blend", Range(0,1)) = .22
        _ShadowFill ("Minimum Diffuse Light", Range(0,1)) = .08
        _Variation ("Plant Color Variation", Range(0,.3)) = 0
        _Wind ("Wind Displacement", Range(0,.6)) = 0
        _WindHeight ("Wind Reaches Full Strength At", Float) = 1
        _Cloth ("Cloth with Anchored Top Edge", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Cull [_Cull]
        ZWrite On

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST, _OpacityTex_ST;
            half4 _Color, _RootTint;
            half _UseAlbedoAlpha, _Cutoff, _UpLight, _ShadowFill, _Variation, _Cloth;
            float _GradientHeight, _GradientStart, _Wind, _WindHeight;
        CBUFFER_END

        TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
        TEXTURE2D(_OpacityTex); SAMPLER(sampler_OpacityTex);
        float3 _LightDirection;

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            float2 clothWeight : TEXCOORD1;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            half3 normalWS : TEXCOORD1;
            float2 uv : TEXCOORD2;
            half2 heightVariation : TEXCOORD3;
            half fog : TEXCOORD4;
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
        };

        float3 Bend(float3 positionWS, float3 root, float clothWeight)
        {
            float height = saturate((positionWS.y - root.y) / max(.05, _WindHeight));
            float weight = lerp(height * height, clothWeight, _Cloth);
            float phase = dot(root.xz, float2(.38, .56)) + _Time.y * 1.65;
            float gust = .66 * sin(phase) + .24 * sin(phase * 1.66 + positionWS.y * .7);
            float3 sway = float3(gust, .12 * sin(phase * 1.9), .44 * sin(phase + .7));
            return positionWS + sway * weight * _Wind;
        }

        Varyings BuildVertex(Attributes input, bool shadow)
        {
            Varyings output = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input, output);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
            float3 root = TransformObjectToWorld(float3(0, 0, 0));
            float3 world = TransformObjectToWorld(input.positionOS.xyz);
            output.normalWS = TransformObjectToWorldNormal(input.normalOS);
            output.positionWS = Bend(world, root, input.clothWeight.x);
            float3 clipWorld = shadow ? ApplyShadowBias(output.positionWS, output.normalWS, _LightDirection) : output.positionWS;
            output.positionCS = TransformWorldToHClip(clipWorld);
            if (shadow)
            {
                #if UNITY_REVERSED_Z
                    output.positionCS.z = min(output.positionCS.z, UNITY_NEAR_CLIP_VALUE * output.positionCS.w);
                #else
                    output.positionCS.z = max(output.positionCS.z, UNITY_NEAR_CLIP_VALUE * output.positionCS.w);
                #endif
            }
            output.uv = input.uv;
            output.heightVariation = half2(saturate((world.y - root.y - _GradientStart) / max(.01, _GradientHeight)),
                frac(sin(dot(root.xz, float2(17.13, 39.67))) * 15731.743));
            output.fog = ComputeFogFactor(output.positionCS.z);
            return output;
        }

        Varyings Vertex(Attributes input) { return BuildVertex(input, false); }
        Varyings ShadowVertex(Attributes input) { return BuildVertex(input, true); }

        half4 ReadAlbedo(float2 uv)
        {
            half4 base = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, TRANSFORM_TEX(uv, _MainTex));
            half mask = SAMPLE_TEXTURE2D(_OpacityTex, sampler_OpacityTex, TRANSFORM_TEX(uv, _OpacityTex)).r;
            clip(lerp(1.0h, base.a, _UseAlbedoAlpha) * mask - _Cutoff);
            return base;
        }

        half4 DepthFragment(Varyings input) : SV_Target
        {
            ReadAlbedo(input.uv);
            return 0;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _ADDITIONAL_LIGHTS

            half4 Fragment(Varyings input, FRONT_FACE_TYPE facing : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half3 normal = normalize(lerp(input.normalWS * IS_FRONT_VFACE(facing, 1.0, -1.0), half3(0, 1, 0), _UpLight));
                half3 albedo = ReadAlbedo(input.uv).rgb * lerp(_RootTint.rgb, _Color.rgb, input.heightVariation.x);
                albedo *= lerp(1.0h - _Variation, 1.0h + _Variation, input.heightVariation.y);
                Light sun = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                AmbientOcclusionFactor ao = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(input.positionCS));
                half3 ambient = max(SampleSH(normal), _ShadowFill * half3(.81, .92, 1.0));
                half3 direct = sun.color * saturate(dot(normal, sun.direction) * .8h + .2h) * sun.shadowAttenuation;
                #if defined(_ADDITIONAL_LIGHTS)
                    uint lights = GetAdditionalLightsCount();
                    for (uint i = 0; i < lights; ++i)
                    {
                        Light local = GetAdditionalLight(i, input.positionWS);
                        direct += local.color * saturate(dot(normal, local.direction)) * local.distanceAttenuation;
                    }
                #endif
                half3 color = albedo * (ambient * ao.indirectAmbientOcclusion + direct * ao.directAmbientOcclusion);
                return half4(MixFog(color, input.fog), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ShadowVertex
            #pragma fragment DepthFragment
            #pragma multi_compile_instancing
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vertex
            #pragma fragment DepthFragment
            #pragma multi_compile_instancing
            ENDHLSL
        }
    }
}
