using System;
using System.Collections.Generic;

namespace ml_pin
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

        public enum NotificationType
        {
            None = 0,
            Friends,
            All
        };

        enum ModSetting
        {
            NotifyType,
            Volume,
            Delay,
            NotifyInPublic,
            NotifyInFriends,
            NotifyInPrivate,
            FriendsAlways
        };

        static bool ms_ready = false;
        static MelonLoader.MelonPreferences_Category ms_category = null;
        static List<MelonLoader.MelonPreferences_Entry> ms_entries = null;

        static NotificationType ms_notifyType = NotificationType.All;
        static int ms_volume = 100;
        static bool ms_delay = true;
        static bool ms_notifyInPublic = true;
        static bool ms_notifyInFriends = true;
        static bool ms_notifyInPrivate = true;
        static bool ms_friendsAlways = true;

        public static readonly SettingEvent<NotificationType> OnNotifyTypeChanged = new SettingEvent<NotificationType>();
        public static readonly SettingEvent<int> OnVolumeChanged = new SettingEvent<int>();
        public static readonly SettingEvent<bool> OnDelayChange = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnNotifyInPublicChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnNotifyInFriendsChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnNotifyInPrivateChanged = new SettingEvent<bool>();
        public static readonly SettingEvent<bool> OnFriendsAlwaysChanged = new SettingEvent<bool>();

        internal static void Init()
        {
            if(ms_ready)
                return;

            ms_category = MelonLoader.MelonPreferences.CreateCategory("PlayersInstanceNotifier", null, true);

            ms_entries = new List<MelonLoader.MelonPreferences_Entry>()
            {
                ms_category.CreateEntry(ModSetting.NotifyType.ToString(), ms_notifyType),
                ms_category.CreateEntry(ModSetting.Volume.ToString(), ms_volume),
                ms_category.CreateEntry(ModSetting.Delay.ToString(), ms_delay),
                ms_category.CreateEntry(ModSetting.NotifyInPublic.ToString(), ms_notifyInPublic),
                ms_category.CreateEntry(ModSetting.NotifyInFriends.ToString(), ms_notifyInFriends),
                ms_category.CreateEntry(ModSetting.NotifyInPrivate.ToString(), ms_notifyInPrivate),
                ms_category.CreateEntry(ModSetting.FriendsAlways.ToString(), ms_friendsAlways),
            };

            ms_notifyType = (NotificationType)ms_entries[(int)ModSetting.NotifyType].BoxedValue;
            ms_volume = Math.Clamp((int)ms_entries[(int)ModSetting.Volume].BoxedValue, 0, 100);
            ms_delay = (bool)ms_entries[(int)ModSetting.Delay].BoxedValue;
            ms_notifyInPublic = (bool)ms_entries[(int)ModSetting.NotifyInPublic].BoxedValue;
            ms_notifyInFriends = (bool)ms_entries[(int)ModSetting.NotifyInFriends].BoxedValue;
            ms_notifyInPrivate = (bool)ms_entries[(int)ModSetting.NotifyInPrivate].BoxedValue;
            ms_friendsAlways = (bool)ms_entries[(int)ModSetting.FriendsAlways].BoxedValue;

            ms_ready = true;
        }

        static void UpdateEntry<T>(ModSetting p_setting, T p_value)
        {
            if(ms_entries != null)
                ms_entries[(int)p_setting].BoxedValue = p_value;
        }

        public static NotificationType NotifyType
        {
            get => ms_notifyType;
            set
            {
                ms_notifyType = value;
                OnNotifyTypeChanged.Invoke(ms_notifyType);
                UpdateEntry(ModSetting.NotifyType, ms_notifyType);
            }
        }

        public static int Volume
        {
            get => ms_volume;
            set
            {
                ms_volume = Math.Clamp(value, 0, 100);
                OnVolumeChanged.Invoke(ms_volume);
                UpdateEntry(ModSetting.Volume, ms_volume);
            }
        }

        public static bool Delay
        {
            get => ms_delay;
            set
            {
                ms_delay = value;
                OnDelayChange.Invoke(ms_delay);
                UpdateEntry(ModSetting.Delay, ms_delay);
            }
        }

        public static bool NotifyInPublic
        {
            get => ms_notifyInPublic;
            set
            {
                ms_notifyInPublic = value;
                OnNotifyInPublicChanged.Invoke(ms_notifyInPublic);
                UpdateEntry(ModSetting.NotifyInPublic, ms_notifyInPublic);
            }
        }

        public static bool NotifyInFriends
        {
            get => ms_notifyInFriends;
            set
            {
                ms_notifyInFriends = value;
                OnNotifyInFriendsChanged.Invoke(ms_notifyInFriends);
                UpdateEntry(ModSetting.NotifyInFriends, ms_notifyInFriends);
            }
        }

        public static bool NotifyInPrivate
        {
            get => ms_notifyInPrivate;
            set
            {
                ms_notifyInPrivate = value;
                OnNotifyInPrivateChanged.Invoke(ms_notifyInPrivate);
                UpdateEntry(ModSetting.NotifyInPrivate, ms_notifyInPrivate);
            }
        }

        public static bool FriendsAlways
        {
            get => ms_friendsAlways;
            set
            {
                ms_friendsAlways = value;
                OnFriendsAlwaysChanged.Invoke(ms_friendsAlways);
                UpdateEntry(ModSetting.FriendsAlways, ms_friendsAlways);
            }
        }
    }
}
