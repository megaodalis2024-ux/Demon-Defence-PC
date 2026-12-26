// Toques del frame actual, leidos UNA sola vez.
// En MonoGame cada TouchPanel.GetState() "consume" las transiciones: tras la primera llamada un toque Pressed pasa a
// Moved y uno Released desaparece. Si dos sistemas leen el panel en el mismo frame (menu de opciones y cocos2d),
// el segundo no ve los toques cortos. Todos deben leer aqui; Game1 llama a NewFrame() al empezar cada Update.
using Microsoft.Xna.Framework.Input.Touch;

namespace DemonDefencePC
{
    public static class TouchFrame
    {
        private static TouchCollection s_state;
        private static bool s_read;

        /// <summary>Empieza un frame nuevo: el siguiente Get() vuelve a leer el panel.</summary>
        public static void NewFrame() => s_read = false;

        /// <summary>Los toques de este frame (la misma coleccion para todos los que pregunten).</summary>
        public static TouchCollection Get()
        {
            if (!s_read)
            {
                s_state = TouchPanel.GetState();
                s_read = true;
            }
            return s_state;
        }
    }
}
