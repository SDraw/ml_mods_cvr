using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;

namespace ml_amt
{
    static internal class MenuUI
    {
        static bool ms_ready = false;

        static Category ms_category = null;

        static internal void Init()
        {
            if(ms_ready)
                return;

            ms_category = QuickMenuAPI.MiscTabPage.AddCategory("Avatar Motion Tweaker");
            ms_category.AddSlider("Crouch limit", "Height limit for avatar to start crouching", Settings.CrouchLimit, 0, 100, 0, 75, true).OnValueUpdated += (value) =>
            {
                Settings.CrouchLimit = (int)value;
            };
            ms_category.AddSlider("Prone limit", "Height limit for avatar to start proning", Settings.ProneLimit, 0, 100, 0, 45, true).OnValueUpdated += (value) =>
            {
                Settings.ProneLimit = (int)value;
            };

            ms_ready = true;
        }
    }
}
