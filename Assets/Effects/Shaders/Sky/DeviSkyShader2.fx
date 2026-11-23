sampler diagonalNoise : register(s1);

float time;
float maxOpacity;
float radius;

float2 screenPosition;
float2 screenSize;
float2 anchorPoint;
float2 playerPosition;

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    float2 pixelationLevel = screenSize * 0.5;
    uv = floor(uv * pixelationLevel) / pixelationLevel;

    float opacity = min(2, maxOpacity);

    if (opacity == 0)
        return sampleColor;

    float4 darkColor = float4(0.03, 0.008, 0.025, 1);
    float4 midColor = float4(0.04, 0.012, 0.03, 1);
    float4 lightColor = float4(0.08, 0.065, 0.16, 1);

    float x = uv.x * 2 - 1;
    float arc = 0.02 + 0.1 * x * x * x * x;
    
    float fade = smoothstep(arc - 0.04, arc + 0.05, uv.y);

    float colorLerp = saturate(uv.y * 1.4);
    float4 color = lerp(darkColor, lightColor, colorLerp);

    color.rgb *= 0.55 + 0.6 * fade;

    float2 spotlightUV = (uv - float2(0.5, 0.7)) * float2(1.0, 0.85);
    float spotlightDist = lerp(length(spotlightUV), max(abs(spotlightUV.x), abs(spotlightUV.y)), 0.35);
    float spotlight = 1 - smoothstep(0.35, 0.5, spotlightDist);
    color.rgb += 0.04 * spotlight;

    color.a = 1;
    
    float2 fogUV = uv + screenPosition / screenSize;
    float fogHeight = uv.y
    + sin(fogUV.x * 8 + time * 0.8) * 0.06
    + sin(fogUV.x * 17 - time * 0.55) * 0.04
    + sin(fogUV.x * 31 + time * 1.2) * 0.02
    + sin(fogUV.x * 5 - time * 0.35) * 0.03;

    float fog = smoothstep(0.68, 1, fogHeight);
    float fogNoise = tex2D(diagonalNoise, fogUV * 4 + float2(time * 0.3, time * 0.11)).r;
    float fogNoise2 = tex2D(diagonalNoise, fogUV * 3 + float2(time * -0.12, time * 0.25)).r;
    fog *= 0.35 + 0.3 * (fogNoise + fogNoise2);
    color.rgb += float3(0.12, 0.015, 0.07) * fog;

    return lerp(sampleColor, color, saturate(opacity));
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}