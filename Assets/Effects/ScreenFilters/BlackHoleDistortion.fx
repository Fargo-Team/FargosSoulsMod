sampler uImage0 : register(s0);
sampler uImage1 : register(s2);
sampler uImage2 : register(s3);

float opacity;

float2 RotatedBy(float2 uv, float angle)
{
    float s = sin(angle);
    float c = cos(angle);
    return float2(uv.x * c - uv.y * s, uv.x * s + uv.y * c);
}

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    float layer = tex2D(uImage1, uv);
    float4 overHole = tex2D(uImage2, uv);
    
    float2 distort = float2(layer, layer);
    distort = smoothstep(0, 1, distort) / 2;
    
    float l = length(distort);
    if (l > 0.6 && overHole.a == 0)
    {
        return float4(0, 0, 0, 0);
    }

    float4 color = tex2D(uImage0, RotatedBy(uv, pow(l, 3.14)));
    
    return color + overHole;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}