using System;
using System.Collections.Generic;
using UnityEngine;

namespace ml_lme
{
    internal static class Settings
    {
        internal class SettingEvent<T>
        {
            event Action<T> m_action;
            public void AddListener(Action<T> p_listener) => m_action += p_listener;
            public void RemoveListener(Action<T> p_listener) => m_action -= p_listener;
            public void Invoke(T p_value) => m_action?.Invoke(p_value);
        }

        public enum LeapTrackingMode
        {
            Screentop = 0,
            Desktop,
            HMD
        }

        enum ModSetting
        {
            Enabled,
            DesktopOffset,
            FingersOnly,
            ModelVisibility,
            TrackingMode,
            RootAngle,
            HeadAttach,
            HeadOffset,
            TrackElbows,
            Interaction,
            Gestures,
            InteractThreadhold,
            GripThreadhold,
            VisualHands,
            MechanimFilter
        };

        static bool ms_ready = false;
        static MelonLoader.MelonPreferences_Category ms_category = null;
        static List<MelonLoader.MelonPreferences_Entry> ms_entries = null;

        static bool ms_enabled = true;
        static Vector3 ms_desktopOffset = new Vector3(0f, -0.45f, 0.3f);
        static bool ms_fingersOnly = false;
        static bool ms_modelVisibility = false;
        static LeapTrackingMode ms_trackingMode = LeapTrackingMode.Desktop;
        static Vector3 ms_rootAngle = Vector3.zero;
        static bool ms_headAttach = false;
        static Vector3 ms_headOffset = new Vector3(0f, -0.3f, 0.15f);
        static bool ms_trackElbows = true;
        static bool ms_interaction = true;
        static bool ms_gestures = false;
        static float ms_interactThreadhold = 0.8f;
        static float ms_gripThreadhold = 0.4f;
        static bool ms_visualHands = false;


        public static readonly SettingEvent<bool> OnEnabledChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<Vector3> OnDesktopOffsetChanged = new SettingEvent<Vector3>();
        public static readonly SettingEvent<bool> OnFingersOnlyChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnModelVisibilityChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<LeapTrackingMode> OnTrackingModeChanged = new SettingEvent<LeapTrackingMode>();
        public static readonly SettingEvent<Vector3> OnRootAngleChanged = new SettingEvent<Vector3>();
        public static readonly SettingEvent<bool> OnHeadAttachChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<Vector3> OnHeadOffsetChanged = new SettingEvent<Vector3>();
        public static readonly SettingEvent<bool> OnTrackElbowsChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnInteractionChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnGesturesChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<float> OnInteractThreadholdChanged = new SettingEvent<float>();
        public static readonly SettingEvent<float> OnGripThreadholdChanged = new SettingEvent<float>();
        public static readonly SettingEvent<bool> OnVisualHandsChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnMechanimFilterChanged = new SettingEvent<bool>();

