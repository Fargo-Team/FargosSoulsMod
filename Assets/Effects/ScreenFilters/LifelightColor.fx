sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);

float globalTime;
float opacity;
float4 mainColor;

float strength;
float2 scroll;

float4 PixelShaderFunction(float4 sample : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    float time = globalTime;
    float center = distance(float2(0.5, 0.5), uv);
    center *= smoothstep(0.25, 1, center);

    float noise = tex2D(noiseTexture, uv + float2(0.1, 0) * time) * center;
    float4 color = tex2D(baseTexture, uv);
    
    return color + noise * mainColor * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}