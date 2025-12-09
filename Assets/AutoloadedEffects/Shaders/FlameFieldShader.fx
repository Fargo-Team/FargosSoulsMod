

sampler noiseScrollTexture : register(s1);

float globalTime;
float2 laserDirection;
matrix uWorldViewProjection;
float2 screenPosition;
float4 darkColor = float4(0.8, 0.1, 0.0, 1.0);
float4 midColor = float4(1.0, 0.55, 0.0, 1.0);
float4 brightColor = float4(1.0, 1.0, 1.0, 1.0);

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

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float2 coords = input.TextureCoordinates.xy;
    float adjustedTime = globalTime * 2;
    float4 baseColor = input.Color;
    coords.y = (coords.y - 0.5) / input.TextureCoordinates.z + 0.5;
    float yFromCenter = distance(coords.y, 0.5);
    float2 adjustedCoords = float2(coords.x * 30, coords.y * 2.2);
    adjustedCoords.x += sin(globalTime * 3 + coords.y * 10) * 0.05;
    adjustedCoords /= 2;

    float warp = sin(coords.y * 7 + adjustedTime * 1.5) * 0.015 +
             cos(coords.x * 5 - adjustedTime * 1.2) * 0.01;
    float2 warpedCoords = adjustedCoords + warp;

    float s1 = sin(adjustedTime * 0.03), c1 = cos(adjustedTime * 0.03);
    float2 r1 = float2(c1 * warpedCoords.x - s1 * warpedCoords.y,
                   s1 * warpedCoords.x + c1 * warpedCoords.y);

    float s2 = sin(-adjustedTime * 0.02), c2 = cos(-adjustedTime * 0.02);
    float2 r2 = float2(c2 * (warpedCoords.x * 1.3) - s2 * (warpedCoords.y * 1.3),
                   s2 * (warpedCoords.x * 1.3) + c2 * (warpedCoords.y * 1.3));

    float s3 = sin(adjustedTime * 0.015), c3 = cos(adjustedTime * 0.015);
    float2 r3 = float2(c3 * (warpedCoords.x * 0.9) - s3 * (warpedCoords.y * 0.9),
                   s3 * (warpedCoords.x * 0.9) + c3 * (warpedCoords.y * 0.9));

    float2 movement = float2(adjustedTime * 0.5, -globalTime * 1.5);
    float4 tex1 = tex2D(noiseScrollTexture, frac(float2(r1.x * 0.8 + adjustedTime * 0.35, r1.y + adjustedTime * 0.15)));
    float4 tex2 = tex2D(noiseScrollTexture, frac(float2(r2.x * 1.7 - adjustedTime * 0.22, r2.y + adjustedTime * 0.18)));
    float4 tex3 = tex2D(noiseScrollTexture, frac(float2(r3.x * 1.3 + adjustedTime * 0.11, r3.y + adjustedTime * 0.31)));

    float textureMesh = pow((tex1.r + tex2.r + tex3.r) / 3.0, 1.1);
    float colorLerp = pow(textureMesh, 0.95); 
    float4 color;
    if (colorLerp < 0.5)
        color = lerp(darkColor, midColor, colorLerp * 2);
    else
        color = lerp(midColor, brightColor, (colorLerp - 0.5) * 2);

    float heat = pow(textureMesh, 3.0);
    color = lerp(color, brightColor, heat * 0.85);

    float opacity = smoothstep(0.45, 0.0, yFromCenter) * color.a;

    opacity *= pow(textureMesh, 0.5);

    color = lerp(color, brightColor, pow(opacity * 1.1, 3.5));

    color *= 1.0 + textureMesh * 0.45;

    //color.rgb += textureMesh * 0.15;

    color *= 1.2 - pow(abs(textureMesh - 0.5), 2.0);
    color *= pow(abs(textureMesh), 0.2);
    return color * opacity;
}



technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}