        internal static void Init()
        {
            if(ms_ready)
                return;

            ms_category = MelonLoader.MelonPreferences.CreateCategory("LeapMotionExtension", null, true);

            ms_entries = new List<MelonLoader.MelonPreferences_Entry>()
            {
                ms_category.CreateEntry(ModSetting.Enabled.ToString(), ms_enabled),
                ms_category.CreateEntry(ModSetting.DesktopOffset.ToString(), ms_desktopOffset),
                ms_category.CreateEntry(ModSetting.FingersOnly.ToString(), ms_fingersOnly),
                ms_category.CreateEntry(ModSetting.ModelVisibility.ToString(), ms_modelVisibility),
                ms_category.CreateEntry(ModSetting.TrackingMode.ToString(), ms_trackingMode),
                ms_category.CreateEntry(ModSetting.RootAngle.ToString(), ms_rootAngle),
                ms_category.CreateEntry(ModSetting.HeadAttach.ToString(), ms_headAttach),
                ms_category.CreateEntry(ModSetting.HeadOffset.ToString(), ms_headOffset),
                ms_category.CreateEntry(ModSetting.TrackElbows.ToString(), ms_trackElbows),
                ms_category.CreateEntry(ModSetting.Interaction.ToString(), ms_interaction),
                ms_category.CreateEntry(ModSetting.Gestures.ToString(), ms_gestures),
                ms_category.CreateEntry(ModSetting.InteractThreadhold.ToString(), ms_interactThreadhold),
                ms_category.CreateEntry(ModSetting.GripThreadhold.ToString(), ms_gripThreadhold),
                ms_category.CreateEntry(ModSetting.VisualHands.ToString(), ms_visualHands)
            };

            ms_enabled = (bool)ms_entries[(int)ModSetting.Enabled].BoxedValue;
            ms_desktopOffset = (Vector3)ms_entries[(int)ModSetting.DesktopOffset].BoxedValue;
            ms_fingersOnly = (bool)ms_entries[(int)ModSetting.FingersOnly].BoxedValue;
            ms_modelVisibility = (bool)ms_entries[(int)ModSetting.ModelVisibility].BoxedValue;
            ms_trackingMode = (LeapTrackingMode)ms_entries[(int)ModSetting.TrackingMode].BoxedValue;
            ms_rootAngle = (Vector3)ms_entries[(int)ModSetting.RootAngle].BoxedValue;
            ms_headAttach = (bool)ms_entries[(int)ModSetting.HeadAttach].BoxedValue;
            ms_headOffset = (Vector3)ms_entries[(int)ModSetting.HeadOffset].BoxedValue;
            ms_trackElbows = (bool)ms_entries[(int)ModSetting.TrackElbows].BoxedValue;
            ms_interaction = (bool)ms_entries[(int)ModSetting.Interaction].BoxedValue;
            ms_gestures = (bool)ms_entries[(int)ModSetting.Gestures].BoxedValue;
            ms_interactThreadhold = (float)ms_entries[(int)ModSetting.InteractThreadhold].BoxedValue;
            ms_gripThreadhold = (float)ms_entries[(int)ModSetting.GripThreadhold].BoxedValue;
            ms_visualHands = (bool)ms_entries[(int)ModSetting.VisualHands].BoxedValue;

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

        public static Vector3 DesktopOffset
        {
            get => ms_desktopOffset;
            set
            {
                ms_desktopOffset = value;
                OnDesktopOffsetChanged.Invoke(ms_desktopOffset);
                UpdateEntry(ModSetting.DesktopOffset, ms_desktopOffset);
            }
        }

        public static bool FingersOnly
        {
            get => ms_fingersOnly;
            set
            {
                ms_fingersOnly = value;
                OnFingersOnlyChanged.Invoke(ms_fingersOnly);
                UpdateEntry(ModSetting.FingersOnly, ms_fingersOnly);
            }
        }

        public static bool ModelVisibility 
        {
            get => ms_modelVisibility;
            set
            {
                ms_modelVisibility = value;
                OnModelVisibilityChanged.Invoke(ms_modelVisibility);
                UpdateEntry(ModSetting.ModelVisibility, ms_modelVisibility);
            }
        }

        public static LeapTrackingMode TrackingMode
        {
            get => ms_trackingMode;
            set
            {
                ms_trackingMode = value;
                OnTrackingModeChanged.Invoke(ms_trackingMode);
                UpdateEntry(ModSetting.TrackingMode, ms_trackingMode);
            }
        }

        public static Vector3 RootAngle
        {
            get => ms_rootAngle;
            set
            {
                ms_rootAngle = value;
                OnRootAngleChanged.Invoke(ms_rootAngle);
                UpdateEntry(ModSetting.RootAngle, ms_rootAngle);
            }
        }

        public static bool HeadAttach
        {
            get => ms_headAttach;
            set
            {
                ms_headAttach = value;
                OnHeadAttachChanged.Invoke(ms_headAttach);
                UpdateEntry(ModSetting.HeadAttach, ms_headAttach);
            }
        }

        public static Vector3 HeadOffset
        {
            get => ms_headOffset;
            set
            {
                ms_headOffset = value;
                OnHeadOffsetChanged.Invoke(ms_headOffset);
                UpdateEntry(ModSetting.HeadOffset, ms_headOffset);
            }
        }

        public static bool TrackElbows
        {
            get => ms_trackElbows;
            set
            {
                ms_trackElbows = value;
                OnTrackElbowsChanged.Invoke(ms_trackElbows);
                UpdateEntry(ModSetting.TrackElbows, ms_trackElbows);
            }
        }

        public static bool Interaction
        {
            get => ms_interaction;
            set
            {
                ms_interaction = value;
                OnInteractionChanged.Invoke(ms_interaction);
                UpdateEntry(ModSetting.Interaction, ms_interaction);
            }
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

        public static float InteractThreadhold
        {
            get => ms_interactThreadhold;
            set
            {
                ms_interactThreadhold = value;
                OnInteractThreadholdChanged.Invoke(ms_interactThreadhold);
                UpdateEntry(ModSetting.InteractThreadhold, ms_interactThreadhold);
            }
        }

        public static float GripThreadhold
        {
            get => ms_gripThreadhold;
            set
            {
                ms_gripThreadhold = value;
                OnGripThreadholdChanged.Invoke(ms_gripThreadhold);
                UpdateEntry(ModSetting.GripThreadhold, ms_gripThreadhold);
            }
        }

        public static bool VisualHands
        {
            get => ms_visualHands;
            set
            {
                ms_visualHands = value;
                OnVisualHandsChanged.Invoke(ms_visualHands);
                UpdateEntry(ModSetting.VisualHands, ms_visualHands);
            }
        }
    }
}
