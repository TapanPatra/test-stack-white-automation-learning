# TestStack.White Automation Framework

This project demonstrates a Windows desktop UI automation framework using **TestStack.White**, **BDDfy**, and **Page Object Model (POM)** pattern.

---

## 📌 Key Concepts

- **Abstract Window Object**: Base window class for shared behaviors and reuse.
- **Page Object Element Map**: Contains all element properties and their location logic.
- **Page Object (Log In Page)**: Holds the actions that can be performed on the page Log In. The best implementations of the pattern hide the usage of the Element Map, wrapping it through all action methods
- **Application Repository**: Manages access to multiple applications.
- **Screen Repository**: Central access point for Page Objects.
- **UI Tests**: NUnit test classes per screen/page.
- **UI Test Repository**: Reusable test methods for composition.
- **Automation Constants Class**: Stores element IDs and names.
- **TestStack.BDDfy**: For BDD-style specs and reporting.
- **Helpers**: Utilities
- **Workflows**: Acceptance test flows.

---

## 🔧 NuGet Dependencies

Ensure you create a **.NET Framework 4.7.1** project and install:

- `UIAComWrapper v1.1.0.14`
- `TestStack.White.Uia3 v0.13.3`
- `TestStack.BDDfy v4.3.2`
- `Newtonsoft.Json v11.0.2`

---

## 📁 Folder Structure (Example)

```
TestAutomation/
├── Constants/
├── Screens/
├── Helpers/
├── Workflows/
├── TestData/
├── Reports/
├── Tests/
├── App.cs
└── README.md
```


---

## 🚀 Getting Started

### Launch an Application

```csharp
Application app = Application.Launch("C:\\Windows\\System32\\calc.exe");

```
### Attach to Running App
```csharp
//Attach by process id
Application application=Application.Attach(10628);
 
//Attach by process name
Application application = Application.Attach("calc");


//Attaches to the process, if it is running or launches a new process
ProcessStartInfo startInfo = new ProcessStartInfo();
startInfo.FileName = "calc.exe";
Application application = Application.AttachOrLaunch(startInfo);

```
### Get Window
```csharp
//SPEED UP WINDOW SEARCH PERFORMANCE
Application application = Application.Attach("notepad");
Window window =application.GetWindow("Codoid-A Test Automation company - Notepad", TestStack.White.Factory.InitializeOption.NoCache);
application.ApplicationSession.Save();

//Get Window by title
Window window =application.GetWindow("Calculator");
 
//Search a window with criteria
Window window = application.GetWindow(SearchCriteria.ByText("Testing services Companies"), TestStack.White.Factory.InitializeOption.NoCatche);


//Returns a list of all main windows in belonging to an application. It doesn't return modal windows.
List<Window> windows = application.GetWindows(); 


```

### Desktop Windows
```csharp
List<Window> windows = Desktop.Instance.Windows();

```
### Modal Windows
```csharp
//Get list of all the modal windows belong to the window.
List<Window> modalWindows = mainWindow.ModalWindows();
//Get modal window with title
Window childWindow = mainWindow.ModalWindow("child");


```

### GET TOOL TIP
```csharp
string message = window.ToolTip;

```
### TAKE SCREENSHOT
```csharp
//Takes a screenshot of the entire desktop, and saves it to disk
Desktop.TakeScreenshot("C:\\white-framework.png", System.Drawing.Imaging.ImageFormat.Png);
	 
//Captures a screenshot of the entire desktop, and returns the bitmap
Bitmap bitmap = Desktop.CaptureScreenshot();
```

###  UI Controls Examples
**Button**
```csharp
//Find
Button button=window.Get<Button>(SearchCriteria.ByText("Calculate"));
	 
//Click
button.Click();
	 
//Double Click
button.DoubleClick();
	 
//Right Click
button.RightClick();
button.RightClickAt(new Point(5, 5));
	 
//Is Enabled
bool isEnabledButton=button.Enabled;
	 
//Take screenshot
Bitmap bitmap = button.VisibleImage;
bitmap.Save("C:\\button.png", System.Drawing.Imaging.ImageFormat.Png);

```
**ComboBox**
```csharp
ComboBox combobox=window.Get<ComboBox>(SearchCriteria.ByAutomationId("261"));
	 
//Select by index
combobox.Select(1);
	 
//Select by text
combobox.Select("Purchase price");

```
**TEXTBOX**
```csharp
SearchCriteria searchCriteria = SearchCriteria.ByClassName("TextBox").AndIndex(1);
 
TextBox textBox = window.Get<TextBox>(searchCriteria);
	 
//Clear and enter text. Use BulkText to set value in textbox for better performance.
textBox.BulkText = "QA Services";
	 
//Click center of text box
textBox.ClickAtCenter();


```
**MOUSE**
```csharp
Mouse mouse = Mouse.Instance;
	 
//Click
mouse.Click();
	 
//Click with Point
mouse.Click(textBox.ClickablePoint);
	 
//Right Click
mouse.RightClick(textBox.ClickablePoint);
	 
//Double Click
mouse.DoubleClick(textBox.ClickablePoint);
	 
//Get cursor location
System.Windows.Point location = mouse.Location;
CheckBox checkbox = window.Get<CheckBox>(SearchCriteria.ByAutomationId("3213482"));
	 
//Check
checkbox.Select();
	 
//Uncheck
checkbox.UnSelect();
	 
//Is checked
bool isChecked=checkbox.Checked;



```
**RadioButton & CheckBox**
```csharp
radio.Select();
bool isChecked = checkbox.Checked;

```
**MenuBar**
```csharp
//Menu bar
MenuBar menubar = window.MenuBar;
	 
//Selecting menu items
menubar.MenuItem("Tools", "Change language", "Polski (Polish)").Click();
	 
//Searching and selecting menu items
menubar.MenuItemBy(SearchCriteria.ByText("Tools"), SearchCriteria.ByText("Change language")).Click();

```

