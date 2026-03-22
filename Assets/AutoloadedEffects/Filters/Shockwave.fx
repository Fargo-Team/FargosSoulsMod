sampler uImage0 : register(s0);

float2 screenPosition;
float2 screenSize;
float2 focusPosition;

float progress; // 0-1 => start-finish
float distortStrength;

float rippleCount;
float rippleSize;
float waveSpeed;

static const float PI = 3.14159265f;

float4 PixelShaderFunction(float2 coords : TEXCOORD0) : COLOR0
{
    float2 targetCoords = (focusPosition - screenPosition) / screenSize;
    float2 centreCoords = (coords - targetCoords) * (screenSize / screenSize.y);
    float dotField = dot(centreCoords, centreCoords);
    float ripple = dotField * rippleSize * PI - progress * waveSpeed;

    if (ripple < 0 && ripple > rippleCount * -2 * PI)
    {
        ripple = saturate(sin(ripple));
    }
    else
    {
        ripple = 0;
    }
    
    float opacity = distortStrength * (1.0f - progress);

    float2 sampleCoords = coords + ((ripple * opacity / screenSize) * centreCoords); // offset coords

    return tex2D(uImage0, sampleCoords);
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}