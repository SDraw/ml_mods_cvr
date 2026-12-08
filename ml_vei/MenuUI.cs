using ABI_RC.Core;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Objects;
using System.IO;
using System.Reflection;

namespace ml_vei
{
    static class MenuUI
    {
        static readonly string ms_namespace = typeof(MenuUI).Namespace;
        static bool ms_ready = false;

        static Category ms_category = null;
        static MultiSelection ms_axisSelection = null;

        internal static void Init()
        {
            if(ms_ready)
                return;

            QuickMenuAPI.PrepareIcon("ViveExtendedInput", "VEI-Priority", GetIconStream("vei_priority.png"));

            ms_category = QuickMenuAPI.MiscTabPage.AddCategory("Vive Extended Input", "ViveExtendedInput");

            ms_category.AddToggle("No gestures while moving", "Disable gestures while moving", Settings.Gestures).OnValueUpdated += (value) =>
            {
                Settings.Gestures = value;
            };

            ms_category.AddToggle("Apply grip/trigger while moving", "Apply grip/trigger input while moving", Settings.GripTrigger).OnValueUpdated += (value) =>
            {
                Settings.GripTrigger = value;
            };

            ms_axisSelection = new MultiSelection("Axis priority", CVRTools.GetPrettyEnumNames<Settings.PriorityAxis>(), (int)Settings.AxisPriority);
            ms_axisSelection.OnOptionUpdated += (value) =>
            {
                Settings.AxisPriority = (Settings.PriorityAxis)value;
            };

            ms_category.AddButton("Axis priority", "VEI-Priority", "Choose main input axis").OnPress += () =>
            {
                QuickMenuAPI.OpenMultiSelect(ms_axisSelection);
            };

            ms_ready = true;
        }

        static Stream GetIconStream(string p_name) => Assembly.GetExecutingAssembly().GetManifestResourceStream(ms_namespace + ".resources.icons." + p_name);
    }
}
