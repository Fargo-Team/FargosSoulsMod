sampler noiseScrollTexture : register(s1);

float globalTime;
float2 laserDirection;
float2 screenPosition;
float opacity1;
float opacity2;
float opacity3;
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
    float2 coords = input.TextureCoordinates;
    float4 color = input.Color;
    float distanceFromCenter = distance(coords.y, 0.5);

    float opacity = lerp(opacity1, opacity2, smoothstep(0, 1, coords.x)) * 4;
    opacity *= opacity3;
    opacity *= 1 - smoothstep(0, 0.4, distanceFromCenter);
    float grad = lerp(0, 1, distanceFromCenter);
    return lerp(float4(0.784, 0.98, 1, 1), color, grad) * opacity * 2;

}

technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}