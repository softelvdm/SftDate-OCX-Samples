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
    Friend WithEvents labelAppointment As System.Windows.Forms.Label
    Friend WithEvents fieldAppointment As AxSftDateLib20.AxSftDate
    Friend WithEvents labelDueDate As System.Windows.Forms.Label
    Friend WithEvents fieldDueDate As AxSftDateLib20.AxSftDate
    Friend WithEvents buttonClear As System.Windows.Forms.Button
    Friend WithEvents labelCalendar As System.Windows.Forms.Label
    Friend WithEvents sftCalendar As AxSftDateLib20.AxSftCalendar
    Friend WithEvents listEvents As System.Windows.Forms.ListView
    Friend WithEvents columnEvent As System.Windows.Forms.ColumnHeader
    Friend WithEvents columnData As System.Windows.Forms.ColumnHeader
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.labelAppointment = New System.Windows.Forms.Label()
        Me.fieldAppointment = New AxSftDateLib20.AxSftDate()
        Me.labelDueDate = New System.Windows.Forms.Label()
        Me.fieldDueDate = New AxSftDateLib20.AxSftDate()
        Me.buttonClear = New System.Windows.Forms.Button()
        Me.labelCalendar = New System.Windows.Forms.Label()
        Me.sftCalendar = New AxSftDateLib20.AxSftCalendar()
        Me.listEvents = New System.Windows.Forms.ListView()
        Me.columnEvent = New System.Windows.Forms.ColumnHeader()
        Me.columnData = New System.Windows.Forms.ColumnHeader()
        CType(Me.fieldAppointment, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.fieldDueDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.sftCalendar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'labelAppointment
        '
        Me.labelAppointment.Location = New System.Drawing.Point(11, 20)
        Me.labelAppointment.Name = "labelAppointment"
        Me.labelAppointment.Size = New System.Drawing.Size(177, 13)
        Me.labelAppointment.TabIndex = 0
        Me.labelAppointment.Text = "&Appointment (weekdays only):"
        '
        'fieldAppointment
        '
        Me.fieldAppointment.Location = New System.Drawing.Point(191, 13)
        Me.fieldAppointment.Name = "fieldAppointment"
        Me.fieldAppointment.OcxState = CType(resources.GetObject("fieldAppointment.OcxState"), System.Windows.Forms.AxHost.State)
        Me.fieldAppointment.Size = New System.Drawing.Size(240, 22)
        Me.fieldAppointment.TabIndex = 1
        '
        'labelDueDate
        '
        Me.labelDueDate.Location = New System.Drawing.Point(11, 52)
        Me.labelDueDate.Name = "labelDueDate"
        Me.labelDueDate.Size = New System.Drawing.Size(177, 13)
        Me.labelDueDate.TabIndex = 2
        Me.labelDueDate.Text = "&Due date (type +7, -3 or a date):"
        '
        'fieldDueDate
        '
        Me.fieldDueDate.Location = New System.Drawing.Point(191, 46)
        Me.fieldDueDate.Name = "fieldDueDate"
        Me.fieldDueDate.OcxState = CType(resources.GetObject("fieldDueDate.OcxState"), System.Windows.Forms.AxHost.State)
        Me.fieldDueDate.Size = New System.Drawing.Size(240, 22)
        Me.fieldDueDate.TabIndex = 3
        '
        'buttonClear
        '
        Me.buttonClear.Location = New System.Drawing.Point(11, 88)
        Me.buttonClear.Name = "buttonClear"
        Me.buttonClear.Size = New System.Drawing.Size(90, 23)
        Me.buttonClear.TabIndex = 4
        Me.buttonClear.Text = "&Clear Events"
        '
        'labelCalendar
        '
        Me.labelCalendar.Location = New System.Drawing.Point(458, 20)
        Me.labelCalendar.Name = "labelCalendar"
        Me.labelCalendar.Size = New System.Drawing.Size(60, 13)
        Me.labelCalendar.TabIndex = 5
        Me.labelCalendar.Text = "Ca&lendar:"
        '
        'sftCalendar
        '
        Me.sftCalendar.Location = New System.Drawing.Point(522, 13)
        Me.sftCalendar.Name = "sftCalendar"
        Me.sftCalendar.OcxState = CType(resources.GetObject("sftCalendar.OcxState"), System.Windows.Forms.AxHost.State)
        Me.sftCalendar.Size = New System.Drawing.Size(260, 230)
        Me.sftCalendar.TabIndex = 6
        '
        'listEvents
        '
        Me.listEvents.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.columnEvent, Me.columnData})
        Me.listEvents.FullRowSelect = True
        Me.listEvents.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.listEvents.HideSelection = False
        Me.listEvents.Location = New System.Drawing.Point(11, 237)
        Me.listEvents.MultiSelect = False
        Me.listEvents.Name = "listEvents"
        Me.listEvents.Size = New System.Drawing.Size(864, 369)
        Me.listEvents.TabIndex = 7
        Me.listEvents.UseCompatibleStateImageBehavior = False
        Me.listEvents.View = System.Windows.Forms.View.Details
        '
        'columnEvent
        '
        Me.columnEvent.Text = "Event"
        Me.columnEvent.Width = 375
        '
        'columnData
        '
        Me.columnData.Text = "Event Data"
        Me.columnData.Width = 375
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(885, 618)
        Me.Controls.Add(Me.labelAppointment)
        Me.Controls.Add(Me.fieldAppointment)
        Me.Controls.Add(Me.labelDueDate)
        Me.Controls.Add(Me.fieldDueDate)
        Me.Controls.Add(Me.buttonClear)
        Me.Controls.Add(Me.labelCalendar)
        Me.Controls.Add(Me.sftCalendar)
        Me.Controls.Add(Me.listEvents)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SftDate/OCX - Event Viewer"
        CType(Me.fieldAppointment, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.fieldDueDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.sftCalendar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

#End Region

    <STAThread()> Shared Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New Form1())
    End Sub

