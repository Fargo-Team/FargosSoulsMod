sampler baseTexture : register(s0);

float zoom;
float globalTime;
float2 screenSize;
float2 screenPosition;
float2 anchorPoint;

float auraSize;
float2 parallax;
float curtainStrength;

float opacity;
float progress;

float4 mainColor;

float InverseLerp(float a, float b, float t)
{
    return saturate((t - a) / (b - a));
}

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{    
    // centerliaze
    float2 center = float2(0.5, 0.5);
    uv = (center - uv) / zoom + center;
    
    float2 worldUV = screenPosition + screenSize * uv;
    
    // curtains
    float dist = length(center.x - uv.x) * 2;
    float xCoord = lerp(1 - worldUV.x * 0.1, uv.x * curtainStrength, 0.85);
    float curtain = sin(xCoord) * 0.35 + dist;
    curtain = smoothstep(2, -0.5, curtain) - progress * (uv.y - 0.25f);
    //

    float4 color = tex2D(baseTexture, uv) * curtain;
    return color * mainColor;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}