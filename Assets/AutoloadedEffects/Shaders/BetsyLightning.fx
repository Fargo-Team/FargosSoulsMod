sampler diagonalNoise : register(s1);

float colorMult;
float time;
float maxOpacity;
float radius;
float innerRadius;
float2 arcAngle;
float arcWidth;

float2 screenPosition;
float2 screenSize;
float2 anchorPoint;

float4 color;

static const float maxInner = 20 * 15;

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
    float2 vec1 = float2(0.56 * 1.5f, 1.2 * 1.5f);
    float2 vec2 = float2(-0.3 * 1.5f, -0.9 * 1.5f);
    float2 vec3 = float2(0.8 * 1.5f, 0.3 * 1.5f);
    
    // Textures
    float noiseMesh1 = tex2D(diagonalNoise, frac(noiseUV * 1.46  + vec1 * adjustedTime)).g;
    float noiseMesh2 = tex2D(diagonalNoise, frac(noiseUV * 1.57 + vec2 * adjustedTime)).g;
    float noiseMesh3 = tex2D(diagonalNoise, frac(noiseUV * 1.57 + vec3 * adjustedTime)).g;
    
    float textureMesh = noiseMesh1 * 0.3 + noiseMesh2 * 0.3 + noiseMesh3 * 0.3;
    
    float opacity = maxOpacity;
   
    
    // Thresholds
    bool border = worldDistance < radius && opacity > 0;
    bool inner = worldDistance < innerRadius; // inner radius
    bool inArc = angleDiff < arcWidth;
    float colorMult = 1;
    if (border)
    {
        float radialMult = 1.0f;
        if (inner && inArc) {
            colorMult = InverseLerp(innerRadius, innerRadius * 0.6f, worldDistance);
        }
        else {
            colorMult = InverseLerp(radius, radius * 0.6f, worldDistance);
        }

        if (inArc)
        {
            if (inner)
            {
                if (radius > maxInner)
                {
                    float l = 1.0f - InverseLerp(arcWidth, arcWidth * 0.8f, angleDiff);
                    colorMult = max(colorMult, l);
                }
            }
            else {
                colorMult *= 1.0f - InverseLerp(arcWidth, arcWidth * 0.8f, angleDiff);
            }
        }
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
