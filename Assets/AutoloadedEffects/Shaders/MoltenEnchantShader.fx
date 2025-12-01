sampler diagonalNoise : register(s1);

float colorMult;
float time;
float maxOpacity;
float radius;

float2 screenPosition;
float2 screenSize;
float2 anchorPoint;
float2 playerPosition;

float InverseLerp(float a, float b, float t)
{
    return saturate((t - a) / (b - a));
}

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    // pixelate
    float pixelationLevel = screenSize * 0.5;
    uv = floor(uv * pixelationLevel) / pixelationLevel;
    //float textureScale = radius / 1400; // 1400 is abom's ritual size
    
    float2 worldUV = screenPosition + screenSize * uv;
    float2 provUV = anchorPoint / screenSize;
    float worldDistance = distance(worldUV, anchorPoint);
    float adjustedTime = time * 0.1;
    
    float2 pixelatedUV = worldUV / screenSize;
    
    // Polar coordinates
    float2 coords = uv;
    // transform to polar, relative to anchor point
    //coords.y /= screenSize.x / screenSize.y; // compensate for 
    float2 anchorCoords = (anchorPoint - screenPosition) / screenSize;
    float distanceFromCenter = distance(coords, anchorCoords);
    float2 polar = float2(atan2(coords.y - anchorCoords.y, coords.x - anchorCoords.x) / (3.141 * 0.125) + 0.5, distanceFromCenter * 1);
   
    
    // Textures
    float polarMult = 4;
    polar.x *= 0.125;
    polar.y *= polarMult;
    float noiseMesh1 = tex2D(diagonalNoise, polar - adjustedTime * float2(-0.47, 3)).g;
    float noiseMesh2 = tex2D(diagonalNoise, polar - adjustedTime * float2(-1.39, 2)).g;
    float noiseMesh3 = tex2D(diagonalNoise, polar - adjustedTime * float2(0.93, 2.7)).g;
    float textureMesh = noiseMesh1 * 0.33 + noiseMesh2 * 0.33 + noiseMesh3 * 0.33;
    
    float opacity = 0.25;
    
    // Thresholds
    bool border = worldDistance < radius && opacity > 0;
    float colorMult = 1;
    if (border) 
        colorMult = 1;
    else
    {
        colorMult = InverseLerp(radius * 6, radius, worldDistance);
    }
        
    opacity = clamp(opacity, 0, maxOpacity);
    
    if (colorMult == 1 && (opacity == 0 || worldDistance > radius))
        return sampleColor;
    
    // Red color
    float4 darkColor = float4(0.65, 0.05, 0, 1);
    float4 midColor = float4(1, 0.275, 0.027, 1);
    float4 lightColor = float4(1, 0.9, 0, 1);
    
    float colorLerp = pow(colorMult, 4);
    float4 color;
    float split = 0.6;
    if (colorLerp < split)
    {
        colorLerp = colorLerp / split;
        color = lerp(darkColor, midColor, colorLerp);
    }
    else
    {
        colorLerp = pow((colorLerp - split) / (1 - split), 3);
        color = lerp(midColor, midColor, colorLerp);
    }
    opacity /= pow(abs(textureMesh), 0.5);

    if (border)
        colorMult += 0.05;
        
    return color * colorMult * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}
