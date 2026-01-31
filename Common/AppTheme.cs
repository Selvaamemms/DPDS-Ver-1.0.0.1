using System.Drawing;

namespace EfCoreWinFormsApp.Common
{
    internal static class AppTheme
    {
        // Windows 11 inspired professional color palette
        
        // Main backgrounds
        public static readonly Color Background = Color.FromArgb(240, 244, 248); // Softer light blue-gray
        public static readonly Color CardBackground = Color.White;
        public static readonly Color SurfaceElevated = Color.FromArgb(250, 251, 252); // Slightly elevated surface
        
        // Text colors
        public static readonly Color TextPrimary = Color.FromArgb(32, 33, 36); // Deep charcoal
        public static readonly Color TextSecondary = Color.FromArgb(95, 99, 104); // Medium gray
        public static readonly Color TextMuted = Color.FromArgb(154, 160, 166); // Light gray
        
        // Primary actions (Windows 11 blue)
        public static readonly Color PrimaryButton = Color.FromArgb(0, 103, 192); // Deeper professional blue
        public static readonly Color PrimaryButtonHover = Color.FromArgb(0, 120, 212); // Lighter on hover
        public static readonly Color PrimaryButtonPressed = Color.FromArgb(0, 90, 170); // Darker when pressed
        
        // Secondary actions
        public static readonly Color SecondaryButton = Color.FromArgb(243, 244, 246);
        public static readonly Color SecondaryButtonHover = Color.FromArgb(229, 231, 235);
        public static readonly Color SecondaryButtonText = Color.FromArgb(55, 65, 81);
        
        // Danger/Delete actions
        public static readonly Color DangerButton = Color.FromArgb(220, 38, 38); // Red
        public static readonly Color DangerButtonHover = Color.FromArgb(239, 68, 68);
        public static readonly Color DangerButtonText = Color.White;
        
        // Sidebar (Professional dark mode option or light)
        public static readonly Color SidebarBackground = Color.FromArgb(248, 249, 250); // Very light gray
        public static readonly Color SidebarText = Color.FromArgb(55, 65, 81);
        public static readonly Color SidebarHover = Color.FromArgb(229, 231, 235); // Light hover
        public static readonly Color SidebarSelected = Color.FromArgb(0, 103, 192); // Match primary
        public static readonly Color SidebarSelectedText = Color.White;
        public static readonly Color SidebarBorder = Color.FromArgb(229, 231, 235);
        
        // Borders and dividers
        public static readonly Color Border = Color.FromArgb(229, 231, 235);
        public static readonly Color BorderLight = Color.FromArgb(243, 244, 246);
        public static readonly Color Divider = Color.FromArgb(229, 231, 235);
        
        // Status colors
        public static readonly Color Success = Color.FromArgb(34, 197, 94);
        public static readonly Color SuccessLight = Color.FromArgb(220, 252, 231);
        public static readonly Color Warning = Color.FromArgb(251, 146, 60);
        public static readonly Color WarningLight = Color.FromArgb(254, 243, 199);
        public static readonly Color Error = Color.FromArgb(239, 68, 68);
        public static readonly Color ErrorLight = Color.FromArgb(254, 226, 226);
        public static readonly Color Info = Color.FromArgb(59, 130, 246);
        public static readonly Color InfoLight = Color.FromArgb(219, 234, 254);
        
        // DataGridView
        public static readonly Color GridHeaderBackground = Color.FromArgb(0, 103, 192);
        public static readonly Color GridHeaderText = Color.White;
        public static readonly Color GridRowAlternate = Color.FromArgb(249, 250, 251);
        public static readonly Color GridRowSelected = Color.FromArgb(219, 234, 254); // Light blue
        public static readonly Color GridRowSelectedText = Color.FromArgb(30, 58, 138); // Dark blue
        public static readonly Color GridRowHover = Color.FromArgb(243, 244, 246);
        
        // Input controls
        public static readonly Color InputBackground = Color.White;
        public static readonly Color InputBorder = Color.FromArgb(209, 213, 219);
        public static readonly Color InputBorderFocus = Color.FromArgb(59, 130, 246);
        public static readonly Color InputText = Color.FromArgb(17, 24, 39);
        public static readonly Color InputPlaceholder = Color.FromArgb(156, 163, 175);
        
        // Shadows (for elevation effect - use with custom painting)
        public static readonly Color Shadow = Color.FromArgb(30, 0, 0, 0); // 30% opacity black
        public static readonly Color ShadowLight = Color.FromArgb(15, 0, 0, 0); // 15% opacity black
        
        // Accents
        public static readonly Color AccentBlue = Color.FromArgb(59, 130, 246);
        public static readonly Color AccentGreen = Color.FromArgb(34, 197, 94);
        public static readonly Color AccentOrange = Color.FromArgb(251, 146, 60);
        public static readonly Color AccentPurple = Color.FromArgb(168, 85, 247);
        
        // Muted (legacy support)
        public static readonly Color MutedText = TextMuted;
    }
}