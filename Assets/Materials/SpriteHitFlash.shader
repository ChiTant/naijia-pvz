Shader "PVZ/Sprite Hit Flash"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        [MaterialToggle] PixelSnap ("Pixel Snap", Float) = 0
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1, 1, 1, 1)
        [HideInInspector] _Flip ("Flip", Vector) = (1, 1, 1, 1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
        [PerRendererData] _HitFlash ("Hit Flash", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment HitFlashFrag
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ PIXELSNAP_ON
            #pragma multi_compile_local _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"

            half _HitFlash; // 当前精灵的叠加亮度比例。

            // 对当前动画帧加亮，再按精灵透明度输出预乘颜色。
            fixed4 HitFlashFrag(v2f input) : SV_Target
            {
                fixed4 spriteColor = SampleSpriteTexture(input.texcoord) * input.color; // 当前帧像素与渲染器颜色。
                if (_HitFlash > 0)
                {
                    // 在显示色彩空间中做加色，使线性项目中的闪光接近原版。
                    #if defined(UNITY_COLORSPACE_GAMMA)
                        spriteColor.rgb = saturate(spriteColor.rgb * (1 + _HitFlash));
                    #else
                        half3 displayColor = LinearToGammaSpace(spriteColor.rgb); // 当前像素的显示色。
                        spriteColor.rgb = GammaToLinearSpace(saturate(displayColor * (1 + _HitFlash)));
                    #endif
                }

                spriteColor.rgb *= spriteColor.a;
                return spriteColor;
            }
            ENDCG
        }
    }
}
