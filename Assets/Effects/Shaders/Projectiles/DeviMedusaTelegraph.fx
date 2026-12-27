sampler diagonalNoise : register(s1);

float colorMult;
float time;
float maxOpacity;
float radius;
float2 arcAngle;
float arcWidth;

float2 screenPosition;
float2 screenSize;
float2 anchorPoint;

float4 color;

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
    
    float2 direction = worldUV - anchorPoint;
    float angleDiff = abs(acos(dot(direction, arcAngle) / (length(direction) * length(arcAngle))));
    float adjustedTime = time * 0.6;
    
    
    // Pixelate the uvs
    float2 pixelatedUV = worldUV / screenSize;
    
    float2 noiseUV = pixelatedUV - (anchorPoint / screenSize);
    
    float textureMesh = 1;
    
    float opacity = maxOpacity;
   
    
    // Thresholds
    bool border = worldDistance < radius && opacity > 0 && angleDiff < arcWidth;
    float colorMult = 1;
    if (border)
    {
        colorMult = InverseLerp(radius, radius * 0.6f, worldDistance);
        colorMult *= InverseLerp(arcWidth, arcWidth * 0.97f, angleDiff);
    }
    else
    {
        colorMult = 0;
    }
        
    opacity = clamp(opacity, 0, maxOpacity);
    
    if (colorMult == 1 && (opacity == 0 || worldDistance > radius))
        return sampleColor;
    
    opacity /= pow(abs(textureMesh), 0.5);
        
    return color * colorMult * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}
