texture color;
sampler2D colorTexture = sampler_state
{
    Texture = (color);
    AddressU = WRAP;
    AddressV = WRAP;
    MagFilter = POINT;
    MinFilter = POINT;
    Mipfilter = POINT;
};

matrix uTransformMatrix;

float time;

// lifted from https://www.shadertoy.com/view/3d3fWN 
float3 hash33(float3 p3)
{
    float3 p = frac(p3 * float3(.1031, .11369, .13787));
    p += dot(p, p.yxz + 19.19);
    return -1.0 + 2.0 * frac(float3((p.x + p.y) * p.z, (p.x + p.z) * p.y, (p.y + p.z) * p.x));
}

float worley(float3 p, float scale)
{

    float3 id = floor(p * scale);
    float3 fd = frac(p * scale);

    float n = 0.;

    float minimalDist = 1.;


    for (float x = -1.; x <= 1.; x++)
    {
        for (float y = -1.; y <= 1.; y++)
        {
            for (float z = -1.; z <= 1.; z++)
            {

                float3 coord = float3(x, y, z);
                float3 rId = hash33(fmod(id + coord, scale)) * 0.5 + 0.5;

                float3 r = coord + rId - fd;

                float d = dot(r, r);

                if (d < minimalDist)
                {
                    minimalDist = d;
                }

            } //z
        } //y
    } //x
    
    return 1.0 - minimalDist;
}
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
    coords.x = (coords.x + 0.25);
    
    float distanceFromCenter = distance(coords, 0.5); // radius 
    
    float3 p = float3(coords.x * 0.7 - time, coords.y - time * 0.2, time);
    float worleyNoise = float(worley(p, 8));
    
    float4 noiseOffset = tex2D(colorTexture, coords * float2(0.05, 0.06) + float2(time, time) * 0.3);

    float widthJitter = 1 - smoothstep(0.01, 0.05, distanceFromCenter - clamp(noiseOffset.r * 0.3, 0.04, 0.15));
    worleyNoise *= widthJitter;
    
    float4 lightCyan = float4(0.812, 1, 0.937, 1);
    lightCyan *= 1 - smoothstep(-0.1, -0.05, distanceFromCenter - clamp(noiseOffset.r * 0.3, 0.04, 0.15) - worleyNoise * 0.05);
    
    return worleyNoise * 2 * color + lightCyan;
}

technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}