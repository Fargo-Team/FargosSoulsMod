sampler baseTexture : register(s0);
sampler noiseScrollTexture : register(s1);

float globalTime;

matrix uTransformMatrix;

struct VertexShaderInput
{
    float4 Position : POSITION0;
    float4 Color : COLOR0;
    float2 TextureCoordinates : TEXCOORD0;
};

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR0;
    float2 TextureCoordinates : TEXCOORD0;
};

VertexShaderOutput VertexShaderFunction(in VertexShaderInput input)
{
    VertexShaderOutput output;
    output.Position = mul(input.Position, uTransformMatrix);
    output.Color = input.Color;
    output.TextureCoordinates = input.TextureCoordinates;
    return output;
}
float QuadraticBump(float x)
{
    return x * (4 - x * 4);
}

float InverseLerp(float a, float b, float t)
{
    return saturate((t - a) / (b - a));
}

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    input.Position.x += input.Position.y * 2;
    float4 color = input.Color;
    float2 coords = input.TextureCoordinates;
    coords.y = (coords.y + 0.5) / 2;
    
    float time = globalTime / 3;
    float distanceFromCenter = distance(coords.y, 0.5);
    float edgefade = 1 - smoothstep(0.15, 0.2, distanceFromCenter);
    
    float noise = 0;
    float amount = 3;
    for (int i = 1; i < amount + 1; i++)
    {
        float2 scroll = float2(0.2 * i, sin(i / 2)) * time;
        noise += 1 - tex2D(noiseScrollTexture, coords.xy + scroll) * 1.05;
    }
    
    noise *= 1.25;
    
    return noise * color * edgefade;
}

technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}