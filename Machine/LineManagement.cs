using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace EfCoreWinFormsApp.Machine
{
    public class LineManagement : Form
    {
        private readonly ApplicationDbContext _dbContext;

        private DataGridView dgvLines;
        private TextBox txtLineName;
        private TextBox txtXloc;
        private TextBox txtYloc;
        private Button btnCreate;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblLineName;
        private Label lblXloc;
        private Label lblYloc;

        private uint? _selectedLineId;

        public LineManagement(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            InitializeUi();
            WireEvents();
        }

        private void InitializeUi()
        {
            Text = "Line Management";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(900, 600);
            FormBorderStyle = FormBorderStyle.None;
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;

            dgvLines = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 300,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Labels and inputs
            lblLineName = new Label { Text = "Line Name", AutoSize = true, Font = new Font("Segoe UI", 10F), Margin = new Padding(0, 6, 8, 6) };
            txtLineName = new TextBox { Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill };

            lblXloc = new Label { Text = "Xloc", AutoSize = true, Font = new Font("Segoe UI", 10F), Margin = new Padding(0, 6, 8, 6) };
            txtXloc = new TextBox { Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill };

            lblYloc = new Label { Text = "Yloc", AutoSize = true, Font = new Font("Segoe UI", 10F), Margin = new Padding(0, 6, 8, 6) };
            txtYloc = new TextBox { Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill };

            // Input grid: 6 columns (Label/Input pairs)
            var formGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 6,
                Padding = new Padding(16, 12, 16, 8)
            };
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // L1
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F)); // I1
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // L2
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F)); // I2
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // L3
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F)); // I3

            formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Row 0: LineName | Xloc | Yloc
            formGrid.Controls.Add(lblLineName, 0, 0);
            formGrid.Controls.Add(txtLineName, 1, 0);
            formGrid.Controls.Add(lblXloc, 2, 0);
            formGrid.Controls.Add(txtXloc, 3, 0);
            formGrid.Controls.Add(lblYloc, 4, 0);
            formGrid.Controls.Add(txtYloc, 5, 0);

            // Buttons panel (left aligned)
            btnCreate = new Button { Text = "Create", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnUpdate = new Button { Text = "Update", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnDelete = new Button { Text = "Delete", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnClear  = new Button { Text = "Clear",  AutoSize = true, Font = new Font("Segoe UI", 10F) };

            var buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(16, 4, 16, 8)
            };
            buttonsPanel.Controls.Add(btnCreate);
            buttonsPanel.Controls.Add(btnUpdate);
            buttonsPanel.Controls.Add(btnDelete);
            buttonsPanel.Controls.Add(btnClear);

            // Add in order so the top-docked DataGridView is added last and sits at the very top
            Controls.Add(buttonsPanel);
            Controls.Add(formGrid);
            Controls.Add(dgvLines); // add last so it's at the top of the form

            Load += (s, e) => LoadLines();
        }

        private void WireEvents()
        {
            dgvLines.SelectionChanged += DgvLines_SelectionChanged;
            btnCreate.Click += BtnCreate_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
        }

        private void LoadLines()
        {
            var list = _dbContext.Lines
                .AsNoTracking()
                .OrderBy(l => l.LineName)
                .Select(l => new
                {
                    l.LineId,
                    l.LineName,
                    l.Xloc,
                    l.Yloc,
                    l.CreateDateTime
                })
                .ToList();
            dgvLines.DataSource = list;
            dgvLines.ClearSelection();
            _selectedLineId = null;
        }

        private void DgvLines_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvLines.CurrentRow == null || dgvLines.CurrentRow.Index < 0)
            {
                return;
            }

            var row = dgvLines.CurrentRow;
            if (row?.Cells["LineId"]?.Value == null) return;

            _selectedLineId = Convert.ToUInt32(row.Cells["LineId"].Value);
            txtLineName.Text = Convert.ToString(row.Cells["LineName"].Value) ?? string.Empty;
            txtXloc.Text = row.Cells["Xloc"].Value == null ? string.Empty : Convert.ToString(row.Cells["Xloc"].Value);
            txtYloc.Text = row.Cells["Yloc"].Value == null ? string.Empty : Convert.ToString(row.Cells["Yloc"].Value);
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            var name = txtLineName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Line Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? x = TryParseInt(txtXloc.Text);
            int? y = TryParseInt(txtYloc.Text);

            var entity = new Line
            {
                LineName = name,
                Xloc = x,
                Yloc = y,
                CreateDateTime = DateTime.Now
            };

            try
            {
                _dbContext.Lines.Add(entity);
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Line created: {entity.LineName} (ID: {entity.LineId})");
                LoadLines();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to create line. {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Failed to create line: {ex.Message}");
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedLineId == null)
            {
                MessageBox.Show("Select a line to update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var name = txtLineName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Line Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? x = TryParseInt(txtXloc.Text);
            int? y = TryParseInt(txtYloc.Text);

            var entity = _dbContext.Lines.FirstOrDefault(l => l.LineId == _selectedLineId.Value);
            if (entity == null)
            {
                MessageBox.Show("Selected line not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            entity.LineName = name;
            entity.Xloc = x;
            entity.Yloc = y;

            try
            {
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Line updated: {entity.LineName} (ID: {entity.LineId})");
                LoadLines();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to update line. {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Failed to update line: {ex.Message}");
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedLineId == null)
            {
                MessageBox.Show("Select a line to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Delete selected line? This cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            var entity = _dbContext.Lines.Include(l => l.Machines).FirstOrDefault(l => l.LineId == _selectedLineId.Value);
            if (entity == null) return;

            if (entity.Machines != null && entity.Machines.Any())
            {
                MessageBox.Show("Cannot delete a line with associated machines.", "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _dbContext.Lines.Remove(entity);
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Line deleted: {entity.LineName} (ID: {entity.LineId})");
                LoadLines();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to delete line. {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Failed to delete line: {ex.Message}");
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
            dgvLines.ClearSelection();
            _selectedLineId = null;
        }

        private void ClearInputs()
        {
            txtLineName.Clear();
            txtXloc.Clear();
            txtYloc.Clear();
        }

        private static int? TryParseInt(string input)
        {
            if (int.TryParse(input, out var v)) return v;
            return null;
        }
    }
}
