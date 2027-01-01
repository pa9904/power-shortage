Shader "PowerShortage/Atmosphere"
{
    Properties { _Wing ("Wing",Float) = 1 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Wing;
            float4 _FacilityAtmosphere;
            struct Input { float4 vertex:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; float2 seed:TEXCOORD1; };
            struct Pixel { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float4 tint:COLOR; };
            float hash(float v) { return frac(sin(v*43.17)*13758.21); }

            Pixel vert(Input v)
            {
                Pixel o;
                o.uv=v.uv;
                float t=_FacilityAtmosphere.x;
                float3 pos=mul(unity_ObjectToWorld,v.vertex).xyz;
                float3 n=v.normal;
                float2 radius=0;
                float3 color=0;
                float a=0;
                float id=v.seed.x;
                float u=hash(id), w=hash(id+71.13);
                float phase=dot(pos,float3(.38,.22,.15));
                float3 toEye=_WorldSpaceCameraPos-pos;
                if (_Wing<1.5)
                {
                    // Wrap around the camera without dragging the dust with it.
                    float3 p=float3(u,w,hash(id+39.8))*16;
                    p+=float3(.13*sin(t+id),-.075*t,.08*t);
                    float3 d=frac((p-_WorldSpaceCameraPos)/16+.5)*16-8;
                    pos=_WorldSpaceCameraPos+d;
                    radius=.009+.016*u;
                    color=float3(1,.83,.55);
                    a=.62*(1-smoothstep(4,8,length(d)))*(.6+.4*sin(1.7*t+id));
                }
                else if (dot(n,toEye)>0 && dot(toEye,toEye)<900)
                {
                    if (_Wing<2.5)
                    {
                        radius=float2(.97,.48);
                        color=float3(1,.39,.055);
                        a=.055+_FacilityAtmosphere.y*(.12+.25*pow(saturate(.5+.5*cos(4*t)),4));
                    }
                    else if (_Wing<3.5)
                    {
                        float age=frac(t*.29+v.seed.y+phase);
                        pos+=n*(.12+age*2.8);
                        pos+=float3(n.z,0,-n.x)*age*(u-.5+sin(t*.63+phase)*.52);
                        pos.y+=.11*sin(t+id)-.32*age;
                        radius=float2(.68+age*1.62,.21+age*.52);
                        color=float3(.52,.82,1);
                        a=.22*sin(age*3.14159);
                    }
                    else
                    {
                        float age=frac(t*.26+phase+v.seed.y*.027)*6;
                        float life=saturate(age);
                        pos+=n*life*(.37+u*.58)+float3(n.z,0,-n.x)*life*(w-.5)*1.7;
                        pos.y+=life*(.42+u)-2.26*life*life;
                        radius=float2(.026,.056+.09*life);
                        color=lerp(float3(1,.91,.63),float3(1,.26,.06),life);
                        a=(1-life*life)*(1-_FacilityAtmosphere.z);
                    }
                }
                float dist=distance(_WorldSpaceCameraPos,pos);
                a*=smoothstep(.65,2,dist)*(1-smoothstep(16,28,dist));
                float3 view=mul(UNITY_MATRIX_V,float4(pos,1)).xyz;
                view.xy+=v.uv*radius;
                o.pos=a>.001 ? mul(UNITY_MATRIX_P,float4(view,1)) : float4(-2,-2,0,1);
                o.tint=float4(color,a);
                return o;
            }

            fixed4 frag(Pixel i):SV_Target
            {
                float f=saturate(1-dot(i.uv,i.uv));
                float alpha=f*f;
                if (_Wing>2.5 && _Wing<3.5)
                {
                    float2 q=i.uv*5;
                    alpha*=.78+.22*sin(q.x+_FacilityAtmosphere.x*1.4+sin(q.y+q.x));
                }
                return float4(i.tint.rgb,i.tint.a*alpha);
            }
            ENDCG
        }
    }
}
