sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);

float globalTime;
float4 mainColor;
float4 lightColor;
float2 screenPosition;
float2 screenSize;
float2 anchorPoint;
float opacity;

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    float time = globalTime * 0.5;
    float2 anchorCoord = (anchorPoint - screenPosition) / screenSize;
    
    float distSin = sin(time * 15 + uv.y * 10) * 0.01;
    float distCos = cos(time * 10 + uv.x * 20) * 2;
    
    float distX = abs(uv.x - anchorCoord.x) + distSin * distCos;
    
    float colWidth = 0.08;
    float colMask = smoothstep(colWidth, colWidth * 0.1, distX);
    
    float2 spin = float2(3, 2);
    float2 stretch = float2(1.25, 3);
    
    float noise = tex2D(noiseTexture, uv * stretch + time * spin) * 2;
    noise = clamp(noise, 0.5, 1.5);
    
    float4 color = tex2D(baseTexture, uv) * noise * colMask;

    float lum = (color.r + color.g + color.b) / 5;
    float light = smoothstep(0, 0.5, lum);
    
    color *= lerp(mainColor, lightColor, lum - 0.25);
    return color * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}