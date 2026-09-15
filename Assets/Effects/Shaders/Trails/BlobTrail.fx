sampler uImage0 : register(s0);
sampler uImage1 : register(s1);

float globalTime;
float baseWidth = 20.4;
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
    float3 TextureCoordinates : TEXCOORD0;
};

VertexShaderOutput VertexShaderFunction(in VertexShaderInput input)
{
    VertexShaderOutput output;
    output.Position = mul(input.Position, uTransformMatrix);
    output.Color = input.Color;
    float u = input.TextureCoordinates.x;
    float width = u < 0.1
        ? lerp(3.5, baseWidth, smoothstep(0.0, 0.1, u))
        : lerp(baseWidth, 0.0, smoothstep(0.1, 1.0, u)) * 4.0;
    output.TextureCoordinates = float3(u, (input.TextureCoordinates.y - 0.5) * width, width);
    return output;
}

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float4 color = input.Color;
    float2 coords = input.TextureCoordinates.xy;
    coords.y = coords.y / max(input.TextureCoordinates.z, 0.000001) + 0.5;
    
	float fadeMapBrightness = tex2D(uImage1, float2(frac(coords.x * 0.7 - globalTime * 1.5), coords.y)).r;
    
    float bloomOpacity = lerp(pow(abs(sin(coords.y * 3.141)), lerp(2, 6, coords.x)), 0.7, coords.x);

    float opacity = 1;

    float y = 0.5 - abs(coords.y - 0.5);
    if (y < 0.25)
        opacity *= pow(y / 0.25, 4);
    
    if (coords.x < 0.05)
        opacity *= pow(coords.x / 0.05, 2);
    if (coords.x > 0.7)
        opacity *= pow(1 - ((coords.x - 0.7) / 0.3), 2);
    return color * opacity * pow(abs(bloomOpacity), 5) * lerp(2, 6, fadeMapBrightness);
}

technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_2_0 VertexShaderFunction();
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}
