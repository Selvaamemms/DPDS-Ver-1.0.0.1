using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using EfCoreWinFormsApp.Common;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.UserAccess;
using WinFormsControl = System.Windows.Forms.Control;

namespace EfCoreWinFormsApp
{
    internal class SideBarAccessController
    {
        private readonly Actor _actor;
        private readonly Func<ApplicationDbContext> _dbFactory;

        private Button? _currentHighlighted;
        private readonly Color _highlightBack = AppTheme.SidebarSelected;
        private readonly Color _highlightFore = AppTheme.SidebarSelectedText;
        private readonly Color _normalBack = AppTheme.SidebarBackground;
        private readonly Color _normalFore = AppTheme.SidebarText;
        private readonly Color _hoverBack = AppTheme.SidebarHover;

        public SideBarAccessController(Actor actor, Func<ApplicationDbContext>? dbFactory = null)
        {
            _actor = actor ?? throw new ArgumentNullException(nameof(actor));
            _dbFactory = dbFactory ?? (() => new ApplicationDbContext());
        }

        public void ApplyAccess(FlowLayoutPanel flowPanelSideBar)
        {
            if (flowPanelSideBar == null) throw new ArgumentNullException(nameof(flowPanelSideBar));

            flowPanelSideBar.BackColor = AppTheme.SidebarBackground;
            flowPanelSideBar.Padding = new Padding(8, 12, 8, 12);

            flowPanelSideBar.Paint += (s, e) =>
            {
                using var pen = new Pen(AppTheme.SidebarBorder, 1);
                e.Graphics.DrawLine(
                    pen,
                    flowPanelSideBar.Width - 1, 0,
                    flowPanelSideBar.Width - 1, flowPanelSideBar.Height);
            };

            bool isAdmin = _actor.Roles.Contains("Admin");
            bool isUser = _actor.Roles.Contains("User");
            bool isSystem = string.Equals(_actor.UserName, "System", StringComparison.OrdinalIgnoreCase)
                || _actor.Roles.Contains("System");

            SetButtonVisible(flowPanelSideBar, "btnDashboard", isAdmin || isUser);
            SetButtonVisible(flowPanelSideBar, "btnSetting", isSystem);
            SetButtonVisible(flowPanelSideBar, "btnOffset", isSystem);
            SetButtonVisible(flowPanelSideBar, "btnUpload", isAdmin || isUser);
            SetButtonVisible(flowPanelSideBar, "btnLine", isAdmin);
            SetButtonVisible(flowPanelSideBar, "btnMachine", isAdmin);
            SetButtonVisible(flowPanelSideBar, "btnCreateUser", isAdmin);
            SetButtonVisible(flowPanelSideBar, "btnModel", isSystem);
            SetButtonVisible(flowPanelSideBar, "btnType", isSystem);
            SetButtonVisible(flowPanelSideBar, "btnResources", isSystem);
            SetButtonVisible(flowPanelSideBar, "btnAbout", isSystem);
            SetButtonVisible(flowPanelSideBar, "btnProtocol", isSystem);
            SetButtonVisible(flowPanelSideBar, "btnRhsRg131", isSystem);

            foreach (WinFormsControl c in flowPanelSideBar.Controls)
            {
                if (c is Button b)
                {
                    StyleSidebarButton(b);

                    b.Click -= SidebarButton_Click;
                    b.Click += SidebarButton_Click;

                    b.MouseEnter -= SidebarButton_MouseEnter;
                    b.MouseEnter += SidebarButton_MouseEnter;
                    b.MouseLeave -= SidebarButton_MouseLeave;
                    b.MouseLeave += SidebarButton_MouseLeave;
                }
            }
        }

        private void StyleSidebarButton(Button btn)
        {
            btn.UseCompatibleTextRendering = true; // improves WinForms text rendering in some cases

            btn.BackColor = _normalBack;
            btn.ForeColor = _normalFore;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;

            // Reduce vertical padding to avoid text being clipped (your screenshot shows clipping)
            btn.Padding = new Padding(16, 8, 16, 8);

            btn.Margin = new Padding(0, 2, 0, 2);
            btn.AutoSize = false;

            // Make the button a bit taller so text sits fully inside the client area
            btn.Height = 48;

            btn.FlatAppearance.MouseOverBackColor = _hoverBack;
            btn.FlatAppearance.MouseDownBackColor = _highlightBack;

            btn.Paint -= SidebarButton_Paint;
            btn.Paint += SidebarButton_Paint;
        }

        private void SidebarButton_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Button btn) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (btn == _currentHighlighted)
            {
                using var brush = new SolidBrush(AppTheme.PrimaryButton);
                e.Graphics.FillRectangle(brush, 0, 0, 3, btn.Height);
            }
        }

        private void SidebarButton_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            if (btn == _currentHighlighted) return;
            btn.BackColor = _hoverBack;
        }

        private void SidebarButton_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            if (btn == _currentHighlighted) return;
            btn.BackColor = _normalBack;
        }

        private void SidebarButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            HighlightButton(btn);
            OpenSingleForm(btn.Name);
        }

        private void HighlightButton(Button btn)
        {
            if (_currentHighlighted != null && _currentHighlighted != btn)
            {
                _currentHighlighted.BackColor = _normalBack;
                _currentHighlighted.ForeColor = _normalFore;
                _currentHighlighted.Invalidate();
            }

            btn.BackColor = _highlightBack;
            btn.ForeColor = _highlightFore;
            btn.Invalidate();
            _currentHighlighted = btn;
        }

        private void OpenSingleForm(string buttonName)
        {
            Type? formType = buttonName switch
            {
                "btnUpload" => typeof(Machine.Upload),
                "btnOffset" => typeof(Machine.Offset),
                "btnLine" => typeof(Machine.LineManagement),
                "btnMachine" => typeof(Machine.MachineManagement),
                "btnCreateUser" => typeof(UserAccess.UserRoleManagement),
                "btnAssignRoles" => typeof(UserAccess.UserRoleManagement),
                "btnProtocol" => typeof(Machine.ProtocolManagement),
                "btnRhsRg131" => typeof(Machine.RhsRg131Manager),
                _ => null
            };
            if (formType == null) return;

            var toClose = Application.OpenForms.Cast<Form>()
                .Where(f => f.GetType() != typeof(Main) && f.GetType() != formType && f.GetType().Name != "Connectivity")
                .ToList();

            foreach (var f in toClose)
            {
                try { f.Close(); } catch { }
            }

            var existing = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.GetType() == formType);
            if (existing != null)
            {
                existing.WindowState = FormWindowState.Normal;
                existing.BringToFront();
                return;
            }

            try
            {
                var frm = CreateFormInstance(formType);
                frm?.Show();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Failed to open form: {ex.Message}");
            }
        }

        private Form? CreateFormInstance(Type formType)
        {
            var ctorWithDb = formType.GetConstructor(new[] { typeof(ApplicationDbContext) });
            if (ctorWithDb != null)
            {
                var db = _dbFactory();
                return ctorWithDb.Invoke(new object[] { db }) as Form;
            }

            return Activator.CreateInstance(formType) as Form;
        }

        private void SetButtonVisible(FlowLayoutPanel parent, string buttonName, bool visible)
        {
            if (parent.Controls[buttonName] is Button btn)
                btn.Visible = visible;
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
