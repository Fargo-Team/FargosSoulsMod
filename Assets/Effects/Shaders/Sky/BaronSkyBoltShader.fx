sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);

float globalTime;
float opacity;
float4 mainColor;

float2 offset;

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    float noise = 1 - tex2D(noiseTexture, (uv + offset) / 4);
    
    float4 color = tex2D(baseTexture, uv) * noise * 2 * opacity;
    return color * mainColor;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}