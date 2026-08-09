sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);

float globalTime;
float opacity;
float2 randOffset;
float4 mainColor;

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    uv.x += sin(globalTime + uv.y * 10) * 0.01;
    uv.y += cos(globalTime + uv.x * 10) * 0.05;
    
    float2 scroll = globalTime * float2(0, -0.4);
    float noise = tex2D(noiseTexture, uv + randOffset + scroll);
    
    noise = mul(noise, noise * 3.5);
    
    float4 color = tex2D(baseTexture, uv) * noise;
    
    if (opacity > 0.25)
    {
        color.a *= floor(opacity + min(1, noise));
    }
    else
    {
        color *= opacity;
    }
    
    return color * mainColor;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}