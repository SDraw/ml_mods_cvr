using System;
using System.Collections.Generic;
using UnityEngine;

namespace ml_prm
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
            Hotkey = 0,
            HotkeyKey,
            VelocityMultiplier,
            MovementDrag,
            AngularDrag,
            Gravity,
            PointersReaction,
            CombatReaction,
            AutoRecover,
            RecoverDelay,
            Slipperiness,
            Bounciness,
            JumpRecover,
            Buoyancy,
            FallDamage,
            FallLimit,
            ImpactSounds,
            ImpactSync,
            ImpactVolume
        }

        static bool ms_ready = false;
        static MelonLoader.MelonPreferences_Category ms_category = null;
        static List<MelonLoader.MelonPreferences_Entry> ms_entries = null;

        static bool ms_hotkey = true;
        static KeyCode ms_hotkeyKey = KeyCode.R;
        static float ms_velocityMultiplier = 2f;
        static float ms_movementDrag = 1f;
        static float ms_angularDrag = 1f;
        static bool ms_gravity = true;
        static bool ms_buoyancy = true;
        static bool ms_pointersReaction = true;
        static bool ms_combatReaction = true;
        static bool ms_autoRecover = false;
        static bool ms_jumpRecover = false;
        static float ms_recoverDelay = 3f;
        static bool ms_slipperiness = false;
        static bool ms_bounciness = false;
        static bool ms_fallDamage = true;
        static float ms_fallLimit = 9.899494f;
        static bool ms_impactSounds = true;
        static bool ms_impactSync = true;
        static int ms_impactVolume = 25;

        public static readonly SettingEvent<bool> OnHotkeyChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<KeyCode> OnHotkeyKeyChanged = new SettingEvent<KeyCode>();
        public static readonly SettingEvent<float> OnVelocityMultiplierChanged = new SettingEvent<float>();
        public static readonly SettingEvent<float> OnMovementDragChanged = new SettingEvent<float>();
        public static readonly SettingEvent<float> OnAngularDragChanged = new SettingEvent<float>();
        public static readonly SettingEvent<bool> OnGravityChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnPointersReactionChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnCombatReactionChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnAutoRecoverChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<float> OnRecoverDelayChanged = new SettingEvent<float>();
        public static readonly SettingEvent<bool> OnSlipperinessChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnBouncinessChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnViewVelocityChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnJumpRecoverChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnBuoyancyChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnFallDamageChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<float> OnFallLimitChanged = new SettingEvent<float>();
        public static readonly SettingEvent<bool> OnGestureGrabChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnImpactSoundsChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnImpactSyncChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<float> OnImpactVolumeChanged = new SettingEvent<float>();

        internal static void Init()
        {
            if(ms_ready)
                return;

            ms_category = MelonLoader.MelonPreferences.CreateCategory("PlayerRagdollMod", "Player Ragdoll Mod");

            ms_entries = new List<MelonLoader.MelonPreferences_Entry>()
            {
                ms_category.CreateEntry(ModSetting.Hotkey.ToString(), ms_hotkey, null, null, true),
                ms_category.CreateEntry(ModSetting.HotkeyKey.ToString(), ms_hotkeyKey, "Hotkey"),
                ms_category.CreateEntry(ModSetting.VelocityMultiplier.ToString(), ms_velocityMultiplier, null, null, true),
                ms_category.CreateEntry(ModSetting.MovementDrag.ToString(), ms_movementDrag, null, null, true),
                ms_category.CreateEntry(ModSetting.AngularDrag.ToString(), ms_angularDrag, null, null, true),
                ms_category.CreateEntry(ModSetting.Gravity.ToString(), ms_gravity, null, null, true),
                ms_category.CreateEntry(ModSetting.PointersReaction.ToString(), ms_pointersReaction, null, null, true),
                ms_category.CreateEntry(ModSetting.CombatReaction.ToString(), ms_combatReaction, null, null, true),
                ms_category.CreateEntry(ModSetting.AutoRecover.ToString(), ms_autoRecover, null, null, true),
                ms_category.CreateEntry(ModSetting.RecoverDelay.ToString(), ms_recoverDelay, null, null, true),
                ms_category.CreateEntry(ModSetting.Slipperiness.ToString(), ms_slipperiness, null, null, true),
                ms_category.CreateEntry(ModSetting.Bounciness.ToString(), ms_bounciness, null, null, true),
                ms_category.CreateEntry(ModSetting.JumpRecover.ToString(), ms_jumpRecover, null, null, true),
                ms_category.CreateEntry(ModSetting.Buoyancy.ToString(), ms_buoyancy, null, null, true),
                ms_category.CreateEntry(ModSetting.FallDamage.ToString(), ms_fallDamage, null, null, true),
                ms_category.CreateEntry(ModSetting.FallLimit.ToString(), ms_fallLimit, null, null, true),
                ms_category.CreateEntry(ModSetting.ImpactSounds.ToString(), ms_impactSounds, null, null, true),
                ms_category.CreateEntry(ModSetting.ImpactSync.ToString(), ms_impactSync, null, null, true),
                ms_category.CreateEntry(ModSetting.ImpactVolume.ToString(), ms_impactVolume, null, null, true)
            };

            ms_entries[(int)ModSetting.HotkeyKey].OnEntryValueChangedUntyped.Subscribe(OnMelonSettingSave_HotkeyKey);

            ms_hotkey = (bool)ms_entries[(int)ModSetting.Hotkey].BoxedValue;
            ms_hotkeyKey = (KeyCode)ms_entries[(int)ModSetting.HotkeyKey].BoxedValue;
            ms_velocityMultiplier = Mathf.Clamp((float)ms_entries[(int)ModSetting.VelocityMultiplier].BoxedValue, 1f, 50f);
            ms_movementDrag = Mathf.Clamp((float)ms_entries[(int)ModSetting.MovementDrag].BoxedValue, 0f, 50f);
            ms_angularDrag = Mathf.Clamp((float)ms_entries[(int)ModSetting.AngularDrag].BoxedValue, 0f, 50f);
            ms_gravity = (bool)ms_entries[(int)ModSetting.Gravity].BoxedValue;
            ms_pointersReaction = (bool)ms_entries[(int)ModSetting.PointersReaction].BoxedValue;
            ms_combatReaction = (bool)ms_entries[(int)ModSetting.CombatReaction].BoxedValue;
            ms_autoRecover = (bool)ms_entries[(int)ModSetting.AutoRecover].BoxedValue;
            ms_recoverDelay = Mathf.Clamp((float)ms_entries[(int)ModSetting.RecoverDelay].BoxedValue, 1f, 10f);
            ms_slipperiness = (bool)ms_entries[(int)ModSetting.Slipperiness].BoxedValue;
            ms_bounciness = (bool)ms_entries[(int)ModSetting.Bounciness].BoxedValue;
            ms_jumpRecover = (bool)ms_entries[(int)ModSetting.JumpRecover].BoxedValue;
            ms_buoyancy = (bool)ms_entries[(int)ModSetting.Buoyancy].BoxedValue;
            ms_fallDamage = (bool)ms_entries[(int)ModSetting.FallDamage].BoxedValue;
            ms_fallLimit = Mathf.Clamp((float)ms_entries[(int)ModSetting.FallLimit].BoxedValue, 4.5f, 44.5f);
            ms_impactSounds = (bool)ms_entries[(int)ModSetting.ImpactSounds].BoxedValue;
            ms_impactSync = (bool)ms_entries[(int)ModSetting.ImpactSync].BoxedValue;
            ms_impactVolume = Mathf.Clamp((int)ms_entries[(int)ModSetting.ImpactVolume].BoxedValue, 0, 100);

            ms_ready = true;
        }

        static void UpdateEntry<T>(ModSetting p_setting, T p_value)
        {
            if(ms_entries != null)
                ms_entries[(int)p_setting].BoxedValue = p_value;
        }

        static void OnMelonSettingSave_HotkeyKey(object p_oldValue, object p_newValue)
        {
            try
            {
                if(p_newValue is KeyCode code)
                {
                    HotkeyKey = code;
                    OnHotkeyKeyChanged.Invoke(HotkeyKey);
                }
            }
            catch(Exception e)
            {
                MelonLoader.MelonLogger.Error(e);
            }
        }

        public static bool Hotkey
        {
            get => ms_hotkey;
            set
            {
                ms_hotkey = value;
                OnHotkeyChanged.Invoke(ms_hotkey);
                UpdateEntry(ModSetting.Hotkey, ms_hotkey);
            }
        }

        public static KeyCode HotkeyKey
        {
            get => ms_hotkeyKey;
            set
            {
                ms_hotkeyKey = value;
                OnHotkeyKeyChanged.Invoke(ms_hotkeyKey);
                UpdateEntry(ModSetting.HotkeyKey, ms_hotkeyKey);
            }
        }

        public static float VelocityMultiplier
        {
            get => ms_velocityMultiplier;
            set
            {
                ms_velocityMultiplier = Mathf.Clamp(value, 1f, 50f);
                OnVelocityMultiplierChanged.Invoke(ms_velocityMultiplier);
                UpdateEntry(ModSetting.VelocityMultiplier, ms_velocityMultiplier);
            }
        }

        public static float MovementDrag
        {
            get => ms_movementDrag;
            set
            {
                ms_movementDrag = Mathf.Clamp(value, 0f, 50f);
                OnMovementDragChanged.Invoke(ms_movementDrag);
                UpdateEntry(ModSetting.MovementDrag, ms_movementDrag);
            }
        }
        public static float AngularDrag
        {
            get => ms_angularDrag;
            set
            {
                ms_angularDrag = Mathf.Clamp(value, 0f, 50f);
                OnAngularDragChanged.Invoke(ms_angularDrag);
                UpdateEntry(ModSetting.AngularDrag, ms_angularDrag);
            }
        }

        public static bool Gravity
        {
            get => ms_gravity;
            set
            {
                ms_gravity = value;
                OnGravityChanged.Invoke(ms_gravity);
                UpdateEntry(ModSetting.Gravity, ms_gravity);
            }
        }

        public static bool PointersReaction
        {
            get => ms_pointersReaction;
            set
            {
                ms_pointersReaction = value;
                OnPointersReactionChanged.Invoke(ms_pointersReaction);
                UpdateEntry(ModSetting.PointersReaction, ms_pointersReaction);
            }
        }

        public static bool CombatReaction
        {
            get => ms_combatReaction;
            set
            {
                ms_combatReaction = value;
                OnCombatReactionChanged.Invoke(ms_combatReaction);
                UpdateEntry(ModSetting.CombatReaction, ms_combatReaction);
            }
        }

        public static bool AutoRecover
        {
            get => ms_autoRecover;
            set
            {
                ms_autoRecover = value;
                OnAutoRecoverChanged.Invoke(ms_autoRecover);
                UpdateEntry(ModSetting.AutoRecover, ms_autoRecover);
            }
        }

        public static float RecoverDelay
        {
            get => ms_recoverDelay;
            set
            {
                ms_recoverDelay = Mathf.Clamp(value, 1f, 10f);
                OnRecoverDelayChanged.Invoke(ms_recoverDelay);
                UpdateEntry(ModSetting.RecoverDelay, ms_recoverDelay);
            }
        }

        public static bool Slipperiness
        {
            get => ms_slipperiness;
            set
            {
                ms_slipperiness = value;
                OnSlipperinessChanged.Invoke(ms_slipperiness);
                UpdateEntry(ModSetting.Slipperiness, ms_slipperiness);
            }
        }

        public static bool Bounciness
        {
            get => ms_bounciness;
            set
            {
                ms_bounciness = value;
                OnBouncinessChanged.Invoke(ms_bounciness);
                UpdateEntry(ModSetting.Bounciness, ms_bounciness);
            }
        }

        public static bool JumpRecover
        {
            get => ms_jumpRecover;
            set
            {
                ms_jumpRecover = value;
                OnJumpRecoverChanged.Invoke(ms_jumpRecover);
                UpdateEntry(ModSetting.JumpRecover, ms_jumpRecover);
            }
        }

        public static bool Buoyancy
        {
            get => ms_buoyancy;
            set
            {
                ms_buoyancy = value;
                OnBuoyancyChanged.Invoke(ms_buoyancy);
                UpdateEntry(ModSetting.Buoyancy, ms_buoyancy);
            }
        }

        public static bool FallDamage
        {
            get => ms_fallDamage;
            set
            {
                ms_fallDamage = value;
                OnFallDamageChanged.Invoke(ms_fallDamage);
                UpdateEntry(ModSetting.FallDamage, ms_fallDamage);
            }
        }

        public static float FallLimit
        {
            get => ms_fallLimit;
            set
            {
                ms_fallLimit = Mathf.Clamp(value, 4.5f, 44.5f);
                OnFallLimitChanged.Invoke(ms_fallLimit);
                UpdateEntry(ModSetting.FallLimit, ms_fallLimit);
            }
        }

        public static bool ImpactSounds
        {
            get => ms_impactSounds;
            set
            {
                ms_impactSounds = value;
                OnImpactSoundsChanged.Invoke(ms_impactSounds);
                UpdateEntry(ModSetting.ImpactSounds, ms_impactSounds);
            }
        }

        public static bool ImpactSync
        {
            get => ms_impactSync;
            set
            {
                ms_impactSync = value;
                OnImpactSyncChanged.Invoke(ms_impactSync);
                UpdateEntry(ModSetting.ImpactSync, ms_impactSync);
            }
        }

        public static int ImpactVolume
        {
            get => ms_impactVolume;
            set
            {
                ms_impactVolume = Mathf.Clamp(value, 0, 100);
                OnImpactVolumeChanged.Invoke(ms_impactVolume);
                UpdateEntry(ModSetting.ImpactVolume, ms_impactVolume);
            }
        }
    }
}
