// 给选卡面板、空槽和按钮统一调整暖棕色调，保留 Sprite 的透明度与 UI 按钮的颜色状态。
Shader "PVZ/UI/Seed Chooser Palette"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _ToneScale ("Tone Scale (RGB)", Vector) = (0.68, 0.79, 0.78, 0)
        _ToneLift ("Tone Lift (RGB)", Vector) = (0.48, 0.28, 0.139, 0)
        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        [HideInInspector] [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "CanUseSpriteAtlas" = "True" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex PaletteVertex
            #pragma fragment PaletteFragment
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            sampler2D _MainTex; // 当前 Image 的 Sprite 纹理。
            half4 _ToneScale; // 显示色空间的各通道对比度。
            half4 _ToneLift; // 显示色空间的各通道亮度增量。
            float4 _ClipRect; // UI 裁切区域，使用与输入顶点相同的坐标空间。

            struct PaletteInput
            {
                float4 position : POSITION; // UI 网格的顶点位置。
                float2 uv : TEXCOORD0; // 图集内的纹理坐标。
                half4 tint : COLOR; // Image 颜色与按钮当前状态的颜色。
            };

            struct PaletteVaryings
            {
                float4 position : SV_POSITION; // 裁切空间中的顶点位置。
                float2 uv : TEXCOORD0; // 传给片元的纹理坐标。
                half4 tint : COLOR; // 传给片元的界面颜色。
                float2 uiPosition : TEXCOORD1; // 用于 RectMask2D 裁切的顶点位置。
            };

            // 变换 UI 顶点，传递纹理坐标、颜色和裁切位置。
            PaletteVaryings PaletteVertex(PaletteInput input)
            {
                PaletteVaryings output;
                output.position = UnityObjectToClipPos(input.position);
                output.uv = input.uv;
                output.tint = input.tint;
                output.uiPosition = input.position.xy;
                return output;
            }

            // 在显示色空间调整 RGB，再乘界面颜色并按纹理透明度输出。
            half4 PaletteFragment(PaletteVaryings input) : SV_Target
            {
                half4 pixel = tex2D(_MainTex, input.uv);
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    pixel.rgb = LinearToGammaSpace(pixel.rgb);
                #endif
                pixel.rgb = saturate(pixel.rgb * _ToneScale.rgb + _ToneLift.rgb);
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    pixel.rgb = GammaToLinearSpace(pixel.rgb);
                #endif
                pixel *= input.tint;
                #ifdef UNITY_UI_CLIP_RECT
                    pixel.a *= UnityGet2DClipping(input.uiPosition, _ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                    clip(pixel.a - 0.001h);
                #endif
                pixel.rgb *= pixel.a;
                return pixel;
            }
            ENDCG
        }
    }
}
