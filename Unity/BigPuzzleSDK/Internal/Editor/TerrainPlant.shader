// BigPuzzleSDK: editor-only shader for the game's plants (trees, bushes, ferns) in the Terrain Patch's editor view: the plant's own
// picture with its see-through parts cut out and simple fixed lighting, so it looks the same in any render pipeline. Not used by
// anything that gets exported.
Shader "Hidden/BigPuzzleSDK/TerrainPlant" {
    Properties {
        _MainTex ("Picture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _Cutoff ("Cutoff", Range(0, 1)) = 0.3
    }
    SubShader {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" }
        Pass {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _Cutoff;

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float3 normal : TEXCOORD0; float2 uv : TEXCOORD1; };

            v2f vert (appdata v) {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i, fixed facing : VFACE) : SV_Target {
                fixed4 t = tex2D(_MainTex, i.uv);
                clip(t.a - _Cutoff);
                float3 n = normalize(i.normal) * (facing > 0 ? 1 : -1);
                float3 sun = normalize(float3(0.35, 0.8, 0.45));
                float light = 0.5 + 0.5 * saturate(dot(n, sun)) + 0.1 * saturate(n.y);
                return fixed4(t.rgb * _Color.rgb * light, 1);
            }
            ENDCG
        }
    }
}
