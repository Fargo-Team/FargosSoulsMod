sampler noiseScrollTexture : register(s1);
sampler crustNoise : register(s2);
float globalTime;
float scalingTime;
float2 laserDirection;
float2 screenPosition;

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

float3 BlendMode_Screen(float3 base, float3 blend)
{
    return base + blend - base * blend;
}

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float2 coords = input.TextureCoordinates;
    float4 color = input.Color;
    
    coords.y = (coords.y + 0.5) / 2;
       
    // distance variables
    float distanceFromCenter = distance(coords.y, 1);
    float distanceFromCenter2 = distance(coords.y, 0.5);
    float distanceFromCenterX = distance(coords.x, 0);
    
    // noise and coordinates
    float2 xy = coords;
    
    xy.y *= distanceFromCenter * 5;
    xy.y += sin(xy.x * 15 - globalTime * 10) * -0.1;
    
    float4 noisetex = tex2D(noiseScrollTexture, float2(coords.x - globalTime, coords.y * 0.2));
    float4 noiseOffset = tex2D(crustNoise, coords * float2(0.3, 9) - float2(globalTime * 2, globalTime * 0.2));
    
    float4 tex3 = lerp(float4(0.6, 0.6, 0.6, 1), tex2D(noiseScrollTexture, float2(xy.x - globalTime * 0.8, xy.y)), 4);
    float test = (tex3.r + tex3.g + tex3.b) - 0.6;
    float4 tex3fix = tex3 * ceil((test + abs(test)) * 0.1);
    
    float3 p = float3(coords.x - globalTime * 2, coords.y * 10, globalTime * 0.6);
    float worleyNoise = float(worley(p, 10));
    
    // colors
    float4 lightCyan = float4(0.467, 1, 0.859, 1);
    float4 cyan = float4(0.231, 1, 0.745, 1);
    float4 lightBlue = float4(0, 1, 1, 1);
    float4 white = float4(0.831, 0.988, 0.937, 1);
    float4 darkBlue = float4(0.2, 0.314, 0.529, 1);
    float4 black = float4(0, 0, 0, 1);
    
    float4 outer = tex3fix.r * lerp(lightBlue, cyan, smoothstep(0, 0.35, coords.x));
    
    float inner = 1 - smoothstep(-0.1, 0.18, distanceFromCenter2 - worleyNoise * 0.03);
    float inner2 = 1 - smoothstep(0.2, 0.28, distanceFromCenter2);
    float whiteFade = smoothstep(1.5, 0, distanceFromCenterX);
    float whiteFade2 = smoothstep(0.1, 0, distanceFromCenterX);
    
    black = lerp(lightCyan, black, 1 - smoothstep(0.08 * worleyNoise, 0.1, distanceFromCenter2)) * 3.5 * inner;
    
    float edgeSoftness = smoothstep(0.2, 0.25, distanceFromCenter2);
    float edgeSoftness2 = 1 - smoothstep(0.19, 0.22, distanceFromCenter2 - noiseOffset.r * 0.05);

    float4 bgColor = float4(BlendMode_Screen(outer.rgb, color.rgb), 1);
    float3 whitestreaks = worleyNoise.r * lightCyan.rgb * whiteFade2;
    
    return lerp((lerp(bgColor, black, black.a) + float4(whitestreaks, 1)), darkBlue, edgeSoftness) * edgeSoftness2;
}

technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}