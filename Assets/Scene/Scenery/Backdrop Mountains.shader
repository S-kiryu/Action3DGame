Shader "SouksLike/Backdrop Mountains"
{
    Properties
    {
        _HazeTint ("Distance Tint", Color) = (0.66, 0.75, 0.81, 1)
        _HazeStart ("Haze Start", Float) = 75
        _HazeEnd ("Haze End", Float) = 360
        _HazeAmount ("Maximum Haze", Range(0, 1)) = 0.78
    }

    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            Cull Back
            ZWrite On

            CGPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "UnityCG.cginc"

            fixed4 _HazeTint;
            float _HazeStart;
            float _HazeEnd;
            float _HazeAmount;

            struct Input
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
            };

            struct Interpolator
            {
                float4 screen : SV_POSITION;
                float3 world : TEXCOORD0;
                fixed4 color : COLOR;
            };

            Interpolator Vertex(Input input)
            {
                Interpolator output;
                output.screen = UnityObjectToClipPos(input.vertex);
                output.world = mul(unity_ObjectToWorld, input.vertex).xyz;
                output.color = input.color;
                return output;
            }

            fixed4 Fragment(Interpolator input) : SV_Target
            {
                float distanceToViewer = distance(input.world, _WorldSpaceCameraPos);
                float haze = smoothstep(_HazeStart, _HazeEnd, distanceToViewer) * _HazeAmount;
                return fixed4(lerp(input.color.rgb, _HazeTint.rgb, haze), 1);
            }
            ENDCG
        }
    }
}
