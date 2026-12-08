using System;
using System.Collections.Generic;

namespace ml_amt
{
    static internal class Settings
    {
        internal class SettingEvent<T>
        {
            event Action<T> m_action;
            public void AddListener(Action<T> p_listener) => m_action += p_listener;
            public void RemoveListener(Action<T> p_listener) => m_action -= p_listener;
            public void Invoke(T p_value) => m_action?.Invoke(p_value);
        }

        internal enum ModSetting
        {
            CrouchLimit,
            ProneLimit
        };

        static bool ms_ready = false;

        static MelonLoader.MelonPreferences_Category ms_category = null;
        static List<MelonLoader.MelonPreferences_Entry> ms_entries = null;

        static int ms_crouchLimit = 75;
        static int ms_proneLimit = 40;

        public static readonly SettingEvent<int> OnCrouchLimitChange = new SettingEvent<int>();
        public static readonly SettingEvent<int> OnProneLimitChange = new SettingEvent<int>();

        internal static void Init()
        {
            if(ms_ready)
                return;

            ms_category = MelonLoader.MelonPreferences.CreateCategory("AvatarMotionTweaker", null, true);

            ms_entries = new List<MelonLoader.MelonPreferences_Entry>()
            {
                ms_category.CreateEntry(ModSetting.CrouchLimit.ToString(), ms_crouchLimit),
                ms_category.CreateEntry(ModSetting.ProneLimit.ToString(), ms_proneLimit)
            };

            ms_crouchLimit = Math.Clamp((int)ms_entries[(int)ModSetting.CrouchLimit].BoxedValue, 0, 100);
            ms_proneLimit = Math.Clamp((int)ms_entries[(int)ModSetting.ProneLimit].BoxedValue, 0, 100);

            ms_ready = true;
        }

        static void UpdateEntry<T>(ModSetting p_setting, T p_value)
        {
            if(ms_entries != null)
                ms_entries[(int)p_setting].BoxedValue = p_value;
        }

        public static int CrouchLimit
        {
            get => ms_crouchLimit;
            set
            {
                ms_crouchLimit = Math.Clamp(value, 0, 100);
                OnCrouchLimitChange.Invoke(ms_crouchLimit);
                UpdateEntry(ModSetting.CrouchLimit, ms_crouchLimit);
            }
        }

        public static int ProneLimit
        {
            get => ms_proneLimit;
            set
            {
                ms_proneLimit = Math.Clamp(value, 0, 100);
                OnProneLimitChange.Invoke(ms_proneLimit);
                UpdateEntry(ModSetting.ProneLimit, ms_proneLimit);
            }
        }
    }
}
