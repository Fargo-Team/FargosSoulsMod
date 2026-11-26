sampler noiseTexture : register(s1);

float globalTime;
float4 mainColor;
float opacity1;
float opacity2;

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
float BlendMode_HardLight(float base, float blend)
{
    return (blend <= 0.5) ? 2 * base * blend : 1 - 2 * (1 - base) * (1 - blend);
}

float3 BlendMode_HardLight(float3 base, float3 blend)
{
    return float3(BlendMode_HardLight(base.r, blend.r),
					BlendMode_HardLight(base.g, blend.g),
					BlendMode_HardLight(base.b, blend.b));
}

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float2 coords = input.TextureCoordinates;
    float4 color = input.Color;
    
    coords.y = (coords.y + 0.5) / 2;
    
    float distanceFromCenter = distance(coords.y, 0.5);
    float distanceFromCenter2 = distance(coords.x, 0.5);

    float4 tex1 = tex2D(noiseTexture, float2(coords.x * 10, coords.y * 0.7) - float2(globalTime * 2.5, 0));
    float4 tex2 = tex2D(noiseTexture, float2(coords.x * 3, coords.y * 0.5) - float2(globalTime * 2, globalTime));
    
    float edgefade = 1 - smoothstep(-0.1, 0.15, distanceFromCenter);
    float edgefade2 = 1 - smoothstep(0, 0.33, distanceFromCenter - tex1 * 0.09);
    float edgefade3 = 1 - smoothstep(0, 0.2, distanceFromCenter);
    
    float fadeToWhite = smoothstep(0.47, 0.5, distanceFromCenter2);
    float fadeToWhite2 = 1 - smoothstep(0, 1, smoothstep(0.495,0.505, distanceFromCenter2));
    float opacity = lerp(opacity1, opacity2, coords.x);
    opacity *= edgefade2;
    opacity *= fadeToWhite2;
    
    return lerp(float4(BlendMode_HardLight(tex1.rgb, color.rgb), 1), float4(BlendMode_HardLight(tex2.rgb, mainColor.rgb), 1) + fadeToWhite * 2 + mainColor * edgefade, edgefade3) * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}