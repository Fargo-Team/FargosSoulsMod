sampler noiseScrollTexture : register(s1);

float globalTime;
float scalingTime;
float2 laserDirection;
float2 screenPosition;
float seed;
float decay;
float textureStretchX1;
// colors
float4 navyBlue;
float4 black;
float4 navyBlue2;
float4 lightCyan;
float4 brightCyan;
float4 olo;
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
float QuadraticBump(float x)
{
    return x * (4 - x * 4);
}

float InverseLerp(float a, float b, float t)
{
    return saturate((t - a) / (b - a));
}

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float2 coords = input.TextureCoordinates;
    float4 color = input.Color;
    
    coords.y = (coords.y + 0.5) / 2;
        
    float distanceFromCenter = distance(coords.y, 0.5);
    float distanceFromCenterX = distance(coords.x, 0.5);
    
    float2 xy = coords;
    xy.y += seed * 0.05;
    xy.x *= 15;
    xy.y *= 0.25;

    float4 tex3 = lerp(float4(0.5, 0.5, 0.5, 1), tex2D(noiseScrollTexture, float2(xy.x * textureStretchX1 - (scalingTime * 1.1), xy.y * 5)), 3);
    float test = (tex3.r + tex3.g + tex3.b)- 0.3;
    float4 tex3fix = tex3 * ceil((test + abs(test)) * 0.1);
    
    float4 tex1 = tex2D(noiseScrollTexture, xy + float2(globalTime * -2.5, globalTime * -0.06));
    float4 tex2 = tex2D(noiseScrollTexture, xy + float2(globalTime * -2, globalTime * -0.1));
    float4 tex = lerp(float4(1, 1, 1, 1), tex1 + tex2, 0.8);
    
    float edgeGlow = smoothstep(0.1, 0.24, distanceFromCenter + 0.1 + smoothstep(0.6, 0, xy.x)) * tex.r * 1.2;
    edgeGlow *= 1 - smoothstep(0.15, 0.2, distanceFromCenter);
    float4 edge = float4(edgeGlow.xxx, 0 * edgeGlow.x) * lerp(navyBlue, black, smoothstep(0, 3, xy.x));
    
    float4 inner = float4(tex.rgb, tex.a + tex.r) * lerp(navyBlue2, black, smoothstep(0, 10, xy.x));
    inner *= 1 - smoothstep(0.15, 0.2, distanceFromCenter);
    
    float edgeGlowOuter = smoothstep(0.15, 0.2, distanceFromCenter * tex2.r + 0.1+ smoothstep(0.3, 0, xy.x * 2.2 * tex2.r) - smoothstep(1, 8, xy.x));
    edgeGlowOuter *= 1 - xy.x * 0.4;
    edgeGlowOuter *= 1 - smoothstep(0, 0.3, distanceFromCenter);
    
    float4 outerColor = lerp(lightCyan, lerp(brightCyan, olo, smoothstep(0, 4, xy.x)), smoothstep(0, 2, xy.x));
    float4 outer = tex3fix.r * outerColor;
    float4 edgeOuter = float4(edgeGlowOuter.xxx, 0 * edgeGlowOuter) * outerColor;
    
    float4 final = outer + edgeOuter + inner + edge;
    float4 tex4 = lerp(float4(0.5, 0.5, 0.5, 1), tex2D(noiseScrollTexture, float2(xy.x * 0.2 - (globalTime * 0.4), xy.y * 4 + (globalTime * 0.1))), 3);
    return lerp(final, final * tex4.r, decay);
}

technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}