Shader "Custom/UI_IconOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        
        [Header(Outline Settings)]
        _OutlineColor ("Outline Color", Color) = (0,0,0,1)
        _OutlineWidth ("Outline Width (Pixels)", Range(0, 100)) = 2.0
        _OutlineSoftness ("Outline Softness", Range(0.01, 1.0)) = 0.2

        // UI Masking 필수 프로퍼티
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _OutlineColor;
            float _OutlineWidth;
            float _OutlineSoftness;
            float4 _ClipRect;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.texcoord = v.texcoord;
                OUT.color = v.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 mainColor = tex2D(_MainTex, IN.texcoord) * IN.color;

                if (_OutlineWidth <= 0.001)
                {
                    mainColor.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                    return mainColor;
                }

                // 픽셀 단위 오프셋 계산
                float2 offset = _MainTex_TexelSize.xy * _OutlineWidth;
                float2 diagOffset = offset * 0.7071; // 대각선 거리 보정 (1 / sqrt(2))

                // 8방향 알파 샘플링
                float maxAlpha = 0.0;
                maxAlpha = max(maxAlpha, tex2D(_MainTex, IN.texcoord + float2(0, offset.y)).a);
                maxAlpha = max(maxAlpha, tex2D(_MainTex, IN.texcoord + float2(0, -offset.y)).a);
                maxAlpha = max(maxAlpha, tex2D(_MainTex, IN.texcoord + float2(offset.x, 0)).a);
                maxAlpha = max(maxAlpha, tex2D(_MainTex, IN.texcoord + float2(-offset.x, 0)).a);
                maxAlpha = max(maxAlpha, tex2D(_MainTex, IN.texcoord + float2(diagOffset.x, diagOffset.y)).a);
                maxAlpha = max(maxAlpha, tex2D(_MainTex, IN.texcoord + float2(-diagOffset.x, diagOffset.y)).a);
                maxAlpha = max(maxAlpha, tex2D(_MainTex, IN.texcoord + float2(diagOffset.x, -diagOffset.y)).a);
                maxAlpha = max(maxAlpha, tex2D(_MainTex, IN.texcoord + float2(-diagOffset.x, -diagOffset.y)).a);

                // 부드러운 외곽선 마스크 생성
                float outlineMask = smoothstep(0.1, 0.1 + _OutlineSoftness, maxAlpha);
                
                // 원본 이미지와 아웃라인 합성
                fixed4 outlineCol = fixed4(_OutlineColor.rgb, _OutlineColor.a * outlineMask * IN.color.a);
                fixed4 finalColor = lerp(outlineCol, mainColor, mainColor.a);

                // UI RectMask2D 지원
                finalColor.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                return finalColor;
            }
            ENDCG
        }
    }
}
