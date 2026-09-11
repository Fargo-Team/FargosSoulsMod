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
    // pixelate
    float2 pixelationLevel = screenSize * 0.5;
    uv = floor(uv * pixelationLevel) / pixelationLevel;
    //float textureScale = radius / 1400; // 1400 is abom's ritual size

    float2 worldUV = screenPosition + screenSize * uv;
    float worldDistance = distance(worldUV, anchorPoint);
    float distanceRatio = worldDistance / radius;
    float adjustedTime = time * 0.1;

    // Pixelate the uvs
    float2 noiseUV = worldUV / screenSize - anchorPoint / screenSize * 0.5;
    noiseUV *= 2;

    float2 vec1 = float2(0.56, -2.2);
    float2 vec2 = float2(-0.3, -3.9);
    float2 vec3 = float2(0.8, -2.7);

    // Textures
    float noiseMesh1 = tex2D(diagonalNoise, frac(noiseUV * 1.46 + vec1 * adjustedTime)).g;
    float noiseMesh2 = tex2D(diagonalNoise, frac(noiseUV * 1.57 + vec2 * adjustedTime)).g;
    float noiseMesh3 = tex2D(diagonalNoise, frac(noiseUV * 1.57 + vec3 * adjustedTime)).g;
    float textureMesh = (noiseMesh1 + noiseMesh2 + noiseMesh3) * 0.3;

    float opacity = min(2, maxOpacity);

    // Thresholds
    float baseMult = 0.8;
    float colorMult = baseMult + (1 - baseMult) * saturate((distanceRatio - 0.45) / 0.55);

    if (distanceRatio > 1 || opacity == 0)
        return sampleColor;

    // dark blue sky color
    float4 darkColor = float4(0.01, 0.02, 0.05, 1);
    float4 midColor = float4(0.02, 0.03, 0.08, 1);
    float4 lightColor = float4(0.05, 0.07, 0.15, 1);

    float distanceSquared = distanceRatio * distanceRatio;
    float mult = lerp(1, textureMesh * 3.4, distanceSquared);
    colorMult *= mult;

    float colorLerp = colorMult * colorMult;
    float4 color;
    float split = 0.6;

    if (colorLerp < split)
    {
        colorLerp /= split;
        color = lerp(darkColor, midColor, colorLerp);
    }
    else
    {
        colorLerp = (colorLerp - split) / (1 - split);
        colorLerp *= colorLerp;
        color = lerp(midColor, lightColor, colorLerp);
    }

    colorMult += 0.05;

    return color * colorMult * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}