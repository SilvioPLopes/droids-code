Shader "DroidsCode/Tutorial/FundoTranslucido"
{
    Properties { _MainTex ("Cartao", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;

            fixed4 frag(v2f_img input) : SV_Target
            {
                fixed4 cor = tex2D(_MainTex, input.uv);
                // O fundo é azul-marinho. Letras escuras dentro das teclas são pretas.
                half azul = cor.b - cor.r;
                half fundo = smoothstep(0.001, 0.006, azul)
                    * (1.0 - smoothstep(0.10, 0.45, max(cor.r, cor.g)));
                cor.a *= lerp(1.0, 0.55, fundo);
                return cor;
            }
            ENDCG
        }
    }
}
