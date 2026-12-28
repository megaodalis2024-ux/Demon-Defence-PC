// Luz de ambiente direccional por mundo: luna (fria) o sol bajo de atardecer (calida).
//
//  - Un haz diagonal en dos bandas difusas entra por una esquina superior; la esquina opuesta queda en penumbra.
//  - Todo va calculado en UNA textura pequena (se crea una vez y solo se rellena al cambiar de mundo) que se dibuja con
//    UNA pasada sobre el suelo y el camino, dentro de DynamicLighting.DrawGround: por debajo de sombras, torres,
//    enemigos, particulas y HUD. Al estar en coordenadas del tablero se inclina con la camara 2.5D.
//  - Mezcla: destino x (1 - alfa) + color. El haz funde el suelo hacia su color en vez de sumar: aclara lo oscuro y
//    apenas toca lo claro, asi que no lleva nada a blanco. La penumbra lleva color: nunca es negro plano.
//  - Las torres y enemigos que cruzan el haz se aclaran un poco (UnitLight, solo CPU).
//  - Las motas (pocas) viven en el pool de AmbientVfxSystem: salen en su misma draw call.
//
// Solo dibujo: no lee ni escribe nada de la logica del juego. Sigue el medidor "Iluminacion" de las opciones.
//
// PARA AJUSTAR UN MUNDO: editar su fila en la tabla Presets.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public enum AtmosphereKind { Moonlight, Sunlight }

    /// <summary>Un haz de luz difusa. Distancias en unidades del tablero (800x480).</summary>
    public readonly struct LightBand
    {
        /// <summary>Separacion del eje que sale de la esquina (positivo = hacia abajo/izquierda) y semiancho.</summary>
        public readonly float Offset, HalfWidth;
        /// <summary>Fuerza relativa (1 = la opacidad del preset).</summary>
        public readonly float Strength;
        public LightBand(float offset, float halfWidth, float strength) { Offset = offset; HalfWidth = halfWidth; Strength = strength; }
    }

    /// <summary>Ambiente de un mundo. Moon() y Sun() dan los valores base; en la tabla se cambia lo que haga falta.</summary>
    public sealed class WorldAtmospherePreset
    {
        public string World;
        public AtmosphereKind Kind;
        /// <summary>Tinte del suelo: multiplica al ambiente del mundo.</summary>
        public Vector3 Tint;
        /// <summary>Color, opacidad (0..1) y angulo (grados bajo la horizontal) del haz.</summary>
        public Vector3 BeamColor;
        public float BeamOpacity, BeamAngle;
        /// <summary>Entra por la esquina superior derecha. Las sombras del juego caen a la derecha: con false casan.</summary>
        public bool FromRight;
        public LightBand Main, Second;
        /// <summary>Oscurecimiento de la esquina opuesta y de los bordes, y color de esa sombra.</summary>
        public float Penumbra, EdgeVignette;
        public Vector3 ShadeColor;
        /// <summary>Cuanto aclara el haz a torres y enemigos.</summary>
        public float UnitLight;
        public Color MoteColor;
        public int Motes;
        public float MoteSpeed;

        public static WorldAtmospherePreset Moon(string world) => new WorldAtmospherePreset
        {
            World = world, Kind = AtmosphereKind.Moonlight,
            Tint = new Vector3(0.97f, 1.02f, 1.10f),
            BeamColor = new Vector3(0.62f, 0.78f, 1f), BeamOpacity = 0.30f, BeamAngle = 38f,
            Main = new LightBand(15f, 88f, 1f), Second = new LightBand(205f, 46f, 0.7f),
            Penumbra = 0.32f, EdgeVignette = 0.26f, ShadeColor = new Vector3(0.03f, 0.05f, 0.12f),
            UnitLight = 0.14f, MoteColor = new Color(190, 220, 255), Motes = 12, MoteSpeed = 7f
        };

        public static WorldAtmospherePreset Sun(string world) => new WorldAtmospherePreset
        {
            World = world, Kind = AtmosphereKind.Sunlight,
            Tint = new Vector3(1.10f, 1.01f, 0.90f),
            BeamColor = new Vector3(1f, 0.72f, 0.36f), BeamOpacity = 0.30f, BeamAngle = 34f,
            Main = new LightBand(10f, 92f, 1f), Second = new LightBand(212f, 50f, 0.7f),
            Penumbra = 0.28f, EdgeVignette = 0.30f, ShadeColor = new Vector3(0.10f, 0.05f, 0.06f),
            UnitLight = 0.14f, MoteColor = new Color(255, 214, 140), Motes = 14, MoteSpeed = 10f
        };
    }

    public static class WorldAtmosphere
    {
        /// <summary>Un ambiente por mundo, en el orden del juego (0..9).</summary>
        public static readonly WorldAtmospherePreset[] Presets = BuildPresets();

        private static WorldAtmospherePreset[] BuildPresets()
        {
            var p = new[]
            {
                WorldAtmospherePreset.Moon("Cementerio embrujado"),
                WorldAtmospherePreset.Moon("Mundo helado"),
                WorldAtmospherePreset.Moon("Espacio"),
                WorldAtmospherePreset.Sun("Inframundo de lava"),
                WorldAtmospherePreset.Sun("Costa pirata"),
                WorldAtmospherePreset.Sun("Antigua China"),
                WorldAtmospherePreset.Sun("Selva prehistorica"),
                WorldAtmospherePreset.Moon("Fondo marino"),
                WorldAtmospherePreset.Sun("Desierto de Egipto"),
                WorldAtmospherePreset.Sun("Ruinas mayas"),
            };
            // Hielo: el fondo ya es claro y azul, el haz es mas blanco y flojo.
            p[1].BeamColor = new Vector3(0.74f, 0.86f, 1f); p[1].BeamOpacity = 0.26f;
            // Espacio: luz de estrella, plateada tirando a violeta.
            p[2].BeamColor = new Vector3(0.72f, 0.72f, 1f); p[2].Tint = new Vector3(1f, 0.99f, 1.08f); p[2].MoteColor = new Color(215, 215, 255);
            // Inframundo: no hay sol; resplandor rojizo de la lava, mas bajo.
            p[3].BeamColor = new Vector3(1f, 0.42f, 0.18f); p[3].BeamOpacity = 0.22f; p[3].Tint = new Vector3(1.06f, 0.98f, 0.94f);
            p[3].ShadeColor = new Vector3(0.10f, 0.02f, 0.02f); p[3].MoteColor = new Color(255, 160, 90);
            // Fondo marino: claridad verdeazulada que baja de la superficie, mas vertical.
            p[7].BeamColor = new Vector3(0.45f, 0.85f, 1f); p[7].BeamAngle = 56f; p[7].Second = new LightBand(-185f, 52f, 0.75f);
            p[7].MoteColor = new Color(170, 235, 255); p[7].MoteSpeed = 5f;
            // Egipto: ya es dorado; menos tinte y menos haz para que el fuego siga destacando.
            p[8].Tint = new Vector3(1.04f, 0.98f, 0.92f); p[8].BeamOpacity = 0.24f;
            // Costa pirata: tinte minimo para que el mar siga siendo azul; la calidez la pone el haz.
            p[4].Tint = new Vector3(1.04f, 1f, 0.98f); p[4].BeamOpacity = 0.26f;
            return p;
        }

        // ---- limites generales ----
        /// <summary>Ningun canal del ambiente baja de aqui: de noche se ve oscuro, nunca negro plano.</summary>
        private const float MinAmbient = 0.28f;
        /// <summary>Tope de motas. En Android la mitad.</summary>
#if ANDROID
        internal const int MaxMotes = 8;
#else
        internal const int MaxMotes = 16;
#endif

        // Zona del tablero que cubre la textura; fuera se repite el borde.
        private const int TexW = 256, TexH = 144;
        private const float X0 = -320f, X1 = 1120f, Y0 = -165f, Y1 = 645f;
        private const float QuadX0 = -800f, QuadX1 = 1600f, QuadY0 = -500f, QuadY1 = 1100f;

        private static Texture2D s_tex;
        private static Color[] s_pixels;
        private static WorldAtmospherePreset s_preset, s_uploaded;
        private static Vector2 s_origin, s_dir, s_side;
        // Rejilla: solo se dibujan las celdas donde hay haz o sombra (el resto del tablero no gasta pixeles).
        private const int CellsX = 24, CellsY = 16;
        private static readonly VertexPositionColorTexture[] s_verts = new VertexPositionColorTexture[(CellsX + 1) * (CellsY + 1)];
        private static readonly short[] s_idx = new short[CellsX * CellsY * 6];
        private static int s_idxCount;
        private static bool s_drawn;

        /// <summary>True si este frame ya se dibujo (incluye la vineta de los bordes, que PostProcess no repite).</summary>
        internal static bool TakeDrawn() { bool d = s_drawn; s_drawn = false; return d; }

        /// <summary>Interruptor general (comparaciones y pruebas).</summary>
        public static bool Enabled = true;

        public static WorldAtmospherePreset Current => s_preset;

        /// <summary>Al entrar en un mundo: elige su preset y ajusta el tono ambiente del suelo y de los sprites.</summary>
        internal static void Configure(int themeId, ref Vector3 ground, ref Vector3 sprites)
        {
            s_preset = Presets[Math.Clamp(themeId, 0, Presets.Length - 1)];
            float a = MathHelper.ToRadians(s_preset.BeamAngle), side = s_preset.FromRight ? -1f : 1f;
            s_origin = new Vector2(s_preset.FromRight ? 800f : 0f, 480f);
            s_dir = new Vector2((float)Math.Cos(a) * side, -(float)Math.Sin(a));
            s_side = new Vector2(s_dir.Y * side, -s_dir.X * side); // hacia abajo y hacia el lado de la luz
            if (!Enabled) return;
            ground = Vector3.Max(ground * s_preset.Tint, new Vector3(MinAmbient));
            sprites *= Vector3.Lerp(Vector3.One, s_preset.Tint, 0.2f); // casi nada: los sprites conservan su color
        }

        /// <summary>1 con la iluminacion al 60 % o mas. Con el medidor bajo se queda en algo mas de la mitad: es la luz del
        /// mundo, no un destello; para quitarla se apaga la iluminacion dinamica.</summary>
        private static float Strength => 0.55f + 0.45f * Math.Min(1f, DisplayManager.Settings.LightingScale / 0.6f);

        private static float Band(in LightBand b, float along, float across)
        {
            float w = b.HalfWidth * (0.8f + Math.Max(0f, along) * 0.0006f); // se abre al alejarse
            float x = (across - b.Offset) / w;
            if (x <= -1f || x >= 1f) return 0f;
            float k = 1f - x * x;
            return b.Strength * k * k;
        }

        /// <summary>Intensidad del haz (0..1) en un punto del tablero.</summary>
        private static float BeamAt(Vector2 p)
        {
            Vector2 v = p - s_origin;
            float along = Vector2.Dot(v, s_dir), across = Vector2.Dot(v, s_side);
            float fade = Math.Max(0f, along) / 900f;
            return Math.Min(1f, Band(s_preset.Main, along, across) + Band(s_preset.Second, along, across)) / (1f + fade * fade);
        }

        /// <summary>Luz que anade el haz a un sprite del tablero.</summary>
        internal static Vector3 UnitLight(Vector2 pos) =>
            !Enabled || s_preset == null ? Vector3.Zero : s_preset.BeamColor * (BeamAt(pos) * s_preset.UnitLight * Strength);

        // ------------------------------------------------------------------ dibujo

        /// <summary>Lo llama DynamicLighting.DrawGround dentro de su DrawScope (muestreo lineal, World identidad).</summary>
        internal static void DrawGround(BasicEffect fx, GraphicsDevice gd)
        {
            if (!Enabled || s_preset == null) return;
            if (s_tex == null || s_tex.IsDisposed)
            {
                s_tex = new Texture2D(gd, TexW, TexH, false, SurfaceFormat.Color);
                s_uploaded = null;
            }
            if (s_uploaded != s_preset) Upload();
            if (s_idxCount == 0) return;
            // Respiracion muy lenta, casi imperceptible.
            float k = Strength * (0.96f + 0.04f * (float)Math.Sin(PcTime.Seconds * 0.45));
            var c = new Color(k, k, k, k);
            for (int i = 0; i < s_verts.Length; i++) s_verts[i].Color = c;
            gd.BlendState = BlendState.AlphaBlend;
            fx.Texture = s_tex;
            foreach (EffectPass pass in fx.CurrentTechnique.Passes)
            {
                pass.Apply();
                gd.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, s_verts, 0, s_verts.Length, s_idx, 0, s_idxCount / 3);
            }
            s_drawn = true;
        }

        // Rellena la textura del mundo (~37 000 pixeles, una vez al entrar). Alfa premultiplicado.
        private static void Upload()
        {
            s_pixels ??= new Color[TexW * TexH];
            uint noise = 2463534242;
            for (int y = 0; y < TexH; y++)
                for (int x = 0; x < TexW; x++)
                {
                    var p = new Vector2(X0 + (x + 0.5f) / TexW * (X1 - X0), Y1 - (y + 0.5f) / TexH * (Y1 - Y0));
                    float beam = BeamAt(p);
                    // Penumbra: crece hacia la esquina opuesta a la luz. Vineta: solo cerca de los bordes del tablero.
                    float along = Vector2.Dot(p - s_origin, s_dir) / 930f;
                    float shade = s_preset.Penumbra * Smooth(0.45f, 1.1f, along);
                    float ex = Math.Abs(p.X - 400f) / 400f, ey = Math.Abs(p.Y - 240f) / 240f;
                    shade += s_preset.EdgeVignette * Smooth(0.8f, 1.35f, (float)Math.Sqrt(ex * ex + ey * ey));
                    shade = Math.Min(0.6f, shade) * (1f - beam);
                    float light = beam * s_preset.BeamOpacity;
                    Vector3 rgb = s_preset.BeamColor * light + s_preset.ShadeColor * shade;
                    float a = 1f - (1f - shade) * (1f - light); // el haz funde hacia su color: lo claro no se quema, lo oscuro se ilumina
                    // Ruido de +-medio nivel: sin bandas visibles en los degradados suaves.
                    noise ^= noise << 13; noise ^= noise >> 17; noise ^= noise << 5;
                    float d = (noise & 0xFFFF) / 65535f;
                    s_pixels[y * TexW + x] = new Color((byte)(rgb.X * 255f + d), (byte)(rgb.Y * 255f + d), (byte)(rgb.Z * 255f + d), (byte)(a * 255f + d));
                }
            s_tex.SetData(s_pixels);
            s_uploaded = s_preset;
            BuildCells();
        }

        private static float CellX(int i) => QuadX0 + (QuadX1 - QuadX0) * i / CellsX;
        private static float CellY(int j) => QuadY1 + (QuadY0 - QuadY1) * j / CellsY;
        private static int Texel(float v, int size) => Math.Clamp((int)Math.Floor(v * size), 0, size - 1);

        private static void BuildCells()
        {
            for (int j = 0; j <= CellsY; j++)
                for (int i = 0; i <= CellsX; i++)
                    s_verts[j * (CellsX + 1) + i] = new VertexPositionColorTexture(new Vector3(CellX(i), CellY(j), 0f), Color.White,
                        new Vector2((CellX(i) - X0) / (X1 - X0), (Y1 - CellY(j)) / (Y1 - Y0)));
            s_idxCount = 0;
            for (int j = 0; j < CellsY; j++)
                for (int i = 0; i < CellsX; i++)
                {
                    int a = j * (CellsX + 1) + i, b = a + CellsX + 1;
                    // Texeles de la celda con uno de margen (el muestreo es lineal). Un nivel es solo el ruido.
                    int x0 = Math.Max(0, Texel(s_verts[a].TextureCoordinate.X, TexW) - 1), x1 = Math.Min(TexW - 1, Texel(s_verts[a + 1].TextureCoordinate.X, TexW) + 1);
                    int y0 = Math.Max(0, Texel(s_verts[a].TextureCoordinate.Y, TexH) - 1), y1 = Math.Min(TexH - 1, Texel(s_verts[b].TextureCoordinate.Y, TexH) + 1);
                    bool used = false;
                    for (int y = y0; y <= y1 && !used; y++)
                        for (int x = x0; x <= x1 && !used; x++) used = s_pixels[y * TexW + x].A > 1;
                    if (!used) continue;
                    s_idx[s_idxCount++] = (short)a; s_idx[s_idxCount++] = (short)(a + 1); s_idx[s_idxCount++] = (short)b;
                    s_idx[s_idxCount++] = (short)(a + 1); s_idx[s_idxCount++] = (short)(b + 1); s_idx[s_idxCount++] = (short)b;
                }
        }
        private static float Smooth(float a, float b, float x)
        {
            float t = MathHelper.Clamp((x - a) / (b - a), 0f, 1f);
            return t * t * (3f - 2f * t);
        }

        /// <summary>Suelta la textura (fin del juego o contexto grafico perdido); se crea de nuevo si hace falta.</summary>
        internal static void ReleaseGpu()
        {
            GpuResources.Drop(ref s_tex);
            s_uploaded = null;
        }

        // ------------------------------------------------------------------ motas

        /// <summary>Motas que debe haber ahora, segun el mundo y el medidor de particulas.</summary>
        internal static int TargetMotes => !Enabled || s_preset == null || !DynamicLighting.Enabled ? 0
            : Math.Clamp((int)(Math.Min(s_preset.Motes, MaxMotes) * DisplayManager.Settings.ParticleScale * Strength), 0, MaxMotes);

        /// <summary>Punto al azar dentro del haz y velocidad en la direccion de la luz.</summary>
        internal static void PlaceMote(Random rng, out Vector2 pos, out Vector2 vel)
        {
            LightBand b = rng.Next(3) == 0 ? s_preset.Second : s_preset.Main;
            pos = default;
            for (int tries = 0; tries < 6; tries++)
            {
                float along = 60f + (float)rng.NextDouble() * 780f;
                float across = b.Offset + ((float)rng.NextDouble() * 1.5f - 0.75f) * b.HalfWidth;
                pos = s_origin + s_dir * along + s_side * across;
                if (pos.X > -40f && pos.X < 840f && pos.Y > -20f && pos.Y < 470f) break;
            }
            vel = s_dir * (s_preset.MoteSpeed * (0.7f + 0.6f * (float)rng.NextDouble()));
        }
    }
}
