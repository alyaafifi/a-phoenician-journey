Shader "Hidden/PhoenicianJourney/EndingMotion"
{
    Properties
    {
        _MainTex ("Painting", 2D) = "black" {}
        _Previous ("Previous pose", 2D) = "black" {}
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex, _Previous;
            // Page, elapsed shot seconds, shot progress, continuous scene clock.
            float4 _Shot;

            float hash(float2 cell)
            {
                float3 a = frac(cell.xyx * float3(.1031,.1030,.0973));
                a += dot(a,a.yzx + 33.33);
                return frac((a.x+a.y)*a.z);
            }

            // Screen space in widths/heights, origin at the top left of the artwork.
            float2 cameraUV(float2 p, float zoom, float angle, float2 offset)
            {
                float2 q = (p-.5)*float2(1.778,1);
                float s = sin(angle), c = cos(angle);
                return float2(c*q.x-s*q.y,s*q.x+c*q.y)/float2(1.778,1)/zoom+.5+offset;
            }

            float3 paint(float2 p)
            {
                return tex2D(_MainTex, float2(p.x,1-p.y)).rgb;
            }

            // Long and short strokes on different depth planes, leaning with the painted rain.
            float rain(float2 p, float t, float density)
            {
                p.x += .29*p.y;
                float2 grid = p*float2(87,6)*density;
                grid.y -= t*(7.5+density);
                float2 id = floor(grid);
                float2 f = frac(grid);
                float r = hash(id);
                float streak = saturate(1-abs(f.x-.18-.65*r)*10);
                return streak*saturate(1-abs(f.y-.5)*4.3)*smoothstep(.45,.9,r);
            }

            float3 storm(float2 p, float page, float age, float phase, float t)
            {
                float gust = smoothstep(0,9.5,t);
                float impact = page == 65 ? exp(-5*age) : 0;
                float roll = (.016+.028*gust)*sin(2.45*t) + .009*sin(4.2*t);
                float2 drift = float2(.006*sin(t*1.5),.013*cos(t*2.45));
                drift += impact*float2(.012*sin(age*52),.019*cos(age*45));
                float2 uv = cameraUV(p,1.07+.055*gust+.048*impact,roll,drift);

                // Lift the breakers behind the rail, excluding mast, rigging and sailor.
                float x = uv.x, y = uv.y;
                float sea = smoothstep(.32,.41,y) * (1-smoothstep(.47+.19*x,.53+.19*x,y));
                sea *= (1-smoothstep(.13,.19,x)) + smoothstep(.69,.75,x);
                uv.y += sea*(.014*sin(x*27+3.8*t)+.007*sin(x*49-5*t));
                uv.x += sea*.008*sin(3.2*t+18*y);
                if (page < 65)
                {
                    float canvas = (1-smoothstep(.025,.18,y))*smoothstep(.35,.43,x)
                        *(1-smoothstep(.54,.64,x));
                    uv.y += canvas*.012*sin(5*t+31*x);
                    float cape = (1-smoothstep(.04,.16,length((uv-float2(.325,.77))*float2(1, .68))));
                    uv.y += cape*.013*sin(6*t+37*x);
                }
                float3 col = paint(uv);
                if (page == 64)
                {
                    float3 old = tex2D(_Previous,float2(uv.x,1-uv.y)).rgb;
                    col = lerp(old,col,smoothstep(0,.16,age));
                }
                float reflection = smoothstep(.74,.98,y)*smoothstep(.44,.53,x)*(1-smoothstep(.76,.84,x));
                col += float3(.11,.08,.13)*reflection*smoothstep(.5,.9,col.r)*sin(8*t+95*y);
                float drops = rain(p,t,1)+.65*rain(p+.25,t*1.55,.63);
                col = lerp(col,float3(.87,.83,1),drops*(.35+.27*gust));
                // Widen the existing lightning into a single wash that bridges the classroom cut.
                float flash = page == 65 ? smoothstep(.76,1,phase) : 0;
                return lerp(col,float3(1,.945,1),flash);
            }

            float dust(float2 p, float t)
            {
                float2 grid = (p + float2(-.012*t,.009*t))*float2(14,8);
                float r = hash(floor(grid));
                float2 center = float2(.2+.57*r+.08*sin(t+6*r),.18+.66*frac(r*47));
                float mote = saturate(1-length(frac(grid)-center)*36);
                return mote*r*(1-smoothstep(.14,.54,p.x))*(.6+.4*sin(t*1.3+83*r));
            }

            float3 room(float2 p, float page, float age, float phase, float t)
            {
                float ease = smoothstep(0,1,phase);
                float zoom = 1.025;
                float2 offset = 0;
                float blur = 0;
                if (page == 66)
                {
                    zoom += .062*ease;
                    offset.y = -.018*ease;
                    blur = .016*smoothstep(.83,1,phase);
                }
                else if (page == 67)
                {
                    zoom += .062*exp(-age*5);
                    offset.y = .036*cos(40*age)*exp(-age*8);
                }
                else if (page == 68)
                {
                    zoom = 1+.055*exp(-age*7)+.018*ease;
                }
                else if (page == 69)
                {
                    zoom = 1.008+.032*(1-ease);
                    offset.y = -.985 * (zoom-1) / (2*zoom);
                    blur = .008*(1-smoothstep(0,.55,age));
                }
                else if (page == 70)
                {
                    zoom = 1.008+.058*ease;
                    offset = float2(-.012,-.023)*ease;
                }
                else
                {
                    float settle = page == 71 ? 1-ease : 0;
                    zoom += .041*settle;
                    offset = float2(-.012,-.023)*settle;
                }
                if (page >= 70) offset += float2(.002*sin(t*1.4),.003*sin(t*1.8));
                float2 uv = cameraUV(p,zoom,0,offset);
                float3 col = paint(uv);
                if (blur > 0)
                {
                    float2 d = float2(.45,1)*blur;
                    col = (col*2 + paint(uv+d) + paint(uv-d)
                        + paint(uv+float2(d.x,-d.y)) + paint(uv+float2(-d.x,d.y)))/6;
                }
                if (page == 66) col = lerp(float3(1,.945,1),col,smoothstep(0,.27,age));
                if (page >= 69 && page <= 71 && age < .16)
                {
                    float3 old = tex2D(_Previous,float2(uv.x,1-uv.y)).rgb;
                    col = lerp(old,col,smoothstep(0,.16,age));
                }
                if (page >= 69)
                {
                    col += float3(1,.82,.47)*dust(p,t)*.57;
                    // The painted lids on 72 and 73 are key poses over the same page 71.
                    // Close smoothly through both silhouettes without a jump at the seam.
                    if (page >= 72)
                    {
                        float progress = page == 72 ? .57*phase : .57+.43*phase;
                        float lid = smoothstep(0,1,progress);
                        float2 q = abs(p-.5)*2;
                        float aperture = 1.98*(1-lid);
                        float edge = q.y + q.x*q.x*(.3+.52*(1-lid));
                        col *= 1-smoothstep(aperture-.014,aperture+.014,edge);
                    }
                }
                return col;
            }

            fixed4 frag(v2f_img input) : SV_Target
            {
                float2 p = float2(input.uv.x,1-input.uv.y);
                float page = _Shot.x;
                float3 col;
                if (page < 66) col = storm(p,page,_Shot.y,_Shot.z,_Shot.w);
                else if (page < 74) col = room(p,page,_Shot.y,_Shot.z,_Shot.w);
                else col = paint(p)*smoothstep(.18,.98,_Shot.z);
                return fixed4(col,1);
            }
            ENDCG
        }
    }
    Fallback Off
}
