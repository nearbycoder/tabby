Shader "Night Shift/Ink" {
    Properties {
        _MainTex ("Pixel atlas", 2D) = "white" {}
        _Rich ("Illustrated atlas", 2D) = "white" {}
        _Sky ("Backdrop", 2D) = "black" {}
        _Title ("Title", 2D) = "white" {}
        _Views ("District views", 2D) = "black" {}
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Rich, _Sky, _Title, _Views;
            struct Data {
                float4 pos : SV_POSITION;
                float4 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };
            Data vert(float4 vertex : POSITION, float4 uv : TEXCOORD0, fixed4 tint : COLOR) {
                Data o;
                o.pos = UnityObjectToClipPos(vertex);
                o.uv = uv;
                o.color = tint;
                return o;
            }
            fixed4 frag(Data i) : SV_Target {
                fixed4 col;
                if (i.uv.z < .5) col=tex2D(_MainTex,i.uv.xy);
                else if (i.uv.z < 1.5) col=tex2D(_Rich,i.uv.xy);
                else if (i.uv.z < 2.5) col=tex2D(_Sky,i.uv.xy);
                else if (i.uv.z < 3.5) col=tex2D(_Title,i.uv.xy);
                else col=tex2D(_Views,i.uv.xy);
                col.rgb=lerp(col.rgb,1,i.uv.w);
                return col*i.color;
            }
            ENDCG
        }
    }
}
