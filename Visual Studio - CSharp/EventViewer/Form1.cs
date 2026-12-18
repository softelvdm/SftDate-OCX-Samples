// SftDate/OCX 2.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftDate-OCX-2.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftDate-OCX-2.0-reference.txt - see AGENTS.md.

using System;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

using AxSftDateLib20;
using SftDateLib20;

namespace EventViewer
{
    public class Form1 : System.Windows.Forms.Form
    {
        private System.Windows.Forms.Label labelAppointment;
        private AxSftDateLib20.AxSftDate fieldAppointment;
        private System.Windows.Forms.Label labelDueDate;
        private AxSftDateLib20.AxSftDate fieldDueDate;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Label labelCalendar;
        private AxSftDateLib20.AxSftCalendar sftCalendar;
        private System.Windows.Forms.ListView listEvents;
        private System.Windows.Forms.ColumnHeader columnEvent;
        private System.Windows.Forms.ColumnHeader columnData;

        public Form1()
        {
            InitializeComponent();
        }

        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.labelAppointment = new System.Windows.Forms.Label();
            this.fieldAppointment = new AxSftDateLib20.AxSftDate();
            this.labelDueDate = new System.Windows.Forms.Label();
            this.fieldDueDate = new AxSftDateLib20.AxSftDate();
            this.buttonClear = new System.Windows.Forms.Button();
            this.labelCalendar = new System.Windows.Forms.Label();
            this.sftCalendar = new AxSftDateLib20.AxSftCalendar();
            this.listEvents = new System.Windows.Forms.ListView();
            this.columnEvent = new System.Windows.Forms.ColumnHeader();
            this.columnData = new System.Windows.Forms.ColumnHeader();
            ((System.ComponentModel.ISupportInitialize)(this.fieldAppointment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldDueDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftCalendar)).BeginInit();
            this.SuspendLayout();
            // 
            // labelAppointment
            // 
            this.labelAppointment.Location = new System.Drawing.Point(11, 20);
            this.labelAppointment.Name = "labelAppointment";
            this.labelAppointment.Size = new System.Drawing.Size(177, 13);
            this.labelAppointment.TabIndex = 0;
            this.labelAppointment.Text = "&Appointment (weekdays only):";
            // 
            // fieldAppointment
            // 
            this.fieldAppointment.Location = new System.Drawing.Point(191, 13);
            this.fieldAppointment.Name = "fieldAppointment";
            this.fieldAppointment.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("fieldAppointment.OcxState")));
            this.fieldAppointment.Size = new System.Drawing.Size(240, 22);
            this.fieldAppointment.TabIndex = 1;
            this.fieldAppointment.ValueChanged += new System.EventHandler(this.field_ValueChanged);
            this.fieldAppointment.RangeChanged += new System.EventHandler(this.field_RangeChanged);
            this.fieldAppointment.ValueValidating += new AxSftDateLib20._ISftDateEvents_ValueValidatingEventHandler(this.fieldAppointment_ValueValidating);
            this.fieldAppointment.TextParsing += new AxSftDateLib20._ISftDateEvents_TextParsingEventHandler(this.field_TextParsing);
            this.fieldAppointment.DropDownOpening += new AxSftDateLib20._ISftDateEvents_DropDownOpeningEventHandler(this.field_DropDownOpening);
            this.fieldAppointment.DropDownOpened += new System.EventHandler(this.field_DropDownOpened);
            this.fieldAppointment.DropDownClosed += new System.EventHandler(this.field_DropDownClosed);
            this.fieldAppointment.DarkModeChange += new AxSftDateLib20._ISftDateEvents_DarkModeChangeEventHandler(this.field_DarkModeChange);
            this.fieldAppointment.HighContrastChange += new AxSftDateLib20._ISftDateEvents_HighContrastChangeEventHandler(this.field_HighContrastChange);
            this.fieldAppointment.DPIChanged += new AxSftDateLib20._ISftDateEvents_DPIChangedEventHandler(this.field_DPIChanged);
            this.fieldAppointment.KeyDownEvent += new AxSftDateLib20._ISftDateEvents_KeyDownEventHandler(this.field_KeyDownEvent);
            this.fieldAppointment.KeyPressEvent += new AxSftDateLib20._ISftDateEvents_KeyPressEventHandler(this.field_KeyPressEvent);
            this.fieldAppointment.KeyUpEvent += new AxSftDateLib20._ISftDateEvents_KeyUpEventHandler(this.field_KeyUpEvent);
            this.fieldAppointment.MouseDownEvent += new AxSftDateLib20._ISftDateEvents_MouseDownEventHandler(this.field_MouseDownEvent);
            this.fieldAppointment.MouseUpEvent += new AxSftDateLib20._ISftDateEvents_MouseUpEventHandler(this.field_MouseUpEvent);
            this.fieldAppointment.MouseDblClk += new AxSftDateLib20._ISftDateEvents_MouseDblClkEventHandler(this.field_MouseDblClk);
            this.fieldAppointment.FocusIn += new System.EventHandler(this.field_FocusIn);
            this.fieldAppointment.FocusOut += new System.EventHandler(this.field_FocusOut);
            // 
            // labelDueDate
            // 
            this.labelDueDate.Location = new System.Drawing.Point(11, 52);
            this.labelDueDate.Name = "labelDueDate";
            this.labelDueDate.Size = new System.Drawing.Size(177, 13);
            this.labelDueDate.TabIndex = 2;
            this.labelDueDate.Text = "&Due date (type +7, -3 or a date):";
            // 
            // fieldDueDate
            // 
            this.fieldDueDate.Location = new System.Drawing.Point(191, 46);
            this.fieldDueDate.Name = "fieldDueDate";
            this.fieldDueDate.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("fieldDueDate.OcxState")));
            this.fieldDueDate.Size = new System.Drawing.Size(240, 22);
            this.fieldDueDate.TabIndex = 3;
            this.fieldDueDate.ValueChanged += new System.EventHandler(this.field_ValueChanged);
            this.fieldDueDate.RangeChanged += new System.EventHandler(this.field_RangeChanged);
            this.fieldDueDate.ValueValidating += new AxSftDateLib20._ISftDateEvents_ValueValidatingEventHandler(this.field_ValueValidating);
            this.fieldDueDate.TextParsing += new AxSftDateLib20._ISftDateEvents_TextParsingEventHandler(this.fieldDueDate_TextParsing);
            this.fieldDueDate.DropDownOpening += new AxSftDateLib20._ISftDateEvents_DropDownOpeningEventHandler(this.field_DropDownOpening);
            this.fieldDueDate.DropDownOpened += new System.EventHandler(this.field_DropDownOpened);
            this.fieldDueDate.DropDownClosed += new System.EventHandler(this.field_DropDownClosed);
            this.fieldDueDate.DarkModeChange += new AxSftDateLib20._ISftDateEvents_DarkModeChangeEventHandler(this.field_DarkModeChange);
            this.fieldDueDate.HighContrastChange += new AxSftDateLib20._ISftDateEvents_HighContrastChangeEventHandler(this.field_HighContrastChange);
            this.fieldDueDate.DPIChanged += new AxSftDateLib20._ISftDateEvents_DPIChangedEventHandler(this.field_DPIChanged);
            this.fieldDueDate.KeyDownEvent += new AxSftDateLib20._ISftDateEvents_KeyDownEventHandler(this.field_KeyDownEvent);
            this.fieldDueDate.KeyPressEvent += new AxSftDateLib20._ISftDateEvents_KeyPressEventHandler(this.field_KeyPressEvent);
            this.fieldDueDate.KeyUpEvent += new AxSftDateLib20._ISftDateEvents_KeyUpEventHandler(this.field_KeyUpEvent);
            this.fieldDueDate.MouseDownEvent += new AxSftDateLib20._ISftDateEvents_MouseDownEventHandler(this.field_MouseDownEvent);
            this.fieldDueDate.MouseUpEvent += new AxSftDateLib20._ISftDateEvents_MouseUpEventHandler(this.field_MouseUpEvent);
            this.fieldDueDate.MouseDblClk += new AxSftDateLib20._ISftDateEvents_MouseDblClkEventHandler(this.field_MouseDblClk);
            this.fieldDueDate.FocusIn += new System.EventHandler(this.field_FocusIn);
            this.fieldDueDate.FocusOut += new System.EventHandler(this.field_FocusOut);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(11, 88);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(90, 23);
            this.buttonClear.TabIndex = 4;
            this.buttonClear.Text = "&Clear Events";
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // labelCalendar
            // 
            this.labelCalendar.Location = new System.Drawing.Point(458, 20);
            this.labelCalendar.Name = "labelCalendar";
            this.labelCalendar.Size = new System.Drawing.Size(60, 13);
            this.labelCalendar.TabIndex = 5;
            this.labelCalendar.Text = "Ca&lendar:";
            // 
            // sftCalendar
            // 
            this.sftCalendar.Location = new System.Drawing.Point(522, 13);
            this.sftCalendar.Name = "sftCalendar";
            this.sftCalendar.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("sftCalendar.OcxState")));
            this.sftCalendar.Size = new System.Drawing.Size(260, 230);
            this.sftCalendar.TabIndex = 6;
            this.sftCalendar.ValueChanged += new System.EventHandler(this.sftCalendar_ValueChanged);
            this.sftCalendar.RangeChanged += new System.EventHandler(this.sftCalendar_RangeChanged);
            this.sftCalendar.ViewChanged += new System.EventHandler(this.sftCalendar_ViewChanged);
            this.sftCalendar.DisplayChanged += new System.EventHandler(this.sftCalendar_DisplayChanged);
            this.sftCalendar.TodayClicked += new System.EventHandler(this.sftCalendar_TodayClicked);
            this.sftCalendar.ClearClicked += new System.EventHandler(this.sftCalendar_ClearClicked);
            this.sftCalendar.FocusIn += new System.EventHandler(this.sftCalendar_FocusIn);
            this.sftCalendar.FocusOut += new System.EventHandler(this.sftCalendar_FocusOut);
            this.sftCalendar.DateActivated += new AxSftDateLib20._ISftCalendarEvents_DateActivatedEventHandler(this.sftCalendar_DateActivated);
            this.sftCalendar.DarkModeChange += new AxSftDateLib20._ISftCalendarEvents_DarkModeChangeEventHandler(this.sftCalendar_DarkModeChange);
            this.sftCalendar.HighContrastChange += new AxSftDateLib20._ISftCalendarEvents_HighContrastChangeEventHandler(this.sftCalendar_HighContrastChange);
            this.sftCalendar.DPIChanged += new AxSftDateLib20._ISftCalendarEvents_DPIChangedEventHandler(this.sftCalendar_DPIChanged);
            this.sftCalendar.KeyDownEvent += new AxSftDateLib20._ISftCalendarEvents_KeyDownEventHandler(this.sftCalendar_KeyDownEvent);
            this.sftCalendar.KeyPressEvent += new AxSftDateLib20._ISftCalendarEvents_KeyPressEventHandler(this.sftCalendar_KeyPressEvent);
            this.sftCalendar.KeyUpEvent += new AxSftDateLib20._ISftCalendarEvents_KeyUpEventHandler(this.sftCalendar_KeyUpEvent);
            this.sftCalendar.MouseDownEvent += new AxSftDateLib20._ISftCalendarEvents_MouseDownEventHandler(this.sftCalendar_MouseDownEvent);
            this.sftCalendar.MouseUpEvent += new AxSftDateLib20._ISftCalendarEvents_MouseUpEventHandler(this.sftCalendar_MouseUpEvent);
            this.sftCalendar.MouseDblClk += new AxSftDateLib20._ISftCalendarEvents_MouseDblClkEventHandler(this.sftCalendar_MouseDblClk);
            // 
            // listEvents
            // 
            this.listEvents.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnEvent,
            this.columnData});
            this.listEvents.FullRowSelect = true;
            this.listEvents.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listEvents.HideSelection = false;
            this.listEvents.Location = new System.Drawing.Point(11, 237);
            this.listEvents.MultiSelect = false;
            this.listEvents.Name = "listEvents";
            this.listEvents.Size = new System.Drawing.Size(864, 369);
            this.listEvents.TabIndex = 7;
            this.listEvents.UseCompatibleStateImageBehavior = false;
            this.listEvents.View = System.Windows.Forms.View.Details;
            // 
            // columnEvent
            // 
            this.columnEvent.Text = "Event";
            this.columnEvent.Width = 375;
            // 
            // columnData
            // 
            this.columnData.Text = "Event Data";
            this.columnData.Width = 375;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(885, 618);
            this.Controls.Add(this.labelAppointment);
            this.Controls.Add(this.fieldAppointment);
            this.Controls.Add(this.labelDueDate);
            this.Controls.Add(this.fieldDueDate);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.labelCalendar);
            this.Controls.Add(this.sftCalendar);
            this.Controls.Add(this.listEvents);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SftDate/OCX - Event Viewer";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fieldAppointment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldDueDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftCalendar)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Form1());
        }
        //--locate-marker--

        private string lastEvent = "";              // the last event logged, so repeated events are collapsed
        private bool lastEventDup;

        // ActiveX controls (AxHost) do not take part in the form's automatic scaling, so the form scales their positions and widths
        protected override void ScaleControl(SizeF factor, BoundsSpecified specified) {
            base.ScaleControl(factor, specified);
            foreach (Control c in Controls)
                if (c is AxHost)
                    c.SetBounds((int)Math.Round(c.Left * factor.Width), (int)Math.Round(c.Top * factor.Height), (int)Math.Round(c.Width * factor.Width), c.Height);
        }

        private void Form1_Load(object sender, EventArgs e) {
            // the format, the free-form editing, the week numbers and the Clear button were set at design time
            fieldAppointment.DarkMode = SftDateDarkModeConstants.darkSftDateAuto;
            fieldAppointment.HighContrastMode = SftDateHighContrastConstants.highContrastSftDateAuto;
            fieldDueDate.DarkMode = SftDateDarkModeConstants.darkSftDateAuto;
            fieldDueDate.HighContrastMode = SftDateHighContrastConstants.highContrastSftDateAuto;
            sftCalendar.DarkMode = SftDateDarkModeConstants.darkSftDateAuto;
            sftCalendar.HighContrastMode = SftDateHighContrastConstants.highContrastSftDateAuto;
            DoLayout();
        }

        // The calendar sizes itself to its month, so the event list and the form follow it.
        private void DoLayout() {
            int margin = labelAppointment.Left;
            int top = Math.Max(sftCalendar.Bottom, buttonClear.Bottom) + margin;
            int right = Math.Max(sftCalendar.Right, listEvents.Right) + margin;
            listEvents.SetBounds(margin, top, right - 2 * margin, listEvents.Height);
            columnData.Width = listEvents.ClientSize.Width - columnEvent.Width;
            ClientSize = new Size(right, listEvents.Bottom + margin);
        }

        private static string FormatDate(object date) {
            return date is DateTime ? ((DateTime)date).ToString("yyyy-MM-dd HH:mm") : "(none)";
        }

        private void AddEvent(string title, string data) {
            if (lastEvent == title) {
                if (lastEventDup)
                    return;
                lastEventDup = true;
                data = "Additional " + title + " events ... now suppressed";
            } else {
                lastEvent = title;
                lastEventDup = false;
            }
            ListViewItem item = listEvents.Items.Add(title);
            item.SubItems.Add(data);
            listEvents.SelectedItems.Clear();
            item.Selected = true;
            item.EnsureVisible();
        }

        // Logs an event with its data; DayFormatting is left out, it is fired for every day shown, and so is MouseMove.
        private void LogEvent(object sender, string name, string data = "", string value = "") {
            string title = (sender == fieldAppointment ? "Appointment: " : sender == fieldDueDate ? "DueDate: " : "Calendar: ") + name;
            if (value.Length > 0)
                title += " (" + value + ")";
            AddEvent(title, data);
        }

        private void buttonClear_Click(object sender, EventArgs e) {
            listEvents.Items.Clear();
            lastEvent = "";
            lastEventDup = false;
        }

        // Appointments are only accepted on weekdays.
        private void fieldAppointment_ValueValidating(object sender, _ISftDateEvents_ValueValidatingEvent e) {
            if (e.newValue is DateTime) {
                DayOfWeek day = ((DateTime)e.newValue).DayOfWeek;
                if (day == DayOfWeek.Saturday || day == DayOfWeek.Sunday)
                    e.cancel = true;
            }
            field_ValueValidating(sender, e);
        }

        // Besides dates in the culture's format, the due date accepts +n and -n days from today.
        private void fieldDueDate_TextParsing(object sender, _ISftDateEvents_TextParsingEvent e) {
            Match m = Regex.Match(e.text, @"^\s*([+-])\s*(\d{1,4})\s*$");
            if (m.Success) {
                int days = int.Parse(m.Groups[2].Value) * (m.Groups[1].Value == "-" ? -1 : 1);
                e.value = DateTime.Today.AddDays(days);
                e.handled = true;
            }
            field_TextParsing(sender, e);
        }

        private void field_ValueChanged(object sender, EventArgs e) {
            LogEvent(sender, "ValueChanged", "", ((AxSftDate)sender).Text);
        }

        private void field_RangeChanged(object sender, EventArgs e) {
            LogEvent(sender, "RangeChanged");
        }

        private void field_ValueValidating(object sender, _ISftDateEvents_ValueValidatingEvent e) {
            LogEvent(sender, e.cancel ? "ValueValidating (canceled, a weekend)" : "ValueValidating",
                "NewValue=" + FormatDate(e.newValue) + " NewRangeEnd=" + FormatDate(e.newRangeEnd) + " Cancel=" + e.cancel);
        }

        private void field_TextParsing(object sender, _ISftDateEvents_TextParsingEvent e) {
            LogEvent(sender, "TextParsing", "Text=" + e.text + " Current=" + FormatDate(e.current) + " Handled=" + e.handled + " Value=" + FormatDate(e.value));
        }

        private void field_DropDownOpening(object sender, _ISftDateEvents_DropDownOpeningEvent e) {
            // e.cancel = true would keep the dropdown closed
            LogEvent(sender, "DropDownOpening", "Cancel=" + e.cancel);
        }

        private void field_DropDownOpened(object sender, EventArgs e) {
            LogEvent(sender, "DropDownOpened");
        }

        private void field_DropDownClosed(object sender, EventArgs e) {
            LogEvent(sender, "DropDownClosed");
        }

        private void field_DarkModeChange(object sender, _ISftDateEvents_DarkModeChangeEvent e) {
            LogEvent(sender, "DarkModeChange", "Active=" + e.active);
        }

        private void field_HighContrastChange(object sender, _ISftDateEvents_HighContrastChangeEvent e) {
            LogEvent(sender, "HighContrastChange", "Active=" + e.active);
        }

        private void field_DPIChanged(object sender, _ISftDateEvents_DPIChangedEvent e) {
            LogEvent(sender, "DPIChanged", "DPI=" + e.dPI);
        }

        private void field_KeyDownEvent(object sender, _ISftDateEvents_KeyDownEvent e) {
            // e.keyCode = 0 would mark the key as handled, so the control ignores it
            LogEvent(sender, "KeyDown", "KeyCode=0x" + e.keyCode.ToString("X2") + " Shift=" + e.shift);
        }

        private void field_KeyPressEvent(object sender, _ISftDateEvents_KeyPressEvent e) {
            LogEvent(sender, "KeyPress", "KeyAscii=" + e.keyAscii);
        }

        private void field_KeyUpEvent(object sender, _ISftDateEvents_KeyUpEvent e) {
            LogEvent(sender, "KeyUp", "KeyCode=0x" + e.keyCode.ToString("X2") + " Shift=" + e.shift);
        }

        private void field_MouseDownEvent(object sender, _ISftDateEvents_MouseDownEvent e) {
            LogEvent(sender, "MouseDown", "Button=" + e.button + " Shift=" + e.shift + " x=" + e.xPos + " y=" + e.yPos);
        }

        private void field_MouseUpEvent(object sender, _ISftDateEvents_MouseUpEvent e) {
            LogEvent(sender, "MouseUp", "Button=" + e.button + " Shift=" + e.shift + " x=" + e.xPos + " y=" + e.yPos);
        }

        private void field_MouseDblClk(object sender, _ISftDateEvents_MouseDblClkEvent e) {
            LogEvent(sender, "MouseDblClk", "Button=" + e.button + " Shift=" + e.shift + " x=" + e.xPos + " y=" + e.yPos);
        }

        private void field_FocusIn(object sender, EventArgs e) {
            LogEvent(sender, "FocusIn");
        }

        private void field_FocusOut(object sender, EventArgs e) {
            LogEvent(sender, "FocusOut");
        }

        private void sftCalendar_ValueChanged(object sender, EventArgs e) {
            LogEvent(sender, "ValueChanged", "", FormatDate(sftCalendar.Value));
        }

        private void sftCalendar_RangeChanged(object sender, EventArgs e) {
            LogEvent(sender, "RangeChanged");
        }

        private void sftCalendar_DateActivated(object sender, _ISftCalendarEvents_DateActivatedEvent e) {
            LogEvent(sender, "DateActivated", "Date=" + FormatDate(e.date));
        }

        private void sftCalendar_ViewChanged(object sender, EventArgs e) {
            string[] views = { "Month", "Year", "Decade", "Century" };
            LogEvent(sender, "ViewChanged", "", views[(int)sftCalendar.View]);
        }

        private void sftCalendar_DisplayChanged(object sender, EventArgs e) {
            LogEvent(sender, "DisplayChanged", "", FormatDate(sftCalendar.DisplayStart));
        }

        private void sftCalendar_TodayClicked(object sender, EventArgs e) {
            LogEvent(sender, "TodayClicked");
        }

        private void sftCalendar_ClearClicked(object sender, EventArgs e) {
            LogEvent(sender, "ClearClicked");
        }

        private void sftCalendar_DarkModeChange(object sender, _ISftCalendarEvents_DarkModeChangeEvent e) {
            LogEvent(sender, "DarkModeChange", "Active=" + e.active);
        }

        private void sftCalendar_HighContrastChange(object sender, _ISftCalendarEvents_HighContrastChangeEvent e) {
            LogEvent(sender, "HighContrastChange", "Active=" + e.active);
        }

        private void sftCalendar_DPIChanged(object sender, _ISftCalendarEvents_DPIChangedEvent e) {
            LogEvent(sender, "DPIChanged", "DPI=" + e.dPI);
        }

        private void sftCalendar_KeyDownEvent(object sender, _ISftCalendarEvents_KeyDownEvent e) {
            LogEvent(sender, "KeyDown", "KeyCode=0x" + e.keyCode.ToString("X2") + " Shift=" + e.shift);
        }

        private void sftCalendar_KeyPressEvent(object sender, _ISftCalendarEvents_KeyPressEvent e) {
            LogEvent(sender, "KeyPress", "KeyAscii=" + e.keyAscii);
        }

        private void sftCalendar_KeyUpEvent(object sender, _ISftCalendarEvents_KeyUpEvent e) {
            LogEvent(sender, "KeyUp", "KeyCode=0x" + e.keyCode.ToString("X2") + " Shift=" + e.shift);
        }

        private void sftCalendar_MouseDownEvent(object sender, _ISftCalendarEvents_MouseDownEvent e) {
            LogEvent(sender, "MouseDown", "Button=" + e.button + " Shift=" + e.shift + " x=" + e.xPos + " y=" + e.yPos);
        }

        private void sftCalendar_MouseUpEvent(object sender, _ISftCalendarEvents_MouseUpEvent e) {
            LogEvent(sender, "MouseUp", "Button=" + e.button + " Shift=" + e.shift + " x=" + e.xPos + " y=" + e.yPos);
        }

        private void sftCalendar_MouseDblClk(object sender, _ISftCalendarEvents_MouseDblClkEvent e) {
            LogEvent(sender, "MouseDblClk", "Button=" + e.button + " Shift=" + e.shift + " x=" + e.xPos + " y=" + e.yPos);
        }

        private void sftCalendar_FocusIn(object sender, EventArgs e) {
            LogEvent(sender, "FocusIn");
        }

        private void sftCalendar_FocusOut(object sender, EventArgs e) {
            LogEvent(sender, "FocusOut");
        }
    }
}
