using System;
using System.Collections.Generic;

namespace ml_pmc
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

        public enum ModSetting
        {
            CopyPosition,
            CopyRotation,
            CopyGestures,
            LookAtMix,
            MirrorPose,
            MirrorPosition,
            MirrorRotation
        }

        static bool ms_ready = false;
        static MelonLoader.MelonPreferences_Category ms_category = null;
        static List<MelonLoader.MelonPreferences_Entry> ms_entries = null;

        static bool ms_copyPosition = true;
        static bool ms_copyRotation = true;
        static bool ms_copyGestrues = true;
        static bool ms_lookAtMix = true;
        static bool ms_mirrorPose = false;
        static bool ms_mirrorPosition = false;
        static bool ms_mirrorRotation = false;

        public static readonly SettingEvent<bool> OnCopyPositionChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnCopyRotationChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnCopyGesturesChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnLookAtMixChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnMirrorPoseChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnMirrorPositionChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnMirrorRotationChanged = new SettingEvent<bool>();

        internal static void Init()
        {
            if(ms_ready)
                return;

            ms_category = MelonLoader.MelonPreferences.CreateCategory("PlayerMovementCopycat", null, true);
            ms_entries = new List<MelonLoader.MelonPreferences_Entry>()
            {
                ms_category.CreateEntry(ModSetting.CopyPosition.ToString(), ms_copyPosition),
                ms_category.CreateEntry(ModSetting.CopyRotation.ToString(), ms_copyRotation),
                ms_category.CreateEntry(ModSetting.CopyGestures.ToString(), ms_copyGestrues),
                ms_category.CreateEntry(ModSetting.LookAtMix.ToString(), ms_lookAtMix),
                ms_category.CreateEntry(ModSetting.MirrorPose.ToString(), ms_mirrorPose),
                ms_category.CreateEntry(ModSetting.MirrorPosition.ToString(), ms_mirrorPosition),
                ms_category.CreateEntry(ModSetting.MirrorRotation.ToString(), ms_mirrorRotation),
            };

            ms_copyPosition = (bool)ms_entries[(int)ModSetting.CopyPosition].BoxedValue;
            ms_copyRotation = (bool)ms_entries[(int)ModSetting.CopyRotation].BoxedValue;
            ms_copyGestrues = (bool)ms_entries[(int)ModSetting.CopyGestures].BoxedValue;
            ms_lookAtMix = (bool)ms_entries[(int)ModSetting.LookAtMix].BoxedValue;
            ms_mirrorPose = (bool)ms_entries[(int)ModSetting.MirrorPose].BoxedValue;
            ms_mirrorPosition = (bool)ms_entries[(int)ModSetting.MirrorPosition].BoxedValue;
            ms_mirrorRotation = (bool)ms_entries[(int)ModSetting.MirrorRotation].BoxedValue;

            ms_ready = true;
        }

        static void UpdateEntry<T>(ModSetting p_setting, T p_value)
        {
            if(ms_entries != null)
                ms_entries[(int)p_setting].BoxedValue = p_value;
        }

        public static bool CopyPosition
        {
            get => ms_copyPosition;
            set
            {
                ms_copyPosition = value;
                OnCopyPositionChanged.Invoke(ms_copyPosition);
                UpdateEntry(ModSetting.CopyPosition, ms_copyPosition);
            }
        }

        public static bool CopyRotation
        {
            get => ms_copyRotation;
            set
            {
                ms_copyRotation = value;
                OnCopyRotationChanged.Invoke(ms_copyRotation);
                UpdateEntry(ModSetting.CopyRotation, ms_copyRotation);
            }
        }

        public static bool CopyGestures
        {
            get => ms_copyGestrues;
            set
            {
                ms_copyGestrues = value;
                OnCopyGesturesChanged.Invoke(ms_copyGestrues);
                UpdateEntry(ModSetting.CopyGestures, ms_copyGestrues);
            }
        }

        public static bool LookAtMix
        {
            get => ms_lookAtMix;
            set
            {
                ms_lookAtMix = value;
                OnLookAtMixChanged.Invoke(ms_lookAtMix);
                UpdateEntry(ModSetting.LookAtMix, ms_lookAtMix);
            }
        }

        public static bool MirrorPose
        {
            get => ms_mirrorPose;
            set
            {
                ms_mirrorPose = value;
                OnMirrorPoseChanged.Invoke(ms_mirrorPose);
                UpdateEntry(ModSetting.MirrorPose, ms_mirrorPose);
            }
        }

        public static bool MirrorPosition
        {
            get => ms_mirrorPosition;
            set
            {
                ms_mirrorPosition = value;
                OnMirrorPositionChanged.Invoke(ms_mirrorPosition);
                UpdateEntry(ModSetting.MirrorPosition, ms_mirrorPosition);
            }
        }

        public static bool MirrorRotation
        {
            get => ms_mirrorRotation;
            set
            {
                ms_mirrorRotation = value;
                OnMirrorRotationChanged.Invoke(ms_mirrorRotation);
                UpdateEntry(ModSetting.MirrorRotation, ms_mirrorRotation);
            }
        }
    }
}
