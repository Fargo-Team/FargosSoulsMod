sampler2D TextureSampler : register(s0);

float pixelSize;
float2 textureSize;

float4 PixelShaderFunction(float2 uv : TEXCOORD0, float4 color : COLOR0) : COLOR
{
    float2 pixelUV = uv;

    pixelUV = floor(pixelUV * textureSize / pixelSize) * pixelSize / textureSize;
    
    float4 texColor = tex2D(TextureSampler, pixelUV);

    return texColor * color;
    
    
}

technique Pixelate
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}