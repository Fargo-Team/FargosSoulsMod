sampler noiseTexture : register(s1);
sampler linesTexture : register(s2);

float globalTime;
float4 mainColor;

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

float2 random2(float2 p)
{
    return frac(sin(float2(dot(p, float2(127.1, 311.7)), dot(p, float2(269.5, 183.3)))) * 43758.5453);
}
float heart2D(float2 P) // https://www.shadertoy.com/view/4slGDB
{
    P *= 2;
    P.y -= 1.25;
	
    float r = length(P);
    P = normalize(P);
    return r -((P.y * pow(abs(P.x), 1)) / (P.y + 1.6) - (1.5) * P.y + 1.5);
}
float2x2 rotate2d(float angle)
{
    return float2x2(cos(angle), -sin(angle),
                sin(angle), cos(angle));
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
    
    float distanceFromCenter = distance(coords.y, 0.5);
    float distanceFromCenter2 = distance(coords.x, 0.5);
    
    float4 noise = tex2D(noiseTexture, float2(frac(coords.x - globalTime * 2), coords.y));
    float4 noise2 = tex2D(noiseTexture, float2(frac(coords.x * 1.4 - globalTime * 2.5), coords.y));
    float comboNoise = (noise.r + noise2.r) - 0.6;
    
    // heart particles
    float2 xy = coords;
    xy.x -= globalTime * 0.8;
    xy *= 12;
    
    float2 i = floor(xy); // integer
    float2 f = frac(xy); // fraction
    float heartParticles = 1;
    
    for (int y = -1; y <= 1; y++)
    {
        for (int x = -1; x <= 1; x++)
        {
            float2 neighbor = float2(x, y);
            float2 offset = random2(i + neighbor);
            offset = 0.5 + 0.5 * sin(globalTime * offset);
            float2 pos = (neighbor + offset) - f;
            pos -= distanceFromCenter;
            pos = mul(pos, rotate2d(globalTime * 6)); // ROTATION!!!!!!!!!!
            pos += distanceFromCenter;
            
            heartParticles = min(heartParticles, heartParticles * heart2D(pos * 9));
        }
    }
    float heartMask = smoothstep(1, 0, heartParticles);
    float4 heartColor = float4(0.831, 0.294, 0.376, 1);
    float4 hearts = lerp(0, heartColor, heartMask);
    
    float edgefade = 1 - smoothstep(0.16, 0.25, distanceFromCenter - comboNoise * 0.1);
    float edgefade2 = smoothstep(0.1, 0.25, distanceFromCenter);
    float4 beamEnergyColor1 = float4(0.929, 0.42, 0.788, 1);
    float4 beamEnergyColor2 = float4(0.91, 0.341, 0.561, 1);
    float3 backingColor = lerp(beamEnergyColor1.rgb, beamEnergyColor2.rgb, edgefade2);
    
    return float4(BlendMode_Screen(backingColor.rgb, comboNoise * mainColor.rgb + hearts.rgb), 1) * edgefade;
}

technique Technique1
{
    pass AutoloadPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}