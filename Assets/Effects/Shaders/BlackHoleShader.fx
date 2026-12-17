sampler baseTexture : register(s0);
sampler diagonalNoise : register(s1);

float globalTime;
float opacity;
float4 mainColor;

float2 screenSize;

float2 RotatedBy(float2 uv, float angle)
{
    float s = sin(angle);
    float c = cos(angle);
    return float2(uv.x * c - uv.y * s, uv.x * s + uv.y * c);
}

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
     // pixelate
    float pixelationLevel = screenSize * 0.1;
    uv = floor(uv * pixelationLevel) / pixelationLevel;
    
    float time = globalTime * 0.4;
    float2 center = float2(0.5, 0.5);
    float l = distance(float2(0.5, 0.5), uv);
    
    float noise = 0;
    int amount = 4;
    for (int i = 1; i < amount + 1; i++)
    {
        noise += tex2D(diagonalNoise, RotatedBy(uv - center, l * 10 - time * i));
    }
    noise = floor(noise * amount / 3.14 * 2);
    
    return tex2D(baseTexture, uv) * noise * mainColor * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}
