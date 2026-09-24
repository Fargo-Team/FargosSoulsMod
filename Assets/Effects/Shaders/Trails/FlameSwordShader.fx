sampler gradientMapTexture : register(s1);

float localTime;
float glowPower;
float edgeFadeThreshold;
float4 glowColor;
matrix uWorldViewProjection;

struct VertexShaderInput
{
    float4 Position : POSITION0;
    float4 Color : COLOR0;
    float3 TextureCoordinates : TEXCOORD0;
};

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR0;
    float3 TextureCoordinates : TEXCOORD0;
};

VertexShaderOutput VertexShaderFunction(in VertexShaderInput input)
{
    VertexShaderOutput output = (VertexShaderOutput) 0;
    float4 pos = mul(input.Position, uWorldViewProjection);
    output.Position = pos;
    
    output.Color = input.Color;
    output.TextureCoordinates = input.TextureCoordinates;

    return output;
}

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    
    float2 coords = input.TextureCoordinates;
    float4 color = input.Color;
    
    coords.y = (coords.y - 0.5) / input.TextureCoordinates.z + 0.5;

    float noise = tex2D(gradientMapTexture, coords * float2(2.93, 0.6) + float2(localTime * -3.5, 0.54));

    float horizontalDistanceFromCenter = distance(coords.y, 0.5);
    float cutoffValue = horizontalDistanceFromCenter;

    cutoffValue += tex2D(gradientMapTexture, coords * float2(4.1, 0.854) + float2(localTime * -5.9 - noise * 2, 0) - noise * 0.5) * 0.6;
    cutoffValue += smoothstep(0.1, 0, coords.x) * 0.6;
    cutoffValue += smoothstep(0.85, 1, coords.x) * 0.2;
    
    float cutoffOpacity = smoothstep(0.5, 0.5 - edgeFadeThreshold, cutoffValue);
    
    float glow = saturate(noise - horizontalDistanceFromCenter) + pow(0.1 / horizontalDistanceFromCenter, glowPower);
    
    return saturate(color + glowColor * glow) * cutoffOpacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}
