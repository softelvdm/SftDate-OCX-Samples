# SftDate/OCX Samples

C#, VB.NET and C++/MFC sample projects for **SftDate/OCX 2.0**, two ActiveX controls, SftDate, a date field with a dropdown calendar and time selection, and SftCalendar, a month calendar, for Windows Forms and C++/MFC applications.

![The SftDate/OCX DemoSample with date, time and range fields, a month calendar and its options](images/sftdate-ocx.png)

**[Product page and free trial](https://softelvdm.com/Store/Product-Detail/Name/SftDate%20OCX%202%200?ProductId=3141)** · **[Documentation](https://softelvdm.com/Documentation/SftDate%20OCX%202%200)**

## What SftDate/OCX does

- Date fields for a date, a time, a date and time or a range of dates, in the culture's short and long formats or a custom format
- Editing one part of the value at a time with the keyboard, the mouse wheel and up/down buttons, or free-form typing parsed in the culture
- Empty fields with a placeholder text, an optional check box and a Clear button, nullable values, and a dropdown with a calendar, a time list or a clock face
- A month calendar with one or more months, month, year, decade and century views, ranges of dates, week numbers, Today and Clear buttons, and special dates such as holidays
- Any culture and its calendar system, including the Japanese, Hijri, Hebrew and Persian calendars, and right-to-left layouts
- Dark mode through the `DarkMode` property (`darkSftDateAuto` follows the Windows light/dark setting, the default is `darkSftDateOff`), Windows High Contrast, Per-Monitor DPI, and UI Automation for screen readers
- 32-bit and 64-bit controls for .NET Framework and .NET 10 (or later) Windows Forms and for Visual C++ with MFC, on Windows 10 and Windows 11
- Applications you build with SftDate/OCX ship royalty-free

## Samples

| Sample | C# | VB.NET | C++ | Shows |
| --- | --- | --- | --- | --- |
| DemoSample | [Visual Studio - CSharp/DemoSample](Visual%20Studio%20-%20CSharp/DemoSample) | [Visual Studio - VB.NET/DemoSample](Visual%20Studio%20-%20VB.NET/DemoSample) | [VC++/DemoSample](VC++/DemoSample) | Date fields of every kind and a month calendar, with options for the culture and calendar system, dark mode, high contrast, buttons, the dropdown, week numbers, holidays and more |
| EventViewer | [Visual Studio - CSharp/EventViewer](Visual%20Studio%20-%20CSharp/EventViewer) | [Visual Studio - VB.NET/EventViewer](Visual%20Studio%20-%20VB.NET/EventViewer) | [VC++/EventViewer](VC++/EventViewer) | The events of two date fields and a month calendar, with an appointment field that refuses weekends and a due date that accepts "+7" or "-3" days from today |

The documentation's [Samples](https://softelvdm.com/Documentation/SftDate%20OCX%202%200/Topic/g_samples) topic has a page for each sample.

## Building the samples

1. Install SftDate/OCX from the [product page](https://softelvdm.com/Store/Product-Detail/Name/SftDate%20OCX%202%200?ProductId=3141); the free trial works. Setup installs the product in `C:\Program Files (x86)\Softelvdm\SftDate OCX 2.0`, where the sample projects look for it, and registers the ActiveX controls.
2. Open a sample's `.sln` file in Visual Studio 2019 or later and run it.

The C# and VB.NET samples are .NET Framework 4.8 projects that reference the controls' type library, which Setup registers.

The C++ samples are MFC dialog applications that build 32-bit (Win32) and 64-bit (x64) applications. They include `SftDarkMode.h` from the `Softelvdm\DLLControl` folder that Setup installs next to the product folder, and use the Visual Studio 2019 (v142) toolset, which later versions of Visual Studio can retarget.

If the product is installed in another folder, set the `SftDateOCXDir` environment variable to that folder, or change the default in `Directory.Build.props`.

## AI coding assistants

GitHub Copilot, Claude Code and other assistants that support remote MCP servers can search and read the SftDate/OCX documentation through `https://softelvdm.com/mcp` after you sign in once with a softelvdm.com account. The documentation is also published as [llms.txt](https://softelvdm.com/llms.txt).

## License

The sample code in this repository is available under the [MIT License](LICENSE), so you can copy it into your own applications. SftDate/OCX itself is commercial software, licensed under the [Softel vdm License Agreement](https://softelvdm.com/Purchase/License%20Agreement).
