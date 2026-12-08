using System;
using System.Collections.Generic;

namespace ml_vpc
{
    static class Settings
    {
        internal class SettingEvent<T>
        {
            event Action<T> m_action;
            public void AddListener(Action<T> p_listener) => m_action += p_listener;
            public void RemoveListener(Action<T> p_listener) => m_action -= p_listener;
            public void Invoke(T p_value) => m_action?.Invoke(p_value);
        }

        public enum CookieMode
        {
            File = 0,
            BrowserFirefox,
            BrowserBrave,
            BrowserChrome, // This one might not work
            BrowserChromium,
            BrowserEdge,
            BrowserOpera,
            BrowserSafari,
            BrowserVivaldi,
            BrowserWhale,
        }

        private enum ModSetting
        {
            Enabled = 0,
            Mode,
        }

        static bool ms_ready = false;
        static MelonLoader.MelonPreferences_Category ms_category = null;
        static List<MelonLoader.MelonPreferences_Entry> ms_entries = null;

        static bool ms_enabled = true;
        static CookieMode ms_cookieMode = CookieMode.File;

        public static readonly SettingEvent<bool> OnEnabledChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<CookieMode> OnModeChanged = new SettingEvent<CookieMode>();

        internal static void Init()
        {
            if(ms_ready)
                return;

            ms_category = MelonLoader.MelonPreferences.CreateCategory("VideoPlayerCookies", null, true);
            ms_entries = new List<MelonLoader.MelonPreferences_Entry>()
            {
                ms_category.CreateEntry(nameof(ModSetting.Enabled), ms_enabled),
                ms_category.CreateEntry(nameof(ModSetting.Mode), ms_cookieMode),
            };

            ms_enabled = (bool)ms_entries[(int)ModSetting.Enabled].BoxedValue;
            ms_cookieMode = (CookieMode)ms_entries[(int)ModSetting.Mode].BoxedValue;

            ms_ready = true;
        }

        static void UpdateEntry<T>(ModSetting p_setting, T p_value)
        {
            if(ms_entries != null)
                ms_entries[(int)p_setting].BoxedValue = p_value;
        }

        public static bool Enabled
        {
            get => ms_enabled;
            set
            {
                ms_enabled = value;
                OnEnabledChanged.Invoke(ms_enabled);
                UpdateEntry(ModSetting.Enabled, ms_enabled);
            }
        }

        public static CookieMode Mode
        {
            get => ms_cookieMode;
            set
            {
                ms_cookieMode = value;
                OnModeChanged.Invoke(ms_cookieMode);
                UpdateEntry(ModSetting.Mode, ms_cookieMode);
            }
        }
    }
}