'--locate-marker--

    Private lastEvent As String = ""              ' the last event logged, so repeated events are collapsed
    Private lastEventDup As Boolean

    ' ActiveX controls (AxHost) do not take part in the form's automatic scaling, so the form scales their positions and widths
    Protected Overrides Sub ScaleControl(factor As SizeF, specified As BoundsSpecified)
        MyBase.ScaleControl(factor, specified)
        For Each c As Control In Controls
            If TypeOf c Is AxHost Then c.SetBounds(CInt(Math.Round(c.Left * factor.Width)), CInt(Math.Round(c.Top * factor.Height)), CInt(Math.Round(c.Width * factor.Width)), c.Height)
        Next
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' the format, the free-form editing, the week numbers and the Clear button were set at design time
        fieldAppointment.DarkMode = SftDateDarkModeConstants.darkSftDateAuto
        fieldAppointment.HighContrastMode = SftDateHighContrastConstants.highContrastSftDateAuto
        fieldDueDate.DarkMode = SftDateDarkModeConstants.darkSftDateAuto
        fieldDueDate.HighContrastMode = SftDateHighContrastConstants.highContrastSftDateAuto
        sftCalendar.DarkMode = SftDateDarkModeConstants.darkSftDateAuto
        sftCalendar.HighContrastMode = SftDateHighContrastConstants.highContrastSftDateAuto
        DoLayout()
    End Sub

    ' The calendar sizes itself to its month, so the event list and the form follow it.
    Private Sub DoLayout()
        Dim margin As Integer = labelAppointment.Left
        Dim top As Integer = Math.Max(sftCalendar.Bottom, buttonClear.Bottom) + margin
        Dim right As Integer = Math.Max(sftCalendar.Right, listEvents.Right) + margin
        listEvents.SetBounds(margin, top, right - 2 * margin, listEvents.Height)
        columnData.Width = listEvents.ClientSize.Width - columnEvent.Width
        ClientSize = New Size(right, listEvents.Bottom + margin)
    End Sub

    Private Shared Function FormatDate(value As Object) As String
        Return If(TypeOf value Is Date, CDate(value).ToString("yyyy-MM-dd HH:mm"), "(none)")
    End Function

    Private Sub AddEvent(title As String, data As String)
        If lastEvent = title Then
            If lastEventDup Then Return
            lastEventDup = True
            data = "Additional " & title & " events ... now suppressed"
        Else
            lastEvent = title
            lastEventDup = False
        End If
        Dim item As ListViewItem = listEvents.Items.Add(title)
        item.SubItems.Add(data)
        listEvents.SelectedItems.Clear()
        item.Selected = True
        item.EnsureVisible()
    End Sub

    ' Logs an event with its data; DayFormatting is left out, it is fired for every day shown, and so is MouseMove.
    Private Sub LogEvent(sender As Object, name As String, Optional data As String = "", Optional value As String = "")
        Dim title As String = If(sender Is fieldAppointment, "Appointment: ", If(sender Is fieldDueDate, "DueDate: ", "Calendar: ")) & name
        If value.Length > 0 Then title &= " (" & value & ")"
        AddEvent(title, data)
    End Sub

    Private Sub buttonClear_Click(sender As Object, e As EventArgs) Handles buttonClear.Click
        listEvents.Items.Clear()
        lastEvent = ""
        lastEventDup = False
    End Sub

    ' Appointments are only accepted on weekdays.
    Private Sub fieldAppointment_ValueValidating(sender As Object, e As _ISftDateEvents_ValueValidatingEvent) Handles fieldAppointment.ValueValidating
        If TypeOf e.newValue Is Date Then
            Dim day As DayOfWeek = CDate(e.newValue).DayOfWeek
            If day = DayOfWeek.Saturday OrElse day = DayOfWeek.Sunday Then e.cancel = True
        End If
        field_ValueValidating(sender, e)
    End Sub

    ' Besides dates in the culture's format, the due date accepts +n and -n days from today.
    Private Sub fieldDueDate_TextParsing(sender As Object, e As _ISftDateEvents_TextParsingEvent) Handles fieldDueDate.TextParsing
        Dim m As Match = Regex.Match(e.text, "^\s*([+-])\s*(\d{1,4})\s*$")
        If m.Success Then
            Dim days As Integer = Integer.Parse(m.Groups(2).Value) * If(m.Groups(1).Value = "-", -1, 1)
            e.value = Date.Today.AddDays(days)
            e.handled = True
        End If
        field_TextParsing(sender, e)
    End Sub

    Private Sub field_ValueChanged(sender As Object, e As EventArgs) Handles fieldAppointment.ValueChanged, fieldDueDate.ValueChanged
        LogEvent(sender, "ValueChanged", "", CType(sender, AxSftDate).Text)
    End Sub

    Private Sub field_RangeChanged(sender As Object, e As EventArgs) Handles fieldAppointment.RangeChanged, fieldDueDate.RangeChanged
        LogEvent(sender, "RangeChanged")
    End Sub

    Private Sub field_ValueValidating(sender As Object, e As _ISftDateEvents_ValueValidatingEvent) Handles fieldDueDate.ValueValidating
        LogEvent(sender, If(e.cancel, "ValueValidating (canceled, a weekend)", "ValueValidating"),
            "NewValue=" & FormatDate(e.newValue) & " NewRangeEnd=" & FormatDate(e.newRangeEnd) & " Cancel=" & e.cancel)
    End Sub

    Private Sub field_TextParsing(sender As Object, e As _ISftDateEvents_TextParsingEvent) Handles fieldAppointment.TextParsing
        LogEvent(sender, "TextParsing", "Text=" & e.text & " Current=" & FormatDate(e.current) & " Handled=" & e.handled & " Value=" & FormatDate(e.value))
    End Sub

    Private Sub field_DropDownOpening(sender As Object, e As _ISftDateEvents_DropDownOpeningEvent) Handles fieldAppointment.DropDownOpening, fieldDueDate.DropDownOpening
        ' e.cancel = True would keep the dropdown closed
        LogEvent(sender, "DropDownOpening", "Cancel=" & e.cancel)
    End Sub

    Private Sub field_DropDownOpened(sender As Object, e As EventArgs) Handles fieldAppointment.DropDownOpened, fieldDueDate.DropDownOpened
        LogEvent(sender, "DropDownOpened")
    End Sub

    Private Sub field_DropDownClosed(sender As Object, e As EventArgs) Handles fieldAppointment.DropDownClosed, fieldDueDate.DropDownClosed
        LogEvent(sender, "DropDownClosed")
    End Sub

    Private Sub field_DarkModeChange(sender As Object, e As _ISftDateEvents_DarkModeChangeEvent) Handles fieldAppointment.DarkModeChange, fieldDueDate.DarkModeChange
        LogEvent(sender, "DarkModeChange", "Active=" & e.active)
    End Sub

    Private Sub field_HighContrastChange(sender As Object, e As _ISftDateEvents_HighContrastChangeEvent) Handles fieldAppointment.HighContrastChange, fieldDueDate.HighContrastChange
        LogEvent(sender, "HighContrastChange", "Active=" & e.active)
    End Sub

    Private Sub field_DPIChanged(sender As Object, e As _ISftDateEvents_DPIChangedEvent) Handles fieldAppointment.DPIChanged, fieldDueDate.DPIChanged
        LogEvent(sender, "DPIChanged", "DPI=" & e.dPI)
    End Sub

    Private Sub field_KeyDownEvent(sender As Object, e As _ISftDateEvents_KeyDownEvent) Handles fieldAppointment.KeyDownEvent, fieldDueDate.KeyDownEvent
        ' e.keyCode = 0 would mark the key as handled, so the control ignores it
        LogEvent(sender, "KeyDown", "KeyCode=0x" & e.keyCode.ToString("X2") & " Shift=" & e.shift)
    End Sub

    Private Sub field_KeyPressEvent(sender As Object, e As _ISftDateEvents_KeyPressEvent) Handles fieldAppointment.KeyPressEvent, fieldDueDate.KeyPressEvent
        LogEvent(sender, "KeyPress", "KeyAscii=" & e.keyAscii)
    End Sub

    Private Sub field_KeyUpEvent(sender As Object, e As _ISftDateEvents_KeyUpEvent) Handles fieldAppointment.KeyUpEvent, fieldDueDate.KeyUpEvent
        LogEvent(sender, "KeyUp", "KeyCode=0x" & e.keyCode.ToString("X2") & " Shift=" & e.shift)
    End Sub

    Private Sub field_MouseDownEvent(sender As Object, e As _ISftDateEvents_MouseDownEvent) Handles fieldAppointment.MouseDownEvent, fieldDueDate.MouseDownEvent
        LogEvent(sender, "MouseDown", "Button=" & e.button & " Shift=" & e.shift & " x=" & e.xPos & " y=" & e.yPos)
    End Sub

    Private Sub field_MouseUpEvent(sender As Object, e As _ISftDateEvents_MouseUpEvent) Handles fieldAppointment.MouseUpEvent, fieldDueDate.MouseUpEvent
        LogEvent(sender, "MouseUp", "Button=" & e.button & " Shift=" & e.shift & " x=" & e.xPos & " y=" & e.yPos)
    End Sub

    Private Sub field_MouseDblClk(sender As Object, e As _ISftDateEvents_MouseDblClkEvent) Handles fieldAppointment.MouseDblClk, fieldDueDate.MouseDblClk
        LogEvent(sender, "MouseDblClk", "Button=" & e.button & " Shift=" & e.shift & " x=" & e.xPos & " y=" & e.yPos)
    End Sub

    Private Sub field_FocusIn(sender As Object, e As EventArgs) Handles fieldAppointment.FocusIn, fieldDueDate.FocusIn
        LogEvent(sender, "FocusIn")
    End Sub

    Private Sub field_FocusOut(sender As Object, e As EventArgs) Handles fieldAppointment.FocusOut, fieldDueDate.FocusOut
        LogEvent(sender, "FocusOut")
    End Sub

    Private Sub sftCalendar_ValueChanged(sender As Object, e As EventArgs) Handles sftCalendar.ValueChanged
        LogEvent(sender, "ValueChanged", "", FormatDate(sftCalendar.Value))
    End Sub

    Private Sub sftCalendar_RangeChanged(sender As Object, e As EventArgs) Handles sftCalendar.RangeChanged
        LogEvent(sender, "RangeChanged")
    End Sub

    Private Sub sftCalendar_DateActivated(sender As Object, e As _ISftCalendarEvents_DateActivatedEvent) Handles sftCalendar.DateActivated
        LogEvent(sender, "DateActivated", "Date=" & FormatDate(e.date))
    End Sub

    Private Sub sftCalendar_ViewChanged(sender As Object, e As EventArgs) Handles sftCalendar.ViewChanged
        Dim views As String() = {"Month", "Year", "Decade", "Century"}
        LogEvent(sender, "ViewChanged", "", views(CInt(sftCalendar.View)))
    End Sub

    Private Sub sftCalendar_DisplayChanged(sender As Object, e As EventArgs) Handles sftCalendar.DisplayChanged
        LogEvent(sender, "DisplayChanged", "", FormatDate(sftCalendar.DisplayStart))
    End Sub

    Private Sub sftCalendar_TodayClicked(sender As Object, e As EventArgs) Handles sftCalendar.TodayClicked
        LogEvent(sender, "TodayClicked")
    End Sub

    Private Sub sftCalendar_ClearClicked(sender As Object, e As EventArgs) Handles sftCalendar.ClearClicked
        LogEvent(sender, "ClearClicked")
    End Sub

    Private Sub sftCalendar_DarkModeChange(sender As Object, e As _ISftCalendarEvents_DarkModeChangeEvent) Handles sftCalendar.DarkModeChange
        LogEvent(sender, "DarkModeChange", "Active=" & e.active)
    End Sub

    Private Sub sftCalendar_HighContrastChange(sender As Object, e As _ISftCalendarEvents_HighContrastChangeEvent) Handles sftCalendar.HighContrastChange
        LogEvent(sender, "HighContrastChange", "Active=" & e.active)
    End Sub

    Private Sub sftCalendar_DPIChanged(sender As Object, e As _ISftCalendarEvents_DPIChangedEvent) Handles sftCalendar.DPIChanged
        LogEvent(sender, "DPIChanged", "DPI=" & e.dPI)
    End Sub

    Private Sub sftCalendar_KeyDownEvent(sender As Object, e As _ISftCalendarEvents_KeyDownEvent) Handles sftCalendar.KeyDownEvent
        LogEvent(sender, "KeyDown", "KeyCode=0x" & e.keyCode.ToString("X2") & " Shift=" & e.shift)
    End Sub

    Private Sub sftCalendar_KeyPressEvent(sender As Object, e As _ISftCalendarEvents_KeyPressEvent) Handles sftCalendar.KeyPressEvent
        LogEvent(sender, "KeyPress", "KeyAscii=" & e.keyAscii)
    End Sub

    Private Sub sftCalendar_KeyUpEvent(sender As Object, e As _ISftCalendarEvents_KeyUpEvent) Handles sftCalendar.KeyUpEvent
        LogEvent(sender, "KeyUp", "KeyCode=0x" & e.keyCode.ToString("X2") & " Shift=" & e.shift)
    End Sub

    Private Sub sftCalendar_MouseDownEvent(sender As Object, e As _ISftCalendarEvents_MouseDownEvent) Handles sftCalendar.MouseDownEvent
        LogEvent(sender, "MouseDown", "Button=" & e.button & " Shift=" & e.shift & " x=" & e.xPos & " y=" & e.yPos)
    End Sub

    Private Sub sftCalendar_MouseUpEvent(sender As Object, e As _ISftCalendarEvents_MouseUpEvent) Handles sftCalendar.MouseUpEvent
        LogEvent(sender, "MouseUp", "Button=" & e.button & " Shift=" & e.shift & " x=" & e.xPos & " y=" & e.yPos)
    End Sub

    Private Sub sftCalendar_MouseDblClk(sender As Object, e As _ISftCalendarEvents_MouseDblClkEvent) Handles sftCalendar.MouseDblClk
        LogEvent(sender, "MouseDblClk", "Button=" & e.button & " Shift=" & e.shift & " x=" & e.xPos & " y=" & e.yPos)
    End Sub

    Private Sub sftCalendar_FocusIn(sender As Object, e As EventArgs) Handles sftCalendar.FocusIn
        LogEvent(sender, "FocusIn")
    End Sub

    Private Sub sftCalendar_FocusOut(sender As Object, e As EventArgs) Handles sftCalendar.FocusOut
        LogEvent(sender, "FocusOut")
    End Sub

End Class
