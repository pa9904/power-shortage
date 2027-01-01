// x: gameplay clock, y: freight machinery, z: generator supply, w: current wing.
float4 _FacilityAtmosphere;

// The main feed reaches successive bays as the surface cabin is called.
float restored(float x)
{
    return smoothstep(0,.23,_FacilityAtmosphere.z-.77*saturate((8.4-x)/16.8));
}

float3 serviceLight(float3 lamp, float2 pos)
{
    if (pos.y<148)
    {
        float seed=dot(floor(pos/float2(4,3)),float2(1.37,4.1));
        float dip=saturate(1-abs(frac(_FacilityAtmosphere.x*.14+seed)-.5)*14);
        return lamp*(1-.36*dip*dip);
    }
    if (pos.y>=1400) return lerp(lamp,float3(.94,1,1),restored(pos.x));
    return lamp;
}

// World-space fixtures match the hand-built wings. Never tint puzzle indicators.
float3 workLamp(float z)
{
    if (z < 148) return float3(1,.78,.50);
    if (z < 710) return float3(.42,1,.84);
    if (z < 1400) return float3(.42,.77,1);
    return float3(1,.57,.31);
}

float3 conduit(float x, float y, float3 tint, float3 backing)
{
    float u = abs(frac(x/3+.5)-.5)*3;
    if (u < .09) return float3(.10,.15,.19) * (u < .056 ? 1.7 : .65);
    float radius = .09;
    float dy = y < .15 ? y : y-.24;
    if (abs(dy) > radius) return backing * (.44+.46*smoothstep(radius,radius+.09,abs(dy)));
    float t = dy/radius;
    float3 pipe = y < .15 ? tint : float3(.46,.54,.58);
    if (u < .145) pipe = float3(.27,.32,.35);
    float shine = 1 - smoothstep(.03,.25,abs(t-.44));
    return pipe * (.22+.6*sqrt(saturate(1-t*t))+.15*t) + .32*shine;
}

// Local service bays on tall uninterrupted faces only.
float3 wallFixtures(float3 concrete, float2 p, float2 size, float3 lamp, float3 paint, float3 world)
{
    float z=world.z;
    float h = p.y + size.y*.5;
    float top = size.y-h;
    float x = abs(frac(p.x/4+.5)-.5)*4;
    float3 steel = float3(.09,.13,.16);
    float rim = size.x*.5-abs(p.x);
    if (rim < .06 || h < .12 || top < .1) return steel*.6;
    float t=_FacilityAtmosphere.x;
    float bay=abs(frac(p.x/8+.5)-.5)*8;
    if (z<148 && rim>.24 && size.x>2.4)
    {
        float2 q=float2(frac(p.x/8+.5)*8-4,top-min(2.04,size.y-2.04));
        float r=length(q);
        if (r<.66)
        {
            if (r>.55) return steel*(r<.58 || r>.63 ? 2.25 : .75);
            if (r<.115) return steel*1.95;
            float blades=sin(atan2(q.y,q.x)*6-5*t+3*r);
            float3 fan=steel*(.25+1.63*smoothstep(-.2,.1,blades));
            return lerp(fan,steel*.77,seam(q.y,.116,.009));
        }
    }
    if (z>=148 && z<710 && size.x>2.4 && rim>.24)
    {
        float dy=abs(top-1.34);
        if (bay<.51 && dy<.19)
        {
            if (bay>.44 || dy>.116) return steel*.6;
            float shine=saturate(1-abs(frac(p.x/8+.5)*8-4-.43*sin(4*t))*3.4);
            return float3(1,.45,.045)*(.47+_FacilityAtmosphere.y*(.31+shine))*(1-.48*seam(p.x,.115,.01));
        }
        if (top>1.54 && top<1.65 && bay<1.48)
        {
            float arrow=step(.5,frac((bay-abs(top-1.595)*1.25)*3.7));
            return lerp(steel,float3(.9,.45,.08),arrow*(.48+.42*_FacilityAtmosphere.y));
        }
    }
    if (top < .48)
    {
        if (abs(top-.29)<.056 && x<1.06 && rim>.24) return .38+.91*lamp;
        return steel * (abs(top-.29)<.10 ? .55 : 1.5);
    }
    float drop = top-.47;
    float width = .85 + drop*.27;
    float flood = exp2(-.54*drop - 2*x*x/(width*width));
    if (x > 1.83)
    {
        float3 rib = steel * (x>1.94 ? 1.7 : .7);
        if (x > 1.92 && x < 1.94) rib += .19;
        if (abs(h-1.07)<.145) rib = paint*.6;
        if (abs(h-.42)<.18 || top<.88) rib *= .57;
        return rib + lamp*flood*.2;
    }
    if (top > .5 && top < 1.09 && size.y>4)
        return conduit(p.x,p.y-size.y*.5+.91,paint,steel);
    float vent=(z>=710 && z<1400) ? clamp(4.57-world.y+h,.57,size.y-1.75) : .57;
    if (abs(h-vent)<.25 && x<.66 && rim>.3)
    {
        float edge = min(.66-x,.25-abs(h-vent));
        if (edge<.045) return steel*1.4;
        return steel*(.42+1.05*seam(h,.073,.012)) + (z>=710 && z<1400 ? float3(.06,.14,.2) : 0);
    }
    float3 wall = concrete * (.67+.23*lamp);
    if (z>=710 && z<1400)
    {
        float frost=saturate(1.15+vent-.57-h+concrete.r*.6);
        wall+=float3(.115,.185,.24)*frost;
    }
    wall *= .52+.48*smoothstep(0,.65,h);
    return wall + lamp * flood * (.16+concrete*.78);
}

float3 deckLighting(float3 metal, float3 pos, float3 lamp, float2 tile, float edge)
{
    // Paired downlights, same 8 x 6 m grid as roof().
    float2 q = abs(frac(pos.xz/float2(8,6)+.5)-.5)*float2(8,6);
    float2 delta = (q-float2(1.95,1.5))*float2(.7,.5);
    float glow = exp2(-dot(delta,delta)*1.42);
    float3 V = normalize(_WorldSpaceCameraPos.xyz-pos);
    float grazing = saturate(1-V.y);
    float streak = exp2(-delta.x*delta.x*12)*glow*grazing*grazing;
    float3 lit = metal*(.60+(.24+.61*glow)*lamp)+lamp*(.035*glow+.15*streak);
    float2 bolt = abs(frac(tile/2.4+.5)-.5)*2.4-.105;
    float d = length(bolt);
    if (d<.04) lit *= d<.022 ? 1.28 : .37;
    if (edge>.16 && edge<.31)
    {
        float slots = seam(tile.x+tile.y,.126,.024);
        lit *= .6-.44*slots;
    }
    if (pos.z>=710 && pos.z<1400)
    {
        float drift=sin(pos.z*1.42+sin(pos.x*1.36+_FacilityAtmosphere.x*.23)-_FacilityAtmosphere.x*.36);
        lit+=float3(.04,.083,.115)*(.57+.43*drift)*(.4+grazing);
    }
    return lit;
}
