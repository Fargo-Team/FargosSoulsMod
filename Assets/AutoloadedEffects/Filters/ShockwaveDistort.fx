sampler baseTexture : register(s0);
sampler layerTexture : register(s1);
sampler noiseTexture : register(s2);

float zoom;
float globalTime;
float strength;

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{    
    float4 layer = tex2D(layerTexture, (uv - 0.5) / zoom + 0.5);
    float noise = tex2D(noiseTexture, uv) * layer.g;
    
    float4 color = tex2D(baseTexture, uv - noise * strength);
    return color;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}