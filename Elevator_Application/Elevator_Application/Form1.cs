using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Elevator_Application
{
    public partial class Form1 : Form
    {
        // --- Elevator visual/model state (very simple for 2 floors) ---
        private int currentFloor = 1;           // 1 or 2
        private int targetFloor = 1;            // where we are going
        private bool doorsOpen = false;         // true when fully open
        private bool isMoving = false;          // true during travel
        private bool pendingMove = false;       // queued move while closing doors

        // --- Animation timers ---
        private Timer moveTimer = new Timer();  // moves the cabin smoothly
        private Timer doorTimer = new Timer();  // opens/closes doors smoothly

        // --- Door animation parameters ---
        // Doors are two panels. We keep their height constant and only change width from edges
        private bool doorOpening = false;       // true => opening, false => closing
        private int doorMaxWidth = 120;         // width of each leaf when fully closed (no distortion)
        private int doorStep = 8;               // width delta per tick (slower = smoother)
        private int doorWidthCurrent = 120;     // 0=open, doorMaxWidth=closed

        // --- Movement animation parameters ---
        private int cabinSpeedPx = 6;           // pixels per tick for vertical movement
        private int yFloor1 = 360;              // cabin Y for floor 1 (bottom)
        private int yFloor2 = 120;              // cabin Y for floor 2 (top)

        // database and state pattern
        private DatabaseHelper database;
        private ElevatorContext elevatorContext;

        public Form1()
        {
            InitializeComponent();
            
            // initialize database and state pattern
            database = new DatabaseHelper();
            elevatorContext = new ElevatorContext(database);
            
            // hook up button events
            btnInsideF1.Click += BtnInsideF1_Click;
            btnInsideF2.Click += BtnInsideF2_Click;
            btnInsideOpen.Click += BtnInsideOpen_Click;
            btnInsideClose.Click += BtnInsideClose_Click;
            btnOutsideF1Up.Click += BtnOutsideF1Up_Click;
            btnOutsideF2Down.Click += BtnOutsideF2Down_Click;
            btnAlarm.Click += BtnAlarm_Click;
            btnHelp.Click += BtnHelp_Click;

            // movement timer: small interval to animate y position
            moveTimer.Interval = 20; // 50 fps feel
            moveTimer.Tick += MoveTimer_Tick;

            doorTimer.Interval = 40;
            doorTimer.Tick += DoorTimer_Tick;

            UpdateStatus("Application started");
            ApplyVisuals();

            // Try to load a cabin interior image named "interior.jpg" from the app folder.
            // If the image exists, use it for both floor interiors. If not, the gradient paint remains.
            try
            {
                string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "interior.jpg");
                if (File.Exists(imagePath))
                {
                    Image img = Image.FromFile(imagePath);
                    panelF1Interior.BackgroundImage = img;
                    panelF1Interior.BackgroundImageLayout = ImageLayout.Stretch;
                    panelF2Interior.BackgroundImage = img;
                    panelF2Interior.BackgroundImageLayout = ImageLayout.Stretch;
                }
            }
            catch { /* ignore if image can't be loaded */ }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnInsideOpen_Click(object sender, EventArgs e)
        {
            if (isMoving) return;
            if (doorsOpen && doorWidthCurrent == 0) return;
            database.LogEvent("ButtonPress", "Inside Open button pressed", currentFloor, elevatorContext.CurrentState.GetName());
            elevatorContext.SetState(new DoorOpenState());
            elevatorContext.Request();
            StartDoorAnimation(true);
        }

        private void BtnInsideClose_Click(object sender, EventArgs e)
        {
            if (isMoving) return;
            if (!doorsOpen && doorWidthCurrent == doorMaxWidth) return;
            database.LogEvent("ButtonPress", "Inside Close button pressed", currentFloor, elevatorContext.CurrentState.GetName());
            elevatorContext.SetState(new IdleState());
            elevatorContext.Request();
            StartDoorAnimation(false);
        }

        private void BtnInsideF1_Click(object sender, EventArgs e)
        {
            database.LogEvent("ButtonPress", "Inside Floor 1 button pressed", currentFloor, elevatorContext.CurrentState.GetName());
            StartMove(1);
        }

        private void BtnInsideF2_Click(object sender, EventArgs e)
        {
            database.LogEvent("ButtonPress", "Inside Floor 2 button pressed", currentFloor, elevatorContext.CurrentState.GetName());
            StartMove(2);
        }

        private void BtnOutsideF1Up_Click(object sender, EventArgs e)
        {
            // Floor 1 - Call Down -> bring elevator to floor 1
            database.LogEvent("ButtonPress", "Outside Floor 1 Call Down button pressed", 1, elevatorContext.CurrentState.GetName());
            StartMove(1);
        }

        private void BtnOutsideF2Down_Click(object sender, EventArgs e)
        {
            // Floor 2 - Call Up -> bring elevator to floor 2
            database.LogEvent("ButtonPress", "Outside Floor 2 Call Up button pressed", 2, elevatorContext.CurrentState.GetName());
            StartMove(2);
        }

        // removed left-side call buttons (Floor 1/2). Outside panel buttons remain.

        private void StartMove(int floor)
        {
            if (isMoving) return;
            if (floor == currentFloor)
            {
                UpdateStatus("Already at floor " + currentFloor);
                return;
            }
            // if doors are open, close them first and then start moving
            if (doorsOpen)
            {
                pendingMove = true;
                targetFloor = floor;
                StartDoorAnimation(false);
                return;
            }
            targetFloor = floor;
            isMoving = true;
            
            // use state pattern
            if (targetFloor > currentFloor)
            {
                elevatorContext.SetState(new MovingUpState());
                elevatorContext.Request();
                // indicator should show upper floor to match real-world display
                labelTopIndicator.Text = "2";
            }
            else
            {
                elevatorContext.SetState(new MovingDownState());
                elevatorContext.Request();
                // indicator should show lower floor during descent
                labelTopIndicator.Text = "1";
            }
            
            UpdateStatus(targetFloor > currentFloor ? "Moving up" : "Moving down");
            ApplyVisuals();
            moveTimer.Start();
        }

        private void MoveTimer_Tick(object sender, EventArgs e)
        {
            // smooth movement towards target floor Y
            int targetY = (targetFloor == 1) ? yFloor1 : yFloor2;
            int currentY = panelCabin.Location.Y;

            if (currentY == targetY)
            {
                // Arrived
                moveTimer.Stop();
                currentFloor = targetFloor;
                elevatorContext.CurrentFloor = currentFloor;
                isMoving = false;

                // when arrived show exact floor in indicator
                labelTopIndicator.Text = currentFloor.ToString();

                // set idle and open doors
                elevatorContext.SetState(new IdleState());
                elevatorContext.Request();
                UpdateStatus("Arrived at floor " + currentFloor);
                elevatorContext.SetState(new DoorOpenState());
                elevatorContext.Request();
                StartDoorAnimation(true);
                return;
            }

            // move up or down step
            int direction = (targetY < currentY) ? -1 : 1;
            int nextY = currentY + direction * cabinSpeedPx;

            // do not overshoot
            if ((direction < 0 && nextY < targetY) || (direction > 0 && nextY > targetY))
            {
                nextY = targetY;
            }
            panelCabin.Location = new Point(panelCabin.Location.X, nextY);
        }

        private void ApplyVisuals()
        {
            // move cabin rectangle to the right Y position (simple jump)
            panelCabin.Location = new Point(panelCabin.Location.X, currentFloor == 1 ? yFloor1 : yFloor2);

            // update status labels
            labelCurrentFloorValue.Text = currentFloor.ToString();
            labelStateValue.Text = elevatorContext.CurrentState.GetName();
            labelDoorsValue.Text = doorsOpen ? "Open" : "Closed";

            // update top indicator
            labelTopIndicator.Text = currentFloor.ToString();
            // center it above the shaft
            int indicatorX = panelShaft.Left + (panelShaft.Width / 2) - (labelTopIndicator.Width / 2);
            labelTopIndicator.Location = new Point(indicatorX, panelShaft.Top - labelTopIndicator.Height + 10);

            // apply door leaf positions for the current floor
            int width = doorWidthCurrent; // 0..doorMaxWidth
            if (currentFloor == 2)
            {
                panelDoorF2Left.Width = width;
                panelDoorF2Right.Width = width;
                panelDoorF2Right.Left = 195 + (doorMaxWidth - width);

                // handle positions (centered vertically on floor 2 doors)
                int handlesY = panelDoorF2Left.Top + (panelDoorF2Left.Height / 2) - (handleF2Left.Height / 2);
                handleF2Left.Location = new Point(panelDoorF2Left.Left + panelDoorF2Left.Width - handleF2Left.Width - 2, handlesY);
                handleF2Right.Location = new Point(panelDoorF2Right.Left + 2, handlesY);
                // keep interiors behind doors
                panelF2Interior.SendToBack();

                // Make the interior panel exactly match the combined door opening
                int leftX = panelDoorF2Left.Left;
                int rightX = panelDoorF2Right.Left + panelDoorF2Right.Width;
                panelF2Interior.Bounds = new Rectangle(leftX, panelDoorF2Left.Top, rightX - leftX, panelDoorF2Left.Height);
            }
            else
            {
                panelDoorF1Left.Width = width;
                panelDoorF1Right.Width = width;
                panelDoorF1Right.Left = 195 + (doorMaxWidth - width);

                // handle positions (centered vertically on floor 1 doors)
                int handlesY = panelDoorF1Left.Top + (panelDoorF1Left.Height / 2) - (handleF1Left.Height / 2);
                handleF1Left.Location = new Point(panelDoorF1Left.Left + panelDoorF1Left.Width - handleF1Left.Width - 2, handlesY);
                handleF1Right.Location = new Point(panelDoorF1Right.Left + 2, handlesY);
                panelF1Interior.SendToBack();

                // Make the interior panel exactly match the combined door opening
                int leftX = panelDoorF1Left.Left;
                int rightX = panelDoorF1Right.Left + panelDoorF1Right.Width;
                panelF1Interior.Bounds = new Rectangle(leftX, panelDoorF1Left.Top, rightX - leftX, panelDoorF1Left.Height);
            }
        }

        // draw a simple vertical gradient to simulate a metallic interior
        private void PanelInterior_Paint(object sender, PaintEventArgs e)
        {
            var rect = ((Control)sender).ClientRectangle;
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                rect,
                Color.FromArgb(200, 205, 215),
                Color.FromArgb(150, 155, 165),
                90f))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
            // draw two subtle vertical stripes for depth
            using (var pen = new Pen(Color.FromArgb(120, 120, 130), 2))
            {
                int x1 = rect.Width / 3;
                int x2 = (rect.Width * 2) / 3;
                e.Graphics.DrawLine(pen, x1, 8, x1, rect.Bottom - 8);
                e.Graphics.DrawLine(pen, x2, 8, x2, rect.Bottom - 8);
            }
        }

        private void UpdateStatus(string message)
        {
            // add to small log and keep last few lines
            string line = DateTime.Now.ToString("HH:mm:ss") + " - " + message;
            listLog.Items.Add(line);
            while (listLog.Items.Count > 3)
            {
                listLog.Items.RemoveAt(0);
            }
        }

        private void StartDoorAnimation(bool opening)
        {
            doorOpening = opening;
            if (opening)
            {
                doorsOpen = true; // reflect intent
            }
            else
            {
                doorsOpen = false;
            }
            doorTimer.Start();
        }

        private void DoorTimer_Tick(object sender, EventArgs e)
        {
            if (doorOpening)
            {
                doorWidthCurrent -= doorStep;
                if (doorWidthCurrent <= 0)
                {
                    doorWidthCurrent = 0;
                    doorTimer.Stop();
                    UpdateStatus("Doors opened");
                    database.LogEvent("DoorAction", "Doors opened", currentFloor, "DoorOpen");
                }
            }
            else
            {
                doorWidthCurrent += doorStep;
                if (doorWidthCurrent >= doorMaxWidth)
                {
                    doorWidthCurrent = doorMaxWidth;
                    doorTimer.Stop();
                    UpdateStatus("Doors closed");
                    database.LogEvent("DoorAction", "Doors closed", currentFloor, "Idle");

                    // if we closed because a move was requested, begin movement now
                    if (pendingMove)
                    {
                        pendingMove = false;
                        isMoving = true;
                        moveTimer.Start();
                    }
                }
            }
            ApplyVisuals();
        }

        private void BtnAlarm_Click(object sender, EventArgs e)
        {
            database.LogEvent("Alarm", "Alarm button pressed", currentFloor, elevatorContext.CurrentState.GetName());
            UpdateStatus("Alarm pressed");
            MessageBox.Show("Alarm has been triggered.", "Alarm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnHelp_Click(object sender, EventArgs e)
        {
            database.LogEvent("Help", "Help button pressed", currentFloor, elevatorContext.CurrentState.GetName());
            UpdateStatus("Help requested");
            MessageBox.Show("Help is on the way.", "Help", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
