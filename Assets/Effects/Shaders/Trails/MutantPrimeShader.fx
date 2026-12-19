sampler noiseTexture : register(s1);

float globalTime;
float4 mainColor;
float2 offset;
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

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float2 coords = input.TextureCoordinates;
    float4 color = input.Color;
    
    coords.y = (coords.y + 0.5) / 2;
    
    coords.x += offset.x * 0.08;
    
    float distanceFromCenter = distance(coords.y, 0.5);
    float distanceFromEdge = distance(distanceFromCenter, 0.4);

    float4 tex1 = tex2D(noiseTexture, float2(coords.x * 3, coords.y * 0.1 + offset.y) - float2(globalTime * 3, 2));
    float4 tex2 = tex2D(noiseTexture, float2(coords.x * 4, coords.y * 0.3 + offset.y) - float2(globalTime * 3, globalTime * 0.2));
    
    float edgefade = 1 - smoothstep(-0.04, 0.2, distanceFromCenter - tex2 * 0.01);
    float edgefade2 = 1 - smoothstep(0.02, 0.1, distanceFromCenter - tex1 * 0.02);
    
    float4 centerColor =  lerp(color, float4(1, 1, 1, 1), 1 - smoothstep(-0.03, 0.05, distanceFromCenter - tex1 * 0.05));
    return lerp(mainColor * 1.5 * edgefade - tex2 * edgefade, centerColor * edgefade2, edgefade2);
}

technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}