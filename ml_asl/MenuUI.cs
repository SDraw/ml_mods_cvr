using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;

namespace ml_asl
{
    static internal class MenuUI
    {
        static bool ms_ready = false;

        static Category ms_category = null;

        static internal void Init()
        {
            if(ms_ready)
                return;

            ms_category = QuickMenuAPI.MiscTabPage.AddCategory("Avatar Synced Look");
            ms_category.AddToggle("Sync look", "Sync simulated eye gaze and blinking", Settings.SyncLook).OnValueUpdated += (value) =>
            {
                Settings.SyncLook = value;
            };

            ms_ready = true;
        }
    }
}
