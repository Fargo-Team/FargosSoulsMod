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
    float distX = abs(uv.x - anchorCoord.x) + distSin;
    
    float colWidth = 0.15;
    float colMask = smoothstep(colWidth, colWidth * 0.1, distX);
    
    float2 noiseUV = uv * float2(0.5, 3);
    float noise = tex2D(noiseTexture, noiseUV + time * float2(2, 2));
    noise = mul(noise, noise * 0.5);
    
    float4 color = tex2D(baseTexture, uv) * noise * colMask;
    
    float lum = (color.r + color.b + color.g) / 3;
    float light = smoothstep(0, 0.5, lum) * 10;
    light = clamp(light, 0, 2);
    
    return color * light * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}