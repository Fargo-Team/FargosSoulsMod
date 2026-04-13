sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);

float globalTime;
float4 mainColor;
float4 lightColor;
float2 screenPosition;
float2 screenSize;
float2 anchorPoint;

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    float time = globalTime * 0.4;

    float2 invScreenSize = 1.0 / screenSize;

    float2 pixelationLevel = screenSize * 0.5;
    float2 pUV = floor(uv * pixelationLevel) / pixelationLevel;

    float2 anchorCoords = (anchorPoint - screenPosition) * invScreenSize;

    float distX = abs(pUV.x - anchorCoords.x);

    float columnWidth = 0.1;

    float columnMask = smoothstep(columnWidth, columnWidth * 0.1, distX);
    float edgeFade = smoothstep(columnWidth * 0.75, columnWidth * 0, distX);

    float height = 1.0 - pUV.y;
    float angle = height * 4.0 - time * 5.5;

    float s, c;
    sincos(angle, s, c);

    float2 centeredUV = float2(pUV.x - 0.5, pUV.y);

    float2 swirlUV = float2(
        centeredUV.x * c - centeredUV.y * s + 0.5,
        centeredUV.x * s + centeredUV.y * c
    );
   

    float2 scroll1 = float2(0, time * 1.2);
    float noise = tex2D(noiseTexture, swirlUV + scroll1) * 1.0;

    float sinVal = sin(pUV.y * 8.0 + time * 3.0);
    float2 turbUV = float2(pUV.x + sinVal * 0.04, pUV.y + time * 1.2);

    noise += tex2D(noiseTexture, turbUV) * (0.15 * edgeFade);

    float tornado = noise * columnMask;
    tornado = tornado * tornado * 2.5;
 

    return tex2D(baseTexture, uv) * tornado * lerp(mainColor, lightColor, edgeFade);
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}