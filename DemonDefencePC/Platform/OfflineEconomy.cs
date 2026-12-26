// Economia offline: sin la tienda de pagos (OpenXLive), los diamantes salen solo de jugar.
//
// Coste total del juego original: desbloquear las 21 torres = 5.750 diamantes y subirlas todas a nivel
// maximo = 21 x (10 + 40 + 80) = 2.730. Total ~8.480. Jugando, el original daba como mucho ~1.900
// (recompensas de primera vez) mas un diamante por cada 150 enemigos; el resto habia que comprarlo.
//
// Con estos valores, superar los 90 niveles en las tres dificultades da del orden de 8.500 diamantes,
// y repetir niveles sigue dando premio, asi que todo se puede desbloquear y mejorar solo jugando.
using System;

namespace DemonDefencePC
{
    public static class OfflineEconomy
    {
        /// <summary>Probabilidad de que un enemigo suelte un diamante: 1 entre N (Easy, Normal, Hard).
        /// Original: 1 entre 150 en todas.</summary>
        public static readonly int[] EnemyDropOneIn = { 40, 30, 20 };

        /// <summary>Multiplicador de las recompensas de primera vez del nivel (superarlo, sin fugas,
        /// limpiar objetos y perfecto). Original: x1.</summary>
        public const int FirstTimeRewardMultiplier = 3;

        /// <summary>Premio por cada victoria, aunque el nivel ya estuviera superado. Original: 0.</summary>
        public static readonly int[] VictoryBonus = { 4, 6, 10 };

        public const string NotEnoughDiamondsMessage =
            "Diamantes insuficientes\n" +
            "Consíguelos jugando: cada victoria da diamantes (más en Normal y Hard).\n" +
            "Los enemigos a veces sueltan alguno y repetir niveles también suma.";

        private static readonly Random s_random = new Random();

        private static int Clamp(int difficulty) => Math.Max(0, Math.Min(2, difficulty));

        /// <summary>Sustituye a Constants.isLuckyEx(1, 150) al morir un enemigo.</summary>
        public static bool RollEnemyDrop(int difficulty)
        {
            lock (s_random)
            {
                return s_random.Next(EnemyDropOneIn[Clamp(difficulty)]) == 0;
            }
        }

        /// <summary>Diamantes al ganar: recompensas de primera vez multiplicadas + premio por victoria.</summary>
        public static int LevelReward(int originalFirstTimeRewards, int difficulty)
        {
            return originalFirstTimeRewards * FirstTimeRewardMultiplier + VictoryBonus[Clamp(difficulty)];
        }
    }
}
