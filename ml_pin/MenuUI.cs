using ABI_RC.Core;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Objects;
using System.IO;
using System.Reflection;

namespace ml_pin
{
    internal static class MenuUI
    {
        static readonly string ms_namespace = typeof(MenuUI).Namespace;
        static bool ms_ready = false;

        static Page ms_page = null;
        static Category ms_category = null;
        static MultiSelection ms_notifySelection = null;

        static internal void Init()
        {
            if(ms_ready)
                return;

            QuickMenuAPI.PrepareIcon("PlayersInstanceNotifier", "PIN-Notify", GetIconStream("pin_notify.png"));
            QuickMenuAPI.PrepareIcon("PlayersInstanceNotifier", "PIN-Filter", GetIconStream("pin_filter.png"));

            ms_page = Page.GetOrCreatePage("PlayersInstanceNotifier", "MainPage", true, "PIN-Notify");
            ms_page.MenuTitle = "Players Instance Notifier";
            ms_page.MenuSubtitle = "Notifications of players join/leave";

            ms_category = ms_page.AddCategory("Settings");

            ms_notifySelection = new MultiSelection("Notifications filter", CVRTools.GetPrettyEnumNames<Settings.NotificationType>(), (int)Settings.NotifyType);
            ms_notifySelection.OnOptionUpdated += (value) =>
            {
                Settings.NotifyType = (Settings.NotificationType)value;
            };

            ms_category.AddButton("Notifications filter", "PIN-Filter", "Play notifications only in specific cases").OnPress += () =>
            {
                QuickMenuAPI.OpenMultiSelect(ms_notifySelection);
            };

            ms_category.AddToggle("Delay", "Toggle delay between notifications", Settings.Delay).OnValueUpdated += (value) =>
            {
                Settings.Delay = value;
            };

            ms_category.AddToggle("Notify in public", "Play notifications in public instances", Settings.NotifyInPublic).OnValueUpdated += (value) =>
            {
                Settings.NotifyInPublic = value;
            };

            ms_category.AddToggle("Notify in friends", "Play notifications in friends instances", Settings.NotifyInFriends).OnValueUpdated += (value) =>
            {
                Settings.NotifyInFriends = value;
            };

            ms_category.AddToggle("Notify in private", "Play notifications in private instances", Settings.NotifyInPrivate).OnValueUpdated += (value) =>
            {
                Settings.NotifyInPrivate = value;
            };

            ms_category.AddToggle("Friends always", "Always play notifications for friends", Settings.FriendsAlways).OnValueUpdated += (value) =>
            {
                Settings.FriendsAlways = value;
            };

            ms_category.AddSlider("Notifications volume", "", Settings.Volume, 0f, 100f, 0).OnValueUpdated += (value) =>
            {
                Settings.Volume = (int)value;
            };

            ms_ready = true;
        }

        static Stream GetIconStream(string p_name) => Assembly.GetExecutingAssembly().GetManifestResourceStream(ms_namespace + ".resources.icons." + p_name);
    }
}
