sampler noiseTexture : register(s1);

float globalTime;
float4 mainColor;
bool Photosensitive;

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
    
    coords.y = (coords.y + 0.5) / 2;
    
    float distanceFromCenter = distance(coords.y, 0.5);
    float distanceFromEdge = distance(distanceFromCenter, 0.4);

    float4 tex1 = tex2D(noiseTexture, float2(coords.x * 2, coords.y * 0.7) - float2(globalTime * (Photosensitive ? 0.05 : 0.2), globalTime * (Photosensitive ? 0.05 : 0.2)));
    float4 tex2 = tex2D(noiseTexture, float2(coords.x * 3, coords.y * 0.5) - float2(globalTime * (Photosensitive ? 0.01 : 0.1), globalTime * (Photosensitive ? 0.01 : 0.1)));
    
    float edgefade = 1 - smoothstep(0.15, 0.26, distanceFromCenter);
    float edgefade2 = 1 - smoothstep(0, 0.3, distanceFromCenter);
    

    return lerp((tex1 * edgefade2 - tex2) + mainColor * 1.8, (color * edgefade2 * 1.1), edgefade2) * edgefade;
}

technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}