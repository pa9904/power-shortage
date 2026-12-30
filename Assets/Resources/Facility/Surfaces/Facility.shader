Shader "PowerShortage/Facility"
{
    Properties
    {
        _MainTex ("Surface", 2D) = "white" {}
        [Normal] _BumpMap ("Detail normals", 2D) = "bump" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [Enum(Deck,0,Wall,1,Shutter,2,Terminal,3,Ceiling,4,Trim,5,Sign,6,Lining,7,Bus,8,Housing,9)] _Style ("Finish", Float) = 0
    }

    SubShader
    {
        // These UVs rely on the unit cube and its individual transform.
        Tags { "RenderType"="Opaque" "DisableBatching"="True" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex, _BumpMap;
            float _Style;
            float3 _Color;

            struct Pixel
            {
                float4 pos : SV_POSITION;
                float2 plane : TEXCOORD0;
                float2 size : TEXCOORD1;
                float3 normal : TEXCOORD2;
                float3 world : TEXCOORD3;
            };

            Pixel vert(appdata_base v)
            {
                Pixel o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.normal = UnityObjectToWorldNormal(v.normal);
                float3 scale = float3(length(unity_ObjectToWorld._m00_m10_m20),
                                      length(unity_ObjectToWorld._m01_m11_m21),
                                      length(unity_ObjectToWorld._m02_m12_m22));
                float3 axis = abs(v.normal);
                float3 p = v.vertex.xyz * scale;
                // Project along the face axis in metres so long walls never stretch the image.
                o.plane = axis.y > .5 ? p.xz : axis.x > .5 ? p.zy : p.xy;
                o.size = axis.y > .5 ? scale.xz : axis.x > .5 ? scale.zy : scale.xy;
                return o;
            }

            float seam(float p, float period, float width)
            {
                float dist = abs(frac(p / period + .5) - .5) * period;
                float aa = max(.001, fwidth(p));
                return (1 - smoothstep(width, width + aa, dist)) * saturate(width * 3 / aa);
            }

            float3 roof(float2 p)
            {
                float2 d = abs(frac(p / float2(8, 6) + .5) - .5) * float2(8, 6);
                float3 col = float3(.065, .101, .135) * (.85 + .15 * cos(p.x * 10));
                if (d.y < .16 || d.x < .11) col *= .4;
                float2 light = abs(float2(d.x - 1.95, d.y - 1.5));
                col += float3(.04,.1,.14) * exp(-light.x * 1.7 - light.y * .6);
                if (light.x < .19 && light.y < 1.15) col *= .24;
                if (light.x < .082 && light.y < 1) col = float3(.52,.73,.81);
                return col;
            }

            float3 surface(Pixel i)
            {
                float3 n = i.normal;
                float2 p = i.plane;
                float2 border = i.size * .5 - abs(p);
                float edge = min(border.x, border.y);
                float diffuse = .78 + .22 * dot(n, normalize(float3(-.45,.9,-.65)));
                if (_Style > 8.5)
                {
                    float grain = tex2D(_MainTex,p/1.5).g;
                    float3 metal = _Color * (.55 + grain * .34);
                    if (border.x < .016 || border.y < .03) metal *= .42;
                    else if (border.x < .026) metal *= 1.55;
                    else if (border.y < .1) metal *= .65;
                    else if (border.y < .13) metal = float3(.92,.49,.14);
                    else metal *= 1 - .58 * seam(p.y,1.2,.009);
                    return metal * diffuse;
                }
                if (_Style > 7.5)
                {
                    // The middle station feeds the shaft from the opposite bank.
                    float direction = (i.world.y > 2 && i.world.y < 7) ? -1 : 1;
                    float along = i.world.x * direction;
                    float chevron = abs(frac(along + abs(p.y) - .85 * _Time.y) - .5);
                    float aa = max(.004, fwidth(along));
                    float pulse = 1 - smoothstep(.09, .09 + aa, chevron);
                    if (edge < .035) return _Color;
                    return lerp(float3(.18,.08,.025),float3(1,.85,.34),pulse);
                }
                if (_Style > 6.5)
                {
                    float2 uv = p / 4.5;
                    float3 slab = tex2D(_MainTex,uv).rgb;
                    float relief = dot(UnpackNormal(tex2D(_BumpMap,uv)).xy, float2(.48,.78));
                    float3 base = _Color * (slab.g + .17 * relief);
                    float rib = abs(frac(p.x / 6 + .5) - .5) * 6;
                    float h = i.world.y;
                    float band = abs(frac((h - 1.05) / 4.8 + .5) - .5) * 4.8;
                    float3 steel = float3(.065,.105,.14);
                    float3 copper = float3(.99,.48,.15);
                    if (edge < .06) return steel;
                    if (rib < .3)
                    {
                        if (rib < .065 && band < 1.15) return float3(.69,.89,1);
                        return steel * (rib < .2 ? 1.45 : .68);
                    }
                    if (band < .18) return band < .055 ? copper : steel;
                    if (i.size.y*.5 - p.y < .65) return steel;
                    base *= 1 - .52 * seam(p.x,3,.014);
                    return base * diffuse * (.74 + .26*saturate(h+1));
                }
                if (_Style > 5.5)
                {
                    if (edge < .018) return float3(.06,.11,.15);
                    if (border.x < .055) return float3(.32,.72,.8);
                    return _Color * (.96 + p.y * .26);
                }
                if (_Style > 4.5) return _Color * (diffuse + .12);
                if (_Style > 3.5) return roof(i.world.xz);
                if (_Style > 2.5)
                {
                    float3 tint = _Color * 1.18;
                    float3 shell = float3(.08,.13,.17) * diffuse;
                    if (edge < .018) return shell * 1.8;
                    if (edge < .04) return shell;
                    if (edge < .055) return tint;
                    if (edge < .083) return shell;
                    float2 d = abs(p);
                    if (_Color.b > _Color.g)
                    {
                        float frame = max(d.x, d.y);
                        if (frame < .068) return frame > .04 ? tint + .35 : shell;
                    }
                    else if (_Color.g > _Color.r)
                    {
                        if (abs(length(p) - .066) < .012 && (p.y < 0 || d.x > .027)) return tint + .38;
                        if (d.x < .012 && p.y > .002 && p.y < .084) return tint + .38;
                    }
                    else if (abs(d.x + d.y - .08) < .016) return tint + .34;
                    return tint * (.76 + .15 * n.y + p.y);
                }

                float2 uv = p / (_Style == 1 ? 4.5 : 1.65);
                float3 albedo = tex2D(_MainTex, uv).rgb;
                float3 bump = UnpackNormal(tex2D(_BumpMap, uv));
                float relief = dot(bump.xy, float2(.64,.85));
                float value = dot(albedo, float3(.3,.58,.12));
                float3 dark = float3(.075,.122,.158);
                float3 caution = float3(.94,.63,.17);
                if (_Style < .5)
                {
                    float3 metal = _Color * (.215 + .55 * value + .19 * relief);
                    float2 tile = p + .5 * i.size;
                    float joint = max(seam(tile.x, 2.4, .009), seam(tile.y, 2.4, .009));
                    metal *= 1 - .54 * joint;
                    if (edge < .035 || n.y < .6) metal *= .57;
                    else if (edge > .08 && edge < .127) metal = lerp(metal, float3(.65,.76,.78), .62);
                    return metal * diffuse;
                }
                if (_Style < 1.5)
                {
                    float h = p.y + i.size.y * .5;
                    float3 paint = i.world.z < 148 ? caution :
                        i.world.z < 710 ? float3(.31,.79,.68) : float3(.27,.64,.96);
                    float3 wall = _Color * (value + .28 * relief);
                    if (h < 1.15) wall *= .57;
                    if ((h > 1.04 && h < 1.15) || (h > .97 && h < 1)) wall = paint * (.54 + value);
                    if (h < .17 || edge < .045 || border.y < .12) wall = dark;
                    wall *= 1 - .41 * seam(p.x + i.size.x * .5, 3, .012);
                    float top = i.size.y - h;
                    if (top > .17 && top < .42 && i.size.y > 3.6)
                    {
                        wall = dark * 1.3;
                        if (abs(top - .29) < .035 && abs(frac(p.x / 4 + .5) - .5) < .27 && border.x > .2)
                            return float3(.73,.92,1);
                    }
                    return wall * diffuse * (.85 + .15 * saturate(h));
                }
                // Ribbed shutter with markings distinct from the amber latch.
                float3 paint = _Color * (.7 + value + .15 * relief - .41 * seam(p.y, .23, .012));
                if (edge < .065 || abs(p.x) < .02) return dark;
                if (border.y < .21) return frac((p.x + p.y) * 2.4) < .5 ? caution : dark;
                return paint * diffuse;
            }

            fixed4 frag(Pixel i) : SV_Target
            {
                float distanceFade = smoothstep(14, 65, length(_WorldSpaceCameraPos.xyz - i.world));
                return float4(lerp(surface(i), float3(.04,.077,.11), distanceFade), 1);
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
