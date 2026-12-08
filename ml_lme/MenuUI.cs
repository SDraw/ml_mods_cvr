using ABI_RC.Core;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Objects;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace ml_lme
{
    internal static class MenuUI
    {
        static readonly string ms_namespace = typeof(MenuUI).Namespace;
        static bool ms_ready = false;

        static Page ms_page = null;
        static Category ms_category = null;
        static MultiSelection ms_trackingModeSelection = null;

        static internal void Init()
        {
            if(ms_ready)
                return;

            QuickMenuAPI.PrepareIcon("LeapMotionExtension", "LM-Icon", GetIconStream("lm_icon.png"));
            QuickMenuAPI.PrepareIcon("LeapMotionExtension", "LM-Mode", GetIconStream("lm_orientation.png"));

            ms_page = Page.GetOrCreatePage("LeapMotionExtension", "MainPage", true, "LM-Icon");
            ms_page.MenuTitle = "Leap Motion Extension";
            ms_page.MenuSubtitle = "Hand tracking hardware support for desktop and VR";

            ms_category = ms_page.AddCategory("Settings");

            ms_category.AddToggle("Enable tracking", "Toggle hardware tracking", Settings.Enabled).OnValueUpdated += (value) =>
            {
                Settings.Enabled = value;
            };

            ms_trackingModeSelection = new MultiSelection("Tracking mode", CVRTools.GetPrettyEnumNames<Settings.LeapTrackingMode>(), (int)Settings.TrackingMode);
            ms_trackingModeSelection.OnOptionUpdated += (value) =>
            {
                Settings.TrackingMode = (Settings.LeapTrackingMode)value;
            };

            ms_category.AddButton("Tracking mode", "LM-Mode", "Orientation of hardware in space").OnPress += () =>
            {
                QuickMenuAPI.OpenMultiSelect(ms_trackingModeSelection);
            };

            ms_category.AddToggle("Head attach", "Attach root to head", Settings.HeadAttach).OnValueUpdated += (value) =>
            {
                Settings.HeadAttach = value;
            };

            ms_category.AddToggle("Track elbows", "Use detected elbows as tracking points", Settings.TrackElbows).OnValueUpdated += (value) =>
            {
                Settings.TrackElbows = value;
            };

            ms_category.AddToggle("Fingers only", "Track only fingers and discard whole hand transformations", Settings.FingersOnly).OnValueUpdated += (value) =>
            {
                Settings.FingersOnly = value;
            };

            ms_category.AddToggle("Recognize gestures", "Detect fingers transforms as in-game gestures", Settings.Gestures).OnValueUpdated += (value) =>
            {
                Settings.Gestures = value;
            };

            ms_category.AddToggle("Model visiblity", "Display hardware controller's model in space", Settings.ModelVisibility).OnValueUpdated += (value) =>
            {
                Settings.ModelVisibility = value;
            };

            ms_category.AddToggle("Visualize hand", "Show transparent hands model in space", Settings.VisualHands).OnValueUpdated += (value) =>
            {
                Settings.VisualHands = value;
            };

            ms_category.AddToggle("Interaction input", "Use detected hand gestures for in-game interaction", Settings.Interaction).OnValueUpdated += (value) =>
            {
                Settings.Interaction = value;
            };

            ms_category.AddSlider("Desktop offset (X)", "Offset in desktop mode on X axis", Settings.DesktopOffset.x, -1f, 1f).OnValueUpdated += (value) =>
            {
                Vector3 l_offset = Settings.DesktopOffset;
                l_offset.x = value;
                Settings.DesktopOffset = l_offset;
            };
            ms_category.AddSlider("Desktop offset (Y)", "Offset in desktop mode on Y axis", Settings.DesktopOffset.y, -1f, 1f).OnValueUpdated += (value) =>
            {
                Vector3 l_offset = Settings.DesktopOffset;
                l_offset.y = value;
                Settings.DesktopOffset = l_offset;
            };
            ms_category.AddSlider("Desktop offset (Z)", "Offset in desktop mode on Z axis", Settings.DesktopOffset.z, -1f, 1f).OnValueUpdated += (value) =>
            {
                Vector3 l_offset = Settings.DesktopOffset;
                l_offset.z = value;
                Settings.DesktopOffset = l_offset;
            };

            ms_category.AddSlider("Head offset (X)", "Head attach offset on X axis", Settings.HeadOffset.x, -1f, 1f).OnValueUpdated += (value) =>
            {
                Vector3 l_offset = Settings.HeadOffset;
                l_offset.x = value;
                Settings.HeadOffset = l_offset;
            };
            ms_category.AddSlider("Head offset (Y)", "Head attach offset on Y axis", Settings.HeadOffset.y, -1f, 1f).OnValueUpdated += (value) =>
            {
                Vector3 l_offset = Settings.HeadOffset;
                l_offset.y = value;
                Settings.HeadOffset = l_offset;
            };
            ms_category.AddSlider("Head offset (Z)", "Head attach offset on Z axis", Settings.HeadOffset.z, -1f, 1f).OnValueUpdated += (value) =>
            {
                Vector3 l_offset = Settings.HeadOffset;
                l_offset.z = value;
                Settings.HeadOffset = l_offset;
            };

            ms_category.AddSlider("Root angle (X)", "Root angle offset on X axis", Settings.RootAngle.x, -180f, 180f).OnValueUpdated += (value) =>
            {
                Vector3 l_angle = Settings.RootAngle;
                l_angle.x = value;
                Settings.RootAngle = l_angle;
            };
            ms_category.AddSlider("Root angle (Y)", "Root angle offset on Y axis", Settings.RootAngle.y, -180f, 180f).OnValueUpdated += (value) =>
            {
                Vector3 l_angle = Settings.RootAngle;
                l_angle.y = value;
                Settings.RootAngle = l_angle;
            };
            ms_category.AddSlider("Root angle (Z)", "Root angle offset on Z axis", Settings.RootAngle.z, -180f, 180f).OnValueUpdated += (value) =>
            {
                Vector3 l_angle = Settings.RootAngle;
                l_angle.z = value;
                Settings.RootAngle = l_angle;
            };

            ms_category.AddSlider("Interact gesture threadhold", "", Settings.InteractThreadhold, 0, 1f).OnValueUpdated += (value) =>
            {
                Settings.InteractThreadhold = value;
            };

            ms_category.AddSlider("Grip gesture threadhold", "", Settings.GripThreadhold, 0, 1f).OnValueUpdated += (value) =>
            {
                Settings.GripThreadhold = value;
            };

            ms_ready = true;
        }

        static Stream GetIconStream(string p_name) => Assembly.GetExecutingAssembly().GetManifestResourceStream(ms_namespace + ".resources.icons." + p_name);
    }
}
