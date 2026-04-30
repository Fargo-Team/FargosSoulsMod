

float spinSpeed;
float4 color;
float opacity;
float timer;
float radius;
float gapCount;
float gapWidth;

float2 anchorPoint;
float2 screenSize;

static const float TWO_PI = 6.283185f;

float InverseLerp(float a, float b, float t)
{
    return saturate((t - a) / (b - a));
}

float4 ShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    float2 worldUV = screenSize * uv;

    float Distance = distance(worldUV, anchorPoint);
    float angle = atan2(worldUV.y - anchorPoint.y, worldUV.x - anchorPoint.x);
    float4 adjustedTime = 0.6f * timer;
    
    float colorMult = InverseLerp(radius, radius * 0.1f, Distance);
    angle += TWO_PI + (0.03f * spinSpeed * adjustedTime);
    
    if (angle % (TWO_PI / gapCount) < gapWidth)
    {
        colorMult = 0;
    }
    
    return color * colorMult * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 ShaderFunction();
    }
}