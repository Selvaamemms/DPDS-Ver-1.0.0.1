//using EfCoreWinFormsApp.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Control.Draggable;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace EfCoreWinFormsApp.Machine
{
    public partial class Dashboard : Form
    {
        bool sideBarExpand = false;
        // Add a field for the DbContext
        private readonly ApplicationDbContext _dbContext;

        // Map of LineId -> generated line Button
        private readonly Dictionary<uint, Button> _lineButtons = new();

        // Refresh button
        private Button? _btnRefresh;

        public Dashboard(ApplicationDbContext dbContext)
        {
            InitializeComponent();
            ControlExtension.Draggable(btnDraggableMachine1, true);
            ControlExtension.Draggable(btnDraggableMachine0, true); // legacy fixed button, no longer used for connectors
            _dbContext = dbContext;

            // Add refresh button and keep it at top-right
            InitializeRefreshButton();
            this.Resize += (s, e) => PositionRefreshButton();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            CreateDynamicButton();
            PositionRefreshButton();
        }

        private void Dashboard_Click(object sender, EventArgs e)
        {

        }

        private void InitializeRefreshButton()
        {
            _btnRefresh = new Button
            {
                Name = "btnRefresh",
                Text = "Refresh",
                Size = new Size(90, 28),
                //Anchor = AnchorStyles.Top | AnchorStyles.Left,
                Location = new Point(12, 60)
            };
            _btnRefresh.Click += (s, e) => ReloadDashboardData();
            this.Controls.Add(_btnRefresh);
        }

        private void PositionRefreshButton()
        {
            if (_btnRefresh != null)
            {
                //_btnRefresh.Location = new Point(
                //    Math.Max(10, this.ClientSize.Width - _btnRefresh.Width - 10 - fLPanelProperties.Width),
                //    10);
                _btnRefresh.Location = new Point(12, 60);
            }
        }

        /// <summary>
        /// Removes existing dynamic Line/Machine buttons and recreates from DB.
        /// </summary>
        private void ReloadDashboardData()
        {
            // Remove dynamic machine buttons
            var toRemove = this.Controls.OfType<Button>()
                .Where(b => b.Name.StartsWith("btnDynamicMachine") || b.Name.StartsWith("btnDynamicLine"))
                .ToList();

            foreach (var b in toRemove)
            {
                if (b.Name.StartsWith("btnDynamicMachine"))
                {
                    b.Click -= DynamicButton_Click;
                    b.LocationChanged -= btnDraggableMachine1_LocationChanged;
                }
                else
                {
                    b.Click -= LineButton_Click;
                    b.LocationChanged -= LineButton_LocationChanged;
                }
                this.Controls.Remove(b);
                b.Dispose();
            }

            _lineButtons.Clear();

            // Recreate from database
            CreateDynamicButton();

            // Force redraw to re-render connectors
            this.Invalidate();
        }

        private void btnDraggableMachine1_Click(object sender, EventArgs e)
        {
            sideBarExpand = true;
            timerPropertiesPanel.Start();

            if (sender is Button clickedButton)
            {
                txtBoxMachineName.Text = clickedButton.Text; // Set the button's text to the TextBox
                txtBoxX.Text = clickedButton.Location.X.ToString(); // Set the X coordinate
                txtBoxY.Text = clickedButton.Location.Y.ToString(); // Set the Y coordinate
            }
        }

        private void btnDraggableMachine1_LocationChanged(object sender, EventArgs e)
        {
            if (sender is Button clickedButton)
            {
                txtBoxMachineName.Text = clickedButton.Text; // Set the button's text to the TextBox
                txtBoxX.Text = clickedButton.Location.X.ToString(); // Set the X coordinate
                txtBoxY.Text = clickedButton.Location.Y.ToString(); // Set the Y coordinate

                // Update Xloc and Yloc in the database if this is a dynamic machine button
                if (clickedButton.Tag is DashboardTag tag && tag.Machine != null)
                {
                    tag.Machine.Xloc = clickedButton.Location.X;
                    tag.Machine.Yloc = clickedButton.Location.Y;
                    _dbContext.Machines.Update(tag.Machine);
                    _dbContext.SaveChanges();

                    // Refresh LineName as well
                    SetLineName(tag.Machine);
                }
            }

            // Redraw the form to update the line
            this.Invalidate();
        }

        private void timerPropertiesPanel_Tick(object sender, EventArgs e)
        {
            if (sideBarExpand)
            {
                if (fLPanelProperties.Width < 320) //275
                    fLPanelProperties.Width += 10;

                if (fLPanelProperties.Width >= 320)
                {
                    //fLPanelProperties.FlowDirection = FlowDirection.LeftToRight;
                    flowLayoutPanel2.FlowDirection = FlowDirection.LeftToRight;
                    flowLayoutPanel3.FlowDirection = FlowDirection.LeftToRight;
                    flowLayoutPanel4.FlowDirection = FlowDirection.LeftToRight;

                    timerPropertiesPanel.Stop();
                    //sideBarExpand = false;
                }
            }
            else
            {
                fLPanelProperties.Width -= 10;
                if (fLPanelProperties.Width <= 0)
                {
                    timerPropertiesPanel.Stop();
                    //sideBarExpand = true;
                }
            }

        }

        private void btnPanelClose_Click(object sender, EventArgs e)
        {
            sideBarExpand = false;
            timerPropertiesPanel.Start();
        }

        private void CreateDynamicButton()
        {
            // First, create dynamic buttons for Lines
            CreateLineButtons();

            // Load all machines with related Model, Line, Configuration, Type, Protocol
            var machines = _dbContext.Machines
                .Include(m => m.Model)
                .Include(m => m.Line)
                .Include(m => m.Configurations)
                .Include(m => m.Type)
                .Include(m => m.Protocol)
                .ToList();

            int btnIndex = 0;
            foreach (var machine in machines)
            {
                var config = machine.Configurations.FirstOrDefault();
                CreateMachineButton(btnIndex, machine, config);
                btnIndex++;
            }
        }

        private void CreateLineButtons()
        {
            _lineButtons.Clear();
            var lines = _dbContext.Lines.AsNoTracking().ToList();
            int idx = 0;
            foreach (var line in lines)
            {
                var lineBtn = new Button
                {
                    Name = "btnDynamicLine" + idx,
                    Text = line.LineName,
                    Size = new Size(120, 40),
                    BackColor = Color.LightSteelBlue,
                    ImageAlign = ContentAlignment.TopCenter,
                    TabIndex = idx,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(line.Xloc ?? 20 + (idx * 10), line.Yloc ?? 20 + (idx * 10)),
                    Tag = line
                };
                lineBtn.Click += LineButton_Click;
                lineBtn.LocationChanged += LineButton_LocationChanged;
                ControlExtension.Draggable(lineBtn, true);
                _lineButtons[line.LineId] = lineBtn;
                this.Controls.Add(lineBtn);
                idx++;
            }
        }

        private void LineButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Line line)
            {
                // Show line info
                txtLineName.Text = line.LineName;
                txtBoxMachineName.Text = line.LineName;
                txtBoxX.Text = btn.Location.X.ToString();
                txtBoxY.Text = btn.Location.Y.ToString();
            }
        }

        private void LineButton_LocationChanged(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Line line)
            {
                // Update line coordinates in DB
                var tracked = _dbContext.Lines.FirstOrDefault(l => l.LineId == line.LineId);
                if (tracked != null)
                {
                    tracked.Xloc = btn.Location.X;
                    tracked.Yloc = btn.Location.Y;
                    _dbContext.Lines.Update(tracked);
                    _dbContext.SaveChanges();
                }
                this.Invalidate();
            }
        }

        private void CreateButton(int btnIndex, DB.Models.Machine machine, DB.Models.Configuration config)
        {
            CreateMachineButton(btnIndex, machine, config);
        }

        private void CreateMachineButton(int btnIndex, DB.Models.Machine machine, DB.Models.Configuration? config)
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            Button dynamicButton = new Button
            {
                Name = "btnDynamicMachine" + btnIndex,
                Text = machine.MachineName,
                Size = new Size(120, 95),
                BackColor = Color.AntiqueWhite,
                Image = (Image)resources.GetObject("btnDraggableMachine1.Image"),
                ImageAlign = ContentAlignment.TopCenter,
                TabIndex = btnIndex,
                TextAlign = ContentAlignment.BottomCenter,
                Location = new Point(machine.Xloc ?? 50, machine.Yloc ?? 50), // Use DB Xloc/Yloc if available
                Tag = new DashboardTag
                {
                    Machine = machine,
                    Model1 = machine.Model!, // Use null-forgiving operator to suppress CS8601
                    Config = config!
                }
            };
            dynamicButton.Click += DynamicButton_Click;
            dynamicButton.LocationChanged += btnDraggableMachine1_LocationChanged;
            ControlExtension.Draggable(dynamicButton, true);
            this.Controls.Add(dynamicButton);
        }

        // Unified click handler for dynamic buttons
        private void DynamicButton_Click(object sender, EventArgs e)
        {
            sideBarExpand = true;
            timerPropertiesPanel.Start();

            if (sender is Button clickedButton)
            {
                var tag = clickedButton.Tag as DashboardTag;

                // Machine info
                var machine = tag.Machine as DB.Models.Machine;
                txtBoxMachineName.Text = machine?.MachineName ?? "";
                try
                {
                    txtType.Text = machine?.Type?.Type1 ?? "";
                }
                catch (Exception)
                {
                    // ignore for now
                }
                txtBoxX.Text = machine?.Xloc?.ToString() ?? "";
                txtBoxY.Text = machine?.Yloc?.ToString() ?? "";

                // Model info
                var model = tag.Model1 as DB.Models.Model;
                txtModel.Text = model?.Model1 ?? "";

                // Configuration and protocol info
                var config = tag.Config as DB.Models.Configuration;
                txtProtocol.Text = machine?.Protocol?.ProtocolName ?? string.Empty;
                txtDownloadLocation.Text = config?.DownloadLocation ?? "";
                txtBackUpLocation.Text = config?.BackUpLocation ?? "";
                txtCOM.Text = config?.Com ?? "";
                txtBaudRate.Text = config?.BaudRate?.ToString() ?? "";
                txtParity.Text = config?.Parity ?? "";
                txtDataBits.Text = config?.DataBits?.ToString() ?? "";

                // Populate Line Name textbox using EF
                SetLineName(machine);
            }

        }

        private void SetLineName(DB.Models.Machine? machine)
        {
            if (machine == null)
            {
                if (txtLineName != null) txtLineName.Text = string.Empty;
                return;
            }

            // Prefer navigation if loaded; otherwise query by LineId
            string? lineName = machine.Line?.LineName;
            if (string.IsNullOrWhiteSpace(lineName))
            {
                var lid = machine.LineId;
                lineName = _dbContext.Set<Line>()
                                     .AsNoTracking()
                                     .Where(l => l.LineId == lid)
                                     .Select(l => l.LineName)
                                     .FirstOrDefault();
            }

            if (txtLineName != null)
                txtLineName.Text = lineName ?? string.Empty;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Draw lines from each Line button to its connected machines
            using (Pen pen = new Pen(Color.Black, 2))
            {
                foreach (System.Windows.Forms.Control control in this.Controls)
                {
                    if (control is Button machineButton && machineButton.Name.StartsWith("btnDynamicMachine") && machineButton.Tag is DashboardTag tag && tag.Machine != null)
                    {
                        var machine = tag.Machine;
                        if (_lineButtons.TryGetValue(machine.LineId, out var lineBtn))
                        {
                            // Calculate the path from lineBtn to the machine button
                            List<Point> path = CalculatePath(lineBtn, machineButton);
                            e.Graphics.DrawLines(pen, path.ToArray());
                        }
                    }
                }
            }
        }

        private List<Point> CalculatePath(Button startButton, Button endButton)
        {
            List<Point> path = new List<Point>();

            // Get the center points of the start and end buttons
            Point start = new Point(
                startButton.Location.X + startButton.Width / 2,
                startButton.Location.Y + startButton.Height / 2
            );

            Point end = new Point(
                endButton.Location.X + endButton.Width / 2,
                endButton.Location.Y + endButton.Height / 2
            );

            // Add the starting point
            path.Add(start);

            // Check if the line intersects with any buttons
            foreach (System.Windows.Forms.Control control in this.Controls)
            {
                if (control is Button button && button != startButton && button != endButton)
                {
                    Rectangle buttonBounds = button.Bounds;

                    // Check if the line intersects the button
                    if (LineIntersectsRectangle(start, end, buttonBounds))
                    {
                        // Add a bend point to go around the button
                        Point bendPoint1 = new Point(buttonBounds.Right + 10, start.Y);
                        Point bendPoint2 = new Point(buttonBounds.Right + 10, end.Y);

                        path.Add(bendPoint1);
                        path.Add(bendPoint2);
                    }
                }
            }

            // Add the ending point
            path.Add(end);

            return path;
        }

        private bool LineIntersectsRectangle(Point p1, Point p2, Rectangle rect)
        {
            // Check if the line intersects any of the rectangle's edges
            return LineIntersectsLine(p1, p2, new Point(rect.Left, rect.Top), new Point(rect.Right, rect.Top)) ||
                   LineIntersectsLine(p1, p2, new Point(rect.Right, rect.Top), new Point(rect.Right, rect.Bottom)) ||
                   LineIntersectsLine(p1, p2, new Point(rect.Right, rect.Bottom), new Point(rect.Left, rect.Bottom)) ||
                   LineIntersectsLine(p1, p2, new Point(rect.Left, rect.Bottom), new Point(rect.Left, rect.Top));
        }

        private bool LineIntersectsLine(Point p1, Point p2, Point p3, Point p4)
        {
            // Check if two lines intersect
            float denominator = (p4.Y - p3.Y) * (p2.X - p1.X) - (p4.X - p3.X) * (p2.Y - p1.Y);
            if (denominator == 0)
                return false;

            float ua = ((p4.X - p3.X) * (p1.Y - p3.Y) - (p4.Y - p3.Y) * (p1.X - p3.X)) / denominator;
            float ub = ((p2.X - p1.X) * (p1.Y - p3.Y) - (p2.Y - p1.Y) * (p1.X - p3.X)) / denominator;

            return ua >= 0 && ua <= 1 && ub >= 0 && ub <= 1;
        }
    }

    class DashboardTag
    {
        public DB.Models.Machine Machine { get; set; }
        public DB.Models.Model Model1 { get; set; }
        public DB.Models.Configuration Config { get; set; }
    }
}