**Listbox**
```csharp

//Check an item
listBox.Check("QA Consultants");
	 
//Uncheck an item
listBox.UnCheck("Quality Assurance");
	 
//Get all the items
ListItems items = listBox.Items;
	 
//Select an item
listBox.Select("Testing and QA Services");
	 
//Get selected item
ListItem listItem = listBox.SelectedItem;


```

**TREE**
```csharp
//Select a node
tree.Node("Codoid", "Services").Select();
	 
//Expand a node
tree.Node("Codoid", "Products").Expand();
	 
//Collapse node
tree.Node("Codoid", "Automation Testing").Collapse();

```

**Wait Until Condition**
```csharp
window.WaitTill(() => textbox.Text.Equals("123"));

```

## WAIT TILL USING DELEGATE
Using the below technique, you can make your script to wait until a certain condition matches.

```csharp
class Program
{
	public static TextBox textbox = null;
	static void Main(string[] args)
	{
		Application application = Application.Attach("calc");
		Window window = application.GetWindow("Calculator");
		textbox = window.Get<TextBox>(SearchCriteria.ByAutomationId("226"));
        //Waits until the textbox value becomes "123". isTextMatch method user defined Method or this condition.
		window.WaitTill(new WaitTillDelegate(isTextMatched));
	}
	static bool isTextMatched()
	{
		bool isMatched = false;
		if (textbox.Text.Equals("123")) { isMatched = true; }
		return isMatched;
	}
}

```


## 🧱 Page Object Model
### Base Page
```csharp
public class BaseScreen {
    protected Window MainWindow;
    public BaseScreen(Window window) => MainWindow = window;
}

```

### Page Class Example
```csharp
public class SettingsScreen : BaseScreen {
    public Button SaveButton => MainWindow.Get<Button>(SearchCriteria.ByAutomationId("Save"));
    public void SaveSettings() {
        SaveButton.Click();
    }
}

```
### Page Factory
```csharp
public static class Screen {
    public static T GetScreen<T>() where T : BaseScreen, new() => new T();
}

```

### Constants Example
```csharp
public static class AutomationName {
    public const string MainWindow = "Main";
    public const string SettingsButton = "Settings";
}

```

### Test Data from JSON
```json
{
  "Service": "localhost",
  "Port": "80"
}

```

```csharp

public class JsonDataAccess {
    public static T GetJsonData<T>(string path) =>
        JsonConvert.DeserializeObject<T>(File.ReadAllText(path));
}

```

### BDDfy Reporting
```csharp
public class ReportConfig : DefaultHtmlReportConfiguration {
    public override string OutputFileName => "TestRunReport.html";
    public override string OutputPath => @"D:\Reports";
}

```

```csharp
public static void TestStackConfig() {
    CoreAppXmlConfiguration.Instance.WaitBasedOnHourGlass = true;
    CoreAppXmlConfiguration.Instance.BusyTimeout = 50000;
    ReportConfig.ConfigureBddfyReporters();
}

```
### Extension Methods Example
```csharp
internal static class ListViewExtensions {
    public static void SelectRow(this ListView list, string name) {
        foreach (var row in list.Rows) {
            if (row.Cells["Name"].Text == name) {
                row.Select(); break;
            }
        }
    }
}

```

### Synchronization Example
```csharp
public static void WaitTill(this UIItem item, Window window, WaitTillDelegate del, TimeSpan timeout) {
    window.WaitWhileBusy();
    window.WaitTill(del, timeout);
}

```

### Sample Test Flow
```csharp
var settingScreen = Screen.GetScreen<SettingsScreen>();
settingScreen.SetSettings(ObjectMother.CreateServiceInfo());
settingScreen.SaveSettings();

```

## Credits
TestStack.White is a .NET UI automation framework by TestStack.