sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);

float globalTime;
float4 mainColor;
float4 lightColor;
float2 screenPosition;
float2 screenSize;
float2 anchorPoint;
float opacity;

float4 AddMesh(sampler tex, float2 uv, float2 speed, float mul)
{
    float meshSpeed = globalTime * 1.5;
    return tex2D(tex, uv + speed - meshSpeed) * mul;
}

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{

    //float time = globalTime * 0.4;

    //float2 invScreenSize = 1.0 / screenSize;

    //float2 pixelationLevel = screenSize * 0.5;
    //float2 pUV = floor(uv * pixelationLevel) / pixelationLevel;

    //float2 anchorCoords = (anchorPoint - screenPosition) * invScreenSize;

    //float xSin = sin(time * 15 + pUV.y * 2) * 0.01;
    //float distX = abs(pUV.x - anchorCoords.x) + xSin;

    //float columnWidth = 0.1;

    //float columnMask = smoothstep(columnWidth, columnWidth * 0.1, distX);
    //float edgeFade = smoothstep(columnWidth * 0.75, columnWidth * 0, distX);

    //float height = 1.0 - pUV.y;
    //float angle = height * 4.0 - time * 5.5;

    //float2 centeredUV = float2(pUV.x - 0.5, pUV.y) * 1.5;

    //float2 swirlUV = float2(
    //    centeredUV.x - centeredUV.y - (sin(time * 2 + centeredUV.y) * 0.5),
    //    centeredUV.x + centeredUV.y - (sin(time * 2 + centeredUV.x) * 0.5)
    //);
   

    //float2 scroll1 = float2(0, time * 1.2);
    //float noise = tex2D(noiseTexture, swirlUV + scroll1) * 1.0;

    //float sinVal = sin(pUV.y * 8.0 + time * 3.0);
    //float2 turbUV = float2(pUV.x + sinVal * 0.04, pUV.y + time * 1.2);

    //float tornado = noise * columnMask;
    //tornado = 3 * pow(tornado, 2);

    //return tex2D(baseTexture, uv) * tornado * lerp(mainColor, lightColor, edgeFade) * opacity;
    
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
    noise = clamp(noise, 0, 1);
    
    float4 color = tex2D(baseTexture, uv) * noise * colMask;

    float lum = (color.r + color.g + color.b) / 5;
    float light = smoothstep(0, 0.5, lum);
    
    color *= lerp(mainColor, lightColor, lum - 0.25);
    
    return color;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}