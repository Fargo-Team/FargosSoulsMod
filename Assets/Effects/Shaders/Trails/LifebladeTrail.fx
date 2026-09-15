
texture NoiseTexture;
sampler2D NoiseSampler = sampler_state
{
    Texture = (NoiseTexture);
    AddressU = WRAP;
    AddressV = WRAP;
    MagFilter = POINT;
    MinFilter = POINT;
    Mipfilter = POINT;
};


float Time;

float4 Color1;
float4 Color2;
float4 ColorGlow;

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    float4 c = tex2D(NoiseSampler, float2(uv.x * 2.0, uv.y) + float2(Time, 0.0));
    
    float lowerLimit = lerp(0.0, 1.2, uv.x);
    float upperLimit = lerp(0.4, 1.2, uv.x);
    
    if (c.r > lowerLimit)
    {
        float4 c2 = c.r > upperLimit ? Color2 : Color1;
        return c2;
    }
    
    return float4(0.0, 0.0, 0.0, 0.0);
    return c * ColorGlow * lerp(1.0, 0.0, uv.x);

}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}
