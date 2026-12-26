// Vida extra de los enemigos (normales, rapidos, voladores y jefes) segun la dificultad elegida.
//
// Se aplica UNA sola vez, en BattleScene.loadCurrentWave, sobre la vida final que el juego ya calculo para esa
// dificultad (archivo de oleadas de la dificultad + reducciones 0,7 / 0,85 del juego original). El resultado pasa
// a Enemy.createEnemy, que lo pone a la vez en maxHealth y currentHealth: la barra de vida arranca al 100 % exacto.
// No toca obstaculos del mapa (GameMapObject), ni el oro de los enemigos, ni el dano de las torres.
using System;

namespace DemonDefencePC
{
    public static class EnemyHealthScaling
    {
        /// <summary>Dificultad Facil (currentLevelDiffcult = 0): +20 %.</summary>
        public const float EasyMultiplier = 1.20f;
        /// <summary>Dificultad Media (currentLevelDiffcult = 1): +30 %.</summary>
        public const float MediumMultiplier = 1.30f;
        /// <summary>Dificultad Alta (currentLevelDiffcult = 2): +40 %.</summary>
        public const float HardMultiplier = 1.40f;
        /// <summary>Cualquier otro modo (no existe hoy): el valor intermedio.</summary>
        public const float OtherMultiplier = 1.30f;

        public static float MultiplierFor(int difficulty) => difficulty switch
        {
            0 => EasyMultiplier,
            1 => MediumMultiplier,
            2 => HardMultiplier,
            _ => OtherMultiplier,
        };

        /// <summary>Vida final con el aumento: redondeo normal y al menos +1 sobre la vida original.</summary>
        public static int Apply(int health, int difficulty)
        {
            if (health <= 0) return health;
            int scaled = (int)Math.Round(health * (double)MultiplierFor(difficulty), MidpointRounding.AwayFromZero);
            return Math.Max(health + 1, scaled);
        }
    }
}
