#if OPENGL
    #define SV_POSITION POSITION
    #define VS_SHADERMODEL vs_3_0
    #define PS_SHADERMODEL ps_3_0
#else
    #define VS_SHADERMODEL vs_4_0_level_9_1
    #define PS_SHADERMODEL ps_4_0_level_9_1
#endif

// Capa 5: Campo de refraccion / distorsion por calor en baja resolucion (portal, lava, explosiones)
// Codifica offset UV en RG (0.5 = sin desplazamiento)
Texture2D SpriteTexture;
sampler2D SpriteTextureSampler = sampler_state
{
    Texture = <SpriteTexture>;
    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = Linear;
    AddressU = Wrap;
    AddressV = Wrap;
};

float Time;
int HeatCount;         // 0..8 zonas activas de calor
float4 HeatZones[8];   // xy = centro UV, z = radio UV, w = fuerza

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR0;
    float2 TextureCoordinates : TEXCOORD0;
};

float4 MainPS(VertexShaderOutput input) : COLOR
{
    float2 uv = input.TextureCoordinates;
    float weight = 0.0;

    [unroll]
    for (int i = 0; i < 8; i++)
    {
        if (i < HeatCount)
        {
            float2 d = uv - HeatZones[i].xy;
            d.x *= 1.66;
            float r = max(0.001, HeatZones[i].z);
            float f = saturate(1.0 - length(d) / r);
            weight += f * f * HeatZones[i].w;
        }
    }

    if (weight <= 0.001)
        return float4(0.5, 0.5, 0.0, 1.0);

    // Ruido animado doble que sube como aire caliente
    float2 nUv1 = uv * float2(3.5, 2.5) + float2(0.0, Time * 0.42);
    float2 nUv2 = uv * float2(6.0, 4.5) + float2(Time * 0.17, Time * 0.68);
    float2 n1 = tex2D(SpriteTextureSampler, nUv1).rg * 2.0 - 1.0;
    float2 n2 = tex2D(SpriteTextureSampler, nUv2).rg * 2.0 - 1.0;
    float2 offset = (n1 * 0.6 + n2 * 0.4) * saturate(weight);

    return float4(offset * 0.5 + 0.5, saturate(weight), 1.0);
}

technique HeatDistortion
{
    pass P0
    {
        PixelShader = compile PS_SHADERMODEL MainPS();
    }
};
