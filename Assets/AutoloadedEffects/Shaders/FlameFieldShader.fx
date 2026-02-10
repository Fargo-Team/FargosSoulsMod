sampler noiseScrollTexture : register(s1);
sampler extraNoiseTexture : register(s2);

float globalTime;
float2 laserDirection;
matrix uWorldViewProjection;
float2 screenPosition;
float4 mainColor;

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
    output.Position = mul(input.Position, uWorldViewProjection);
    output.Color = input.Color;
    output.TextureCoordinates = input.TextureCoordinates;
    return output;
}

float4 AddMesh(sampler tex, float2 uv, float2 speed, float mul)
{
    float meshSpeed = globalTime * 1.5;
    float4 result = tex2D(tex, uv + speed - meshSpeed) * mul;
    
    return result;
}

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float2 uv = input.TextureCoordinates.xy;
    float adjustedTime = globalTime * 2.2;
    
    // make this normal uv setting, not this fung of shit
    uv.y = ((uv.y - 0.5) / input.TextureCoordinates.z + 0.5) * 2.2;
    uv.x *= 30;
    uv /= 2;
    
    uv.x += sin(adjustedTime * 1.5 + uv.y * 10) * 0.05;
    uv.y += sin(adjustedTime * 5 - uv.x * 5) * 0.05;
    
    float noise = AddMesh(noiseScrollTexture, uv, float2(0.015, -2), 5) + AddMesh(noiseScrollTexture, uv, float2(-0.015, -5), 2) + AddMesh(noiseScrollTexture, uv, float2(0.1, -10), 3) + AddMesh(extraNoiseTexture, uv, float2(0, -5), 10);
    float extraNoise = AddMesh(extraNoiseTexture, uv, float2(0.015, -2), 5);
    
    float distCenter = distance(uv.y, 0.5);
    float opacityMul = 0.5;
    float opacity = smoothstep(0.45, -0.5, distCenter) * opacityMul;
    
    noise = mul(noise, noise * 0.15);
    float4 color = mainColor * noise;
    
    float compression = 200;
    color = mul(color, (1 + input.Position.y) / compression) * 0.25;
    
    return color * extraNoise * opacity;
}



technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}

