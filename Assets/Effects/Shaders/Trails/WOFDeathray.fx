sampler noiseScrollTexture : register(s1);

float globalTime;
float scalingTime;
float2 laserDirection;
float2 screenPosition;
float multiplier1;
float multiplier2;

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
        
    float distanceFromCenter = distance(coords.y, 0.5);
    float distanceFromCenterX = distance(coords.x, 0.5);
    
    float2 xy = coords;
    float4 lightred = float4(0.62, 0, 0, 1);
    
    float4 BloodNoise1 = tex2D(noiseScrollTexture, coords * float2(4, 1) - float2(globalTime * 2, 0));
    float4 BloodNoise12 = tex2D(noiseScrollTexture, coords * float2(2.4, 1.3) - float2(globalTime * 2.5, 0));
    float4 BloodNoise2 = tex2D(noiseScrollTexture, coords * float2(2, 3 * multiplier1) - float2(globalTime * 2.5, globalTime * 0.1));
    
    float4 contrast = float4(0.5, 0.5, 0.5, 1);
    
    float4 BloodNoiseFix = lerp(contrast, BloodNoise1, 0.6);
    float4 BloodNoiseFix2 = lerp(contrast, BloodNoise12, 0.7);
    float4 BloodNoiseFix3 = lerp(contrast, BloodNoise2, 0.6);
    
    float4 mainColor = BloodNoiseFix3 * lightred + BloodNoiseFix2 * BloodNoiseFix * color;
    
    float4 white = float4(0.122, 0.008, 0.008, 1);
    white *= smoothstep(0.02, -0.1, distanceFromCenter - (BloodNoise1.r + BloodNoise12.r) * 0.15);
    
    return lerp(mainColor * smoothstep(0.23, 0.1, distanceFromCenter - (BloodNoise1.r + BloodNoise12.r) * 0.03), white, white.a);
}

technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}