using System;
using System.Collections.Generic;
using UnityEngine;

namespace ml_pam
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
            Enabled = 0,
            GrabOffset,
            LeadHand,
            HandsExtension,
            ExtensionSpeed,
            LeftHandKey,
            RightHandKey
        }
        public enum LeadHand
        {
            Left = 0,
            Right,
            Both
        }

        static bool ms_ready = false;
        static MelonLoader.MelonPreferences_Category ms_category = null;
        static List<MelonLoader.MelonPreferences_Entry> ms_entries = null;

        static bool ms_enabled = true;
        static float ms_grabOffset = 0.5f;
        static LeadHand ms_leadHand = LeadHand.Right;
        static bool ms_handsExtension = true;
        static float ms_extensionSpeed = 3f;
        static KeyCode ms_leftHandKey = KeyCode.Q;
        static KeyCode ms_rightHandKey = KeyCode.E;

        public static readonly SettingEvent<bool> OnEnabledChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<float> OnGrabOffsetChanged = new SettingEvent<float>();
        public static readonly SettingEvent<LeadHand> OnLeadingHandChanged = new SettingEvent<LeadHand>();
        public static readonly SettingEvent<bool> OnHandsExtensionChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<float> OnExtensionSpeedChanged = new SettingEvent<float>();
        public static readonly SettingEvent<KeyCode> OnLeftHandKeyChanged = new SettingEvent<KeyCode>();
        public static readonly SettingEvent<KeyCode> OnRightHandKeyChanged = new SettingEvent<KeyCode>();

        internal static void Init()
        {
            if(ms_ready)
                return;

            ms_category = MelonLoader.MelonPreferences.CreateCategory("PickupArmMovement", "Pickup Arm Movement");

            ms_entries = new List<MelonLoader.MelonPreferences_Entry>()
            {
                ms_category.CreateEntry(ModSetting.Enabled.ToString(), ms_enabled, null, null, true),
                ms_category.CreateEntry(ModSetting.GrabOffset.ToString(), ms_grabOffset, null, null, true),
                ms_category.CreateEntry(ModSetting.LeadHand.ToString(), ms_leadHand, null, null, true),
                ms_category.CreateEntry(ModSetting.HandsExtension.ToString(), ms_handsExtension, null, null, true),
                ms_category.CreateEntry(ModSetting.ExtensionSpeed.ToString(), ms_extensionSpeed, null, null, true),
                ms_category.CreateEntry(ModSetting.LeftHandKey.ToString(), ms_leftHandKey, "Left hand key"),
                ms_category.CreateEntry(ModSetting.RightHandKey.ToString(), ms_rightHandKey, "Right hand key")
            };

            ms_entries[(int)ModSetting.LeftHandKey].OnEntryValueChangedUntyped.Subscribe(OnMelonSettingSave_LeftHandKey);
            ms_entries[(int)ModSetting.RightHandKey].OnEntryValueChangedUntyped.Subscribe(OnMelonSettingSave_RightHandKey);

            ms_enabled = (bool)ms_entries[(int)ModSetting.Enabled].BoxedValue;
            ms_grabOffset = (float)ms_entries[(int)ModSetting.GrabOffset].BoxedValue;
            ms_leadHand = (LeadHand)ms_entries[(int)ModSetting.LeadHand].BoxedValue;
            ms_handsExtension = (bool)ms_entries[(int)ModSetting.HandsExtension].BoxedValue;
            ms_extensionSpeed = Math.Clamp((float)ms_entries[(int)ModSetting.ExtensionSpeed].BoxedValue, 1f, 50f);
            ms_leftHandKey = (KeyCode)ms_entries[(int)ModSetting.LeftHandKey].BoxedValue;
            ms_rightHandKey = (KeyCode)ms_entries[(int)ModSetting.RightHandKey].BoxedValue;

            ms_ready = true;
        }

        static void UpdateEntry<T>(ModSetting p_setting, T p_value)
        {
            if(ms_entries != null)
                ms_entries[(int)p_setting].BoxedValue = p_value;
        }

        // Controlable with Mowods or UIExtensionKit
        static void OnMelonSettingSave_LeftHandKey(object p_oldValue, object p_newValue)
        {
            try
            {
                if(p_newValue is KeyCode code)
                {
                    ms_leftHandKey = code;
                    OnLeftHandKeyChanged.Invoke(LeftHandKey);
                }
            }
            catch(Exception e)
            {
                MelonLoader.MelonLogger.Error(e);
            }
        }

        // Controlable with Mowods or UIExtensionKit
        static void OnMelonSettingSave_RightHandKey(object p_oldValue, object p_newValue)
        {
            try
            {
                if(p_newValue is KeyCode code)
                {
                    ms_rightHandKey = code;
                    OnRightHandKeyChanged.Invoke(RightHandKey);
                }
            }
            catch(Exception e)
            {
                MelonLoader.MelonLogger.Error(e);
            }
        }

        // Settings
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

        public static float GrabOffset
        {
            get => ms_grabOffset;
            set
            {
                ms_grabOffset = value;
                OnGrabOffsetChanged.Invoke(ms_grabOffset);
                UpdateEntry(ModSetting.GrabOffset, ms_grabOffset);
            }
        }

        public static LeadHand LeadingHand
        {
            get => ms_leadHand;
            set
            {
                ms_leadHand = value;
                OnLeadingHandChanged.Invoke(ms_leadHand);
                UpdateEntry(ModSetting.LeadHand, ms_leadHand);
            }
        }

        public static bool HandsExtension
        {
            get => ms_handsExtension;
            set
            {
                ms_handsExtension = value;
                OnHandsExtensionChanged.Invoke(ms_handsExtension);
                UpdateEntry(ModSetting.HandsExtension, ms_handsExtension);
            }
        }

        public static float ExtensionSpeed
        {
            get => ms_extensionSpeed;
            set
            {
                ms_extensionSpeed = Mathf.Clamp(value, 1f, 50f);
                OnExtensionSpeedChanged.Invoke(ms_extensionSpeed);
                UpdateEntry(ModSetting.ExtensionSpeed, ms_extensionSpeed);
            }
        }

        public static KeyCode LeftHandKey
        {
            get => ms_leftHandKey;
            set
            {
                ms_leftHandKey = value;
                OnLeftHandKeyChanged.Invoke(ms_leftHandKey);
                UpdateEntry(ModSetting.LeftHandKey, ms_leftHandKey);
            }
        }

        public static KeyCode RightHandKey
        {
            get => ms_rightHandKey;
            set
            {
                ms_rightHandKey = value;
                OnRightHandKeyChanged.Invoke(ms_rightHandKey);
                UpdateEntry(ModSetting.RightHandKey, ms_rightHandKey);
            }
        }
    }
}
