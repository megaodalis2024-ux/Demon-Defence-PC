// Opciones graficas del port de PC. Se guardan en settings.json junto al ejecutable.
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DemonDefencePC
{
    public enum WindowMode { Windowed, Borderless, Fullscreen }
    public enum AspectMode { Original, Stretch }
    public enum TextureFilterMode { Smooth, Sharp }
    public enum CameraMode { Classic2D, Tilted25D }
    public enum VfxQuality { Classic, High, Ultra }
    public enum DofMode { Off, Subtle, Cinematic }
    public enum MotionBlurMode { Off, Light, High }
    public enum BorderSceneryMode { Thematic, SimpleGround, Off }
    public enum RenderQualityProfile { Clean60, Balanced, Ultra }

    public class GraphicsSettings
    {
        /// <summary>Resoluciones ofrecidas. (0,0) significa "nativa del monitor".</summary>
        public static readonly (int W, int H)[] Resolutions =
        {
            (1280, 720), (1600, 960), (1920, 1080), (2560, 1440), (0, 0)
        };

        public static readonly int[] FpsLimits = { 60, 120, 144, 165, 0 }; // 0 = ilimitado
        public static readonly int[] MsaaLevels = { 0, 2, 4, 8 };

        public int ResolutionWidth { get; set; } = 1280;
        public int ResolutionHeight { get; set; } = 720;
        public WindowMode WindowMode { get; set; } = WindowMode.Windowed;

        /// <summary>Modo al que vuelve F11 / Alt+Enter desde ventana (el ultimo de pantalla completa usado).</summary>
        public WindowMode LastFullscreenMode { get; set; } = WindowMode.Fullscreen;
        public AspectMode AspectMode { get; set; } = AspectMode.Original;
        public int FpsLimit { get; set; } = 60;
        public bool VSync { get; set; } = true;
        public TextureFilterMode TextureFilter { get; set; } = TextureFilterMode.Smooth;
        public int Msaa { get; set; } = 2;
        public bool Bloom { get; set; } = false;
        public bool Shadows { get; set; } = false;
        public CameraMode CameraMode { get; set; } = CameraMode.Classic2D;

        /// <summary>Usar reemplazos PNG de ContentHD/ cuando existan (sin carpeta no cambia nada).</summary>
        public bool HdTextures { get; set; } = true;

        /// <summary>Iluminacion dinamica con rebote de luz en las batallas.</summary>
        public bool DynamicLighting { get; set; } = true;

        /// <summary>Particulas de disparo/impacto: Clasico (solo las del juego), Alto, Ultra (fisica completa).</summary>
        public VfxQuality VfxParticles { get; set; } = VfxQuality.Ultra;

        /// <summary>Profundidad de campo estilo diorama (solo con la camara 2.5D en batalla).</summary>
        public DofMode DepthOfField { get; set; } = DofMode.Subtle;

        /// <summary>Desenfoque de movimiento solo en lo que se mueve rapido.</summary>
        public MotionBlurMode MotionBlur { get; set; } = MotionBlurMode.Light;

        /// <summary>Entorno en los margenes del tablero con la camara 2.5D (escenario tematico, suelo simple o telon plano).</summary>
        public BorderSceneryMode BorderScenery { get; set; } = BorderSceneryMode.Thematic;

        /// <summary>Aligera los efectos solo mientras la grafica no da abasto (ver LoadGovernor).</summary>
        public bool AutoPerformance { get; set; } = true;

        /// <summary>Contador de FPS en tiempo real abajo a la izquierda (desactivado por defecto).</summary>
        public bool ShowFps { get; set; } = false;

        /// <summary>Perfil de escalado para AO de contacto, reflejos tipo path tracing y VFX ambientales.</summary>
        public RenderQualityProfile RenderProfile { get; set; } = RenderQualityProfile.Ultra;

        /// <summary>Version interna del perfil (permite migrar una sola vez desde el antiguo AndroidSafeMode a 2.5D).</summary>
        public int SettingsVersion { get; set; } = 0;

        /// <summary>Medidores en porcentaje (0..150 %, pasos de 10 %, 100 = estandar) para PC y Android.</summary>
        public int LightingLevel { get; set; } = 100;
        public int DofLevel { get; set; } = 100;
        public int ParticleLevel { get; set; } = 100;

        [JsonIgnore] public float LightingScale => LightingLevel / 100f;
        [JsonIgnore] public float DofScale => DofLevel / 100f;
        [JsonIgnore] public float ParticleScale => ParticleLevel / 100f;

        [JsonIgnore]
        public bool UsesNativeResolution => ResolutionWidth == 0 || ResolutionHeight == 0;

        [JsonIgnore]
        #if ANDROID
        public static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "settings.json");
#else
        public static string FilePath => Path.Combine(AppContext.BaseDirectory, "settings.json");
#endif

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static GraphicsSettings Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var s = JsonSerializer.Deserialize<GraphicsSettings>(File.ReadAllText(FilePath), JsonOptions);
                    if (s != null)
                    {
#if ANDROID
                        if (s.SettingsVersion < 2)
                        {
                            ApplyAndroid25DDefaults(s);
                            s.SettingsVersion = 2;
                            s.Validate();
                            s.Save();
                            return s;
                        }
#endif
                        s.Validate();
                        return s;
                    }
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine("settings.json no valido, se usan valores por defecto: " + e.Message);
            }
            var defaults = new GraphicsSettings();
