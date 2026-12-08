using ABI_RC.Core;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Objects;
using System.IO;
using System.Reflection;

namespace ml_vpc
{
    static class MenuUI
    {
        static readonly string ms_namespace = typeof(MenuUI).Namespace;
        static bool ms_ready = false;

        static Category ms_category = null;
        static MultiSelection ms_modeSelection = null;

        internal static void Init()
        {
            if(ms_ready)
                return;

            QuickMenuAPI.PrepareIcon("VideoPlayerCookies", "VPC-Cookie", GetIconStream("vpc_cookie.png"));

            ms_category = QuickMenuAPI.MiscTabPage.AddCategory("Video Player Cookies", "VideoPlayerCookies");

            ms_category.AddToggle("Enabled", "Toggle usage of cookies for videoplayers", Settings.Enabled).OnValueUpdated += (value) =>
            {
                Settings.Enabled = value;
            };

            ms_modeSelection = new MultiSelection("Cookies mode", CVRTools.GetPrettyEnumNames<Settings.CookieMode>(), (int)Settings.Mode);
            ms_modeSelection.OnOptionUpdated += (value) =>
            {
                Settings.Mode = (Settings.CookieMode)value;
            };

            ms_category.AddButton("Cookies mode", "VPC-Cookie", "The way cookies are fetched").OnPress += () =>
            {
                QuickMenuAPI.OpenMultiSelect(ms_modeSelection);
            };

            ms_ready = true;
        }

        static Stream GetIconStream(string p_name) => Assembly.GetExecutingAssembly().GetManifestResourceStream(ms_namespace + ".resources.icons." + p_name);
    }
}
