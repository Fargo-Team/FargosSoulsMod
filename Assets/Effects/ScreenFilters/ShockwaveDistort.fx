sampler baseTexture : register(s0);
sampler layerTexture : register(s2);

float strength;

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{    
    float layer = tex2D(layerTexture, uv);
    layer = smoothstep(0, 1, layer);

    float4 color = tex2D(baseTexture, uv - layer * strength);
    return color;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}