#if ANDROID
            ApplyAndroid25DDefaults(defaults);
            defaults.SettingsVersion = 2;
#else
            defaults.SettingsVersion = 2;
#endif
            defaults.Validate();
            defaults.Save();
            return defaults;
        }

#if ANDROID
        private static void ApplyAndroid25DDefaults(GraphicsSettings s)
        {
            s.WindowMode = WindowMode.Fullscreen;
            s.LastFullscreenMode = WindowMode.Fullscreen;
            s.ResolutionWidth = 0;
            s.ResolutionHeight = 0;
            s.Msaa = 0;
            s.CameraMode = CameraMode.Tilted25D;
            s.BorderScenery = BorderSceneryMode.Thematic;
            s.DynamicLighting = true;
            s.Shadows = true;
            s.Bloom = true;
            s.DepthOfField = DofMode.Subtle;
            s.VfxParticles = VfxQuality.High;
            s.MotionBlur = MotionBlurMode.Off;
            s.RenderProfile = RenderQualityProfile.Balanced;
            s.ShowFps = true;
        }
#endif

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)); // en Android la carpeta Documents no existe al instalar
                File.WriteAllText(FilePath, JsonSerializer.Serialize(this, JsonOptions));
            }
            catch (Exception e)
            {
                Console.Error.WriteLine("No se pudo guardar settings.json: " + e.Message);
            }
        }

        /// <summary>Corrige valores fuera de rango (por ejemplo si se edita el JSON a mano).</summary>
        public void Validate()
        {
            if (!Resolutions.Any(r => r.W == ResolutionWidth && r.H == ResolutionHeight))
            {
                ResolutionWidth = 1280;
                ResolutionHeight = 720;
            }
            if (!FpsLimits.Contains(FpsLimit)) FpsLimit = 60;
            if (!MsaaLevels.Contains(Msaa)) Msaa = 0;
            if (!Enum.IsDefined(WindowMode)) WindowMode = WindowMode.Windowed;
            if (!Enum.IsDefined(LastFullscreenMode) || LastFullscreenMode == WindowMode.Windowed) LastFullscreenMode = WindowMode.Fullscreen;
            if (!Enum.IsDefined(AspectMode)) AspectMode = AspectMode.Original;
            if (!Enum.IsDefined(TextureFilter)) TextureFilter = TextureFilterMode.Smooth;
            if (!Enum.IsDefined(CameraMode)) CameraMode = CameraMode.Classic2D;
            if (!Enum.IsDefined(VfxParticles)) VfxParticles = VfxQuality.Ultra;
            if (!Enum.IsDefined(DepthOfField)) DepthOfField = DofMode.Subtle;
            if (!Enum.IsDefined(MotionBlur)) MotionBlur = MotionBlurMode.Light;
            if (!Enum.IsDefined(BorderScenery)) BorderScenery = BorderSceneryMode.Thematic;
            if (!Enum.IsDefined(RenderProfile)) RenderProfile = RenderQualityProfile.Ultra;
            LightingLevel = Math.Clamp((int)Math.Round(LightingLevel / 10.0) * 10, 0, 150);
            DofLevel = Math.Clamp((int)Math.Round(DofLevel / 10.0) * 10, 0, 150);
            ParticleLevel = Math.Clamp((int)Math.Round(ParticleLevel / 10.0) * 10, 0, 150);
#if ANDROID
            WindowMode = WindowMode.Fullscreen;
            LastFullscreenMode = WindowMode.Fullscreen;
            ResolutionWidth = 0;
            ResolutionHeight = 0;
            Msaa = 0;
            if (AndroidSafeMode) ApplyAndroidSafeMode();
#endif
        }

#if ANDROID
        /// <summary>Modo seguro del port Android (desactivado: Android ya corre el perfil 2.5D Balanced a 60 FPS).</summary>
        public const bool AndroidSafeMode = false;

        private void ApplyAndroidSafeMode()
        {
            WindowMode = WindowMode.Fullscreen;        // la Activity siempre ocupa la pantalla
            LastFullscreenMode = WindowMode.Fullscreen;
            ResolutionWidth = 0; ResolutionHeight = 0; // nativa del movil
            AspectMode = AspectMode.Original;
            FpsLimit = 60;
            VSync = true;
            Msaa = 0;
            Bloom = false;
            Shadows = false;
            CameraMode = CameraMode.Classic2D;
            DynamicLighting = false;
            VfxParticles = VfxQuality.Classic;
            DepthOfField = DofMode.Off;
            // Motion blur no se fuerza: es barato (estelas por sprite) y el jugador puede activarlo en Opciones.
            BorderScenery = BorderSceneryMode.Off;
        }
#endif
    }
}
