Shader "PowerShortage/Equipment"
{
    Properties { _MainTex("Base", 2D)="white" {} }
    SubShader
    {
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Pixel {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float3 world : TEXCOORD2;
            };
            sampler2D _MainTex;
            Pixel vert(appdata_base v)
            {
                Pixel o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.normal=UnityObjectToWorldNormal(v.normal);
                o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.uv=v.texcoord.xy;
                return o;
            }
            fixed4 frag(Pixel i):SV_Target
            {
                float3 n=normalize(i.normal);
                float3 view=normalize(_WorldSpaceCameraPos-i.world);
                float3 light=normalize(float3(.32,.8,-.45));
                float3 base=tex2D(_MainTex,i.uv).rgb;
                float3 lit=base*(.62+.43*saturate(dot(n,light))+.18*n.y);
                lit+=float3(.085,.12,.15)*pow(saturate(dot(n,normalize(view+light))),24);
                return float4(lerp(lit,float3(.04,.077,.11),smoothstep(14,65,length(_WorldSpaceCameraPos-i.world))),1);
            }
            ENDCG
        }
    }
}
