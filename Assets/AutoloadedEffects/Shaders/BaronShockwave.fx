sampler diagonalNoise : register(s1);

float colorMult;
float time;
float maxOpacity;
float radius;

float2 screenPosition;
float2 screenSize;
float2 anchorPoint;
float2 nearbyPosition;
float arcWidth;

float4 darkColor;
float4 midColor;

float InverseLerp(float a, float b, float t)
{
    return saturate((t - a) / (b - a));
}

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
        // pixelate
    float pixelationLevel = screenSize * 0.5;
    uv = floor(uv * pixelationLevel) / pixelationLevel;
    
    float2 worldUV = screenPosition + screenSize * uv;
    float2 provUV = anchorPoint / screenSize;
    float worldDistance = distance(worldUV, anchorPoint);
    float adjustedTime = time * -0.35;
    
    float2 direction = worldUV - anchorPoint;
    float angleDiff = abs(acos(dot(direction, nearbyPosition) / (length(direction) * length(nearbyPosition))));

    float2 coords = uv;

    float2 anchorCoords = (anchorPoint - screenPosition) / screenSize;
    float2 delta = coords - anchorCoords;
    float distanceFromCenter = length(delta);
    float2 polar = float2(atan2(delta.y, delta.x) / (3.141 * 0.25) + 0.5, distanceFromCenter);

    polar.y *= 4;
    polar.x *= 0.125;

    float2 timeShift1 = adjustedTime * float2(-0.37, 0.94);
    float2 timeShift2 = adjustedTime * float2(0.0, 0.7);
    float2 timeShift3 = adjustedTime * float2(0.43, 1.13);
    float2 timeShift4 = adjustedTime * float2(0.15, 1.7);

    float noiseMesh1 = tex2D(diagonalNoise, polar - timeShift1).g;
    float noiseMesh2 = tex2D(diagonalNoise, polar - timeShift2).g;
    float noiseMesh3 = tex2D(diagonalNoise, polar - timeShift3).g;
    float noiseMeshDetail = tex2D(diagonalNoise, polar * 3.5 - timeShift4).g;

    float textureMesh = (noiseMesh1 + noiseMesh2 + noiseMesh3) * (1.0 / 3.0);
    
    float opacity = 1;
    
    
    // Thresholds
    bool border = worldDistance < radius && opacity > 0;
    float colorMult = 1;
    if (border) 
        colorMult = pow(InverseLerp(radius * 0.4, radius, worldDistance), 0.5);
    else
    {
        colorMult = InverseLerp(radius * 1.15, radius, worldDistance);
    }
    colorMult *= InverseLerp(arcWidth, arcWidth * 0.4f, angleDiff);
    colorMult *= 0.68f;
        
    opacity *= maxOpacity;
    
    
    if (colorMult == 1 && (opacity == 0 || worldDistance > radius))
        return sampleColor;
    
    
    float colorLerp = pow(colorMult, 2);
    float4 color;
    float split = 0.6;
    color = lerp(darkColor, midColor, colorLerp);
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
