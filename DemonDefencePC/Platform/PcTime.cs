// Reloj comun de las animaciones visuales que no dependen del planificador de cocos2d (niebla de los bordes,
// luces que laten). Un solo Stopwatch para todo.
using System.Diagnostics;

namespace DemonDefencePC
{
    public static class PcTime
    {
        private static readonly Stopwatch s_clock = Stopwatch.StartNew();
        /// <summary>Segundos desde el arranque.</summary>
        public static double Seconds => s_clock.Elapsed.TotalSeconds;
    }
}
