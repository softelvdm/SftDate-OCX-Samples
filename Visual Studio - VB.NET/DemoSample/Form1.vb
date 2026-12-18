' SftDate/OCX 2.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftDate-OCX-2.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftDate-OCX-2.0-reference.txt - see AGENTS.md.

Option Explicit On

Imports System.Globalization
Imports System.Text.RegularExpressions
Imports AxSftDateLib20
Imports SftDateLib20

Public Class Form1
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    Friend WithEvents labelDate As System.Windows.Forms.Label
    Friend WithEvents fieldDate As AxSftDateLib20.AxSftDate
    Friend WithEvents labelLongDate As System.Windows.Forms.Label
    Friend WithEvents fieldLongDate As AxSftDateLib20.AxSftDate
    Friend WithEvents labelTimeList As System.Windows.Forms.Label
    Friend WithEvents fieldTimeList As AxSftDateLib20.AxSftDate
    Friend WithEvents labelTimeClock As System.Windows.Forms.Label
    Friend WithEvents fieldTimeClock As AxSftDateLib20.AxSftDate
    Friend WithEvents labelDateTime As System.Windows.Forms.Label
    Friend WithEvents fieldDateTime As AxSftDateLib20.AxSftDate
    Friend WithEvents labelRange As System.Windows.Forms.Label
    Friend WithEvents fieldRange As AxSftDateLib20.AxSftDate
    Friend WithEvents labelOptional As System.Windows.Forms.Label
    Friend WithEvents fieldOptional As AxSftDateLib20.AxSftDate
    Friend WithEvents labelEmpty As System.Windows.Forms.Label
    Friend WithEvents fieldEmpty As AxSftDateLib20.AxSftDate
    Friend WithEvents labelFreeForm As System.Windows.Forms.Label
    Friend WithEvents fieldFreeForm As AxSftDateLib20.AxSftDate
    Friend WithEvents labelCustom As System.Windows.Forms.Label
    Friend WithEvents fieldCustom As AxSftDateLib20.AxSftDate
    Friend WithEvents labelHelp As System.Windows.Forms.Label
    Friend WithEvents labelCulture As System.Windows.Forms.Label
    Friend WithEvents comboCulture As System.Windows.Forms.ComboBox
    Friend WithEvents labelDarkMode As System.Windows.Forms.Label
    Friend WithEvents comboDarkMode As System.Windows.Forms.ComboBox
    Friend WithEvents labelHighContrast As System.Windows.Forms.Label
    Friend WithEvents comboHighContrast As System.Windows.Forms.ComboBox
    Friend WithEvents labelButtons As System.Windows.Forms.Label
    Friend WithEvents comboButtons As System.Windows.Forms.ComboBox
    Friend WithEvents labelBorder As System.Windows.Forms.Label
    Friend WithEvents comboBorder As System.Windows.Forms.ComboBox
    Friend WithEvents labelAlignment As System.Windows.Forms.Label
    Friend WithEvents comboAlignment As System.Windows.Forms.ComboBox
    Friend WithEvents labelAcross As System.Windows.Forms.Label
    Friend WithEvents comboAcross As System.Windows.Forms.ComboBox
    Friend WithEvents labelDown As System.Windows.Forms.Label
    Friend WithEvents comboDown As System.Windows.Forms.ComboBox
    Friend WithEvents labelWeekNumbers As System.Windows.Forms.Label
    Friend WithEvents comboWeekNumbers As System.Windows.Forms.ComboBox
    Friend WithEvents labelFirstDay As System.Windows.Forms.Label
    Friend WithEvents comboFirstDay As System.Windows.Forms.ComboBox
    Friend WithEvents labelViews As System.Windows.Forms.Label
    Friend WithEvents comboViews As System.Windows.Forms.ComboBox
    Friend WithEvents checkTrailing As System.Windows.Forms.CheckBox
    Friend WithEvents checkTodayButton As System.Windows.Forms.CheckBox
    Friend WithEvents checkHighlightToday As System.Windows.Forms.CheckBox
    Friend WithEvents checkClearButton As System.Windows.Forms.CheckBox
    Friend WithEvents checkHolidays As System.Windows.Forms.CheckBox
    Friend WithEvents checkWeekends As System.Windows.Forms.CheckBox
    Friend WithEvents checkDisableWeekends As System.Windows.Forms.CheckBox
    Friend WithEvents checkRangeSelect As System.Windows.Forms.CheckBox
    Friend WithEvents checkThisYear As System.Windows.Forms.CheckBox
    Friend WithEvents checkDropOnFocus As System.Windows.Forms.CheckBox
    Friend WithEvents checkAutoAdvance As System.Windows.Forms.CheckBox
    Friend WithEvents checkColors As System.Windows.Forms.CheckBox
    Friend WithEvents checkThemes As System.Windows.Forms.CheckBox
    Friend WithEvents sftCalendar As AxSftDateLib20.AxSftCalendar
    Friend WithEvents labelSelection As System.Windows.Forms.Label
    Friend WithEvents buttonClose As System.Windows.Forms.Button
    Friend WithEvents groupFields As System.Windows.Forms.GroupBox
    Friend WithEvents groupOptions As System.Windows.Forms.GroupBox
    Friend WithEvents groupCalendar As System.Windows.Forms.GroupBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.labelDate = New System.Windows.Forms.Label()
        Me.fieldDate = New AxSftDateLib20.AxSftDate()
        Me.labelLongDate = New System.Windows.Forms.Label()
        Me.fieldLongDate = New AxSftDateLib20.AxSftDate()
        Me.labelTimeList = New System.Windows.Forms.Label()
        Me.fieldTimeList = New AxSftDateLib20.AxSftDate()
        Me.labelTimeClock = New System.Windows.Forms.Label()
        Me.fieldTimeClock = New AxSftDateLib20.AxSftDate()
        Me.labelDateTime = New System.Windows.Forms.Label()
        Me.fieldDateTime = New AxSftDateLib20.AxSftDate()
        Me.labelRange = New System.Windows.Forms.Label()
        Me.fieldRange = New AxSftDateLib20.AxSftDate()
        Me.labelOptional = New System.Windows.Forms.Label()
        Me.fieldOptional = New AxSftDateLib20.AxSftDate()
        Me.labelEmpty = New System.Windows.Forms.Label()
        Me.fieldEmpty = New AxSftDateLib20.AxSftDate()
        Me.labelFreeForm = New System.Windows.Forms.Label()
        Me.fieldFreeForm = New AxSftDateLib20.AxSftDate()
        Me.labelCustom = New System.Windows.Forms.Label()
        Me.fieldCustom = New AxSftDateLib20.AxSftDate()
        Me.labelHelp = New System.Windows.Forms.Label()
        Me.labelCulture = New System.Windows.Forms.Label()
        Me.comboCulture = New System.Windows.Forms.ComboBox()
        Me.labelDarkMode = New System.Windows.Forms.Label()
        Me.comboDarkMode = New System.Windows.Forms.ComboBox()
        Me.labelHighContrast = New System.Windows.Forms.Label()
        Me.comboHighContrast = New System.Windows.Forms.ComboBox()
        Me.labelButtons = New System.Windows.Forms.Label()
        Me.comboButtons = New System.Windows.Forms.ComboBox()
        Me.labelBorder = New System.Windows.Forms.Label()
        Me.comboBorder = New System.Windows.Forms.ComboBox()
        Me.labelAlignment = New System.Windows.Forms.Label()
        Me.comboAlignment = New System.Windows.Forms.ComboBox()
        Me.labelAcross = New System.Windows.Forms.Label()
        Me.comboAcross = New System.Windows.Forms.ComboBox()
        Me.labelDown = New System.Windows.Forms.Label()
        Me.comboDown = New System.Windows.Forms.ComboBox()
        Me.labelWeekNumbers = New System.Windows.Forms.Label()
        Me.comboWeekNumbers = New System.Windows.Forms.ComboBox()
        Me.labelFirstDay = New System.Windows.Forms.Label()
        Me.comboFirstDay = New System.Windows.Forms.ComboBox()
        Me.labelViews = New System.Windows.Forms.Label()
        Me.comboViews = New System.Windows.Forms.ComboBox()
        Me.checkTrailing = New System.Windows.Forms.CheckBox()
        Me.checkTodayButton = New System.Windows.Forms.CheckBox()
        Me.checkHighlightToday = New System.Windows.Forms.CheckBox()
        Me.checkClearButton = New System.Windows.Forms.CheckBox()
        Me.checkHolidays = New System.Windows.Forms.CheckBox()
        Me.checkWeekends = New System.Windows.Forms.CheckBox()
        Me.checkDisableWeekends = New System.Windows.Forms.CheckBox()
        Me.checkRangeSelect = New System.Windows.Forms.CheckBox()
        Me.checkThisYear = New System.Windows.Forms.CheckBox()
        Me.checkDropOnFocus = New System.Windows.Forms.CheckBox()
        Me.checkAutoAdvance = New System.Windows.Forms.CheckBox()
        Me.checkColors = New System.Windows.Forms.CheckBox()
        Me.checkThemes = New System.Windows.Forms.CheckBox()
        Me.sftCalendar = New AxSftDateLib20.AxSftCalendar()
        Me.labelSelection = New System.Windows.Forms.Label()
        Me.buttonClose = New System.Windows.Forms.Button()
        Me.groupFields = New System.Windows.Forms.GroupBox()
        Me.groupOptions = New System.Windows.Forms.GroupBox()
        Me.groupCalendar = New System.Windows.Forms.GroupBox()
        CType(Me.fieldDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.fieldLongDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.fieldTimeList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.fieldTimeClock, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.fieldDateTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.fieldRange, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.fieldOptional, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.fieldEmpty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.fieldFreeForm, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.fieldCustom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.sftCalendar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'labelDate
        '
        Me.labelDate.Location = New System.Drawing.Point(21, 39)
        Me.labelDate.Name = "labelDate"
        Me.labelDate.Size = New System.Drawing.Size(96, 13)
        Me.labelDate.TabIndex = 0
        Me.labelDate.Text = "&Date:"
        '
        'fieldDate
        '
        Me.fieldDate.Location = New System.Drawing.Point(120, 33)
        Me.fieldDate.Name = "fieldDate"
        Me.fieldDate.OcxState = CType(resources.GetObject("fieldDate.OcxState"), System.Windows.Forms.AxHost.State)
        Me.fieldDate.Size = New System.Drawing.Size(234, 22)
        Me.fieldDate.TabIndex = 1
        '
        'labelLongDate
        '
        Me.labelLongDate.Location = New System.Drawing.Point(21, 68)
        Me.labelLongDate.Name = "labelLongDate"
        Me.labelLongDate.Size = New System.Drawing.Size(96, 13)
        Me.labelLongDate.TabIndex = 2
        Me.labelLongDate.Text = "&Long date:"
        '
        'fieldLongDate
        '
        Me.fieldLongDate.Location = New System.Drawing.Point(120, 62)
        Me.fieldLongDate.Name = "fieldLongDate"
        Me.fieldLongDate.OcxState = CType(resources.GetObject("fieldLongDate.OcxState"), System.Windows.Forms.AxHost.State)
        Me.fieldLongDate.Size = New System.Drawing.Size(234, 22)
        Me.fieldLongDate.TabIndex = 3
        '
        'labelTimeList
        '
        Me.labelTimeList.Location = New System.Drawing.Point(21, 98)
        Me.labelTimeList.Name = "labelTimeList"
        Me.labelTimeList.Size = New System.Drawing.Size(96, 13)
        Me.labelTimeList.TabIndex = 4
        Me.labelTimeList.Text = "&Time (list):"
        '
        'fieldTimeList
        '
        Me.fieldTimeList.Location = New System.Drawing.Point(120, 91)
        Me.fieldTimeList.Name = "fieldTimeList"
        Me.fieldTimeList.OcxState = CType(resources.GetObject("fieldTimeList.OcxState"), System.Windows.Forms.AxHost.State)
        Me.fieldTimeList.Size = New System.Drawing.Size(234, 22)
        Me.fieldTimeList.TabIndex = 5
        '
        'labelTimeClock
        '
        Me.labelTimeClock.Location = New System.Drawing.Point(21, 127)
        Me.labelTimeClock.Name = "labelTimeClock"
        Me.labelTimeClock.Size = New System.Drawing.Size(96, 13)
        Me.labelTimeClock.TabIndex = 6
        Me.labelTimeClock.Text = "Time (&clock):"
        '
        'fieldTimeClock
        '
        Me.fieldTimeClock.Location = New System.Drawing.Point(120, 120)
        Me.fieldTimeClock.Name = "fieldTimeClock"
        Me.fieldTimeClock.OcxState = CType(resources.GetObject("fieldTimeClock.OcxState"), System.Windows.Forms.AxHost.State)
        Me.fieldTimeClock.Size = New System.Drawing.Size(234, 22)
        Me.fieldTimeClock.TabIndex = 7
        '
        'labelDateTime
        '
        Me.labelDateTime.Location = New System.Drawing.Point(21, 156)
        Me.labelDateTime.Name = "labelDateTime"
        Me.labelDateTime.Size = New System.Drawing.Size(96, 13)
        Me.labelDateTime.TabIndex = 8
        Me.labelDateTime.Text = "Date &and time:"
        '
        'fieldDateTime
        '
        Me.fieldDateTime.Location = New System.Drawing.Point(120, 150)
        Me.fieldDateTime.Name = "fieldDateTime"
        Me.fieldDateTime.OcxState = CType(resources.GetObject("fieldDateTime.OcxState"), System.Windows.Forms.AxHost.State)
        Me.fieldDateTime.Size = New System.Drawing.Size(234, 22)
        Me.fieldDateTime.TabIndex = 9
        '
        'labelRange
        '
        Me.labelRange.Location = New System.Drawing.Point(21, 185)
        Me.labelRange.Name = "labelRange"
        Me.labelRange.Size = New System.Drawing.Size(96, 13)
        Me.labelRange.TabIndex = 10
        Me.labelRange.Text = "&Range:"
        '
        'fieldRange
        '
        Me.fieldRange.Location = New System.Drawing.Point(120, 179)
        Me.fieldRange.Name = "fieldRange"
        Me.fieldRange.OcxState = CType(resources.GetObject("fieldRange.OcxState"), System.Windows.Forms.AxHost.State)
        Me.fieldRange.Size = New System.Drawing.Size(234, 22)
        Me.fieldRange.TabIndex = 11
        '
        'labelOptional
        '
        Me.labelOptional.Location = New System.Drawing.Point(21, 215)
        Me.labelOptional.Name = "labelOptional"
        Me.labelOptional.Size = New System.Drawing.Size(96, 13)
        Me.labelOptional.TabIndex = 12
        Me.labelOptional.Text = "&Optional date:"
        '
        'fieldOptional
        '
        Me.fieldOptional.Location = New System.Drawing.Point(120, 208)
        Me.fieldOptional.Name = "fieldOptional"
        Me.fieldOptional.OcxState = CType(resources.GetObject("fieldOptional.OcxState"), System.Windows.Forms.AxHost.State)
        Me.fieldOptional.Size = New System.Drawing.Size(234, 22)
        Me.fieldOptional.TabIndex = 13
        '
        'labelEmpty
        '
        Me.labelEmpty.Location = New System.Drawing.Point(21, 244)
        Me.labelEmpty.Name = "labelEmpty"
        Me.labelEmpty.Size = New System.Drawing.Size(96, 13)
        Me.labelEmpty.TabIndex = 14
        Me.labelEmpty.Text = "&Empty allowed:"
        '
        'fieldEmpty
        '
        Me.fieldEmpty.Location = New System.Drawing.Point(120, 237)
        Me.fieldEmpty.Name = "fieldEmpty"
        Me.fieldEmpty.OcxState = CType(resources.GetObject("fieldEmpty.OcxState"), System.Windows.Forms.AxHost.State)
        Me.fieldEmpty.Size = New System.Drawing.Size(234, 22)
        Me.fieldEmpty.TabIndex = 15
        '
        'labelFreeForm
        '
        Me.labelFreeForm.Location = New System.Drawing.Point(21, 273)
        Me.labelFreeForm.Name = "labelFreeForm"
        Me.labelFreeForm.Size = New System.Drawing.Size(96, 13)
        Me.labelFreeForm.TabIndex = 16
        Me.labelFreeForm.Text = "&Free-form:"
        '
        'fieldFreeForm
        '
        Me.fieldFreeForm.Location = New System.Drawing.Point(120, 267)
        Me.fieldFreeForm.Name = "fieldFreeForm"
        Me.fieldFreeForm.OcxState = CType(resources.GetObject("fieldFreeForm.OcxState"), System.Windows.Forms.AxHost.State)
        Me.fieldFreeForm.Size = New System.Drawing.Size(234, 22)
        Me.fieldFreeForm.TabIndex = 17
        '
        'labelCustom
        '
        Me.labelCustom.Location = New System.Drawing.Point(21, 302)
        Me.labelCustom.Name = "labelCustom"
        Me.labelCustom.Size = New System.Drawing.Size(96, 13)
        Me.labelCustom.TabIndex = 18
        Me.labelCustom.Text = "Custo&m format:"
        '
        'fieldCustom
        '
        Me.fieldCustom.Location = New System.Drawing.Point(120, 296)
        Me.fieldCustom.Name = "fieldCustom"
        Me.fieldCustom.OcxState = CType(resources.GetObject("fieldCustom.OcxState"), System.Windows.Forms.AxHost.State)
        Me.fieldCustom.Size = New System.Drawing.Size(234, 22)
        Me.fieldCustom.TabIndex = 19
        '
        'labelHelp
        '
        Me.labelHelp.Location = New System.Drawing.Point(11, 340)
        Me.labelHelp.Name = "labelHelp"
        Me.labelHelp.Size = New System.Drawing.Size(354, 117)
        Me.labelHelp.TabIndex = 20
        Me.labelHelp.Text = ""
        '
        'labelCulture
        '
        Me.labelCulture.Location = New System.Drawing.Point(387, 36)
        Me.labelCulture.Name = "labelCulture"
        Me.labelCulture.Size = New System.Drawing.Size(105, 13)
        Me.labelCulture.TabIndex = 21
        Me.labelCulture.Text = "C&ulture:"
        '
        'comboCulture
        '
        Me.comboCulture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboCulture.DropDownWidth = 255
        Me.comboCulture.Location = New System.Drawing.Point(495, 33)
        Me.comboCulture.Name = "comboCulture"
        Me.comboCulture.Size = New System.Drawing.Size(135, 21)
        Me.comboCulture.TabIndex = 22
        '
        'labelDarkMode
        '
        Me.labelDarkMode.Location = New System.Drawing.Point(387, 62)
        Me.labelDarkMode.Name = "labelDarkMode"
        Me.labelDarkMode.Size = New System.Drawing.Size(105, 13)
        Me.labelDarkMode.TabIndex = 23
        Me.labelDarkMode.Text = "Dar&k mode:"
        '
        'comboDarkMode
        '
        Me.comboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboDarkMode.Location = New System.Drawing.Point(495, 59)
        Me.comboDarkMode.Name = "comboDarkMode"
        Me.comboDarkMode.Size = New System.Drawing.Size(135, 21)
        Me.comboDarkMode.TabIndex = 24
        '
        'labelHighContrast
        '
        Me.labelHighContrast.Location = New System.Drawing.Point(387, 88)
        Me.labelHighContrast.Name = "labelHighContrast"
        Me.labelHighContrast.Size = New System.Drawing.Size(105, 13)
        Me.labelHighContrast.TabIndex = 25
        Me.labelHighContrast.Text = "&High contrast:"
        '
        'comboHighContrast
        '
        Me.comboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboHighContrast.Location = New System.Drawing.Point(495, 85)
        Me.comboHighContrast.Name = "comboHighContrast"
        Me.comboHighContrast.Size = New System.Drawing.Size(135, 21)
        Me.comboHighContrast.TabIndex = 26
        '
        'labelButtons
        '
        Me.labelButtons.Location = New System.Drawing.Point(387, 114)
        Me.labelButtons.Name = "labelButtons"
        Me.labelButtons.Size = New System.Drawing.Size(105, 13)
        Me.labelButtons.TabIndex = 27
        Me.labelButtons.Text = "&Buttons:"
        '
        'comboButtons
        '
        Me.comboButtons.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboButtons.Location = New System.Drawing.Point(495, 111)
        Me.comboButtons.Name = "comboButtons"
        Me.comboButtons.Size = New System.Drawing.Size(135, 21)
        Me.comboButtons.TabIndex = 28
        '
        'labelBorder
        '
        Me.labelBorder.Location = New System.Drawing.Point(387, 140)
        Me.labelBorder.Name = "labelBorder"
        Me.labelBorder.Size = New System.Drawing.Size(105, 13)
        Me.labelBorder.TabIndex = 29
        Me.labelBorder.Text = "Border:"
        '
        'comboBorder
        '
        Me.comboBorder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboBorder.Location = New System.Drawing.Point(495, 137)
        Me.comboBorder.Name = "comboBorder"
        Me.comboBorder.Size = New System.Drawing.Size(135, 21)
        Me.comboBorder.TabIndex = 30
        '
        'labelAlignment
        '
        Me.labelAlignment.Location = New System.Drawing.Point(387, 166)
        Me.labelAlignment.Name = "labelAlignment"
        Me.labelAlignment.Size = New System.Drawing.Size(105, 13)
        Me.labelAlignment.TabIndex = 31
        Me.labelAlignment.Text = "Dropdown al&ignment:"
        '
        'comboAlignment
        '
        Me.comboAlignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboAlignment.Location = New System.Drawing.Point(495, 163)
        Me.comboAlignment.Name = "comboAlignment"
        Me.comboAlignment.Size = New System.Drawing.Size(135, 21)
        Me.comboAlignment.TabIndex = 32
        '
        'labelAcross
        '
        Me.labelAcross.Location = New System.Drawing.Point(387, 192)
        Me.labelAcross.Name = "labelAcross"
        Me.labelAcross.Size = New System.Drawing.Size(105, 13)
        Me.labelAcross.TabIndex = 33
        Me.labelAcross.Text = "Months acro&ss:"
        '
        'comboAcross
        '
        Me.comboAcross.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboAcross.Location = New System.Drawing.Point(495, 189)
        Me.comboAcross.Name = "comboAcross"
        Me.comboAcross.Size = New System.Drawing.Size(135, 21)
        Me.comboAcross.TabIndex = 34
        '
        'labelDown
        '
        Me.labelDown.Location = New System.Drawing.Point(387, 218)
        Me.labelDown.Name = "labelDown"
        Me.labelDown.Size = New System.Drawing.Size(105, 13)
        Me.labelDown.TabIndex = 35
        Me.labelDown.Text = "Months do&wn:"
        '
        'comboDown
        '
        Me.comboDown.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboDown.Location = New System.Drawing.Point(495, 215)
        Me.comboDown.Name = "comboDown"
        Me.comboDown.Size = New System.Drawing.Size(135, 21)
        Me.comboDown.TabIndex = 36
        '
        'labelWeekNumbers
        '
        Me.labelWeekNumbers.Location = New System.Drawing.Point(387, 244)
        Me.labelWeekNumbers.Name = "labelWeekNumbers"
        Me.labelWeekNumbers.Size = New System.Drawing.Size(105, 13)
        Me.labelWeekNumbers.TabIndex = 37
        Me.labelWeekNumbers.Text = "Week &numbers:"
        '
        'comboWeekNumbers
        '
        Me.comboWeekNumbers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboWeekNumbers.Location = New System.Drawing.Point(495, 241)
        Me.comboWeekNumbers.Name = "comboWeekNumbers"
        Me.comboWeekNumbers.Size = New System.Drawing.Size(135, 21)
        Me.comboWeekNumbers.TabIndex = 38
        '
        'labelFirstDay
        '
        Me.labelFirstDay.Location = New System.Drawing.Point(387, 270)
        Me.labelFirstDay.Name = "labelFirstDay"
        Me.labelFirstDay.Size = New System.Drawing.Size(105, 13)
        Me.labelFirstDay.TabIndex = 39
        Me.labelFirstDay.Text = "First da&y of week:"
        '
        'comboFirstDay
        '
        Me.comboFirstDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboFirstDay.Location = New System.Drawing.Point(495, 267)
        Me.comboFirstDay.Name = "comboFirstDay"
        Me.comboFirstDay.Size = New System.Drawing.Size(135, 21)
        Me.comboFirstDay.TabIndex = 40
        '
        'labelViews
        '
        Me.labelViews.Location = New System.Drawing.Point(387, 296)
        Me.labelViews.Name = "labelViews"
        Me.labelViews.Size = New System.Drawing.Size(105, 13)
        Me.labelViews.TabIndex = 41
        Me.labelViews.Text = "&Views:"
        '
        'comboViews
        '
        Me.comboViews.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboViews.Location = New System.Drawing.Point(495, 293)
        Me.comboViews.Name = "comboViews"
        Me.comboViews.Size = New System.Drawing.Size(135, 21)
        Me.comboViews.TabIndex = 42
        '
        'checkTrailing
        '
        Me.checkTrailing.AutoSize = False
        Me.checkTrailing.Location = New System.Drawing.Point(642, 33)
        Me.checkTrailing.Name = "checkTrailing"
        Me.checkTrailing.Size = New System.Drawing.Size(177, 17)
        Me.checkTrailing.TabIndex = 43
        Me.checkTrailing.Text = "Days of other months"
        '
        'checkTodayButton
        '
        Me.checkTodayButton.AutoSize = False
        Me.checkTodayButton.Location = New System.Drawing.Point(642, 55)
        Me.checkTodayButton.Name = "checkTodayButton"
        Me.checkTodayButton.Size = New System.Drawing.Size(177, 17)
        Me.checkTodayButton.TabIndex = 44
        Me.checkTodayButton.Text = "Today button"
        '
        'checkHighlightToday
        '
        Me.checkHighlightToday.AutoSize = False
        Me.checkHighlightToday.Location = New System.Drawing.Point(642, 78)
        Me.checkHighlightToday.Name = "checkHighlightToday"
        Me.checkHighlightToday.Size = New System.Drawing.Size(177, 17)
        Me.checkHighlightToday.TabIndex = 45
        Me.checkHighlightToday.Text = "Highlight today"
        '
        'checkClearButton
        '
        Me.checkClearButton.AutoSize = False
        Me.checkClearButton.Location = New System.Drawing.Point(642, 101)
        Me.checkClearButton.Name = "checkClearButton"
        Me.checkClearButton.Size = New System.Drawing.Size(177, 17)
        Me.checkClearButton.TabIndex = 46
        Me.checkClearButton.Text = "Clear button in calendars"
        '
        'checkHolidays
        '
        Me.checkHolidays.AutoSize = False
        Me.checkHolidays.Location = New System.Drawing.Point(642, 124)
        Me.checkHolidays.Name = "checkHolidays"
        Me.checkHolidays.Size = New System.Drawing.Size(177, 17)
        Me.checkHolidays.TabIndex = 47
        Me.checkHolidays.Text = "Holidays (s&pecial dates)"
        '
        'checkWeekends
        '
        Me.checkWeekends.AutoSize = False
        Me.checkWeekends.Location = New System.Drawing.Point(642, 146)
        Me.checkWeekends.Name = "checkWeekends"
        Me.checkWeekends.Size = New System.Drawing.Size(177, 17)
        Me.checkWeekends.TabIndex = 48
        Me.checkWeekends.Text = "Color weekends (event)"
        '
        'checkDisableWeekends
        '
        Me.checkDisableWeekends.AutoSize = False
        Me.checkDisableWeekends.Location = New System.Drawing.Point(642, 169)
        Me.checkDisableWeekends.Name = "checkDisableWeekends"
        Me.checkDisableWeekends.Size = New System.Drawing.Size(177, 17)
        Me.checkDisableWeekends.TabIndex = 49
        Me.checkDisableWeekends.Text = "Disable weekends"
        '
        'checkRangeSelect
        '
        Me.checkRangeSelect.AutoSize = False
        Me.checkRangeSelect.Location = New System.Drawing.Point(642, 192)
        Me.checkRangeSelect.Name = "checkRangeSelect"
        Me.checkRangeSelect.Size = New System.Drawing.Size(177, 17)
        Me.checkRangeSelect.TabIndex = 50
        Me.checkRangeSelect.Text = "Calendar selects a ran&ge"
        '
        'checkThisYear
        '
        Me.checkThisYear.AutoSize = False
        Me.checkThisYear.Location = New System.Drawing.Point(642, 215)
        Me.checkThisYear.Name = "checkThisYear"
        Me.checkThisYear.Size = New System.Drawing.Size(177, 17)
        Me.checkThisYear.TabIndex = 51
        Me.checkThisYear.Text = "Limit to this year"
        '
        'checkDropOnFocus
        '
        Me.checkDropOnFocus.AutoSize = False
        Me.checkDropOnFocus.Location = New System.Drawing.Point(642, 237)
        Me.checkDropOnFocus.Name = "checkDropOnFocus"
        Me.checkDropOnFocus.Size = New System.Drawing.Size(177, 17)
        Me.checkDropOnFocus.TabIndex = 52
        Me.checkDropOnFocus.Text = "Open the dropdown on focus"
        '
        'checkAutoAdvance
        '
        Me.checkAutoAdvance.AutoSize = False
        Me.checkAutoAdvance.Location = New System.Drawing.Point(642, 260)
        Me.checkAutoAdvance.Name = "checkAutoAdvance"
        Me.checkAutoAdvance.Size = New System.Drawing.Size(177, 17)
        Me.checkAutoAdvance.TabIndex = 53
        Me.checkAutoAdvance.Text = "Auto advance to the next part"
        '
        'checkColors
        '
        Me.checkColors.AutoSize = False
        Me.checkColors.Location = New System.Drawing.Point(642, 283)
        Me.checkColors.Name = "checkColors"
        Me.checkColors.Size = New System.Drawing.Size(177, 17)
        Me.checkColors.TabIndex = 54
        Me.checkColors.Text = "Custom colors"
        '
        'checkThemes
        '
        Me.checkThemes.AutoSize = False
        Me.checkThemes.Location = New System.Drawing.Point(642, 306)
        Me.checkThemes.Name = "checkThemes"
        Me.checkThemes.Size = New System.Drawing.Size(177, 17)
        Me.checkThemes.TabIndex = 55
        Me.checkThemes.Text = "Use themes"
        '
        'sftCalendar
        '
        Me.sftCalendar.Location = New System.Drawing.Point(386, 372)
        Me.sftCalendar.Name = "sftCalendar"
        Me.sftCalendar.OcxState = CType(resources.GetObject("sftCalendar.OcxState"), System.Windows.Forms.AxHost.State)
        Me.sftCalendar.Size = New System.Drawing.Size(460, 230)
        Me.sftCalendar.TabIndex = 56
        '
        'labelSelection
        '
        Me.labelSelection.Location = New System.Drawing.Point(386, 540)
        Me.labelSelection.Name = "labelSelection"
        Me.labelSelection.Size = New System.Drawing.Size(429, 16)
        Me.labelSelection.TabIndex = 57
        Me.labelSelection.Text = "Selected:"
        Me.labelSelection.UseMnemonic = False
        '
        'buttonClose
        '
        Me.buttonClose.Location = New System.Drawing.Point(750, 561)
        Me.buttonClose.Name = "buttonClose"
        Me.buttonClose.Size = New System.Drawing.Size(75, 23)
        Me.buttonClose.TabIndex = 58
        Me.buttonClose.Text = "Close"
        '
        'groupFields
        '
        Me.groupFields.Location = New System.Drawing.Point(11, 11)
        Me.groupFields.Name = "groupFields"
        Me.groupFields.Size = New System.Drawing.Size(354, 319)
        Me.groupFields.TabIndex = 59
        Me.groupFields.TabStop = False
        Me.groupFields.Text = "SftDate fields"
        '
        'groupOptions
        '
        Me.groupOptions.Location = New System.Drawing.Point(375, 11)
        Me.groupOptions.Name = "groupOptions"
        Me.groupOptions.Size = New System.Drawing.Size(450, 333)
        Me.groupOptions.TabIndex = 60
        Me.groupOptions.TabStop = False
        Me.groupOptions.Text = "Options"
        '
        'groupCalendar
        '
        Me.groupCalendar.Location = New System.Drawing.Point(375, 353)
        Me.groupCalendar.Name = "groupCalendar"
        Me.groupCalendar.Size = New System.Drawing.Size(450, 195)
        Me.groupCalendar.TabIndex = 61
        Me.groupCalendar.TabStop = False
        Me.groupCalendar.Text = "SftCalendar"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.buttonClose
        Me.ClientSize = New System.Drawing.Size(836, 595)
        Me.Controls.Add(Me.labelDate)
        Me.Controls.Add(Me.fieldDate)
        Me.Controls.Add(Me.labelLongDate)
        Me.Controls.Add(Me.fieldLongDate)
        Me.Controls.Add(Me.labelTimeList)
        Me.Controls.Add(Me.fieldTimeList)
        Me.Controls.Add(Me.labelTimeClock)
        Me.Controls.Add(Me.fieldTimeClock)
        Me.Controls.Add(Me.labelDateTime)
        Me.Controls.Add(Me.fieldDateTime)
        Me.Controls.Add(Me.labelRange)
        Me.Controls.Add(Me.fieldRange)
        Me.Controls.Add(Me.labelOptional)
        Me.Controls.Add(Me.fieldOptional)
        Me.Controls.Add(Me.labelEmpty)
        Me.Controls.Add(Me.fieldEmpty)
        Me.Controls.Add(Me.labelFreeForm)
        Me.Controls.Add(Me.fieldFreeForm)
        Me.Controls.Add(Me.labelCustom)
        Me.Controls.Add(Me.fieldCustom)
        Me.Controls.Add(Me.labelHelp)
        Me.Controls.Add(Me.labelCulture)
        Me.Controls.Add(Me.comboCulture)
        Me.Controls.Add(Me.labelDarkMode)
        Me.Controls.Add(Me.comboDarkMode)
        Me.Controls.Add(Me.labelHighContrast)
        Me.Controls.Add(Me.comboHighContrast)
        Me.Controls.Add(Me.labelButtons)
        Me.Controls.Add(Me.comboButtons)
        Me.Controls.Add(Me.labelBorder)
        Me.Controls.Add(Me.comboBorder)
        Me.Controls.Add(Me.labelAlignment)
        Me.Controls.Add(Me.comboAlignment)
        Me.Controls.Add(Me.labelAcross)
        Me.Controls.Add(Me.comboAcross)
        Me.Controls.Add(Me.labelDown)
        Me.Controls.Add(Me.comboDown)
        Me.Controls.Add(Me.labelWeekNumbers)
        Me.Controls.Add(Me.comboWeekNumbers)
        Me.Controls.Add(Me.labelFirstDay)
        Me.Controls.Add(Me.comboFirstDay)
        Me.Controls.Add(Me.labelViews)
        Me.Controls.Add(Me.comboViews)
        Me.Controls.Add(Me.checkTrailing)
        Me.Controls.Add(Me.checkTodayButton)
        Me.Controls.Add(Me.checkHighlightToday)
        Me.Controls.Add(Me.checkClearButton)
        Me.Controls.Add(Me.checkHolidays)
        Me.Controls.Add(Me.checkWeekends)
        Me.Controls.Add(Me.checkDisableWeekends)
        Me.Controls.Add(Me.checkRangeSelect)
        Me.Controls.Add(Me.checkThisYear)
        Me.Controls.Add(Me.checkDropOnFocus)
        Me.Controls.Add(Me.checkAutoAdvance)
        Me.Controls.Add(Me.checkColors)
        Me.Controls.Add(Me.checkThemes)
        Me.Controls.Add(Me.sftCalendar)
        Me.Controls.Add(Me.labelSelection)
        Me.Controls.Add(Me.buttonClose)
        Me.Controls.Add(Me.groupFields)
        Me.Controls.Add(Me.groupOptions)
        Me.Controls.Add(Me.groupCalendar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SftDate/OCX - Demo Sample"
        CType(Me.fieldDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.fieldLongDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.fieldTimeList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.fieldTimeClock, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.fieldDateTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.fieldRange, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.fieldOptional, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.fieldEmpty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.fieldFreeForm, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.fieldCustom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.sftCalendar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

#End Region

    <STAThread()> Shared Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New Form1())
    End Sub

'--locate-marker--

    ' A culture is a locale name (empty for the Windows setting) and a calendar system (the locale's own, or one of its alternate calendars)
    Private Class Culture
        Public Name, Locale As String
        Public Calendar As SftDateCalendarTypeConstants
        Public Sub New(name As String, locale As String, calendar As SftDateCalendarTypeConstants)
            Me.Name = name
            Me.Locale = locale
            Me.Calendar = calendar
        End Sub
        Public Overrides Function ToString() As String
            Return Name
        End Function
    End Class

    Private Shared ReadOnly cultures As Culture() = {
        New Culture("(Windows setting)", "", SftDateCalendarTypeConstants.calendarSftDateDefault),
        New Culture("English (United States)", "en-US", SftDateCalendarTypeConstants.calendarSftDateDefault),
        New Culture("German (Germany)", "de-DE", SftDateCalendarTypeConstants.calendarSftDateDefault),
        New Culture("French (France)", "fr-FR", SftDateCalendarTypeConstants.calendarSftDateDefault),
        New Culture("Japanese (Japan), Japanese calendar", "ja-JP", SftDateCalendarTypeConstants.calendarSftDateJapanese),
        New Culture("Arabic (Saudi Arabia), Um Al Qura calendar", "ar-SA", SftDateCalendarTypeConstants.calendarSftDateDefault),
        New Culture("Hebrew (Israel), Hebrew calendar", "he-IL", SftDateCalendarTypeConstants.calendarSftDateHebrew),
        New Culture("Thai (Thailand), Buddhist calendar", "th-TH", SftDateCalendarTypeConstants.calendarSftDateDefault),
        New Culture("Persian (Iran), Persian calendar", "fa-IR", SftDateCalendarTypeConstants.calendarSftDateDefault)
    }
    Private Shared ReadOnly borderStyles As SftDateBorderConstants() = {
        SftDateBorderConstants.borderSftDateFixedSingle, SftDateBorderConstants.borderSftDateFixed3D, SftDateBorderConstants.borderSftDateNone
    }
    Private Shared ReadOnly viewSets As SftDateViewsConstants() = {
        SftDateViewsConstants.viewsSftDateAll,
        SftDateViewsConstants.viewsSftDateMonth Or SftDateViewsConstants.viewsSftDateYear,
        SftDateViewsConstants.viewsSftDateMonth
    }

    Private Const DefaultColor As UInteger = CUInt(SftDateColorConstants.colorSftDateDefault And &HFFFFFFFFL)
    Private Shared Function Ole(color As Color) As UInteger
        Return CUInt(ColorTranslator.ToOle(color))
    End Function

    Private fields As AxSftDate()
    Private minDate, maxDate As Date          ' the controls' own limits
    Private initialized As Boolean

    ' calls field for each field and calendar for the calendar
    Private Sub ForEachControl(field As Action(Of AxSftDate), calendar As Action(Of AxSftCalendar))
        For Each f As AxSftDate In fields
            field(f)
        Next
        calendar(sftCalendar)
    End Sub

    ' calls action for the Calendar object of each control, which holds the calendar settings of the fields' dropdowns too
    Private Sub ForEachCalendar(action As Action(Of SftDateCalendar))
        ForEachControl(Sub(f) action(f.Calendar), Sub(c) action(c.Calendar))
    End Sub

    ' ActiveX controls (AxHost) do not take part in the form's automatic scaling, so the form scales their positions and widths
    Protected Overrides Sub ScaleControl(factor As SizeF, specified As BoundsSpecified)
        MyBase.ScaleControl(factor, specified)
        For Each c As Control In Controls
            If TypeOf c Is AxHost Then c.SetBounds(CInt(Math.Round(c.Left * factor.Width)), CInt(Math.Round(c.Top * factor.Height)), CInt(Math.Round(c.Width * factor.Width)), c.Height)
        Next
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        fields = New AxSftDate() {
            fieldDate, fieldLongDate, fieldTimeList, fieldTimeClock, fieldDateTime,
            fieldRange, fieldOptional, fieldEmpty, fieldFreeForm, fieldCustom
        }

        ' the fields' formats and buttons were set at design time; these follow Windows
        Dim current As Date = Date.Now
        ForEachControl(Sub(f)
                           f.DarkMode = SftDateDarkModeConstants.darkSftDateAuto
                           f.HighContrastMode = SftDateHighContrastConstants.highContrastSftDateAuto
                           f.ImageScaling = SftDateScalingConstants.scalingSftDateStretch
                           If f IsNot fieldEmpty AndAlso f IsNot fieldRange Then f.Value = current
                       End Sub,
                       Sub(c)
                           c.DarkMode = SftDateDarkModeConstants.darkSftDateAuto
                           c.HighContrastMode = SftDateHighContrastConstants.highContrastSftDateAuto
                           c.ImageScaling = SftDateScalingConstants.scalingSftDateStretch
                           c.Value = current
                       End Sub)
        fieldRange.SetRange(current, current.AddDays(6))
        minDate = sftCalendar.MinDate
        maxDate = sftCalendar.MaxDate

        labelHelp.Text = "Type into the parts of a field, change a part with the Up and Down keys or the mouse wheel, and open the " &
            "dropdown with F4 or Alt+Down. In the dropdown of the date and time field, Tab switches between the calendar " &
            "and the time. The free-form field parses what you type in the selected culture." & vbCrLf & vbCrLf &
            "The options apply to all fields and calendars; the month counts apply to the SftCalendar control."

        ' the options start out with the controls' settings
        Dim cal As SftDateCalendar = sftCalendar.Calendar
        comboCulture.Items.AddRange(cultures)
        comboCulture.SelectedIndex = 0
        comboDarkMode.Items.AddRange(New Object() {"Off", "On", "Auto"})
        comboDarkMode.SelectedIndex = CInt(sftCalendar.DarkMode)
        comboHighContrast.Items.AddRange(New Object() {"Off", "On", "Auto"})
        comboHighContrast.SelectedIndex = CInt(sftCalendar.HighContrastMode)
        comboButtons.Items.AddRange(New Object() {"Dropdown", "Up/down", "Dropdown, up/down", "None"})
        comboButtons.SelectedIndex = CInt(fieldDate.Buttons)
        comboBorder.Items.AddRange(New Object() {"Single", "3D", "None"})
        comboBorder.SelectedIndex = Math.Max(0, Array.IndexOf(borderStyles, fieldDate.BorderStyle))
        comboAlignment.Items.AddRange(New Object() {"Near", "Far"})
        comboAlignment.SelectedIndex = CInt(fieldDate.DropDownAlignment)
        comboAcross.Items.AddRange(New Object() {"1", "2", "3"})
        comboAcross.SelectedIndex = cal.MonthsAcross - 1
        comboDown.Items.AddRange(New Object() {"1", "2"})
        comboDown.SelectedIndex = cal.MonthsDown - 1
        comboWeekNumbers.Items.AddRange(New Object() {"None", "Culture rule", "ISO 8601"})
        comboWeekNumbers.SelectedIndex = If(Not cal.ShowWeekNumbers, 0, If(cal.WeekNumberRule = SftDateWeekRuleConstants.weekRuleSftDateISO8601, 2, 1))
        comboFirstDay.Items.AddRange(New Object() {"(Culture)", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"})
        comboFirstDay.SelectedIndex = CInt(cal.FirstDayOfWeek)
        comboViews.Items.AddRange(New Object() {"All", "Month and year", "Month only"})
        comboViews.SelectedIndex = Math.Max(0, Array.IndexOf(viewSets, cal.AllowedViews))
        checkTrailing.Checked = cal.ShowTrailingDates
        checkTodayButton.Checked = cal.ShowTodayButton
        checkHighlightToday.Checked = cal.HighlightToday
        checkClearButton.Checked = cal.ShowClearButton
        checkDropOnFocus.Checked = fieldDate.DropOnFocus
        checkAutoAdvance.Checked = fieldDate.AutoAdvance
        checkThemes.Checked = sftCalendar.UseThemes

        initialized = True
        ShowSelection()
        DoLayout()
    End Sub

    ' The calendar sizes itself to its months, so its group box, the selection text, the Close button and the form follow it.
    Private Sub DoLayout()
        Dim margin As Integer = groupFields.Left
        sftCalendar.Location = New Point(groupCalendar.Left + margin, groupCalendar.Top + 2 * margin)
        Dim width As Integer = Math.Max(groupOptions.Width, sftCalendar.Width + 2 * margin)
        labelSelection.SetBounds(sftCalendar.Left, sftCalendar.Bottom + margin \ 2, width - 2 * margin, labelSelection.Height)
        groupCalendar.Size = New Size(width, labelSelection.Bottom + margin - groupCalendar.Top)
        Dim right As Integer = groupCalendar.Right + margin
        Dim bottom As Integer = Math.Max(groupCalendar.Bottom, labelHelp.Bottom) + margin
        buttonClose.Location = New Point(right - margin - buttonClose.Width, bottom)
        ClientSize = New Size(right, buttonClose.Bottom + margin)
    End Sub

    Private Function FormatLongDate(value As Date) As String
        Dim culture As Culture = cultures(comboCulture.SelectedIndex)
        Dim info As CultureInfo = CType(If(culture.Locale.Length = 0, CultureInfo.CurrentCulture, New CultureInfo(culture.Locale)).Clone(), CultureInfo)
        If culture.Calendar = SftDateCalendarTypeConstants.calendarSftDateJapanese Then
            info.DateTimeFormat.Calendar = New JapaneseCalendar()
        ElseIf culture.Calendar = SftDateCalendarTypeConstants.calendarSftDateHebrew Then
            info.DateTimeFormat.Calendar = New HebrewCalendar()
        End If
        Return value.ToString("D", info)
    End Function

    Private Sub ShowSelection()
        Dim selection As String = "Selected: (none)"
        If sftCalendar.SelectionMode = SftDateSelectionModeConstants.selectionSftDateRange Then
            If TypeOf sftCalendar.RangeStart Is Date Then
                Dim start As Date = CDate(sftCalendar.RangeStart)
                Dim [end] As Date = If(TypeOf sftCalendar.RangeEnd Is Date, CDate(sftCalendar.RangeEnd), start)
                selection = "Selected: " & FormatLongDate(start) & " - " & FormatLongDate([end])
            End If
        ElseIf TypeOf sftCalendar.Value Is Date Then
            selection = "Selected: " & FormatLongDate(CDate(sftCalendar.Value))
        End If
        labelSelection.Text = selection
    End Sub

    Private Sub sftCalendar_ValueChanged(sender As Object, e As EventArgs) Handles sftCalendar.ValueChanged, sftCalendar.RangeChanged
        ShowSelection()
    End Sub

    ' Colors set by the application are used as given in dark mode too, so the scheme has a variant for each mode.
    Private Sub SetColorScheme(cal As SftDateCalendar, dark As Boolean, [on] As Boolean)
        cal.TitleBackColor = If([on], Ole(Color.FromArgb(0, 95, 115)), DefaultColor)
        cal.TitleForeColor = If([on], Ole(Color.White), DefaultColor)
        cal.DayOfWeekForeColor = If(Not [on], DefaultColor, If(dark, Ole(Color.FromArgb(110, 190, 205)), Ole(Color.FromArgb(0, 95, 115))))
        cal.WeekNumberForeColor = If(Not [on], DefaultColor, If(dark, Ole(Color.FromArgb(110, 190, 205)), Ole(Color.FromArgb(0, 95, 115))))
        cal.TodayColor = If([on], Ole(Color.FromArgb(225, 140, 30)), DefaultColor)
        cal.SelectedBackColor = If([on], Ole(Color.FromArgb(225, 140, 30)), DefaultColor)
        cal.SelectedForeColor = If([on], Ole(Color.White), DefaultColor)
        cal.RangeBackColor = If(Not [on], DefaultColor, If(dark, Ole(Color.FromArgb(95, 60, 20)), Ole(Color.FromArgb(250, 225, 190))))
    End Sub

    Private Sub SetColorScheme(field As AxSftDate, [on] As Boolean)
        SetColorScheme(field.Calendar, field.DarkModeActive, [on])
        Dim ocx As ISftDate = CType(field.GetOcx(), ISftDate)
        ocx.SegmentHighlightBackColor = If([on], Ole(Color.FromArgb(225, 140, 30)), DefaultColor)
        ocx.SegmentHighlightForeColor = If([on], Ole(Color.White), DefaultColor)
    End Sub

    Private Sub SetColorSchemes()
        ForEachControl(Sub(f) SetColorScheme(f, checkColors.Checked), Sub(c) SetColorScheme(c.Calendar, c.DarkModeActive, checkColors.Checked))
    End Sub

    Private Sub field_DarkModeChange(sender As Object, e As _ISftDateEvents_DarkModeChangeEvent) Handles fieldDate.DarkModeChange, fieldLongDate.DarkModeChange,
            fieldTimeList.DarkModeChange, fieldTimeClock.DarkModeChange, fieldDateTime.DarkModeChange, fieldRange.DarkModeChange,
            fieldOptional.DarkModeChange, fieldEmpty.DarkModeChange, fieldFreeForm.DarkModeChange, fieldCustom.DarkModeChange
        SetColorScheme(CType(sender, AxSftDate), checkColors.Checked)
    End Sub

    Private Sub sftCalendar_DarkModeChange(sender As Object, e As _ISftCalendarEvents_DarkModeChangeEvent) Handles sftCalendar.DarkModeChange
        SetColorScheme(sftCalendar.Calendar, e.active, checkColors.Checked)
    End Sub

    ' Special dates repeat every year, month or week, and can be bold, colored, disabled, show a picture and a tooltip.
    Private Sub SetHolidays(show As Boolean)
        Dim today As Date = Date.Today
        Dim monday As Date = today.AddDays(-((CInt(today.DayOfWeek) + 6) Mod 7))
        ForEachCalendar(Sub(cal)
                            Dim dates As SftDateSpecialDates = cal.SpecialDates
                            dates.Clear()
                            If Not show Then Return
                            Dim day As SftDateSpecialDate = dates.Add(New Date(today.Year, 1, 1), SftDateRecurrenceConstants.recurrenceSftDateAnnually)
                            day.Bold = True
                            day.ForeColor = Ole(Color.Firebrick)
                            day.ToolTip = "New Year's Day"
                            day = dates.Add(New Date(today.Year, 7, 4), SftDateRecurrenceConstants.recurrenceSftDateAnnually)
                            day.Bold = True
                            day.ForeColor = Ole(Color.Firebrick)
                            day.ToolTip = "Independence Day"
                            day = dates.Add(New Date(today.Year, 12, 25), SftDateRecurrenceConstants.recurrenceSftDateAnnually)
                            day.Bold = True
                            day.ForeColor = Ole(Color.Firebrick)
                            day.BackColor = Ole(Color.MistyRose)
                            day.ToolTip = "Christmas Day"
                            day = dates.Add(New Date(today.Year, 1, 15), SftDateRecurrenceConstants.recurrenceSftDateMonthly)
                            day.Enabled = False
                            day.ToolTip = "Closed for inventory"
                            day = dates.Add(monday, SftDateRecurrenceConstants.recurrenceSftDateWeekly)
                            day.ForeColor = Ole(Color.RoyalBlue)
                            day.Picture.SetColorSample(Ole(Color.RoyalBlue), Ole(Color.RoyalBlue))
                            day.ToolTip = "Team meeting"
                        End Sub)
    End Sub

    ' any day of any calendar can be changed here; this colors weekends that aren't special dates
    Private Sub FormatDay(day As SftDateDayFormatting)
        If checkWeekends.Checked AndAlso day.Weekend AndAlso day.SpecialDate < 0 Then day.ForeColor = Ole(Color.IndianRed)
    End Sub

    Private Sub field_DayFormatting(sender As Object, e As _ISftDateEvents_DayFormattingEvent) Handles fieldDate.DayFormatting, fieldLongDate.DayFormatting,
            fieldTimeList.DayFormatting, fieldTimeClock.DayFormatting, fieldDateTime.DayFormatting, fieldRange.DayFormatting,
            fieldOptional.DayFormatting, fieldEmpty.DayFormatting, fieldFreeForm.DayFormatting, fieldCustom.DayFormatting
        FormatDay(e.day)
    End Sub

    Private Sub sftCalendar_DayFormatting(sender As Object, e As _ISftCalendarEvents_DayFormattingEvent) Handles sftCalendar.DayFormatting
        FormatDay(e.day)
    End Sub

    Private Sub option_Changed(sender As Object, e As EventArgs) Handles comboCulture.SelectedIndexChanged, comboDarkMode.SelectedIndexChanged,
            comboHighContrast.SelectedIndexChanged, comboButtons.SelectedIndexChanged, comboBorder.SelectedIndexChanged,
            comboAlignment.SelectedIndexChanged, comboAcross.SelectedIndexChanged, comboDown.SelectedIndexChanged,
            comboWeekNumbers.SelectedIndexChanged, comboFirstDay.SelectedIndexChanged, comboViews.SelectedIndexChanged,
            checkTrailing.CheckedChanged, checkTodayButton.CheckedChanged, checkHighlightToday.CheckedChanged, checkClearButton.CheckedChanged,
            checkHolidays.CheckedChanged, checkWeekends.CheckedChanged, checkDisableWeekends.CheckedChanged, checkRangeSelect.CheckedChanged,
            checkThisYear.CheckedChanged, checkDropOnFocus.CheckedChanged, checkAutoAdvance.CheckedChanged, checkColors.CheckedChanged,
            checkThemes.CheckedChanged
        ' Handles clauses also run while InitializeComponent sets up the form, before Form1_Load has set up the fields
        If Not initialized Then Return
        If sender Is comboCulture Then
            Dim culture As Culture = cultures(comboCulture.SelectedIndex)
            Dim rtl As Boolean = If(culture.Locale.Length = 0, CultureInfo.CurrentCulture, New CultureInfo(culture.Locale)).TextInfo.IsRightToLeft
            ' the new culture may not offer the current calendar system, so it is reset first
            ForEachControl(Sub(f)
                               f.CalendarType = SftDateCalendarTypeConstants.calendarSftDateDefault
                               f.Culture = culture.Locale
                               f.CalendarType = culture.Calendar
                               f.CtlRightToLeft = rtl
                           End Sub,
                           Sub(c)
                               c.CalendarType = SftDateCalendarTypeConstants.calendarSftDateDefault
                               c.Culture = culture.Locale
                               c.CalendarType = culture.Calendar
                               c.CtlRightToLeft = rtl
                           End Sub)
            ShowSelection()
        ElseIf sender Is comboDarkMode Then
            Dim mode As SftDateDarkModeConstants = CType(comboDarkMode.SelectedIndex, SftDateDarkModeConstants)
            ForEachControl(Sub(f) f.DarkMode = mode, Sub(c) c.DarkMode = mode)
            SetColorSchemes()
        ElseIf sender Is comboHighContrast Then
            Dim mode As SftDateHighContrastConstants = CType(comboHighContrast.SelectedIndex, SftDateHighContrastConstants)
            ForEachControl(Sub(f) f.HighContrastMode = mode, Sub(c) c.HighContrastMode = mode)
        ElseIf sender Is comboButtons Then
            For Each f As AxSftDate In fields
                f.Buttons = CType(comboButtons.SelectedIndex, SftDateButtonsConstants)
            Next
        ElseIf sender Is comboBorder Then
            For Each f As AxSftDate In fields
                f.BorderStyle = borderStyles(comboBorder.SelectedIndex)
            Next
        ElseIf sender Is comboAlignment Then
            For Each f As AxSftDate In fields
                f.DropDownAlignment = CType(comboAlignment.SelectedIndex, SftDateAlignConstants)
            Next
        ElseIf sender Is comboAcross Then
            sftCalendar.Calendar.MonthsAcross = comboAcross.SelectedIndex + 1
        ElseIf sender Is comboDown Then
            sftCalendar.Calendar.MonthsDown = comboDown.SelectedIndex + 1
        ElseIf sender Is comboWeekNumbers Then
            ForEachCalendar(Sub(cal)
                                cal.ShowWeekNumbers = comboWeekNumbers.SelectedIndex > 0
                                cal.WeekNumberRule = If(comboWeekNumbers.SelectedIndex = 2, SftDateWeekRuleConstants.weekRuleSftDateISO8601, SftDateWeekRuleConstants.weekRuleSftDateCulture)
                            End Sub)
        ElseIf sender Is comboFirstDay Then
            ForEachCalendar(Sub(cal) cal.FirstDayOfWeek = CType(comboFirstDay.SelectedIndex, SftDateFirstDayConstants))
        ElseIf sender Is comboViews Then
            ForEachCalendar(Sub(cal) cal.AllowedViews = viewSets(comboViews.SelectedIndex))
        ElseIf sender Is checkTrailing Then
            ForEachCalendar(Sub(cal) cal.ShowTrailingDates = checkTrailing.Checked)
        ElseIf sender Is checkTodayButton Then
            ForEachCalendar(Sub(cal) cal.ShowTodayButton = checkTodayButton.Checked)
        ElseIf sender Is checkHighlightToday Then
            ForEachCalendar(Sub(cal) cal.HighlightToday = checkHighlightToday.Checked)
        ElseIf sender Is checkClearButton Then
            ForEachCalendar(Sub(cal) cal.ShowClearButton = checkClearButton.Checked)
        ElseIf sender Is checkHolidays Then
            SetHolidays(checkHolidays.Checked)
        ElseIf sender Is checkWeekends Then
            ' the DayFormatting event colors the days; RefreshDays asks for them again
            ForEachCalendar(Sub(cal) cal.RefreshDays())
        ElseIf sender Is checkDisableWeekends Then
            ForEachCalendar(Sub(cal) cal.DisabledDaysOfWeek = If(checkDisableWeekends.Checked, SftDateDaysConstants.daysSftDateWeekend, SftDateDaysConstants.daysSftDateNone))
        ElseIf sender Is checkRangeSelect Then
            sftCalendar.SelectionMode = If(checkRangeSelect.Checked, SftDateSelectionModeConstants.selectionSftDateRange, SftDateSelectionModeConstants.selectionSftDateSingle)
            ShowSelection()
        ElseIf sender Is checkThisYear Then
            Dim first As New Date(Date.Today.Year, 1, 1), last As New Date(Date.Today.Year, 12, 31)
            ForEachControl(Sub(f)
                               f.MinDate = If(checkThisYear.Checked, first, minDate)
                               f.MaxDate = If(checkThisYear.Checked, last, maxDate)
                           End Sub,
                           Sub(c)
                               c.MinDate = If(checkThisYear.Checked, first, minDate)
                               c.MaxDate = If(checkThisYear.Checked, last, maxDate)
                           End Sub)
            ShowSelection()
        ElseIf sender Is checkDropOnFocus Then
            For Each f As AxSftDate In fields
                f.DropOnFocus = checkDropOnFocus.Checked
            Next
        ElseIf sender Is checkAutoAdvance Then
            For Each f As AxSftDate In fields
                f.AutoAdvance = checkAutoAdvance.Checked
            Next
        ElseIf sender Is checkColors Then
            SetColorSchemes()
        ElseIf sender Is checkThemes Then
            ForEachControl(Sub(f) f.UseThemes = checkThemes.Checked, Sub(c) c.UseThemes = checkThemes.Checked)
        End If
        DoLayout()
    End Sub

    Private Sub buttonClose_Click(sender As Object, e As EventArgs) Handles buttonClose.Click
        Close()
    End Sub

End Class
