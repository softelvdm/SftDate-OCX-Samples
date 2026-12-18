// SftDate/OCX 2.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftDate-OCX-2.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftDate-OCX-2.0-reference.txt - see AGENTS.md.

using System;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

using AxSftDateLib20;
using SftDateLib20;

namespace DemoSample
{
    public class Form1 : System.Windows.Forms.Form
    {
        private System.Windows.Forms.Label labelDate;
        private AxSftDateLib20.AxSftDate fieldDate;
        private System.Windows.Forms.Label labelLongDate;
        private AxSftDateLib20.AxSftDate fieldLongDate;
        private System.Windows.Forms.Label labelTimeList;
        private AxSftDateLib20.AxSftDate fieldTimeList;
        private System.Windows.Forms.Label labelTimeClock;
        private AxSftDateLib20.AxSftDate fieldTimeClock;
        private System.Windows.Forms.Label labelDateTime;
        private AxSftDateLib20.AxSftDate fieldDateTime;
        private System.Windows.Forms.Label labelRange;
        private AxSftDateLib20.AxSftDate fieldRange;
        private System.Windows.Forms.Label labelOptional;
        private AxSftDateLib20.AxSftDate fieldOptional;
        private System.Windows.Forms.Label labelEmpty;
        private AxSftDateLib20.AxSftDate fieldEmpty;
        private System.Windows.Forms.Label labelFreeForm;
        private AxSftDateLib20.AxSftDate fieldFreeForm;
        private System.Windows.Forms.Label labelCustom;
        private AxSftDateLib20.AxSftDate fieldCustom;
        private System.Windows.Forms.Label labelHelp;
        private System.Windows.Forms.Label labelCulture;
        private System.Windows.Forms.ComboBox comboCulture;
        private System.Windows.Forms.Label labelDarkMode;
        private System.Windows.Forms.ComboBox comboDarkMode;
        private System.Windows.Forms.Label labelHighContrast;
        private System.Windows.Forms.ComboBox comboHighContrast;
        private System.Windows.Forms.Label labelButtons;
        private System.Windows.Forms.ComboBox comboButtons;
        private System.Windows.Forms.Label labelBorder;
        private System.Windows.Forms.ComboBox comboBorder;
        private System.Windows.Forms.Label labelAlignment;
        private System.Windows.Forms.ComboBox comboAlignment;
        private System.Windows.Forms.Label labelAcross;
        private System.Windows.Forms.ComboBox comboAcross;
        private System.Windows.Forms.Label labelDown;
        private System.Windows.Forms.ComboBox comboDown;
        private System.Windows.Forms.Label labelWeekNumbers;
        private System.Windows.Forms.ComboBox comboWeekNumbers;
        private System.Windows.Forms.Label labelFirstDay;
        private System.Windows.Forms.ComboBox comboFirstDay;
        private System.Windows.Forms.Label labelViews;
        private System.Windows.Forms.ComboBox comboViews;
        private System.Windows.Forms.CheckBox checkTrailing;
        private System.Windows.Forms.CheckBox checkTodayButton;
        private System.Windows.Forms.CheckBox checkHighlightToday;
        private System.Windows.Forms.CheckBox checkClearButton;
        private System.Windows.Forms.CheckBox checkHolidays;
        private System.Windows.Forms.CheckBox checkWeekends;
        private System.Windows.Forms.CheckBox checkDisableWeekends;
        private System.Windows.Forms.CheckBox checkRangeSelect;
        private System.Windows.Forms.CheckBox checkThisYear;
        private System.Windows.Forms.CheckBox checkDropOnFocus;
        private System.Windows.Forms.CheckBox checkAutoAdvance;
        private System.Windows.Forms.CheckBox checkColors;
        private System.Windows.Forms.CheckBox checkThemes;
        private AxSftDateLib20.AxSftCalendar sftCalendar;
        private System.Windows.Forms.Label labelSelection;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.GroupBox groupFields;
        private System.Windows.Forms.GroupBox groupOptions;
        private System.Windows.Forms.GroupBox groupCalendar;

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
            this.labelDate = new System.Windows.Forms.Label();
            this.fieldDate = new AxSftDateLib20.AxSftDate();
            this.labelLongDate = new System.Windows.Forms.Label();
            this.fieldLongDate = new AxSftDateLib20.AxSftDate();
            this.labelTimeList = new System.Windows.Forms.Label();
            this.fieldTimeList = new AxSftDateLib20.AxSftDate();
            this.labelTimeClock = new System.Windows.Forms.Label();
            this.fieldTimeClock = new AxSftDateLib20.AxSftDate();
            this.labelDateTime = new System.Windows.Forms.Label();
            this.fieldDateTime = new AxSftDateLib20.AxSftDate();
            this.labelRange = new System.Windows.Forms.Label();
            this.fieldRange = new AxSftDateLib20.AxSftDate();
            this.labelOptional = new System.Windows.Forms.Label();
            this.fieldOptional = new AxSftDateLib20.AxSftDate();
            this.labelEmpty = new System.Windows.Forms.Label();
            this.fieldEmpty = new AxSftDateLib20.AxSftDate();
            this.labelFreeForm = new System.Windows.Forms.Label();
            this.fieldFreeForm = new AxSftDateLib20.AxSftDate();
            this.labelCustom = new System.Windows.Forms.Label();
            this.fieldCustom = new AxSftDateLib20.AxSftDate();
            this.labelHelp = new System.Windows.Forms.Label();
            this.labelCulture = new System.Windows.Forms.Label();
            this.comboCulture = new System.Windows.Forms.ComboBox();
            this.labelDarkMode = new System.Windows.Forms.Label();
            this.comboDarkMode = new System.Windows.Forms.ComboBox();
            this.labelHighContrast = new System.Windows.Forms.Label();
            this.comboHighContrast = new System.Windows.Forms.ComboBox();
            this.labelButtons = new System.Windows.Forms.Label();
            this.comboButtons = new System.Windows.Forms.ComboBox();
            this.labelBorder = new System.Windows.Forms.Label();
            this.comboBorder = new System.Windows.Forms.ComboBox();
            this.labelAlignment = new System.Windows.Forms.Label();
            this.comboAlignment = new System.Windows.Forms.ComboBox();
            this.labelAcross = new System.Windows.Forms.Label();
            this.comboAcross = new System.Windows.Forms.ComboBox();
            this.labelDown = new System.Windows.Forms.Label();
            this.comboDown = new System.Windows.Forms.ComboBox();
            this.labelWeekNumbers = new System.Windows.Forms.Label();
            this.comboWeekNumbers = new System.Windows.Forms.ComboBox();
            this.labelFirstDay = new System.Windows.Forms.Label();
            this.comboFirstDay = new System.Windows.Forms.ComboBox();
            this.labelViews = new System.Windows.Forms.Label();
            this.comboViews = new System.Windows.Forms.ComboBox();
            this.checkTrailing = new System.Windows.Forms.CheckBox();
            this.checkTodayButton = new System.Windows.Forms.CheckBox();
            this.checkHighlightToday = new System.Windows.Forms.CheckBox();
            this.checkClearButton = new System.Windows.Forms.CheckBox();
            this.checkHolidays = new System.Windows.Forms.CheckBox();
            this.checkWeekends = new System.Windows.Forms.CheckBox();
            this.checkDisableWeekends = new System.Windows.Forms.CheckBox();
            this.checkRangeSelect = new System.Windows.Forms.CheckBox();
            this.checkThisYear = new System.Windows.Forms.CheckBox();
            this.checkDropOnFocus = new System.Windows.Forms.CheckBox();
            this.checkAutoAdvance = new System.Windows.Forms.CheckBox();
            this.checkColors = new System.Windows.Forms.CheckBox();
            this.checkThemes = new System.Windows.Forms.CheckBox();
            this.sftCalendar = new AxSftDateLib20.AxSftCalendar();
            this.labelSelection = new System.Windows.Forms.Label();
            this.buttonClose = new System.Windows.Forms.Button();
            this.groupFields = new System.Windows.Forms.GroupBox();
            this.groupOptions = new System.Windows.Forms.GroupBox();
            this.groupCalendar = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.fieldDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldLongDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldTimeList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldTimeClock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldDateTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldRange)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldOptional)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldEmpty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldFreeForm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldCustom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftCalendar)).BeginInit();
            this.SuspendLayout();
            // 
            // labelDate
            // 
            this.labelDate.Location = new System.Drawing.Point(21, 39);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(96, 13);
            this.labelDate.TabIndex = 0;
            this.labelDate.Text = "&Date:";
            // 
            // fieldDate
            // 
            this.fieldDate.Location = new System.Drawing.Point(120, 33);
            this.fieldDate.Name = "fieldDate";
            this.fieldDate.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("fieldDate.OcxState")));
            this.fieldDate.Size = new System.Drawing.Size(234, 22);
            this.fieldDate.TabIndex = 1;
            this.fieldDate.DayFormatting += new AxSftDateLib20._ISftDateEvents_DayFormattingEventHandler(this.field_DayFormatting);
            this.fieldDate.DarkModeChange += new AxSftDateLib20._ISftDateEvents_DarkModeChangeEventHandler(this.field_DarkModeChange);
            // 
            // labelLongDate
            // 
            this.labelLongDate.Location = new System.Drawing.Point(21, 68);
            this.labelLongDate.Name = "labelLongDate";
            this.labelLongDate.Size = new System.Drawing.Size(96, 13);
            this.labelLongDate.TabIndex = 2;
            this.labelLongDate.Text = "&Long date:";
            // 
            // fieldLongDate
            // 
            this.fieldLongDate.Location = new System.Drawing.Point(120, 62);
            this.fieldLongDate.Name = "fieldLongDate";
            this.fieldLongDate.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("fieldLongDate.OcxState")));
            this.fieldLongDate.Size = new System.Drawing.Size(234, 22);
            this.fieldLongDate.TabIndex = 3;
            this.fieldLongDate.DayFormatting += new AxSftDateLib20._ISftDateEvents_DayFormattingEventHandler(this.field_DayFormatting);
            this.fieldLongDate.DarkModeChange += new AxSftDateLib20._ISftDateEvents_DarkModeChangeEventHandler(this.field_DarkModeChange);
            // 
            // labelTimeList
            // 
            this.labelTimeList.Location = new System.Drawing.Point(21, 98);
            this.labelTimeList.Name = "labelTimeList";
            this.labelTimeList.Size = new System.Drawing.Size(96, 13);
            this.labelTimeList.TabIndex = 4;
            this.labelTimeList.Text = "&Time (list):";
            // 
            // fieldTimeList
            // 
            this.fieldTimeList.Location = new System.Drawing.Point(120, 91);
            this.fieldTimeList.Name = "fieldTimeList";
            this.fieldTimeList.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("fieldTimeList.OcxState")));
            this.fieldTimeList.Size = new System.Drawing.Size(234, 22);
            this.fieldTimeList.TabIndex = 5;
            this.fieldTimeList.DayFormatting += new AxSftDateLib20._ISftDateEvents_DayFormattingEventHandler(this.field_DayFormatting);
            this.fieldTimeList.DarkModeChange += new AxSftDateLib20._ISftDateEvents_DarkModeChangeEventHandler(this.field_DarkModeChange);
            // 
            // labelTimeClock
            // 
            this.labelTimeClock.Location = new System.Drawing.Point(21, 127);
            this.labelTimeClock.Name = "labelTimeClock";
            this.labelTimeClock.Size = new System.Drawing.Size(96, 13);
            this.labelTimeClock.TabIndex = 6;
            this.labelTimeClock.Text = "Time (&clock):";
            // 
            // fieldTimeClock
            // 
            this.fieldTimeClock.Location = new System.Drawing.Point(120, 120);
            this.fieldTimeClock.Name = "fieldTimeClock";
            this.fieldTimeClock.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("fieldTimeClock.OcxState")));
            this.fieldTimeClock.Size = new System.Drawing.Size(234, 22);
            this.fieldTimeClock.TabIndex = 7;
            this.fieldTimeClock.DayFormatting += new AxSftDateLib20._ISftDateEvents_DayFormattingEventHandler(this.field_DayFormatting);
            this.fieldTimeClock.DarkModeChange += new AxSftDateLib20._ISftDateEvents_DarkModeChangeEventHandler(this.field_DarkModeChange);
            // 
            // labelDateTime
            // 
            this.labelDateTime.Location = new System.Drawing.Point(21, 156);
            this.labelDateTime.Name = "labelDateTime";
            this.labelDateTime.Size = new System.Drawing.Size(96, 13);
            this.labelDateTime.TabIndex = 8;
            this.labelDateTime.Text = "Date &and time:";
            // 
            // fieldDateTime
            // 
            this.fieldDateTime.Location = new System.Drawing.Point(120, 150);
            this.fieldDateTime.Name = "fieldDateTime";
            this.fieldDateTime.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("fieldDateTime.OcxState")));
            this.fieldDateTime.Size = new System.Drawing.Size(234, 22);
            this.fieldDateTime.TabIndex = 9;
            this.fieldDateTime.DayFormatting += new AxSftDateLib20._ISftDateEvents_DayFormattingEventHandler(this.field_DayFormatting);
            this.fieldDateTime.DarkModeChange += new AxSftDateLib20._ISftDateEvents_DarkModeChangeEventHandler(this.field_DarkModeChange);
            // 
            // labelRange
            // 
            this.labelRange.Location = new System.Drawing.Point(21, 185);
            this.labelRange.Name = "labelRange";
            this.labelRange.Size = new System.Drawing.Size(96, 13);
            this.labelRange.TabIndex = 10;
            this.labelRange.Text = "&Range:";
            // 
            // fieldRange
            // 
            this.fieldRange.Location = new System.Drawing.Point(120, 179);
            this.fieldRange.Name = "fieldRange";
            this.fieldRange.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("fieldRange.OcxState")));
            this.fieldRange.Size = new System.Drawing.Size(234, 22);
            this.fieldRange.TabIndex = 11;
            this.fieldRange.DayFormatting += new AxSftDateLib20._ISftDateEvents_DayFormattingEventHandler(this.field_DayFormatting);
            this.fieldRange.DarkModeChange += new AxSftDateLib20._ISftDateEvents_DarkModeChangeEventHandler(this.field_DarkModeChange);
            // 
            // labelOptional
            // 
            this.labelOptional.Location = new System.Drawing.Point(21, 215);
            this.labelOptional.Name = "labelOptional";
            this.labelOptional.Size = new System.Drawing.Size(96, 13);
            this.labelOptional.TabIndex = 12;
            this.labelOptional.Text = "&Optional date:";
            // 
            // fieldOptional
            // 
            this.fieldOptional.Location = new System.Drawing.Point(120, 208);
            this.fieldOptional.Name = "fieldOptional";
            this.fieldOptional.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("fieldOptional.OcxState")));
            this.fieldOptional.Size = new System.Drawing.Size(234, 22);
            this.fieldOptional.TabIndex = 13;
            this.fieldOptional.DayFormatting += new AxSftDateLib20._ISftDateEvents_DayFormattingEventHandler(this.field_DayFormatting);
            this.fieldOptional.DarkModeChange += new AxSftDateLib20._ISftDateEvents_DarkModeChangeEventHandler(this.field_DarkModeChange);
            // 
            // labelEmpty
            // 
            this.labelEmpty.Location = new System.Drawing.Point(21, 244);
            this.labelEmpty.Name = "labelEmpty";
            this.labelEmpty.Size = new System.Drawing.Size(96, 13);
            this.labelEmpty.TabIndex = 14;
            this.labelEmpty.Text = "&Empty allowed:";
            // 
            // fieldEmpty
            // 
            this.fieldEmpty.Location = new System.Drawing.Point(120, 237);
            this.fieldEmpty.Name = "fieldEmpty";
            this.fieldEmpty.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("fieldEmpty.OcxState")));
            this.fieldEmpty.Size = new System.Drawing.Size(234, 22);
            this.fieldEmpty.TabIndex = 15;
            this.fieldEmpty.DayFormatting += new AxSftDateLib20._ISftDateEvents_DayFormattingEventHandler(this.field_DayFormatting);
            this.fieldEmpty.DarkModeChange += new AxSftDateLib20._ISftDateEvents_DarkModeChangeEventHandler(this.field_DarkModeChange);
            // 
            // labelFreeForm
            // 
            this.labelFreeForm.Location = new System.Drawing.Point(21, 273);
            this.labelFreeForm.Name = "labelFreeForm";
            this.labelFreeForm.Size = new System.Drawing.Size(96, 13);
            this.labelFreeForm.TabIndex = 16;
            this.labelFreeForm.Text = "&Free-form:";
            // 
            // fieldFreeForm
            // 
            this.fieldFreeForm.Location = new System.Drawing.Point(120, 267);
            this.fieldFreeForm.Name = "fieldFreeForm";
            this.fieldFreeForm.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("fieldFreeForm.OcxState")));
            this.fieldFreeForm.Size = new System.Drawing.Size(234, 22);
            this.fieldFreeForm.TabIndex = 17;
            this.fieldFreeForm.DayFormatting += new AxSftDateLib20._ISftDateEvents_DayFormattingEventHandler(this.field_DayFormatting);
            this.fieldFreeForm.DarkModeChange += new AxSftDateLib20._ISftDateEvents_DarkModeChangeEventHandler(this.field_DarkModeChange);
            // 
            // labelCustom
            // 
            this.labelCustom.Location = new System.Drawing.Point(21, 302);
            this.labelCustom.Name = "labelCustom";
            this.labelCustom.Size = new System.Drawing.Size(96, 13);
            this.labelCustom.TabIndex = 18;
            this.labelCustom.Text = "Custo&m format:";
            // 
            // fieldCustom
            // 
            this.fieldCustom.Location = new System.Drawing.Point(120, 296);
            this.fieldCustom.Name = "fieldCustom";
            this.fieldCustom.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("fieldCustom.OcxState")));
            this.fieldCustom.Size = new System.Drawing.Size(234, 22);
            this.fieldCustom.TabIndex = 19;
            this.fieldCustom.DayFormatting += new AxSftDateLib20._ISftDateEvents_DayFormattingEventHandler(this.field_DayFormatting);
            this.fieldCustom.DarkModeChange += new AxSftDateLib20._ISftDateEvents_DarkModeChangeEventHandler(this.field_DarkModeChange);
            // 
            // labelHelp
            // 
            this.labelHelp.Location = new System.Drawing.Point(11, 340);
            this.labelHelp.Name = "labelHelp";
            this.labelHelp.Size = new System.Drawing.Size(354, 117);
            this.labelHelp.TabIndex = 20;
            this.labelHelp.Text = "";
            // 
            // labelCulture
            // 
            this.labelCulture.Location = new System.Drawing.Point(387, 36);
            this.labelCulture.Name = "labelCulture";
            this.labelCulture.Size = new System.Drawing.Size(105, 13);
            this.labelCulture.TabIndex = 21;
            this.labelCulture.Text = "C&ulture:";
            // 
            // comboCulture
            // 
            this.comboCulture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCulture.DropDownWidth = 255;
            this.comboCulture.Location = new System.Drawing.Point(495, 33);
            this.comboCulture.Name = "comboCulture";
            this.comboCulture.Size = new System.Drawing.Size(135, 21);
            this.comboCulture.TabIndex = 22;
            this.comboCulture.SelectedIndexChanged += new System.EventHandler(this.option_Changed);
            // 
            // labelDarkMode
            // 
            this.labelDarkMode.Location = new System.Drawing.Point(387, 62);
            this.labelDarkMode.Name = "labelDarkMode";
            this.labelDarkMode.Size = new System.Drawing.Size(105, 13);
            this.labelDarkMode.TabIndex = 23;
            this.labelDarkMode.Text = "Dar&k mode:";
            // 
            // comboDarkMode
            // 
            this.comboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDarkMode.Location = new System.Drawing.Point(495, 59);
            this.comboDarkMode.Name = "comboDarkMode";
            this.comboDarkMode.Size = new System.Drawing.Size(135, 21);
            this.comboDarkMode.TabIndex = 24;
            this.comboDarkMode.SelectedIndexChanged += new System.EventHandler(this.option_Changed);
            // 
            // labelHighContrast
            // 
            this.labelHighContrast.Location = new System.Drawing.Point(387, 88);
            this.labelHighContrast.Name = "labelHighContrast";
            this.labelHighContrast.Size = new System.Drawing.Size(105, 13);
            this.labelHighContrast.TabIndex = 25;
            this.labelHighContrast.Text = "&High contrast:";
            // 
            // comboHighContrast
            // 
            this.comboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHighContrast.Location = new System.Drawing.Point(495, 85);
            this.comboHighContrast.Name = "comboHighContrast";
            this.comboHighContrast.Size = new System.Drawing.Size(135, 21);
            this.comboHighContrast.TabIndex = 26;
            this.comboHighContrast.SelectedIndexChanged += new System.EventHandler(this.option_Changed);
            // 
            // labelButtons
            // 
            this.labelButtons.Location = new System.Drawing.Point(387, 114);
            this.labelButtons.Name = "labelButtons";
            this.labelButtons.Size = new System.Drawing.Size(105, 13);
            this.labelButtons.TabIndex = 27;
            this.labelButtons.Text = "&Buttons:";
            // 
            // comboButtons
            // 
            this.comboButtons.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboButtons.Location = new System.Drawing.Point(495, 111);
            this.comboButtons.Name = "comboButtons";
            this.comboButtons.Size = new System.Drawing.Size(135, 21);
            this.comboButtons.TabIndex = 28;
            this.comboButtons.SelectedIndexChanged += new System.EventHandler(this.option_Changed);
            // 
            // labelBorder
            // 
            this.labelBorder.Location = new System.Drawing.Point(387, 140);
            this.labelBorder.Name = "labelBorder";
            this.labelBorder.Size = new System.Drawing.Size(105, 13);
            this.labelBorder.TabIndex = 29;
            this.labelBorder.Text = "Border:";
            // 
            // comboBorder
            // 
            this.comboBorder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBorder.Location = new System.Drawing.Point(495, 137);
            this.comboBorder.Name = "comboBorder";
            this.comboBorder.Size = new System.Drawing.Size(135, 21);
            this.comboBorder.TabIndex = 30;
            this.comboBorder.SelectedIndexChanged += new System.EventHandler(this.option_Changed);
            // 
            // labelAlignment
            // 
            this.labelAlignment.Location = new System.Drawing.Point(387, 166);
            this.labelAlignment.Name = "labelAlignment";
            this.labelAlignment.Size = new System.Drawing.Size(105, 13);
            this.labelAlignment.TabIndex = 31;
            this.labelAlignment.Text = "Dropdown al&ignment:";
            // 
            // comboAlignment
            // 
            this.comboAlignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAlignment.Location = new System.Drawing.Point(495, 163);
            this.comboAlignment.Name = "comboAlignment";
            this.comboAlignment.Size = new System.Drawing.Size(135, 21);
            this.comboAlignment.TabIndex = 32;
            this.comboAlignment.SelectedIndexChanged += new System.EventHandler(this.option_Changed);
            // 
            // labelAcross
            // 
            this.labelAcross.Location = new System.Drawing.Point(387, 192);
            this.labelAcross.Name = "labelAcross";
            this.labelAcross.Size = new System.Drawing.Size(105, 13);
            this.labelAcross.TabIndex = 33;
            this.labelAcross.Text = "Months acro&ss:";
            // 
            // comboAcross
            // 
            this.comboAcross.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAcross.Location = new System.Drawing.Point(495, 189);
            this.comboAcross.Name = "comboAcross";
            this.comboAcross.Size = new System.Drawing.Size(135, 21);
            this.comboAcross.TabIndex = 34;
            this.comboAcross.SelectedIndexChanged += new System.EventHandler(this.option_Changed);
            // 
            // labelDown
            // 
            this.labelDown.Location = new System.Drawing.Point(387, 218);
            this.labelDown.Name = "labelDown";
            this.labelDown.Size = new System.Drawing.Size(105, 13);
            this.labelDown.TabIndex = 35;
            this.labelDown.Text = "Months do&wn:";
            // 
            // comboDown
            // 
            this.comboDown.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDown.Location = new System.Drawing.Point(495, 215);
            this.comboDown.Name = "comboDown";
            this.comboDown.Size = new System.Drawing.Size(135, 21);
            this.comboDown.TabIndex = 36;
            this.comboDown.SelectedIndexChanged += new System.EventHandler(this.option_Changed);
            // 
            // labelWeekNumbers
            // 
            this.labelWeekNumbers.Location = new System.Drawing.Point(387, 244);
            this.labelWeekNumbers.Name = "labelWeekNumbers";
            this.labelWeekNumbers.Size = new System.Drawing.Size(105, 13);
            this.labelWeekNumbers.TabIndex = 37;
            this.labelWeekNumbers.Text = "Week &numbers:";
            // 
            // comboWeekNumbers
            // 
            this.comboWeekNumbers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboWeekNumbers.Location = new System.Drawing.Point(495, 241);
            this.comboWeekNumbers.Name = "comboWeekNumbers";
            this.comboWeekNumbers.Size = new System.Drawing.Size(135, 21);
            this.comboWeekNumbers.TabIndex = 38;
            this.comboWeekNumbers.SelectedIndexChanged += new System.EventHandler(this.option_Changed);
            // 
            // labelFirstDay
            // 
            this.labelFirstDay.Location = new System.Drawing.Point(387, 270);
            this.labelFirstDay.Name = "labelFirstDay";
            this.labelFirstDay.Size = new System.Drawing.Size(105, 13);
            this.labelFirstDay.TabIndex = 39;
            this.labelFirstDay.Text = "First da&y of week:";
            // 
            // comboFirstDay
            // 
            this.comboFirstDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFirstDay.Location = new System.Drawing.Point(495, 267);
            this.comboFirstDay.Name = "comboFirstDay";
            this.comboFirstDay.Size = new System.Drawing.Size(135, 21);
            this.comboFirstDay.TabIndex = 40;
            this.comboFirstDay.SelectedIndexChanged += new System.EventHandler(this.option_Changed);
            // 
            // labelViews
            // 
            this.labelViews.Location = new System.Drawing.Point(387, 296);
            this.labelViews.Name = "labelViews";
            this.labelViews.Size = new System.Drawing.Size(105, 13);
            this.labelViews.TabIndex = 41;
            this.labelViews.Text = "&Views:";
            // 
            // comboViews
            // 
            this.comboViews.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboViews.Location = new System.Drawing.Point(495, 293);
            this.comboViews.Name = "comboViews";
            this.comboViews.Size = new System.Drawing.Size(135, 21);
            this.comboViews.TabIndex = 42;
            this.comboViews.SelectedIndexChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkTrailing
            // 
            this.checkTrailing.AutoSize = false;
            this.checkTrailing.Location = new System.Drawing.Point(642, 33);
            this.checkTrailing.Name = "checkTrailing";
            this.checkTrailing.Size = new System.Drawing.Size(177, 17);
            this.checkTrailing.TabIndex = 43;
            this.checkTrailing.Text = "Days of other months";
            this.checkTrailing.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkTodayButton
            // 
            this.checkTodayButton.AutoSize = false;
            this.checkTodayButton.Location = new System.Drawing.Point(642, 55);
            this.checkTodayButton.Name = "checkTodayButton";
            this.checkTodayButton.Size = new System.Drawing.Size(177, 17);
            this.checkTodayButton.TabIndex = 44;
            this.checkTodayButton.Text = "Today button";
            this.checkTodayButton.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkHighlightToday
            // 
            this.checkHighlightToday.AutoSize = false;
            this.checkHighlightToday.Location = new System.Drawing.Point(642, 78);
            this.checkHighlightToday.Name = "checkHighlightToday";
            this.checkHighlightToday.Size = new System.Drawing.Size(177, 17);
            this.checkHighlightToday.TabIndex = 45;
            this.checkHighlightToday.Text = "Highlight today";
            this.checkHighlightToday.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkClearButton
            // 
            this.checkClearButton.AutoSize = false;
            this.checkClearButton.Location = new System.Drawing.Point(642, 101);
            this.checkClearButton.Name = "checkClearButton";
            this.checkClearButton.Size = new System.Drawing.Size(177, 17);
            this.checkClearButton.TabIndex = 46;
            this.checkClearButton.Text = "Clear button in calendars";
            this.checkClearButton.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkHolidays
            // 
            this.checkHolidays.AutoSize = false;
            this.checkHolidays.Location = new System.Drawing.Point(642, 124);
            this.checkHolidays.Name = "checkHolidays";
            this.checkHolidays.Size = new System.Drawing.Size(177, 17);
            this.checkHolidays.TabIndex = 47;
            this.checkHolidays.Text = "Holidays (s&pecial dates)";
            this.checkHolidays.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkWeekends
            // 
            this.checkWeekends.AutoSize = false;
            this.checkWeekends.Location = new System.Drawing.Point(642, 146);
            this.checkWeekends.Name = "checkWeekends";
            this.checkWeekends.Size = new System.Drawing.Size(177, 17);
            this.checkWeekends.TabIndex = 48;
            this.checkWeekends.Text = "Color weekends (event)";
            this.checkWeekends.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkDisableWeekends
            // 
            this.checkDisableWeekends.AutoSize = false;
            this.checkDisableWeekends.Location = new System.Drawing.Point(642, 169);
            this.checkDisableWeekends.Name = "checkDisableWeekends";
            this.checkDisableWeekends.Size = new System.Drawing.Size(177, 17);
            this.checkDisableWeekends.TabIndex = 49;
            this.checkDisableWeekends.Text = "Disable weekends";
            this.checkDisableWeekends.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkRangeSelect
            // 
            this.checkRangeSelect.AutoSize = false;
            this.checkRangeSelect.Location = new System.Drawing.Point(642, 192);
            this.checkRangeSelect.Name = "checkRangeSelect";
            this.checkRangeSelect.Size = new System.Drawing.Size(177, 17);
            this.checkRangeSelect.TabIndex = 50;
            this.checkRangeSelect.Text = "Calendar selects a ran&ge";
            this.checkRangeSelect.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkThisYear
            // 
            this.checkThisYear.AutoSize = false;
            this.checkThisYear.Location = new System.Drawing.Point(642, 215);
            this.checkThisYear.Name = "checkThisYear";
            this.checkThisYear.Size = new System.Drawing.Size(177, 17);
            this.checkThisYear.TabIndex = 51;
            this.checkThisYear.Text = "Limit to this year";
            this.checkThisYear.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkDropOnFocus
            // 
            this.checkDropOnFocus.AutoSize = false;
            this.checkDropOnFocus.Location = new System.Drawing.Point(642, 237);
            this.checkDropOnFocus.Name = "checkDropOnFocus";
            this.checkDropOnFocus.Size = new System.Drawing.Size(177, 17);
            this.checkDropOnFocus.TabIndex = 52;
            this.checkDropOnFocus.Text = "Open the dropdown on focus";
            this.checkDropOnFocus.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkAutoAdvance
            // 
            this.checkAutoAdvance.AutoSize = false;
            this.checkAutoAdvance.Location = new System.Drawing.Point(642, 260);
            this.checkAutoAdvance.Name = "checkAutoAdvance";
            this.checkAutoAdvance.Size = new System.Drawing.Size(177, 17);
            this.checkAutoAdvance.TabIndex = 53;
            this.checkAutoAdvance.Text = "Auto advance to the next part";
            this.checkAutoAdvance.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkColors
            // 
            this.checkColors.AutoSize = false;
            this.checkColors.Location = new System.Drawing.Point(642, 283);
            this.checkColors.Name = "checkColors";
            this.checkColors.Size = new System.Drawing.Size(177, 17);
            this.checkColors.TabIndex = 54;
            this.checkColors.Text = "Custom colors";
            this.checkColors.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // checkThemes
            // 
            this.checkThemes.AutoSize = false;
            this.checkThemes.Location = new System.Drawing.Point(642, 306);
            this.checkThemes.Name = "checkThemes";
            this.checkThemes.Size = new System.Drawing.Size(177, 17);
            this.checkThemes.TabIndex = 55;
            this.checkThemes.Text = "Use themes";
            this.checkThemes.CheckedChanged += new System.EventHandler(this.option_Changed);
            // 
            // sftCalendar
            // 
            this.sftCalendar.Location = new System.Drawing.Point(386, 372);
            this.sftCalendar.Name = "sftCalendar";
            this.sftCalendar.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("sftCalendar.OcxState")));
            this.sftCalendar.Size = new System.Drawing.Size(460, 230);
            this.sftCalendar.TabIndex = 56;
            this.sftCalendar.ValueChanged += new System.EventHandler(this.sftCalendar_ValueChanged);
            this.sftCalendar.RangeChanged += new System.EventHandler(this.sftCalendar_ValueChanged);
            this.sftCalendar.DayFormatting += new AxSftDateLib20._ISftCalendarEvents_DayFormattingEventHandler(this.sftCalendar_DayFormatting);
            this.sftCalendar.DarkModeChange += new AxSftDateLib20._ISftCalendarEvents_DarkModeChangeEventHandler(this.sftCalendar_DarkModeChange);
            // 
            // labelSelection
            // 
            this.labelSelection.Location = new System.Drawing.Point(386, 540);
            this.labelSelection.Name = "labelSelection";
            this.labelSelection.Size = new System.Drawing.Size(429, 16);
            this.labelSelection.TabIndex = 57;
            this.labelSelection.Text = "Selected:";
            this.labelSelection.UseMnemonic = false;
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(750, 561);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(75, 23);
            this.buttonClose.TabIndex = 58;
            this.buttonClose.Text = "Close";
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // groupFields
            // 
            this.groupFields.Location = new System.Drawing.Point(11, 11);
            this.groupFields.Name = "groupFields";
            this.groupFields.Size = new System.Drawing.Size(354, 319);
            this.groupFields.TabIndex = 59;
            this.groupFields.TabStop = false;
            this.groupFields.Text = "SftDate fields";
            // 
            // groupOptions
            // 
            this.groupOptions.Location = new System.Drawing.Point(375, 11);
            this.groupOptions.Name = "groupOptions";
            this.groupOptions.Size = new System.Drawing.Size(450, 333);
            this.groupOptions.TabIndex = 60;
            this.groupOptions.TabStop = false;
            this.groupOptions.Text = "Options";
            // 
            // groupCalendar
            // 
            this.groupCalendar.Location = new System.Drawing.Point(375, 353);
            this.groupCalendar.Name = "groupCalendar";
            this.groupCalendar.Size = new System.Drawing.Size(450, 195);
            this.groupCalendar.TabIndex = 61;
            this.groupCalendar.TabStop = false;
            this.groupCalendar.Text = "SftCalendar";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonClose;
            this.ClientSize = new System.Drawing.Size(836, 595);
            this.Controls.Add(this.labelDate);
            this.Controls.Add(this.fieldDate);
            this.Controls.Add(this.labelLongDate);
            this.Controls.Add(this.fieldLongDate);
            this.Controls.Add(this.labelTimeList);
            this.Controls.Add(this.fieldTimeList);
            this.Controls.Add(this.labelTimeClock);
            this.Controls.Add(this.fieldTimeClock);
            this.Controls.Add(this.labelDateTime);
            this.Controls.Add(this.fieldDateTime);
            this.Controls.Add(this.labelRange);
            this.Controls.Add(this.fieldRange);
            this.Controls.Add(this.labelOptional);
            this.Controls.Add(this.fieldOptional);
            this.Controls.Add(this.labelEmpty);
            this.Controls.Add(this.fieldEmpty);
            this.Controls.Add(this.labelFreeForm);
            this.Controls.Add(this.fieldFreeForm);
            this.Controls.Add(this.labelCustom);
            this.Controls.Add(this.fieldCustom);
            this.Controls.Add(this.labelHelp);
            this.Controls.Add(this.labelCulture);
            this.Controls.Add(this.comboCulture);
            this.Controls.Add(this.labelDarkMode);
            this.Controls.Add(this.comboDarkMode);
            this.Controls.Add(this.labelHighContrast);
            this.Controls.Add(this.comboHighContrast);
            this.Controls.Add(this.labelButtons);
            this.Controls.Add(this.comboButtons);
            this.Controls.Add(this.labelBorder);
            this.Controls.Add(this.comboBorder);
            this.Controls.Add(this.labelAlignment);
            this.Controls.Add(this.comboAlignment);
            this.Controls.Add(this.labelAcross);
            this.Controls.Add(this.comboAcross);
            this.Controls.Add(this.labelDown);
            this.Controls.Add(this.comboDown);
            this.Controls.Add(this.labelWeekNumbers);
            this.Controls.Add(this.comboWeekNumbers);
            this.Controls.Add(this.labelFirstDay);
            this.Controls.Add(this.comboFirstDay);
            this.Controls.Add(this.labelViews);
            this.Controls.Add(this.comboViews);
            this.Controls.Add(this.checkTrailing);
            this.Controls.Add(this.checkTodayButton);
            this.Controls.Add(this.checkHighlightToday);
            this.Controls.Add(this.checkClearButton);
            this.Controls.Add(this.checkHolidays);
            this.Controls.Add(this.checkWeekends);
            this.Controls.Add(this.checkDisableWeekends);
            this.Controls.Add(this.checkRangeSelect);
            this.Controls.Add(this.checkThisYear);
            this.Controls.Add(this.checkDropOnFocus);
            this.Controls.Add(this.checkAutoAdvance);
            this.Controls.Add(this.checkColors);
            this.Controls.Add(this.checkThemes);
            this.Controls.Add(this.sftCalendar);
            this.Controls.Add(this.labelSelection);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.groupFields);
            this.Controls.Add(this.groupOptions);
            this.Controls.Add(this.groupCalendar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SftDate/OCX - Demo Sample";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fieldDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldLongDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldTimeList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldTimeClock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldDateTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldRange)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldOptional)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldEmpty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldFreeForm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fieldCustom)).EndInit();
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

        // A culture is a locale name (empty for the Windows setting) and a calendar system (the locale's own, or one of its alternate calendars)
        private class Culture {
            public string Name, Locale;
            public SftDateCalendarTypeConstants Calendar;
            public Culture(string name, string locale, SftDateCalendarTypeConstants calendar) { Name = name; Locale = locale; Calendar = calendar; }
            public override string ToString() { return Name; }
        }

        private static readonly Culture[] cultures = {
            new Culture("(Windows setting)", "", SftDateCalendarTypeConstants.calendarSftDateDefault),
            new Culture("English (United States)", "en-US", SftDateCalendarTypeConstants.calendarSftDateDefault),
            new Culture("German (Germany)", "de-DE", SftDateCalendarTypeConstants.calendarSftDateDefault),
            new Culture("French (France)", "fr-FR", SftDateCalendarTypeConstants.calendarSftDateDefault),
            new Culture("Japanese (Japan), Japanese calendar", "ja-JP", SftDateCalendarTypeConstants.calendarSftDateJapanese),
            new Culture("Arabic (Saudi Arabia), Um Al Qura calendar", "ar-SA", SftDateCalendarTypeConstants.calendarSftDateDefault),
            new Culture("Hebrew (Israel), Hebrew calendar", "he-IL", SftDateCalendarTypeConstants.calendarSftDateHebrew),
            new Culture("Thai (Thailand), Buddhist calendar", "th-TH", SftDateCalendarTypeConstants.calendarSftDateDefault),
            new Culture("Persian (Iran), Persian calendar", "fa-IR", SftDateCalendarTypeConstants.calendarSftDateDefault),
        };
        private static readonly SftDateBorderConstants[] borderStyles = {
            SftDateBorderConstants.borderSftDateFixedSingle, SftDateBorderConstants.borderSftDateFixed3D, SftDateBorderConstants.borderSftDateNone,
        };
        private static readonly SftDateViewsConstants[] viewSets = {
            SftDateViewsConstants.viewsSftDateAll,
            SftDateViewsConstants.viewsSftDateMonth | SftDateViewsConstants.viewsSftDateYear,
            SftDateViewsConstants.viewsSftDateMonth,
        };

        private const uint DefaultColor = unchecked((uint)SftDateColorConstants.colorSftDateDefault);
        private static uint Ole(Color color) { return (uint)ColorTranslator.ToOle(color); }

        private AxSftDate[] fields;
        private DateTime minDate, maxDate;          // the controls' own limits
        private bool initialized;

        // calls field for each field and calendar for the calendar
        private void ForEachControl(Action<AxSftDate> field, Action<AxSftCalendar> calendar) {
            foreach (AxSftDate f in fields)
                field(f);
            calendar(sftCalendar);
        }

        // calls action for the Calendar object of each control, which holds the calendar settings of the fields' dropdowns too
        private void ForEachCalendar(Action<SftDateCalendar> action) {
            ForEachControl(f => action(f.Calendar), c => action(c.Calendar));
        }

        // ActiveX controls (AxHost) do not take part in the form's automatic scaling, so the form scales their positions and widths
        protected override void ScaleControl(SizeF factor, BoundsSpecified specified) {
            base.ScaleControl(factor, specified);
            foreach (Control c in Controls)
                if (c is AxHost)
                    c.SetBounds((int)Math.Round(c.Left * factor.Width), (int)Math.Round(c.Top * factor.Height), (int)Math.Round(c.Width * factor.Width), c.Height);
        }

        private void Form1_Load(object sender, EventArgs e) {
            fields = new AxSftDate[] {
                fieldDate, fieldLongDate, fieldTimeList, fieldTimeClock, fieldDateTime,
                fieldRange, fieldOptional, fieldEmpty, fieldFreeForm, fieldCustom,
            };

            // the fields' formats and buttons were set at design time; these follow Windows
            DateTime now = DateTime.Now;
            ForEachControl(f => {
                f.DarkMode = SftDateDarkModeConstants.darkSftDateAuto;
                f.HighContrastMode = SftDateHighContrastConstants.highContrastSftDateAuto;
                f.ImageScaling = SftDateScalingConstants.scalingSftDateStretch;
                if (f != fieldEmpty && f != fieldRange)
                    f.Value = now;
            }, c => {
                c.DarkMode = SftDateDarkModeConstants.darkSftDateAuto;
                c.HighContrastMode = SftDateHighContrastConstants.highContrastSftDateAuto;
                c.ImageScaling = SftDateScalingConstants.scalingSftDateStretch;
                c.Value = now;
            });
            fieldRange.SetRange(now, now.AddDays(6));
            minDate = sftCalendar.MinDate;
            maxDate = sftCalendar.MaxDate;

            labelHelp.Text = "Type into the parts of a field, change a part with the Up and Down keys or the mouse wheel, and open the " +
                "dropdown with F4 or Alt+Down. In the dropdown of the date and time field, Tab switches between the calendar " +
                "and the time. The free-form field parses what you type in the selected culture.\r\n\r\n" +
                "The options apply to all fields and calendars; the month counts apply to the SftCalendar control.";

            // the options start out with the controls' settings
            SftDateCalendar cal = sftCalendar.Calendar;
            comboCulture.Items.AddRange(cultures);
            comboCulture.SelectedIndex = 0;
            comboDarkMode.Items.AddRange(new object[] { "Off", "On", "Auto" });
            comboDarkMode.SelectedIndex = (int)sftCalendar.DarkMode;
            comboHighContrast.Items.AddRange(new object[] { "Off", "On", "Auto" });
            comboHighContrast.SelectedIndex = (int)sftCalendar.HighContrastMode;
            comboButtons.Items.AddRange(new object[] { "Dropdown", "Up/down", "Dropdown, up/down", "None" });
            comboButtons.SelectedIndex = (int)fieldDate.Buttons;
            comboBorder.Items.AddRange(new object[] { "Single", "3D", "None" });
            comboBorder.SelectedIndex = Math.Max(0, Array.IndexOf(borderStyles, fieldDate.BorderStyle));
            comboAlignment.Items.AddRange(new object[] { "Near", "Far" });
            comboAlignment.SelectedIndex = (int)fieldDate.DropDownAlignment;
            comboAcross.Items.AddRange(new object[] { "1", "2", "3" });
            comboAcross.SelectedIndex = cal.MonthsAcross - 1;
            comboDown.Items.AddRange(new object[] { "1", "2" });
            comboDown.SelectedIndex = cal.MonthsDown - 1;
            comboWeekNumbers.Items.AddRange(new object[] { "None", "Culture rule", "ISO 8601" });
            comboWeekNumbers.SelectedIndex = !cal.ShowWeekNumbers ? 0 : cal.WeekNumberRule == SftDateWeekRuleConstants.weekRuleSftDateISO8601 ? 2 : 1;
            comboFirstDay.Items.AddRange(new object[] { "(Culture)", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });
            comboFirstDay.SelectedIndex = (int)cal.FirstDayOfWeek;
            comboViews.Items.AddRange(new object[] { "All", "Month and year", "Month only" });
            comboViews.SelectedIndex = Math.Max(0, Array.IndexOf(viewSets, cal.AllowedViews));
            checkTrailing.Checked = cal.ShowTrailingDates;
            checkTodayButton.Checked = cal.ShowTodayButton;
            checkHighlightToday.Checked = cal.HighlightToday;
            checkClearButton.Checked = cal.ShowClearButton;
            checkDropOnFocus.Checked = fieldDate.DropOnFocus;
            checkAutoAdvance.Checked = fieldDate.AutoAdvance;
            checkThemes.Checked = sftCalendar.UseThemes;

            initialized = true;
            ShowSelection();
            DoLayout();
        }

        // The calendar sizes itself to its months, so its group box, the selection text, the Close button and the form follow it.
        private void DoLayout() {
            int margin = groupFields.Left;
            sftCalendar.Location = new Point(groupCalendar.Left + margin, groupCalendar.Top + 2 * margin);
            int width = Math.Max(groupOptions.Width, sftCalendar.Width + 2 * margin);
            labelSelection.SetBounds(sftCalendar.Left, sftCalendar.Bottom + margin / 2, width - 2 * margin, labelSelection.Height);
            groupCalendar.Size = new Size(width, labelSelection.Bottom + margin - groupCalendar.Top);
            int right = groupCalendar.Right + margin;
            int bottom = Math.Max(groupCalendar.Bottom, labelHelp.Bottom) + margin;
            buttonClose.Location = new Point(right - margin - buttonClose.Width, bottom);
            ClientSize = new Size(right, buttonClose.Bottom + margin);
        }

        private string FormatLongDate(DateTime date) {
            Culture culture = cultures[comboCulture.SelectedIndex];
            CultureInfo info = (CultureInfo)(culture.Locale.Length == 0 ? CultureInfo.CurrentCulture : new CultureInfo(culture.Locale)).Clone();
            if (culture.Calendar == SftDateCalendarTypeConstants.calendarSftDateJapanese)
                info.DateTimeFormat.Calendar = new JapaneseCalendar();
            else if (culture.Calendar == SftDateCalendarTypeConstants.calendarSftDateHebrew)
                info.DateTimeFormat.Calendar = new HebrewCalendar();
            return date.ToString("D", info);
        }

        private void ShowSelection() {
            string text = "Selected: (none)";
            if (sftCalendar.SelectionMode == SftDateSelectionModeConstants.selectionSftDateRange) {
                if (sftCalendar.RangeStart is DateTime) {
                    DateTime start = (DateTime)sftCalendar.RangeStart;
                    DateTime end = sftCalendar.RangeEnd is DateTime ? (DateTime)sftCalendar.RangeEnd : start;
                    text = "Selected: " + FormatLongDate(start) + " - " + FormatLongDate(end);
                }
            } else if (sftCalendar.Value is DateTime)
                text = "Selected: " + FormatLongDate((DateTime)sftCalendar.Value);
            labelSelection.Text = text;
        }

        private void sftCalendar_ValueChanged(object sender, EventArgs e) {
            ShowSelection();
        }

        // Colors set by the application are used as given in dark mode too, so the scheme has a variant for each mode.
        private void SetColorScheme(SftDateCalendar cal, bool dark, bool on) {
            cal.TitleBackColor = on ? Ole(Color.FromArgb(0, 95, 115)) : DefaultColor;
            cal.TitleForeColor = on ? Ole(Color.White) : DefaultColor;
            cal.DayOfWeekForeColor = !on ? DefaultColor : dark ? Ole(Color.FromArgb(110, 190, 205)) : Ole(Color.FromArgb(0, 95, 115));
            cal.WeekNumberForeColor = !on ? DefaultColor : dark ? Ole(Color.FromArgb(110, 190, 205)) : Ole(Color.FromArgb(0, 95, 115));
            cal.TodayColor = on ? Ole(Color.FromArgb(225, 140, 30)) : DefaultColor;
            cal.SelectedBackColor = on ? Ole(Color.FromArgb(225, 140, 30)) : DefaultColor;
            cal.SelectedForeColor = on ? Ole(Color.White) : DefaultColor;
            cal.RangeBackColor = !on ? DefaultColor : dark ? Ole(Color.FromArgb(95, 60, 20)) : Ole(Color.FromArgb(250, 225, 190));
        }

        private void SetColorScheme(AxSftDate field, bool on) {
            SetColorScheme(field.Calendar, field.DarkModeActive, on);
            ISftDate ocx = (ISftDate)field.GetOcx();
            ocx.SegmentHighlightBackColor = on ? Ole(Color.FromArgb(225, 140, 30)) : DefaultColor;
            ocx.SegmentHighlightForeColor = on ? Ole(Color.White) : DefaultColor;
        }

        private void SetColorSchemes() {
            ForEachControl(f => SetColorScheme(f, checkColors.Checked), c => SetColorScheme(c.Calendar, c.DarkModeActive, checkColors.Checked));
        }

        private void field_DarkModeChange(object sender, _ISftDateEvents_DarkModeChangeEvent e) {
            SetColorScheme((AxSftDate)sender, checkColors.Checked);
        }

        private void sftCalendar_DarkModeChange(object sender, _ISftCalendarEvents_DarkModeChangeEvent e) {
            SetColorScheme(sftCalendar.Calendar, e.active, checkColors.Checked);
        }

        // Special dates repeat every year, month or week, and can be bold, colored, disabled, show a picture and a tooltip.
        private void SetHolidays(bool show) {
            DateTime today = DateTime.Today;
            DateTime monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
            ForEachCalendar(cal => {
                SftDateSpecialDates dates = cal.SpecialDates;
                dates.Clear();
                if (!show)
                    return;
                SftDateSpecialDate day = dates.Add(new DateTime(today.Year, 1, 1), SftDateRecurrenceConstants.recurrenceSftDateAnnually);
                day.Bold = true;
                day.ForeColor = Ole(Color.Firebrick);
                day.ToolTip = "New Year's Day";
                day = dates.Add(new DateTime(today.Year, 7, 4), SftDateRecurrenceConstants.recurrenceSftDateAnnually);
                day.Bold = true;
                day.ForeColor = Ole(Color.Firebrick);
                day.ToolTip = "Independence Day";
                day = dates.Add(new DateTime(today.Year, 12, 25), SftDateRecurrenceConstants.recurrenceSftDateAnnually);
                day.Bold = true;
                day.ForeColor = Ole(Color.Firebrick);
                day.BackColor = Ole(Color.MistyRose);
                day.ToolTip = "Christmas Day";
                day = dates.Add(new DateTime(today.Year, 1, 15), SftDateRecurrenceConstants.recurrenceSftDateMonthly);
                day.Enabled = false;
                day.ToolTip = "Closed for inventory";
                day = dates.Add(monday, SftDateRecurrenceConstants.recurrenceSftDateWeekly);
                day.ForeColor = Ole(Color.RoyalBlue);
                day.Picture.SetColorSample(Ole(Color.RoyalBlue), Ole(Color.RoyalBlue));
                day.ToolTip = "Team meeting";
            });
        }

        // any day of any calendar can be changed here; this colors weekends that aren't special dates
        private void DayFormatting(SftDateDayFormatting day) {
            if (checkWeekends.Checked && day.Weekend && day.SpecialDate < 0)
                day.ForeColor = Ole(Color.IndianRed);
        }

        private void field_DayFormatting(object sender, _ISftDateEvents_DayFormattingEvent e) {
            DayFormatting(e.day);
        }

        private void sftCalendar_DayFormatting(object sender, _ISftCalendarEvents_DayFormattingEvent e) {
            DayFormatting(e.day);
        }

        private void option_Changed(object sender, EventArgs e) {
            if (!initialized)
                return;
            if (sender == comboCulture) {
                Culture culture = cultures[comboCulture.SelectedIndex];
                bool rtl = (culture.Locale.Length == 0 ? CultureInfo.CurrentCulture : new CultureInfo(culture.Locale)).TextInfo.IsRightToLeft;
                // the new culture may not offer the current calendar system, so it is reset first
                ForEachControl(f => {
                    f.CalendarType = SftDateCalendarTypeConstants.calendarSftDateDefault;
                    f.Culture = culture.Locale;
                    f.CalendarType = culture.Calendar;
                    f.CtlRightToLeft = rtl;
                }, c => {
                    c.CalendarType = SftDateCalendarTypeConstants.calendarSftDateDefault;
                    c.Culture = culture.Locale;
                    c.CalendarType = culture.Calendar;
                    c.CtlRightToLeft = rtl;
                });
                ShowSelection();
            } else if (sender == comboDarkMode) {
                SftDateDarkModeConstants mode = (SftDateDarkModeConstants)comboDarkMode.SelectedIndex;
                ForEachControl(f => f.DarkMode = mode, c => c.DarkMode = mode);
                SetColorSchemes();
            } else if (sender == comboHighContrast) {
                SftDateHighContrastConstants mode = (SftDateHighContrastConstants)comboHighContrast.SelectedIndex;
                ForEachControl(f => f.HighContrastMode = mode, c => c.HighContrastMode = mode);
            } else if (sender == comboButtons) {
                foreach (AxSftDate f in fields)
                    f.Buttons = (SftDateButtonsConstants)comboButtons.SelectedIndex;
            } else if (sender == comboBorder) {
                foreach (AxSftDate f in fields)
                    f.BorderStyle = borderStyles[comboBorder.SelectedIndex];
            } else if (sender == comboAlignment) {
                foreach (AxSftDate f in fields)
                    f.DropDownAlignment = (SftDateAlignConstants)comboAlignment.SelectedIndex;
            } else if (sender == comboAcross) {
                sftCalendar.Calendar.MonthsAcross = comboAcross.SelectedIndex + 1;
            } else if (sender == comboDown) {
                sftCalendar.Calendar.MonthsDown = comboDown.SelectedIndex + 1;
            } else if (sender == comboWeekNumbers) {
                ForEachCalendar(cal => {
                    cal.ShowWeekNumbers = comboWeekNumbers.SelectedIndex > 0;
                    cal.WeekNumberRule = comboWeekNumbers.SelectedIndex == 2 ? SftDateWeekRuleConstants.weekRuleSftDateISO8601 : SftDateWeekRuleConstants.weekRuleSftDateCulture;
                });
            } else if (sender == comboFirstDay) {
                ForEachCalendar(cal => cal.FirstDayOfWeek = (SftDateFirstDayConstants)comboFirstDay.SelectedIndex);
            } else if (sender == comboViews) {
                ForEachCalendar(cal => cal.AllowedViews = viewSets[comboViews.SelectedIndex]);
            } else if (sender == checkTrailing) {
                ForEachCalendar(cal => cal.ShowTrailingDates = checkTrailing.Checked);
            } else if (sender == checkTodayButton) {
                ForEachCalendar(cal => cal.ShowTodayButton = checkTodayButton.Checked);
            } else if (sender == checkHighlightToday) {
                ForEachCalendar(cal => cal.HighlightToday = checkHighlightToday.Checked);
            } else if (sender == checkClearButton) {
                ForEachCalendar(cal => cal.ShowClearButton = checkClearButton.Checked);
            } else if (sender == checkHolidays) {
                SetHolidays(checkHolidays.Checked);
            } else if (sender == checkWeekends) {
                // the DayFormatting event colors the days; RefreshDays asks for them again
                ForEachCalendar(cal => cal.RefreshDays());
            } else if (sender == checkDisableWeekends) {
                ForEachCalendar(cal => cal.DisabledDaysOfWeek = checkDisableWeekends.Checked ? SftDateDaysConstants.daysSftDateWeekend : SftDateDaysConstants.daysSftDateNone);
            } else if (sender == checkRangeSelect) {
                sftCalendar.SelectionMode = checkRangeSelect.Checked ? SftDateSelectionModeConstants.selectionSftDateRange : SftDateSelectionModeConstants.selectionSftDateSingle;
                ShowSelection();
            } else if (sender == checkThisYear) {
                DateTime first = new DateTime(DateTime.Today.Year, 1, 1), last = new DateTime(DateTime.Today.Year, 12, 31);
                ForEachControl(f => {
                    f.MinDate = checkThisYear.Checked ? first : minDate;
                    f.MaxDate = checkThisYear.Checked ? last : maxDate;
                }, c => {
                    c.MinDate = checkThisYear.Checked ? first : minDate;
                    c.MaxDate = checkThisYear.Checked ? last : maxDate;
                });
                ShowSelection();
            } else if (sender == checkDropOnFocus) {
                foreach (AxSftDate f in fields)
                    f.DropOnFocus = checkDropOnFocus.Checked;
            } else if (sender == checkAutoAdvance) {
                foreach (AxSftDate f in fields)
                    f.AutoAdvance = checkAutoAdvance.Checked;
            } else if (sender == checkColors) {
                SetColorSchemes();
            } else if (sender == checkThemes) {
                ForEachControl(f => f.UseThemes = checkThemes.Checked, c => c.UseThemes = checkThemes.Checked);
            }
            DoLayout();
        }

        private void buttonClose_Click(object sender, EventArgs e) {
            Close();
        }
    }
}
