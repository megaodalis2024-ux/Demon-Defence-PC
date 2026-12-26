#if OPENGL
    #define SV_POSITION POSITION
    #define VS_SHADERMODEL vs_3_0
    #define PS_SHADERMODEL ps_3_0
#else
    #define VS_SHADERMODEL vs_4_0_level_9_1
    #define PS_SHADERMODEL ps_4_0_level_9_1
#endif

// Capa 1: Normal Mapping 2D economico con lista acotada de hasta 8 luces (fuego, cohetes, lava, portal)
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

Texture2D NormalTexture;
sampler2D NormalTextureSampler = sampler_state
{
    Texture = <NormalTexture>;
    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = Linear;
    AddressU = Wrap;
    AddressV = Wrap;
};

float2 NormalTileScale;    // repeticion de la textura de normales sobre la escena
float NormalStrength;      // 0..1 intensidad del relieve
float3 AmbientColor;       // tono ambiente base (sombras frias suaves)
int LightCount;            // numero activo de luces (0..8)
float4 LightPosRadius[8];  // xy = UV pantalla (0..1), z = radio UV, w = intensidad
float4 LightColor[8];      // rgb = color de luz, a = altura Z virtual

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR0;
    float2 TextureCoordinates : TEXCOORD0;
};

float4 MainPS(VertexShaderOutput input) : COLOR
{
    float2 uv = input.TextureCoordinates;
    float4 baseCol = tex2D(SpriteTextureSampler, uv) * input.Color;
    if (baseCol.a <= 0.001)
        return baseCol;

    // Normal tangente precalculada/procedural en [-1, 1]
    float3 nSample = tex2D(NormalTextureSampler, uv * NormalTileScale).xyz * 2.0 - 1.0;
    float3 N = normalize(float3(nSample.xy * NormalStrength, max(0.25, nSample.z)));

    float3 accum = AmbientColor;

    [unroll]
    for (int i = 0; i < 8; i++)
    {
        if (i < LightCount)
        {
            float2 delta = LightPosRadius[i].xy - uv;
            // Compensacion ligera de aspecto 16:9
            delta.x *= 1.66;
            float dist = length(delta);
            float rad = max(0.001, LightPosRadius[i].z);
            float att = saturate(1.0 - dist / rad);
            att = att * att;

            float3 L = normalize(float3(delta, max(0.08, LightColor[i].a)));
            float ndotl = saturate(dot(N, L));
            accum += LightColor[i].rgb * (LightPosRadius[i].w * att * (0.35 + 0.85 * ndotl));
        }
    }

    // Mezcla suave para preservar el arte HD original sin quemar colores
    float3 lit = baseCol.rgb * lerp(float3(1.0, 1.0, 1.0), accum, saturate(NormalStrength));
    return float4(lit, baseCol.a);
}

technique NormalMap2D
{
    pass P0
    {
        PixelShader = compile PS_SHADERMODEL MainPS();
    }
};
