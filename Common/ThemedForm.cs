using System.Drawing;
using System.Windows.Forms;

namespace EfCoreWinFormsApp.Common
{
    public class ThemedForm : Form
    {
        protected ThemedForm()
        {
            ApplyThemeDefaults();
        }

        protected virtual void ApplyThemeDefaults()
        {
            BackColor = AppTheme.Background;
            Font = new Font("Segoe UI", 9F);
            ForeColor = AppTheme.TextPrimary;
        }

        private void InitializeComponent()
        {

        }
    }
}