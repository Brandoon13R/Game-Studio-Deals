Shader "Custom/StylizedOfficeLit"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        _Color("Color", Color) = (1, 1, 1, 1)
        [HDR] _EmissionColor("Emission Color", Color) = (0, 0, 0, 1)
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _Color;
                float4 _EmissionColor;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Safe normal normalization (never NaN even on degenerate triangles)
                float3 n = input.normalWS;
                float lenSq = dot(n, n);
                n = (lenSq > 1e-6f) ? (n * rsqrt(lenSq)) : float3(0.0f, 1.0f, 0.0f);

                // 1. Isometric Key Directional Light (Warm sunlight from top-front-left)
                const float3 keyDir = normalize(float3(-0.42f, 0.78f, -0.46f));
                float ndotlKey = saturate(dot(n, keyDir));

                // 2. Soft Isometric Rim/Fill Light
                const float3 fillDir = normalize(float3(0.55f, 0.48f, -0.68f));
                float ndotlFill = saturate(dot(n, fillDir));

                // 3. Hemispheric Sky-Ground Ambient Gradient
                float hemi = saturate(n.y * 0.5f + 0.5f);
                float3 ambient = lerp(float3(0.24f, 0.27f, 0.34f), float3(0.46f, 0.49f, 0.55f), hemi);

                float3 directLight = (ndotlKey * float3(0.76f, 0.74f, 0.70f))
                                   + (ndotlFill * float3(0.20f, 0.23f, 0.28f));

                // 4. Subtle Analytical Ambient Glow from Dual Monitor Screens (Cyan-Blue)
                float3 monitorGlowPos = float3(-0.32f, 0.85f, -0.05f);
                float3 toMonitor = monitorGlowPos - input.positionWS;
                float distMonSq = dot(toMonitor, toMonitor) + 0.35f;
                float3 monDir = toMonitor * rsqrt(distMonSq);
                float monAtten = saturate(1.0f / (1.0f + distMonSq * 0.85f));
                float monFacing = saturate(dot(n, monDir) * 0.65f + 0.35f);
                float3 monitorGlow = float3(0.10f, 0.45f, 0.72f) * (monAtten * monFacing * 0.65f);

                // 5. Subtle Analytical Ambient Glow from Server Rack LEDs (Emerald-Cyan)
                float3 rackGlowPos = float3(1.45f, 0.95f, 1.45f);
                float3 toRack = rackGlowPos - input.positionWS;
                float distRackSq = dot(toRack, toRack) + 0.35f;
                float3 rackDir = toRack * rsqrt(distRackSq);
                float rackAtten = saturate(1.0f / (1.0f + distRackSq * 0.75f));
                float rackFacing = saturate(dot(n, rackDir) * 0.65f + 0.35f);
                float3 rackGlow = float3(0.08f, 0.58f, 0.52f) * (rackAtten * rackFacing * 0.75f);

                float3 litColor = _BaseColor.rgb * saturate(ambient + directLight)
                                + (_BaseColor.rgb * (monitorGlow + rackGlow))
                                + (monitorGlow * 0.14f)
                                + (rackGlow * 0.16f)
                                + clamp(_EmissionColor.rgb, 0.0f, 4.0f);

                return half4(saturate(litColor), 1.0h);
            }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
