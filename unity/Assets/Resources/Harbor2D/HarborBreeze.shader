Shader "Hidden/PhoenicianJourney/HarborBreeze"
{
    Properties { _MainTex ("Harbor", 2D) = "white" {} }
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

            sampler2D _MainTex;
            float _Seconds;
            float _ShipFocus;
            static const float2 canvas = float2(1366,768);

            // All bounds use the illustrator's coordinates, measured from the top left.
            float zone(float x, float lo, float hi, float edge)
            {
                return smoothstep(0, edge, min(x-lo,hi-x));
            }

            // Two tapered strokes per gull. Alternate wing beats with longer glides.
            float gull(float2 p, float t, float size)
            {
                p /= size;
                float u = abs(p.x) / 10;
                float beat = sin(t*12) * smoothstep(.05,.8,sin(t*1.83));
                float y = (-3.1 + 4.8*beat)*u - 2.1*sin(u*3.14);
                float width = .93 - .72*u;
                return saturate(1-u*u*u*u)*saturate(width+.55-abs(p.y-y));
            }

            fixed4 frag(v2f_img input) : SV_Target
            {
                float2 p = float2(input.uv.x,1-input.uv.y)*canvas;
                float x = p.x, y = p.y, t = _Seconds;
                float2 d = 0;
                float light = 0;
                float breeze = .74+.18*sin(t*.77)+.08*sin(t*1.51);

                if (y < 310)
                {
                    // Clouds drift in the open sky. Ease out before the trees and rigging.
                    float clouds = zone(x,150,610,53)*zone(y,138,266,29)
                        + zone(x,625,1076,62)*(1-smoothstep(115,178,y))
                        + zone(x,849,1070,42)*zone(y,111,223,31)
                        + zone(x,883,1068,37)*zone(y,238,308,16);
                    d.x += clouds*(19*sin(.092*t + y*.002)+3*sin(.19*t));
                    float canopy = zone(x,1048,1365,37)*(1-smoothstep(146,208,y))
                        *smoothstep(1200,1250,x+.96*y)*(1-smoothstep(1230,1320,x)*smoothstep(80,173,y));
                    d.xy += canopy*float2(1.65*sin(2.2*t+x*.031),1.15*sin(t*2.4-x*.05))*breeze;
                    float awning = zone(x,132,498,60)*(1-smoothstep(85,116,y))*smoothstep(0,62,y);
                    d.y += awning*breeze*(2.9*sin(2.1*t+x*.025)+1.1*sin(3.2*t+x*.041));
                }

                if (y > 230 && y < 435)
                {
                    // Pin the sail to the yard. The outlined ship has a higher yard and a wider sail.
                    float drop = y-(291-.18*(x-630)-13*_ShipFocus);
                    float sail = smoothstep(6,90,drop)*zone(y,235,420,27)
                        *zone(x,610,790+12*_ShipFocus,23);
                    float swell = sin(2.33*t+.041*x-.018*y)+.38*sin(3.74*t+.081*x+.033*y);
                    d.x += 3.9*sail*breeze*swell;
                    d.y += 1.65*sail*breeze*sin(2.33*t+.047*x);
                    light += .038*sail*swell;
                    // The suspended fabric catches the same gust a little later.
                    float cloth = zone(x,1186,1287,15)*smoothstep(334,397,y)*(1-smoothstep(400,431,y));
                    d.x += cloth*breeze*(5.7*sin(2.32*t-.033*y)+1.65*sin(t*4.2+.08*x));
                    d.y += cloth*breeze*2*sin(3.1*t-.066*x);
                    light += .06*cloth*sin(3.3*t+.15*x);
                }

                float glint = 0;
                if (y > 455 && y < 518)
                {
                    // Separate sea windows keep the reflections off the hull, masonry and ladders.
                    float sea = zone(y,455,517,6)*(zone(x,334,550,15)*zone(y,449,496,6)
                        + zone(x,374,479,9)*smoothstep(490,496,y)
                        + zone(x,882,1058,14)*zone(y,449,489,6)
                        + zone(x,896,958,8)*smoothstep(483,489,y));
                    float wave = sin(.088*x+1.05*y+2.65*t)+.5*sin(.14*x-.67*y-3.7*t);
                    d += sea*float2(3.5*wave,.69*sin(.09*x+.67*y-2.1*t));
                    float ripple = frac((y+.5*wave-t*1.15)/5.7);
                    float reflection = sin(.109*x+4.7*floor((y+.5*wave-t*1.15)/5.7)+2*t);
                    glint = sea*smoothstep(.65,1,reflection)*zone(ripple,.28,.65,.17);
                }

                float2 uv = (p+d)/canvas;
                fixed4 col = tex2D(_MainTex,float2(uv.x,1-uv.y));
                col.rgb *= 1+light;
                col.rgb = lerp(col.rgb,float3(1,.82,.63),glint*.61);

                // A loose group crosses the gap between the awning and branches.
                if (y < 204)
                {
                    float flight = frac((t+1)/22)*22;
                    float2 center = float2(223+flight*75,136-24*sin(flight*.5)+6*sin(flight*1.4));
                    float2 q = p-center;
                    float birds = gull(q,t,1.02);
                    birds += gull(q+float2(30,-13+3*sin(t)),t+.43,.78);
                    birds += gull(q+float2(57,-5+4*cos(t*.8)),t+.87,.66);
                    float visible = zone(x,285,1050,87)*zone(y,92,199,14);
                    col.rgb = lerp(col.rgb,float3(.29,.24,.37),saturate(birds)*visible*.85);
                }
                return col;
            }
            ENDCG
        }
    }
    Fallback Off
}
