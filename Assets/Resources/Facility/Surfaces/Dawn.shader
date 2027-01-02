Shader "PowerShortage/Dawn"
{
    Properties { _Supply ("City power", Range(0,1)) = 0 }
    SubShader
    {
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Supply;
            float hash(float n) { return frac(sin(n*17.72+5.23)*639.573); }

            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 p=(i.uv-.5)*float2(3,1);
                float3 sky=lerp(float3(1,.54,.24),float3(.08,.28,.52),smoothstep(.025,.34,p.y));
                float d=length(p-float2(.066,.17));
                sky+=float3(1,.71,.36)*(.34*exp(-d*13)+1-smoothstep(.026,.027,d));
                float haze=sin(p.y*186+sin(p.x*17))*.5+.5;
                sky+=.045*haze*haze;
                for(int j=0;j<3;j++)
                {
                    float x=p.x*(66-16*j)+47*j;
                    float seed=floor(x);
                    float top=.008+.072*hash(seed)*(1-.28*j);
                    float offset=abs(frac(x)-.5);
                    float3 steel=lerp(float3(.38,.29,.31),float3(.045,.088,.134),j*.5);
                    if(p.y<top+.017 && offset<.021) sky=steel;
                    if(p.y<top+.006 && offset<.17) sky=steel;
                    if(p.y<top && offset<.48)
                    {
                        float2 window=float2(x*6,p.y*340);
                        float occupied=hash(floor(window.x)+floor(window.y)*19);
                        float power=smoothstep(occupied*.1+abs(p.x)*1.48,.18+occupied*.1+abs(p.x)*1.48,_Supply);
                        float lit=step(.64,occupied)*step(.33,frac(window.x))*step(.42,frac(window.y));
                        sky=steel+lit*power*float3(1,.64,.23)*(.48+.23*j);
                    }
                }
                return float4(sky,1);
            }
            ENDCG
        }
    }
}
