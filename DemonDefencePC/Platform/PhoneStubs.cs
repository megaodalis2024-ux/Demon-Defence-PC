using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Xna.Framework;

namespace Microsoft.Xna.Framework.GamerServices
{
    public enum MessageBoxIcon { None, Error, Warning, Alert }

    internal sealed class GuideResult : IAsyncResult
    {
        public object Value;
        public object AsyncState { get; set; }
        public WaitHandle AsyncWaitHandle => null;
        public bool CompletedSynchronously => true;
        public bool IsCompleted => true;
    }

    public static class Guide
    {
#if !ANDROID
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);

        private const uint MB_OK = 0x0, MB_OKCANCEL = 0x1, MB_TOPMOST = 0x40000;
        private const int IDOK = 1;
#endif

        public static bool IsVisible => false;

        public static IAsyncResult BeginShowMessageBox(string title, string text, IEnumerable<string> buttons,
            int focusButton, MessageBoxIcon icon, AsyncCallback callback, object state)
        {
            int? choice = 0;
#if !ANDROID
            int count = buttons?.Count() ?? 1;
            try
            {
                int r = MessageBoxW(IntPtr.Zero, text, title, (count > 1 ? MB_OKCANCEL : MB_OK) | MB_TOPMOST);
                choice = r == IDOK ? 0 : 1;
            }
            catch (Exception)
            {
                choice = 0;
            }
#endif
            var result = new GuideResult { Value = choice, AsyncState = state };
            callback?.Invoke(result);
            return result;
        }

        public static int? EndShowMessageBox(IAsyncResult result) => (result as GuideResult)?.Value as int?;

        public static IAsyncResult BeginShowKeyboardInput(PlayerIndex player, string title, string description,
            string defaultText, AsyncCallback callback, object state)
        {
            var result = new GuideResult { Value = null, AsyncState = state };
            callback?.Invoke(result);
            return result;
        }

        public static string EndShowKeyboardInput(IAsyncResult result) => (result as GuideResult)?.Value as string;
    }
}

namespace Microsoft.Phone.Tasks
{
    public class MarketplaceDetailTask { public string ContentIdentifier { get; set; } public void Show() { } }
    public class MarketplaceReviewTask { public void Show() { } }
}

namespace Microsoft.Phone.Info
{
    public static class DeviceExtendedProperties
    {
        public static object GetValue(string name) => 0L;
    }
}