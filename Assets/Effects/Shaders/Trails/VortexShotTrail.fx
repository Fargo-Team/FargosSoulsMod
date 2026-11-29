sampler uImage0 : register(s0);
sampler uImage1 : register(s1);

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


float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float4 color = input.Color;
    float2 coords = input.TextureCoordinates;
    
    coords.y = (coords.y + 0.5) / 2;
    
	float fadeMapBrightness = tex2D(uImage1, float2(frac(coords.x * 0.7 - globalTime * 1.5), coords.y)).r;
    
    float bloomOpacity = lerp(pow(abs(sin(coords.y * 3.141)), lerp(2, 6, coords.x)), 0.7, coords.x);

    float opacity = 1;

    float y = 0.5 - abs(coords.y - 0.5);
    if (y < 0.1)
        opacity *= pow(y / 0.1, 4);
    
    if (y > 0.4)
        color = lerp(color, float4(1, 1, 1, 1), (1 - coords.x) * (y - 0.4) / 0.1);
    
    if (y < 0.35)
        color = float4(0, 0.35, 0, 1);
    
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
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}
