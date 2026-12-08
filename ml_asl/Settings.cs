using System.Collections.Generic;

namespace ml_asl
{
    static internal class Settings
    {
        public enum ModSetting
        {
            SyncLook = 0
        }

        static bool ms_ready = false;
        static MelonLoader.MelonPreferences_Category ms_category = null;
        static List<MelonLoader.MelonPreferences_Entry> ms_entries = null;

        static bool ms_syncLook = true;

        internal static void Init()
        {
            if(ms_ready)
                return;

            ms_category = MelonLoader.MelonPreferences.CreateCategory("AvatarSyncedLook", null, true);

            ms_entries = new List<MelonLoader.MelonPreferences_Entry>()
            {
                ms_category.CreateEntry(ModSetting.SyncLook.ToString(), ms_syncLook)
            };

            ms_syncLook = (bool)ms_entries[(int)ModSetting.SyncLook].BoxedValue;

            ms_ready = true;
        }

        static public bool SyncLook
        {
            get => ms_syncLook;
            set
            {
                ms_syncLook = value;

                if(ms_entries != null)
                    ms_entries[(int)ModSetting.SyncLook].BoxedValue = value;
            }
        }
    }
}
