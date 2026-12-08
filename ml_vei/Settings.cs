using System;
using System.Collections.Generic;

namespace ml_vei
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

        enum ModSetting
        {
            Gestures = 0,
            GripTrigger,
            AxisPriority
        }

        public enum PriorityAxis
        {
            Grip = 0,
            Trigger
        }

        static bool ms_ready = false;
        static MelonLoader.MelonPreferences_Category ms_category = null;
        static List<MelonLoader.MelonPreferences_Entry> ms_entries = null;

        static bool ms_gestures = true;
        static bool ms_gripTrigger = true;
        static PriorityAxis ms_axisPriority = PriorityAxis.Grip;

        public static readonly SettingEvent<bool> OnGesturesChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnGripTriggerChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<PriorityAxis> OnAxisPriorityChanged = new SettingEvent<PriorityAxis>();

        internal static void Init()
        {
            if(ms_ready)
                return;

            ms_category = MelonLoader.MelonPreferences.CreateCategory("ViveExtendedInput", null, true);

            ms_entries = new List<MelonLoader.MelonPreferences_Entry>()
            {
                ms_category.CreateEntry(ModSetting.Gestures.ToString(), ms_gestures),
                ms_category.CreateEntry(ModSetting.GripTrigger.ToString(), ms_gripTrigger),
                ms_category.CreateEntry(ModSetting.AxisPriority.ToString(), ms_axisPriority),
            };

            ms_gestures = (bool)ms_entries[(int)ModSetting.Gestures].BoxedValue;
            ms_gripTrigger = (bool)ms_entries[(int)ModSetting.GripTrigger].BoxedValue;
            ms_axisPriority = (PriorityAxis)ms_entries[(int)ModSetting.AxisPriority].BoxedValue;

            ms_ready = true;
        }

        static void UpdateEntry<T>(ModSetting p_setting, T p_value)
        {
            if(ms_entries != null)
                ms_entries[(int)p_setting].BoxedValue = p_value;
        }

        public static bool Gestures
        {
            get => ms_gestures;
            set
            {
                ms_gestures = value;
                OnGesturesChanged.Invoke(ms_gestures);
                UpdateEntry(ModSetting.Gestures, ms_gestures);
            }
        }

        public static bool GripTrigger
        {
            get => ms_gripTrigger;
            set
            {
                ms_gripTrigger = value;
                OnGripTriggerChanged.Invoke(ms_gripTrigger);
                UpdateEntry(ModSetting.GripTrigger, ms_gripTrigger);
            }
        }

        public static PriorityAxis AxisPriority
        {
            get => ms_axisPriority;
            set
            {
                ms_axisPriority = value;
                OnAxisPriorityChanged.Invoke(ms_axisPriority);
                UpdateEntry(ModSetting.AxisPriority, ms_axisPriority);
            }
        }
    }
}
