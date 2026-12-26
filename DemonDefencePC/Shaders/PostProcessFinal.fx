#if OPENGL
    #define SV_POSITION POSITION
    #define VS_SHADERMODEL vs_3_0
    #define PS_SHADERMODEL ps_3_0
#else
    #define VS_SHADERMODEL vs_4_0_level_9_1
    #define PS_SHADERMODEL ps_4_0_level_9_1
#endif

// Capa 6: Pase final unico (Scene + HeatDistortion + Bloom + ACES + Color Grading + Vineta + Aberracion cromatica sutil)
Texture2D SpriteTexture;
sampler2D SpriteTextureSampler = sampler_state
{
    Texture = <SpriteTexture>;
    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = Linear;
    AddressU = Clamp;
    AddressV = Clamp;
};

Texture2D BloomTexture;
sampler2D BloomSampler = sampler_state
{
    Texture = <BloomTexture>;
    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = Linear;
    AddressU = Clamp;
    AddressV = Clamp;
};

Texture2D HeatTexture;
sampler2D HeatSampler = sampler_state
{
    Texture = <HeatTexture>;
    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = Linear;
    AddressU = Clamp;
    AddressV = Clamp;
};

float BloomIntensity;
float HeatScale;           // amplitud UV de distorsion por calor (0 = desactivado)
float VignetteStrength;    // 0..1
float ChromaticStrength;   // aberracion cromatica radial muy sutil (ej. 0.0016)
float Exposure;            // compensacion de exposicion antes de ACES
float GradeStrength;       // intensidad del color grading calido/frio

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR0;
    float2 TextureCoordinates : TEXCOORD0;
};

float3 ACESFilm(float3 x)
{
    const float a = 2.51;
    const float b = 0.03;
    const float c = 2.43;
    const float d = 0.59;
    const float e = 0.14;
    return saturate((x * (a * x + b)) / (x * (c * x + d) + e));
}

float4 MainPS(VertexShaderOutput input) : COLOR
{
    float2 uv = input.TextureCoordinates;

    // 1. Refraccion por calor (baja resolucion)
    if (HeatScale > 0.00001)
    {
        float2 heat = tex2D(HeatSampler, uv).rg * 2.0 - 1.0;
        uv = saturate(uv + heat * HeatScale);
    }

    // 2. Aberracion cromatica radial muy sutil (solo en bordes)
    float2 fromCenter = uv - 0.5;
    float distSq = dot(fromCenter, fromCenter);
    float3 sceneCol;
    if (ChromaticStrength > 0.00001)
    {
        float2 caOffset = fromCenter * (ChromaticStrength * distSq * 4.0);
        sceneCol.r = tex2D(SpriteTextureSampler, saturate(uv + caOffset)).r;
        sceneCol.g = tex2D(SpriteTextureSampler, uv).g;
        sceneCol.b = tex2D(SpriteTextureSampler, saturate(uv - caOffset)).b;
    }
    else
    {
        sceneCol = tex2D(SpriteTextureSampler, uv).rgb;
    }

    // 3. Suma de Bloom
    if (BloomIntensity > 0.001)
    {
        float3 bloom = tex2D(BloomSampler, uv).rgb;
        sceneCol += bloom * BloomIntensity;
    }

    // 4. Tone Mapping ACES (mezclado suave para mantener brillo vivo de arte 2D)
    float3 exposed = sceneCol * Exposure;
    float3 mapped = ACESFilm(exposed);
    float3 col = lerp(sceneCol, mapped, 0.72);

    // 5. Color Grading: sombras frias suaves + calidos saturados en fuego/lava
    if (GradeStrength > 0.001)
    {
        float luma = dot(col, float3(0.2126, 0.7152, 0.0722));
        float3 coolShadow = float3(0.93, 0.96, 1.07);
        float3 warmLight  = float3(1.07, 1.01, 0.94);
        float3 tint = lerp(coolShadow, warmLight, smoothstep(0.18, 0.78, luma));
        float3 graded = col * tint;
        // Realce suave de saturacion
        graded = lerp(float3(luma, luma, luma), graded, 1.08);
        col = lerp(col, saturate(graded), GradeStrength);
    }

    // 6. Vineta radial cinematografica
    if (VignetteStrength > 0.001)
    {
        float vig = smoothstep(0.18, 0.72, distSq);
        col *= (1.0 - vig * VignetteStrength);
    }

    return float4(saturate(col), 1.0);
}

technique PostProcessFinal
{
    pass P0
    {
        PixelShader = compile PS_SHADERMODEL MainPS();
    }
};
