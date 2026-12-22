Shader "Sanctum/Frosted Glass"
{
    Properties
    {
        [PerRendererData] _MainTex ("UI Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local_fragment _ MENU_BACKGROUND
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float3 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position);
                output.uv = uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                //Blur the room behind the menu, leaving the text and buttons sharp.
                float2 uv = input.uv;
                float2 stepSize = float2(_ScreenParams.y / _ScreenParams.x, 1.0) * 0.0038;
                #if defined(MENU_BACKGROUND)
                    //Fill the main menu without stretching the room on wider screens.
                    float ratio = (_ScreenParams.x / _ScreenParams.y) / (1366.0 / 768.0);
                    float2 crop = min(float2(ratio, 1.0 / ratio), 1.0);
                    uv = (uv - 0.5) * crop + 0.5;
                    stepSize *= crop;
                #endif
                half3 room = 0;
                [unroll] for (int x = -2; x <= 2; x++)
                {
                    [unroll] for (int y = -2; y <= 2; y++)
                    {
                        half weight = (3 - abs(x)) * (3 - abs(y));
                        float2 sampleUV = saturate(uv + float2(x, y) * stepSize);
                        #if defined(MENU_BACKGROUND)
                            room += SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, sampleUV, 2).rgb * weight;
                        #else
                            room += SampleSceneColor(sampleUV) * weight;
                        #endif
                    }
                }
                float fade = saturate(1.0 - dot(uv - 0.5, uv - 0.5) * 1.8);
                half3 tint = half3(0.009, 0.012, 0.016);
                return half4((room / 81.0 * 0.15 + tint) * fade, 1);
            }
            ENDHLSL
        }
    }
}
