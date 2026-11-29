# AI Programming Log

Project:** StellarExplorer1  
AI system:** Llama 3.2 3B Instruct  
AI integration:** AI Studio extension in Visual Studio

This document records the AI-assisted programming work completed during the development of the StellarExplorer1 assignment. It includes the prompts submitted, the AI responses, any generated code, and explanations of how the suggestions were used or modified.

Feature 1 – Star Chart

1.1 Star class implementation
### 1.1 Star Class Implementation (`Star.cs`)

| Item | Details |
|---|---|
| **Feature** | Feature 1 – Star Chart |
| **Task** | Create the `Star.cs` model class |
| **AI system** | Llama 3.2 3B Instruct |
| **AI integration** | AI Studio extension in Visual Studio |
| **Purpose** | To create a model class representing individual stars in the application. |

**Original AI Prompt**

```text
I am developing a WPF desktop application named StellarExplorer1 using C# and .NET 10.

I am currently implementing Feature 1 – Star Chart.

Help me create a C# model class named Star.cs.

It must contain these properties:

- int Id
- string Name
- double Distance
- double X
- double Y
- double Z
- double Magnitude
- string Spect

Requirements:
1. Use public properties with getters and setters.
2. Use PascalCase naming.
3. Include XML documentation comments for the class and every property.
4. Give string properties appropriate default values to avoid nullable warnings.
5. Do not create additional classes.
6. Do not modify any other files.

Return the complete C# code and briefly explain each property.
```

**Complete AI Response – Generated Code**

```csharp
using System;

/// <summary>
/// Represents a star in the StellarExplorer1 application.
/// </summary>
public class Star
{
    /// <summary>
    /// Unique identifier for the star.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Name of the star.
    /// </summary>
    public string Name { get; set; } = "Unknown";

    /// <summary>
    /// Average distance from Earth to the star in astronomical units (AU).
    /// </summary>
    public double Distance { get; set; }

    /// <summary>
    /// X-coordinate of the star's position in a 3D space.
    /// </summary>
    public double X { get; set; }

    /// <summary>
    /// Y-coordinate of the star's position in a 3D space.
    /// </summary>
    public double Y { get; set; }

    /// <summary>
    /// Z-coordinate of the star's position in a 3D space.
    /// </summary>
    public double Z { get; set; }

    /// <summary>
    /// Apparent magnitude of the star as seen from Earth.
    /// </summary>
    public double Magnitude { get; set; }

    /// <summary>
    /// Spectral type of the star (e.g., O, B, A, F, G, K, M).
    /// </summary>
    public string Spect { get; set; } = "Unknown";
}
```

**AI Response – Property Explanations**

- `Id`: Unique identifier for the star.
- `Name`: Name of the star. Defaults to `"Unknown"`.
- `Distance`: Average distance from Earth to the star in astronomical units (AU).
- `X`: X-coordinate of the star's position in 3D space.
- `Y`: Y-coordinate of the star's position in 3D space.
- `Z`: Z-coordinate of the star's position in 3D space.
- `Magnitude`: Apparent magnitude of the star as seen from Earth.
- `Spect`: Spectral type of the star, such as O, B, A, F, G, K or M. Defaults to `"Unknown"`.

**Implementation and Explanation**

The AI generated a `Star` model class containing the eight requested public properties. The class uses appropriate C# data types: `int` for the identifier, `string` for the star name and spectral type, and `double` for numerical astronomical data and 3D coordinates.

XML documentation comments were included for the class and every property. The string properties were assigned the default value `"Unknown"` to avoid nullable reference warnings.

The generated class provides a common data structure for storing information about individual stars. It is used by the application when loading and managing star catalogue records.

**Developer Review and Testing**

The generated code was reviewed and used as the basis for the `Star.cs` model class. The implementation was subsequently organised under the `StellarExplorer1.Models` namespace.

The class was kept separate from other application components, following the single-responsibility approach requested in the prompt.

**Outcome:** The `Star.cs` model class was implemented for Feature 1 and used as the foundation for loading and displaying star catalogue data.

**Reflection**

Using the AI assistant helped generate the initial model structure and XML documentation quickly. I reviewed the generated code and integrated it into the project's existing namespace and structure.

1.2 Star collection and CSV loading

### 1.2 StarCollection Class Design

| Item | Details |
|---|---|
| **Feature** | Feature 1 – Star Chart |
| **Task** | Design the responsibilities and methods of the `StarCollection` class |
| **AI system** | Llama 3.2 3B Instruct |
| **AI integration** | AI Studio extension in Visual Studio |
| **Related class** | `Star.cs` |
| **Data format** | CSV (Comma Separated Values) |
| **Purpose** | Plan how star catalogue records would be loaded, organised and accessed by the application. |

**Original AI Prompt**

```text
I am developing StellarExplorer1, a WPF desktop application using C# and .NET 10.

I have already created:
- Models/Star.cs
- Models/StarCollection.cs

The Star class contains:
Id, Name, Distance, X, Y, Z, Magnitude and Spect.

Help me design the StarCollection class for Feature 1 – Star Chart.

The assignment requires:

1. Loading at least 2,000 real star records from a local data file.
2. Reading and managing Star objects.
3. Supporting catalogue designations for stars without proper names.
4. Making the star collection accessible to other parts of the application.

For now:
- Explain the responsibilities and proposed methods of StarCollection.
- Recommend a suitable local data format (CSV is acceptable).
- Explain how missing star names should be handled.
- Explain how the class should interact with Star.cs.
- Do not generate code.
- Do not modify any files.

Keep the design suitable for a beginner-level C# WPF project.
```

**Complete AI Response**

The `StarCollection` class will be responsible for loading, managing, and providing access to a collection of `Star` objects. Its primary responsibilities include:

1. Loading star data from a local CSV file.
2. Reading and parsing the CSV file into a list of `Star` objects.
3. Managing the list of loaded stars (e.g., adding, removing, searching).
4. Providing a catalog-style interface for retrieving stars by designation.

**Proposed Methods**

- `LoadStarsFromCsv(string filePath)`: Loads star data from a specified CSV file and returns a list of `Star` objects.
- `AddStar(Star star)`: Adds a new `Star` object to the collection.
- `RemoveStar(int id)`: Removes a `Star` object by its ID.
- `GetStarById(int id)`: Retrieves a `Star` object by its ID.
- `GetStarsByDesignation(string designation)`: Returns a list of `Star` objects matching the specified catalog designation (e.g., "Sirius", "Alpha Centauri").

**Recommended Local Data Format**

A suitable local data format for this project is CSV (Comma Separated Values). CSV files are widely supported and easy to work with, making them an excellent choice for storing star data.

**Handling Missing Star Names**

To handle stars without proper names, you can use catalog designations as a fallback. For example:

- If a star's name is missing, use its designation (e.g., "Alpha Centauri") as the display name.
- You can also consider using placeholder names or generic labels for unidentified stars.

**Interaction with `Star.cs`**

The `StarCollection` class should interact with the `Star` class as follows:

- The `Star` class will contain properties that match the CSV file's column headers (e.g., `Id`, `Name`, `Distance`, etc.).
- The `StarCollection` class will load a list of `Star` objects from the CSV file and manage them accordingly.
- When retrieving stars, the `StarCollection` class will use the `Star` class to access the star's data.

By following this design, you'll be able to create an efficient and accessible `StarCollection` class that complements your `Star` model and supports the catalog-style interface required for Feature 1 – Star Chart.

**Developer Review and Implementation Decisions**

The proposed design provided an initial plan for separating star data management from the WPF user interface.

During implementation, the following decisions were made:

1. The CSV file `bigstarchart.csv` was selected as the local data source.
2. The existing `Star` model was reused to represent each record.
3. The collection was stored in a `List<Star>`.
4. Catalogue designations were used when proper star names were unavailable.
5. The implemented class provided `GetLoadedStars()` to make the loaded collection accessible to other parts of the application.

The initial design proposed additional methods for adding, removing and searching stars. These were design suggestions and were not all implemented in the final class.

**Outcome**

The design established the responsibilities of `StarCollection` before its implementation. It helped guide the development of the CSV-loading functionality and the integration between `StarCollection.cs` and `Star.cs`.

**Reflection**

The AI assistant helped me plan the structure of the data-management class before writing code. This made it easier to understand the responsibilities of each class and keep the project organised. I then adapted the proposed design to the actual requirements of the application.

## 1.3 StarCollection Implementation (`StarCollection.cs`)

| **Item** | **Details** |
|---|---|
| **Feature** | Feature 1 – Star Chart |
| **Task** | Implement CSV loading and create a collection of `Star` objects |
| **AI system** | Llama 3.2 3B Instruct |
| **AI integration** | AI Studio extension in Visual Studio |
| **Data source** | `bigstarchart.csv` |
| **Data records** | 2,000 star records |
| **Purpose** | Load the star catalogue, parse its data and provide access to the loaded stars. |

**Original AI Prompt**

```text
I am developing StellarExplorer1, a WPF desktop application using C# and .NET 10.

I have a Star class in the StellarExplorer1.Models namespace with the following properties:

Id, Name, Distance, X, Y, Z, Magnitude and Spect.

I want to implement the StarCollection class to load star data from my local CSV file, bigstarchart.csv.

The CSV file contains 2,000 star records and 37 columns.

Help me implement the StarCollection class.

The implementation should:
1. Read the CSV file.
2. Skip the header row.
3. Parse each valid record into a Star object.
4. Use the correct CSV column indexes for the star properties.
5. Use a proper star name when available.
6. If a proper name is unavailable, use available catalogue designations as fallback names.
7. Handle invalid or missing numerical values safely.
8. Use invariant culture when parsing numerical values.
9. Avoid creating another Star class.
10. Make the loaded stars accessible to other parts of the application.

Return the complete C# code and explain the implementation.
```

**AI Response – Implementation Approach**

The AI assistant suggested creating a `StarCollection` class that stores the loaded stars in a `List<Star>`. It proposed reading the CSV file, skipping the header, parsing the individual columns and creating a `Star` object for each valid record.

It also suggested using catalogue identifiers when a proper star name was unavailable and using `double.TryParse` to avoid errors when parsing numerical values.

**Generated Code Review and Debugging**

The first generated implementation required several corrections before it could be used successfully.

The following issues were identified during the review:

- The required `System.IO` namespace was missing.
- The CSV loop condition could omit the final data record.
- The proper-name column index was incorrect.
- Some catalogue fallback names were not handled correctly.
- The spectral type fallback logic was incorrect.
- Some generated code contained syntax and variable-scope errors.
- The implementation needed to check that a CSV row contained enough columns before accessing its values.
- Invalid star IDs needed to be skipped rather than assigned an arbitrary value.

I submitted follow-up prompts asking the AI assistant to correct these issues. The revised code was checked again before being integrated into the project.

**Final Implemented Code – `StarCollection.cs`**

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

namespace StellarExplorer1.Models
{
    /// <summary>
    /// Represents a collection of stars loaded from a CSV file.
    /// </summary>
    public class StarCollection
    {
        private List<Star> _stars = new List<Star>();

        public StarCollection(string csvFilePath)
        {
            LoadStarsFromCsv(csvFilePath);
        }

        public List<Star> GetLoadedStars()
        {
            return _stars;
        }

        private void LoadStarsFromCsv(string csvFilePath)
        {
            string[] lines = File.ReadAllLines(csvFilePath);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');

                if (values.Length < 37)
                    continue;

                if (!int.TryParse(values[0], out int id))
                    continue;

                Star star = new Star
                {
                    Id = id,
                    Name = GetProperNameOrDesignation(values, id),

                    Distance = double.TryParse(
                        values[9],
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double distance) ? distance : 0.0,

                    Magnitude = double.TryParse(
                        values[13],
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double magnitude) ? magnitude : 0.0,

                    Spect = string.IsNullOrWhiteSpace(values[15])
                        ? "Unknown"
                        : values[15].Trim(),

                    X = double.TryParse(
                        values[17],
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double x) ? x : 0.0,

                    Y = double.TryParse(
                        values[18],
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double y) ? y : 0.0,

                    Z = double.TryParse(
                        values[19],
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double z) ? z : 0.0
                };

                _stars.Add(star);
            }
        }

        private string GetProperNameOrDesignation(
            string[] values,
            int id)
        {
            if (!string.IsNullOrWhiteSpace(values[6]))
                return values[6].Trim();

            if (!string.IsNullOrWhiteSpace(values[1]))
                return $"HIP-{values[1].Trim()}";

            if (!string.IsNullOrWhiteSpace(values[2]))
                return $"HD-{values[2].Trim()}";

            if (!string.IsNullOrWhiteSpace(values[3]))
                return $"HR-{values[3].Trim()}";

            if (!string.IsNullOrWhiteSpace(values[4]))
                return $"Gl-{values[4].Trim()}";

            if (!string.IsNullOrWhiteSpace(values[29]))
                return $"Bayer-{values[29].Trim()}";

            if (!string.IsNullOrWhiteSpace(values[30]))
                return $"Flamsteed-{values[30].Trim()}";

            return $"STAR-{id}";
        }
    }
}
```

**Implementation Explanation**

The final implementation performs the following operations:

1. Reads all lines from `bigstarchart.csv` using `File.ReadAllLines()`.
2. Starts at index `1` to skip the CSV header.
3. Splits each row into individual values.
4. Checks that each row contains at least 37 columns.
5. Uses `int.TryParse()` to validate the star ID and skips records with invalid IDs.
6. Uses `double.TryParse()` with `CultureInfo.InvariantCulture` to parse numerical values.
7. Creates a `Star` object for each valid record.
8. Adds each object to the `_stars` collection.
9. Provides `GetLoadedStars()` so other application components can access the loaded stars.

The `GetProperNameOrDesignation()` method checks for a proper name first. If one is unavailable, it checks the available catalogue identifiers in the following order:

- HIP
- HD
- HR
- Gl
- Bayer
- Flamsteed
- Generated `STAR-` identifier as the final fallback.

**Developer Review and Testing**

The final code was integrated into the existing `StellarExplorer1.Models` namespace and used the previously created `Star` class.

The application was built successfully, and the CSV loading functionality was tested.

<ins>Test result:</ins> The application successfully loaded **2,000 stars** from `bigstarchart.csv`.

**Outcome**

The `StarCollection` class successfully loads and manages the star records required by Feature 1. It also provides fallback names for stars without proper names, allowing the application to identify and display catalogue entries.

**Reflection**

The AI assistant helped generate the initial CSV-loading implementation. However, the first versions contained several errors involving column indexes, missing namespaces, loop conditions and fallback logic. I reviewed the generated code, identified the problems and used follow-up prompts to improve it. This process helped me understand CSV parsing, data validation, object creation and the importance of testing AI-generated code before using it in a project.

---

## 1.4 Feature 2 – Initial 3D Viewport Setup Using HelixToolkit

| **Item** | **Details** |
|---|---|
| **Feature** | Feature 2 – Visualising the Star Chart |
| **Task** | Create an interactive 3D viewport |
| **AI system** | Llama 3.2 3B Instruct |
| **AI integration** | AI Studio extension in Visual Studio |
| **Framework** | WPF with .NET 10 |
| **Library** | HelixToolkit.Wpf 3.1.2 |
| **File** | `MainWindow.xaml` |
| **Purpose** | Set up the 3D viewing area for displaying and exploring stars. |

**Original AI Prompt**

```text
I am developing a WPF desktop application named StellarExplorer1 using C# and .NET 10.

I have installed the NuGet package HelixToolkit.Wpf version 3.1.2.

I am now implementing Feature 2 – Visualising the Star Chart.

My MainWindow.xaml file currently contains an empty WPF window.

Help me create the initial 3D viewport using HelixToolkit.

Requirements:
1. Use the correct HelixToolkit WPF XML namespace.
2. Add a HelixViewport3D inside the main Grid.
3. Allow the standard mouse controls for rotating, zooming and panning the 3D view.
4. Include a coordinate system visualisation.
5. Include suitable lighting.
6. Do not add any stars yet.
7. Do not write any C# code.
8. Return the complete XAML file.
9. Briefly explain the components.

Make sure the XAML is suitable for HelixToolkit.Wpf 3.1.2.
```

**Complete AI Response – Initial Generated XAML**

```xml
<Window x:Class="StellarExplorer1.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
        xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
        xmlns:local="clr-namespace:StellarExplorer1"
        xmlns:hv="clr-namespace:HelixToolkit.Wpf;assembly=HelixToolkit.Wpf"
        mc:Ignorable="d"
        Title="MainWindow" Height="450" Width="800">

    <Grid>
        <hv:HelixViewport3D x:Name="vp3D"
                            MouseUp="vp3D_MouseUp"
                            MouseDown="vp3D_MouseDown"
                            MouseWheel="vp3D_MouseWheel">

            <!-- Coordinate system visualization -->
            <hv:CoordinateSystem />

            <!-- Directional light -->
            <hv:DirectionalLight Color="#FF000000"
                                 Position="0,0,0.1" />

        </hv:HelixViewport3D>
    </Grid>
</Window>
```

**AI Response – Explanation**

The AI assistant explained that:

- The `hv` XML namespace provides access to HelixToolkit WPF controls.
- `HelixViewport3D` provides the interactive 3D viewing area.
- The coordinate system provides a visual reference for the 3D axes.
- Lighting is included to illuminate 3D objects.
- The viewport supports mouse-based camera interaction.

**Developer Review and Implementation Decisions**

The generated XAML was reviewed before being used. Some elements needed reconsideration:

- The generated mouse event handlers would require corresponding C# methods, even though the prompt requested XAML only.
- The generated directional light used a black colour, which would not provide useful illumination.
- The coordinate-system element and other HelixToolkit elements needed to be checked against the installed library version.

I subsequently used a simpler viewport setup with `DefaultLights`, which provides standard lighting for the 3D scene.

**Final Implemented XAML**

The following is the XAML used in the application:

```xml
<Window x:Class="StellarExplorer1.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
        xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
        xmlns:hv="clr-namespace:HelixToolkit.Wpf;assembly=HelixToolkit.Wpf"
        mc:Ignorable="d"
        Title="Stellar Explorer - 3D Star Chart"
        Height="600"
        Width="1000"
        Background="Black">

    <Grid Background="Black">

        <hv:HelixViewport3D x:Name="viewport"
                            Background="Black">

            <hv:DefaultLights />

        </hv:HelixViewport3D>

        <CheckBox x:Name="ShowAllStarsCheckBox"
                  Content="Show all stars"
                  IsChecked="True"
                  Foreground="White"
                  FontSize="14"
                  Margin="15"
                  HorizontalAlignment="Left"
                  VerticalAlignment="Top" />

    </Grid>
</Window>
```

**Implementation Explanation**

The final XAML creates a black 3D viewport using `HelixViewport3D`. The `DefaultLights` element provides lighting for objects displayed in the scene.

The window dimensions were increased to provide more room for the star chart. A `CheckBox` named `ShowAllStarsCheckBox` was also added. This control is used by the C# code to allow the user to show or filter catalogue entries without proper star names.

The viewport provides the foundation for displaying the star collection as 3D points and adding camera navigation functionality.

**Developer Review and Testing**

The XAML was integrated into `MainWindow.xaml` and tested in Visual Studio.

The application built successfully and opened with the 3D viewport displayed. The initial viewport was subsequently extended with C# code to render stars, display their names and support navigation.

**Outcome**

The initial HelixToolkit viewport was successfully integrated into StellarExplorer1. It provided the 3D environment needed for the remaining Feature 2 implementation.

**Reflection**

The AI assistant helped me understand how to integrate HelixToolkit into a WPF application using XAML. However, I did not use every part of the generated code unchanged. I reviewed the lighting and event-handler configuration and adapted the viewport to suit the project. This demonstrated the importance of checking AI-generated XAML against the actual library and application requirements.

## 1.5 Refining the HelixToolkit 3D Viewport

| **Item** | **Details** |
|---|---|
| **Feature** | Feature 2 – Visualising the Star Chart |
| **Task** | Refine the initial 3D viewport and add a coordinate system |
| **AI system** | Llama 3.2 3B Instruct |
| **AI integration** | AI Studio extension in Visual Studio |
| **Library** | HelixToolkit.Wpf 3.1.2 |
| **File** | `MainWindow.xaml` |
| **Purpose** | Configure the viewport with lighting, a coordinate system and standard camera controls. |

**Original AI Prompt**

```text
I am developing a WPF desktop application called StellarExplorer1 using C# and .NET 10.

The NuGet package HelixToolkit.Wpf version 3.1.2 is already installed.

My current MainWindow.xaml is:

<Window x:Class="StellarExplorer1.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
        xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
        xmlns:local="clr-namespace:StellarExplorer1"
        mc:Ignorable="d"
        Title="MainWindow" Height="450" Width="800">
    <Grid>
    </Grid>
</Window>

TASK:

Return the complete revised MainWindow.xaml that creates a basic 3D viewport using HelixToolkit.Wpf 3.1.2.

Requirements:
1. Declare the correct HelixToolkit XML namespace.
2. Add a HelixViewport3D inside the existing Grid.
3. Add DefaultLights.
4. Add CoordinateSystemVisual3D.
5. Allow standard HelixToolkit mouse rotation, zooming and panning.
6. Do not add mouse event handlers or require any changes to MainWindow.xaml.cs.
7. Do not add stars or CSV loading yet.
8. Keep the code compatible with HelixToolkit.Wpf 3.1.2.

Explain the changes briefly.
```

**Complete AI Response – Generated XAML**

```xml
<Window x:Class="StellarExplorer1.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
        xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
        xmlns:hv="clr-namespace:HelixToolkit.Wpf;assembly=HelixToolkit.Wpf"
        mc:Ignorable="d"
        Title="MainWindow" Height="450" Width="800">
    <Grid>
        <hv:HelixViewport3D x:Name="viewport" DefaultLights="True" CoordinateSystemVisual3D="{Binding}" MouseMoveEnabled="True" />
    </Grid>
</Window>
```

**AI Response – Explanation**

The AI assistant explained that:

1. The `hv` XML namespace provides access to HelixToolkit controls.
2. `HelixViewport3D` creates the main 3D viewing area.
3. The `DefaultLights` property enables default lighting.
4. `CoordinateSystemVisual3D` provides a visual coordinate system.
5. Mouse interaction is intended to support rotation, zooming and panning.

**Developer Review and Corrections**

The generated XAML required further review. Although the response described the required components, it did not correctly demonstrate how to add `DefaultLights` and `CoordinateSystemVisual3D` as visual elements inside the viewport.

The response also used `CoordinateSystemVisual3D="{Binding}"`, which was not the correct way to add the coordinate-system visual.

The intended structure was to place the lighting and coordinate-system elements inside `HelixViewport3D` as child elements. The viewport's standard mouse interaction did not require manually adding mouse event handlers.

**Final Implementation Decision**

The application was subsequently configured with `HelixViewport3D` and `DefaultLights`. The final viewport was kept simple so that the star-rendering functionality could be implemented separately.

**Outcome**

The AI-generated XAML provided a starting point for understanding the HelixToolkit viewport. Its incorrect property usage was identified during review, and the viewport was adapted before further development.

**Reflection**

This task demonstrated that AI-generated XAML should not be accepted without checking the actual structure and supported properties of the installed library. I learned to distinguish between properties and visual elements that need to be placed inside a viewport.

---

## 1.6 First Version of 3D Star Rendering

| **Item** | **Details** |
|---|---|
| **Feature** | Feature 2 – Visualising the Star Chart |
| **Task** | Load the star catalogue and render stars as 3D points |
| **AI system** | Llama 3.2 3B Instruct |
| **AI integration** | AI Studio extension in Visual Studio |
| **Library** | HelixToolkit.Wpf 3.1.2 |
| **Files** | `MainWindow.xaml.cs`, `Star.cs`, `StarCollection.cs` |
| **Purpose** | Display the loaded star catalogue in the 3D viewport. |

**Original AI Prompt**

```text
I am developing a WPF application called StellarExplorer1 using C# and .NET 10.

I have installed HelixToolkit.Wpf version 3.1.2.

My project already contains:
- Models/Star.cs
- Models/StarCollection.cs
- MainWindow.xaml
- MainWindow.xaml.cs
- bigstarchart.csv

The CSV file has its Build Action set to Content and Copy to Output Directory set to Copy if newer.

My current MainWindow.xaml contains:

<Window x:Class="StellarExplorer1.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
        xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
        xmlns:hv="clr-namespace:HelixToolkit.Wpf;assembly=HelixToolkit.Wpf"
        mc:Ignorable="d"
        Title="Stellar Explorer - 3D Star Chart"
        Height="600"
        Width="1000">

    <Grid>
        <hv:HelixViewport3D x:Name="viewport">
            <hv:DefaultLights />
            <hv:CoordinateSystemVisual3D />
        </hv:HelixViewport3D>
    </Grid>
</Window>

The Star class is in namespace StellarExplorer1.Models and has these properties:

- Id
- Name
- Distance
- X
- Y
- Z
- Magnitude
- Spect

The StarCollection class is also in namespace StellarExplorer1.Models. It has a constructor accepting a CSV file path and a method called GetLoadedStars() that returns List<Star>.

TASK:

Implement the first version of 3D star rendering by revising MainWindow.xaml.cs.

Requirements:

1. Load the CSV using StarCollection.
2. Find the CSV file in the application's output directory using AppDomain.CurrentDomain.BaseDirectory.
3. Use HelixToolkit's PointsVisual3D to represent the stars.
4. Convert each star's X, Y and Z coordinates into a System.Windows.Media.Media3D.Point3D.
5. Display all successfully loaded stars in the existing HelixViewport3D named viewport.
6. Use a single visible colour for all stars for now.
7. Set an appropriate point size so the stars can be seen.
8. Update the window title to display the number of loaded stars.
9. Handle a missing CSV file gracefully with a clear error message.
10. Keep the implementation compatible with WPF and HelixToolkit.Wpf 3.1.2.

Do not modify Star.cs, StarCollection.cs or MainWindow.xaml.

Return the complete revised MainWindow.xaml.cs file and briefly explain the implementation.
```

**Complete AI Response – Generated Code**

```csharp
using System;
using System.IO;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;

namespace StellarExplorer1
{
    public partial class MainWindow : Window
    {
        private StarCollection _starCollection = null;

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bigstarchart.csv");
                var starsLoaded = new List<Star>();

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"The CSV file '{filePath}' does not exist.");
                }

                _starCollection = new StarCollection(filePath);
                starsLoaded = _starCollection.GetLoadedStars();

                PointSize = 1.0;
                Title = $"Stellar Explorer - {starsLoaded.Count} Stars";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading the CSV file: {ex.Message}");
                Environment.Exit(1);
            }

            var pointsVisual3D = new PointsVisual3D
            {
                Colors = Brushes.White,
                PointSize = 0.2f
            };

            foreach (var star in starsLoaded)
            {
                Media3D.Point3D point = new Media3D.Point3D(star.X, star.Y, star.Z);
                pointsVisual3D.Points.Add(point);
            }

            viewport.Content = pointsVisual3D;
        }
    }
}
```

**AI Response – Explanation**

The AI assistant explained that the implementation:

- Uses `AppDomain.CurrentDomain.BaseDirectory` to locate the CSV file in the output directory.
- Uses `StarCollection` to load the star records.
- Uses `PointsVisual3D` to represent stars in the viewport.
- Converts each star's coordinates into a `Point3D`.
- Uses white as the initial colour for the stars.
- Updates the window title with the number of loaded stars.
- Displays an error message if the CSV file cannot be found.

**Developer Review and Identified Problems**

The generated code contained several problems and could not be used unchanged.

The following issues were identified:

1. The `System.Windows` namespace was missing, which is needed for `Window` and `MessageBox`.
2. The `System.Collections.Generic` namespace was missing for `List<Star>`.
3. The `StellarExplorer1.Models` namespace was missing for `Star` and `StarCollection`.
4. The variable `starsLoaded` was declared inside the `try` block but used outside it.
5. `PointSize` was assigned directly, rather than being set on the `PointsVisual3D` object.
6. `Brushes` was used without importing `System.Windows.Media`.
7. The code used `Media3D.Point3D` even though the relevant namespace had already been imported.
8. The code assigned `viewport.Content`, which needed to be checked against the actual viewport structure and existing XAML.

These issues showed that the AI response was not a complete, directly compilable implementation.

**Developer Review and Implementation Decisions**

The generated code was used as a starting point for understanding how to render the stars with HelixToolkit.

The implementation was subsequently developed and tested in the existing project. The CSV-loading functionality was retained, and the star coordinates were converted into 3D points for display.

The existing viewport and camera interaction were kept separate from the star-loading logic.

**Testing**

The application was built and tested in Visual Studio. The star catalogue was successfully loaded, and the stars were displayed in the 3D chart.

**Outcome**

The first version of 3D star rendering established the connection between the `StarCollection` data and the HelixToolkit viewport.

**Reflection**

The AI assistant helped identify the relevant HelixToolkit visual class and the general process for converting catalogue coordinates into 3D points. However, the generated code contained namespace, variable-scope and property-usage errors. Reviewing and correcting these errors helped me understand how WPF code-behind interacts with XAML and how 3D visual objects are added to the viewport.

---

## 1.7 Implementing Spectral-Class Colours

| **Item** | **Details** |
|---|---|
| **Feature** | Feature 2 – Visualising the Star Chart |
| **Task** | Apply different colours to stars according to their spectral classes |
| **AI system** | Llama 3.2 3B Instruct |
| **AI integration** | AI Studio extension in Visual Studio |
| **Library** | HelixToolkit.Wpf 3.1.2 |
| **File** | `MainWindow.xaml.cs` |
| **Purpose** | Make the different stellar spectral classes visually distinguishable. |

**Original AI Prompt**

```text
I have a working WPF 3D star chart using HelixToolkit.Wpf 3.1.2 and .NET 10.

My application successfully loads 2,000 stars from bigstarchart.csv and displays them using PointsVisual3D.

I want to implement spectral-class colouring.

Requirements:
1. O-type stars: Blue.
2. B-type stars: Blue-white.
3. A-type stars: White.
4. F-type stars: Yellow-white.
5. G-type stars: Yellow.
6. K-type stars: Orange.
7. M-type stars: Red.
8. Unknown or missing spectral classes: Grey.

Please examine my existing MainWindow.xaml.cs implementation and suggest the simplest beginner-friendly way to implement this using HelixToolkit.Wpf.

Important:
- Preserve the existing CSV loading functionality.
- Preserve the existing 3D camera controls.
- Do not change Star.cs or StarCollection.cs.
- Avoid unnecessary classes or complicated architecture.
- Explain the proposed changes before providing the complete revised MainWindow.xaml.cs.

I will review the code before using it.
```

**Complete AI Response – Proposed Changes**

To implement spectral-class coloring, we'll introduce a new `StarColor` enum and modify the existing `StarCollection` class to return a custom `Star` object with an added color property.

1. **Enum for Star Colors:** We will define an enum `StarColors` in `MainWindow.xaml.cs` to represent the different spectral classes.
2. **Custom Star Object:** The existing `Star` class will remain unchanged, but we'll create a new custom version of it (`CustomStar`) that includes the color property.

**Generated Code**

```csharp
using System;
using System.IO;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;

namespace StellarExplorer1
{
    public partial class MainWindow : Window
    {
        private StarCollection _starCollection = null;

        // Enum for Star Colors
        public enum StarColors { O, B, A, F, G, K, M, Unknown };

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bigstarchart.csv");
                var starsLoaded = new List<CustomStar>();

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"The CSV file '{filePath}' does not exist.");
                }

                _starCollection = new StarCollection(filePath);
                starsLoaded = _starCollection.GetLoadedStars();

                PointSize = 1.0;
                Title = $"Stellar Explorer - {starsLoaded.Count} Stars";

                // Map spectral class to color
                foreach (var star in starsLoaded)
                {
                    switch ((StarColors)Enum.Parse(typeof(StarColors), star.Spectral))
                    {
                        case StarColors.O:
                            star.Color = Brushes.Blue;
                            break;
                        case StarColors.B:
                            star.Color = Brushes.BlueWhite;
                            break;
                        case StarColors.A:
                            star.Color = Brushes.White;
                            break;
                        case StarColors.F:
                            star.Color = Brushes.YellowWhite;
                            break;
                        case StarColors.G:
                            star.Color = Brushes.Yellow;
                            break;
                        case StarColors.K:
                            star.Color = Brushes.Orange;
                            break;
                        case StarColors.M:
                            star.Color = Brushes.Red;
                            break;
                        default:
                            star.Color = Brushes.Gray;
                            break;
                    }
                }

                var pointsVisual3D = new PointsVisual3D
                {
                    Colors = Brushes.White,
                    PointSize = 0.2f
                };

                foreach (var star in starsLoaded)
                {
                    Media3D.Point3D point = new Media3D.Point3D(star.X, star.Y, star.Z);
                    pointsVisual3D.Points.Add(new Point3DCollection(new[] { point }));
                }

                // Add custom colors to visual
                pointsVisual3D.Colors.Add(starCollection.GetColors());

                viewport.Content = pointsVisual3D;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading the CSV file: {ex.Message}");
                Environment.Exit(1);
            }
        }

        // Custom Star class with added color property
        public class CustomStar
        {
            public double Id { get; set; }
            public string Name { get; set; }
            public double Distance { get; set; }
            public double X { get; set; }
            public double Y { get; set; }
            public double Z { get; set; }
            public string Spect { get; set; } // spectral class
            public Brush Color { get; set; }
        }

        private Brush[] GetColors()
        {
            var colors = new Brush[StarCollection.Instance.StarCount];

            for (int i = 0; i < StarCollection.Instance.StarCount; i++)
            {
                if (StarCollection.Instance.GetSpectralClass(i) == StarColors.O)
                    colors[i] = Brushes.Blue;
                else if (StarCollection.Instance.GetSpectralClass(i) == StarColors.B)
                    colors[i] = Brushes.BlueWhite;
                else if (StarCollection.Instance.GetSpectralClass(i) == StarColors.A)
                    colors[i] = Brushes.White;
                else if (StarCollection.Instance.GetSpectralClass(i) == StarColors.F)
                    colors[i] = Brushes.YellowWhite;
                else if (StarCollection.Instance.GetSpectralClass(i) == StarColors.G)
                    colors[i] = Brushes.Yellow;
                else if (StarCollection.Instance.GetSpectralClass(i) == StarColors.K)
                    colors[i] = Brushes.Orange;
                else if (StarCollection.Instance.GetSpectralClass(i) == StarColors.M)
                    colors[i] = Brushes.Red;
                else
                    colors[i] = Brushes.Gray;
            }

            return colors;
        }
    }
}
```

**AI Response – Explanation**

The AI assistant proposed introducing an enum for the spectral classes and a custom star class containing an additional colour property. It then suggested assigning colours based on each star's spectral class using a `switch` statement.

The proposed colour mapping was:

| **Spectral class** | **Suggested colour** |
|---|---|
| O | Blue |
| B | Blue-white |
| A | White |
| F | Yellow-white |
| G | Yellow |
| K | Orange |
| M | Red |
| Unknown | Grey |

**Developer Review and Identified Problems**

The generated response did not correctly follow the requirements of the prompt.

The following issues were identified:

1. It introduced a `CustomStar` class even though the existing `Star` class already contained all required properties.
2. It attempted to assign `List<Star>` to `List<CustomStar>`, which is not a valid assignment.
3. It referred to `star.Spectral`, although the existing property is named `Spect`.
4. It used `Brushes.BlueWhite` and `Brushes.YellowWhite`, which are not standard predefined WPF brushes.
5. It used an undefined `starCollection` variable.
6. It referred to `StarCollection.Instance`, `StarCount` and `GetSpectralClass()`, which were not part of the existing `StarCollection` implementation.
7. It attempted to use `PointsVisual3D.Colors` as though it were a brush collection. This was not the correct approach for the intended implementation.
8. It did not correctly preserve the existing collection and rendering structure.

**Developer Review and Implementation Decisions**

The proposed custom class and additional enum were unnecessary for this application.

The existing `Star.Spect` property already contains the spectral classification. Therefore, the simpler approach was to determine a colour from that property when rendering the stars.

The implementation was subsequently organised around the existing star collection and HelixToolkit point visuals. The spectral classes were assigned the required colours without modifying `Star.cs` or `StarCollection.cs`.

**Testing**

The application was built and tested after the spectral-colour implementation. The stars were displayed using different colours according to their spectral classes, with grey used for unknown classifications.

**Outcome**

Spectral-class colouring was added to the 3D star chart. This made the different types of stars easier to distinguish visually.

**Reflection**

The AI assistant initially proposed an unnecessarily complicated solution that introduced additional classes and referenced properties and methods that did not exist in the project. Reviewing the code helped me recognise that the existing `Spect` property was sufficient. I chose a simpler implementation that preserved the existing data model and avoided unnecessary changes to other files.

---

## 1.8 Planning the Display of Star Names

| **Item** | **Details** |
|---|---|
| **Feature** | Feature 2 – Visualising the Star Chart |
| **Task** | Plan how to display star names next to their 3D positions |
| **AI system** | Llama 3.2 3B Instruct |
| **AI integration** | AI Studio extension in Visual Studio |
| **Library** | HelixToolkit.Wpf 3.1.2 |
| **File to be revised** | `MainWindow.xaml.cs` |
| **Purpose** | Display star names while avoiding excessive labels in the 3D chart. |

**Original AI Prompt**

```text
My WPF application StellarExplorer1 currently:
- Loads 2,000 stars from bigstarchart.csv.
- Displays stars in a HelixToolkit.Wpf 3D viewport.
- Uses different colours for O, B, A, F, G, K and M spectral classes.
- Supports mouse rotation and zoom.

I want to implement the next Feature 2 requirement: displaying star names in the 3D star chart.

Requirements:
1. Display star names next to their corresponding 3D star positions.
2. Use the existing Star.Name property.
3. Avoid making the chart overcrowded with 2,000 labels.
4. Preserve spectral-class colouring.
5. Preserve existing mouse rotation and zoom functionality.
6. Use HelixToolkit.Wpf 3.1.2 and .NET 10.
7. Do not modify Star.cs or StarCollection.cs unless absolutely necessary.

First explain your proposed implementation and which HelixToolkit classes you recommend.

Do not provide revised code yet. I want to review the approach first.
```

**Complete AI Response – Proposed Implementation**

To implement the star names display feature without overcrowding the chart, we'll use a combination of techniques:

1. **Label Overlap Reduction:** We can rotate the labels slightly away from their corresponding stars to reduce overlap. This is achievable using HelixToolkit's built-in `LabelPlacement` property or by manually adjusting label positions.
2. **Scatter Label Placement:** Instead of placing labels directly at star positions, we'll use a scatter placement strategy for labels, allowing them to be positioned around the stars without overlapping.

To achieve these goals while preserving existing spectral-class coloring and mouse rotation/zoom functionality:

- We will utilize HelixToolkit's `Label` class as the base for our custom label control. This class is designed specifically for 3D labeling in HelixToolkit.
- We'll create a custom subclass of `Label`, named `StarLabel`, to enhance its features. This custom label will be used to display star names and will inherit behavior from the original `Label` class.
- To avoid cluttering the chart, we'll implement a technique called "scatter labeling," where labels are placed at a specified distance from their corresponding stars along a plane.

**Recommended HelixToolkit Classes**

The AI assistant recommended:

- `HelixToolkit.Wpf.Label`: Described as a base class for custom 3D labels.
- `HelixToolkit.Wpf.LabelPlacement`: Described as a property for controlling label placement.
- `HelixToolkit.Wpf.Point3D`: Described as the class used to position the labels.

**Developer Review and Evaluation**

The suggested approach required further investigation before implementation.

The response did not provide a clear, verified explanation of how these proposed classes and properties would work with the installed HelixToolkit.Wpf 3.1.2 package.

In particular:

1. The response did not establish that `Label` and `LabelPlacement` were appropriate, available APIs for this implementation.
2. It proposed creating a custom `StarLabel` class, although the requirement was to avoid unnecessary additional classes.
3. It did not explain how the suggested scatter-placement technique would be implemented.
4. It did not provide a practical method for limiting the number of labels displayed.
5. It did not demonstrate how the proposed labels would remain associated with their corresponding 3D star positions.

**Developer Implementation Decision**

Rather than immediately implementing the suggested custom label system, I considered a simpler approach using the existing `Star.Name` property and HelixToolkit's 3D text visual functionality.

The aim was to display proper star names while avoiding unnecessary labels for stars that only had generated catalogue designations.

This approach would allow the chart to retain its spectral-class colours and existing camera controls.

**Outcome**

The AI assistant provided an initial discussion of possible label-placement techniques. However, its recommendations were not sufficiently verified or detailed to use directly. Further implementation and testing were required to achieve the star-name display requirement.

**Reflection**

This task showed that AI-generated technical recommendations should be checked against the actual library API. The assistant suggested classes and properties without demonstrating that they were suitable for the installed package. I therefore evaluated the suggestions instead of implementing them immediately. This helped me focus on a simpler solution that fitted the existing application structure and avoided unnecessary custom classes.

## 1.9 Implementing Labels for Genuine Star Names

| **Item** | **Details** |
|---|---|
| **Feature** | Feature 2 – Visualising the Star Chart |
| **Task** | Display proper star names beside their corresponding 3D positions |
| **AI system** | Llama 3.2 3B Instruct |
| **AI integration** | AI Studio extension in Visual Studio |
| **Library** | HelixToolkit.Wpf 3.1.2 |
| **File** | `MainWindow.xaml.cs` |
| **Purpose** | Display genuine star names without overcrowding the 3D chart with catalogue identifiers. |

**Original AI Prompt**

```text
I want to implement Option A for my StellarExplorer1 WPF application.

Display labels only for stars that have proper names. Do not display generated catalogue names such as HIP-, HD-, HR-, Gl- or STAR- identifiers.

Project details:
- WPF application using .NET 10.
- HelixToolkit.Wpf version 3.1.2.
- Star data loaded from bigstarchart.csv.
- Existing Star class has properties Id, Name, Distance, X, Y, Z, Magnitude and Spect.
- Existing StarCollection class loads 2,000 stars.
- MainWindow.xaml.cs currently displays stars using separate PointsVisual3D collections for spectral-class colours.
- The viewport supports mouse rotation and zoom.

Requirements:
1. Use BillboardTextVisual3D if supported by HelixToolkit.Wpf 3.1.2.
2. Display labels only for stars with genuine proper names.
3. Do not display generated catalogue identifiers.
4. Place each label near its corresponding star using its X, Y and Z coordinates.
5. Preserve all existing spectral-class colours.
6. Preserve existing camera controls.
7. Do not modify Star.cs or StarCollection.cs.
8. Avoid unnecessary custom classes.

First, explain how to identify genuine proper names using the existing Star.Name property and how BillboardTextVisual3D works in this version.

Then provide the complete revised MainWindow.xaml.cs, keeping all existing functionality.

If any proposed HelixToolkit API or property is uncertain, identify that uncertainty rather than inventing it.
```

**Complete AI Response – Explanation**

The AI assistant suggested identifying genuine proper names by checking the existing `Star.Name` property.

The proposed filtering approach was:

1. Check for empty strings.
2. Exclude names beginning with `HIP-`.
3. Exclude names beginning with `HD-`.
4. Exclude names beginning with `HR-`.
5. Exclude names beginning with `Gl-`.
6. Exclude names beginning with `STAR-`.

The AI assistant also suggested using `BillboardTextVisual3D` to display text labels near the corresponding star positions.

It stated that the class appeared to have been maintained in the HelixToolkit WPF library, but acknowledged that compatibility with version 3.1.2 had not been explicitly verified.

**Complete AI Response – Generated Code**

```csharp
using System;
using System.IO;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;

namespace StellarExplorer1
{
    public partial class MainWindow : Window
    {
        private StarCollection _starCollection = null;

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "bigstarchart.csv");

                var starsLoaded = new List<Star>();

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException(
                        $"The CSV file '{filePath}' does not exist.");
                }

                _starCollection = new StarCollection(filePath);
                starsLoaded = _starCollection.GetLoadedStars();

                PointSize = 1.0;
                Title = $"Stellar Explorer - {starsLoaded.Count} Stars";

                var pointsVisual3D = new PointsVisual3D
                {
                    Colors = Brushes.White,
                    PointSize = 0.2f
                };

                foreach (var star in starsLoaded)
                {
                    string name = star.Name;

                    if (string.IsNullOrEmpty(name) ||
                        name.StartsWith("HIP-") ||
                        name.StartsWith("HD-") ||
                        name.StartsWith("HR-") ||
                        name.StartsWith("Gl-") ||
                        name.StartsWith("STAR-"))
                    {
                        continue;
                    }

                    Media3D.Point3D point =
                        new Media3D.Point3D(star.X, star.Y, star.Z);

                    pointsVisual3D.Points.Add(point);

                    var billboardLabel = new BillboardTextVisual3D
                    {
                        Content = name,
                        PointPosition = Enum.GetValues(
                                typeof(BillboardTextAlignment))
                            .Cast<BillboardTextAlignment>()
                            .First(al ->
                                al == BillboardTextAlignment.Center)
                    };

                    pointsVisual3D.Content =
                        new VisualCollection { billboardLabel };

                    switch ((StarColors)Enum.Parse(
                        typeof(StarColors), star.Spect))
                    {
                        case StarColors.O:
                            billboardLabel.Color = Brushes.Blue;
                            break;

                        case StarColors.B:
                            billboardLabel.Color = Brushes.BlueWhite;
                            break;

                        case StarColors.A:
                            billboardLabel.Color = Brushes.White;
                            break;

                        case StarColors.F:
                            billboardLabel.Color = Brushes.YellowWhite;
                            break;

                        case StarColors.G:
                            billboardLabel.Color = Brushes.Yellow;
                            break;

                        case StarColors.K:
                            billboardLabel.Color = Brushes.Orange;
                            break;

                        case StarColors.M:
                            billboardLabel.Color = Brushes.Red;
                            break;
                    }
                }

                viewport.Content = pointsVisual3D;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred while loading the CSV file: {ex.Message}");

                Environment.Exit(1);
            }
        }
    }
}
```

**Developer Review and Identified Problems**

The generated implementation contained several problems and could not be used unchanged.

1. The code attempted to set `PointSize` directly instead of configuring the relevant visual.
2. It used `Brushes.BlueWhite` and `Brushes.YellowWhite`, which are not standard predefined WPF brushes.
3. It used `star.Spect` to parse an enum, which could fail for values containing additional spectral information or unexpected text.
4. It attempted to assign a visual collection to `pointsVisual3D.Content`, which was not the appropriate way to add multiple independent labels to the viewport.
5. It used `BillboardTextAlignment`, `PointPosition` and other members without demonstrating that these were valid properties for the installed package version.
6. It did not correctly preserve the existing spectral-colour rendering structure.
7. The filtering code did not check all possible generated catalogue-name prefixes used by the application.

**Developer Review and Implementation Decisions**

The existing `Star.Name` property was sufficient to identify which stars should receive labels. There was no need to modify `Star.cs` or `StarCollection.cs`.

The final application used a proper-name filtering method to exclude generated catalogue identifiers. Labels were created using `BillboardTextVisual3D` and positioned using the corresponding star coordinates.

The label implementation was kept separate from the spectral-class point visuals so that adding labels would not replace the existing coloured star points.

The application also retained the existing mouse camera controls.

**Testing**

The application was built and tested. Properly named stars were displayed with labels, while generated catalogue names were excluded.

**Outcome**

The 3D star chart was extended to display genuine star names without displaying labels for every catalogue record.

**Reflection**

The AI assistant identified a useful approach for filtering names and suggested a suitable type of 3D text visual. However, its generated code contained incorrect property usage and did not correctly manage multiple labels. I reviewed these problems and implemented the label functionality using the existing star model and the application's existing viewport structure.

---

## 1.10 Planning Keyboard Navigation

| **Item** | **Details** |
|---|---|
| **Feature** | Feature 2 – Visualising the Star Chart |
| **Task** | Plan keyboard navigation for the 3D camera |
| **AI system** | Llama 3.2 3B Instruct |
| **AI integration** | AI Studio extension in Visual Studio |
| **Framework** | WPF with .NET 10 |
| **Library** | HelixToolkit.Wpf 3.1.2 |
| **Purpose** | Allow users to navigate the 3D star chart using the keyboard. |

**Original AI Prompt**

```text
I am developing a WPF 3D star-chart application using C#, .NET 10 and HelixToolkit.Wpf 3.1.2.

My current MainWindow.xaml.cs already:
- Loads 2,000 stars from a CSV file.
- Displays stars using PointsVisual3D.
- Uses spectral-class colours.
- Displays proper-name labels using BillboardTextVisual3D.
- Provides an interactive checkbox to show all stars or only stars with genuine proper names.
- Uses HelixViewport3D named viewport.

I want to add keyboard navigation to the 3D star chart.

Propose a safe implementation for these controls:
- W/S: move the camera forward/backward.
- A/D: move the camera left/right.
- Q/E: move the camera up/down.
- Arrow keys: rotate the view.

Requirements:
1. Preserve all existing functionality.
2. Preserve mouse rotation, panning and zoom.
3. Use the existing HelixToolkit.Wpf 3.1.2 API.
4. Do not introduce unnecessary dependencies.
5. Explain which methods and event handlers need to be added.
6. Do not rewrite unrelated code.
7. Do not assume an API exists without verifying its compatibility with HelixToolkit.Wpf 3.1.2.

Please provide the proposed code and explain how it works. I will review it before implementing it.
```

**Complete AI Response – Initial Proposal**

The AI assistant proposed using keyboard events and HelixToolkit camera-control functionality.

It suggested:

1. Handling `KeyDown` and `KeyUp` events.
2. Using HelixToolkit camera navigation methods.
3. Modifying the viewport camera to support keyboard movement and rotation.

**Generated Code**

The initial generated response included calls such as:

```csharp
viewport.CameraController.MoveForward();
viewport.CameraController.MoveBackward();
viewport.CameraController.MoveLeft();
viewport.CameraController.MoveRight();
viewport.CameraController.MoveUp();
viewport.CameraController.MoveDown();
```

It also proposed using `ViewportCameraController` commands and additional keyboard-navigation events.

**Developer Review and Identified Problems**

The response did not establish that the suggested methods and commands were supported by HelixToolkit.Wpf 3.1.2.

The proposed code also introduced:

- Undefined variables and properties.
- Unverified camera-controller methods.
- Unverified keyboard-navigation event arguments.
- Unnecessary event handlers.
- Keyboard rotation commands that were not properly explained.

The code did not provide a sufficiently reliable implementation for the existing application.

**Developer Decision**

I rejected the proposed implementation because it rewrote parts of the application and relied on unverified HelixToolkit APIs.

I decided to focus on the standard WPF camera properties instead of introducing additional dependencies or relying on undocumented navigation methods.

---

## 1.11 Refining Keyboard Navigation Using Standard WPF Camera Properties

| **Item** | **Details** |
|---|---|
| **Feature** | Feature 2 – Visualising the Star Chart |
| **Task** | Move the existing 3D camera using keyboard input |
| **AI system** | Llama 3.2 3B Instruct |
| **AI integration** | AI Studio extension in Visual Studio |
| **Framework** | WPF with .NET 10 |
| **Library** | HelixToolkit.Wpf 3.1.2 |
| **Purpose** | Implement keyboard movement without changing the existing camera-control system. |

**Follow-up AI Prompt**

```text
I rejected your previous implementation because it rewrote my existing application and introduced unverified HelixToolkit APIs.

Please focus ONLY on keyboard navigation.

My application uses:
- WPF with .NET 10.
- HelixToolkit.Wpf version 3.1.2.
- A HelixViewport3D named viewport.
- The existing viewport camera and mouse controls already work correctly.

I need keyboard navigation using W, A, S, D, Q and E.

Please:
1. Explain how to access the existing PerspectiveCamera through viewport.Camera.
2. Show how to move its Position and LookDirection safely.
3. Provide a small standalone C# method for moving the camera in six directions.
4. Explain how to connect Window KeyDown events to that method.
5. Explain how to preserve the camera's existing orientation.
6. Do not rewrite MainWindow.xaml.cs.
7. Do not invent HelixToolkit APIs. Use standard WPF camera properties where possible.

Do not implement arrow-key rotation yet. Focus only on camera movement.
```

**Complete AI Response – Revised Explanation and Code**

The AI assistant suggested accessing the existing camera through `viewport.Camera`.

It proposed the following camera declaration:

```csharp
private PerspectiveCamera _camera =
    (PerspectiveCamera)viewport.Camera;
```

It then suggested moving the camera using a `Vector3`:

```csharp
public void MoveCamera(double deltaX, double deltaY)
{
    Vector3 movement = new Vector3(deltaX, deltaY, 0);
    _camera.Position += movement;
}
```

For a standalone movement method, it proposed:

```csharp
public static void MoveCameraInDirection(
    Window window,
    PerspectiveCamera camera,
    double directionX,
    double directionY)
{
    Vector3 movement =
        new Vector3(directionX, directionY, 0);

    camera.Position += movement;
}
```

It also suggested connecting keyboard input using a `KeyDown` event:

```csharp
private void window_KeyDown(
    object sender,
    KeyEventArgs e)
{
    switch (e.Key)
    {
        case Key.W:
            MoveCameraInDirection(window, _camera, 0, -1);
            break;

        case Key.S:
            MoveCameraInDirection(window, _camera, 0, 1);
            break;

        case Key.A:
            MoveCameraInDirection(window, _camera, -1, 0);
            break;

        case Key.D:
            MoveCameraInDirection(window, _camera, 1, 0);
            break;

        case Key.Q:
            MoveCameraInDirection(window, _camera, 0, 1);
            break;

        case Key.E:
            MoveCameraInDirection(window, _camera, 0, -1);
            break;
    }
}
```

Finally, the AI assistant proposed restoring camera orientation with:

```csharp
public void RestoreCameraOrientation()
{
    _camera.Rotation = viewport.Rotation;
}
```

**Developer Review and Identified Problems**

Although this response moved away from unverified HelixToolkit navigation methods, it still contained several issues:

1. The camera field was initialised directly from `viewport.Camera`, which may not be ready at field-initialisation time.
2. It used `Vector3` rather than the WPF `Vector3D` type expected by `PerspectiveCamera.Position`.
3. The movement method accepted only two movement values and did not properly support all six directions.
4. The proposed movement was based on fixed world axes rather than the camera's current orientation.
5. It did not update `LookDirection`, although moving `Position` alone can preserve the viewing direction because the look direction is relative to the camera position.
6. The proposed `Rotation` property and `viewport.Rotation` usage were not valid standard `PerspectiveCamera` properties.
7. The example referenced a `window` variable that was not defined in the supplied code.
8. The proposed constructor example used invalid method naming and syntax.

**Developer Review and Implementation Decisions**

The final implementation used the standard WPF `PerspectiveCamera` properties rather than relying on additional HelixToolkit navigation APIs.

The camera was obtained from `viewport.Camera` after the viewport had loaded.

The movement was calculated relative to the camera's current orientation using its `LookDirection` and `UpDirection`. A right-direction vector was calculated from these vectors, allowing the camera to move relative to the direction in which the user was looking.

The keyboard controls were implemented as follows:

| **Key** | **Movement** |
|---|---|
| W | Forward |
| S | Backward |
| A | Left |
| D | Right |
| Q | Up |
| E | Down |

The camera position was adjusted using a movement vector and a movement-speed value. This avoided changing the existing camera orientation when moving through the 3D scene.

The `PreviewKeyDown` event was used to handle keyboard input in the WPF window.

**Final Implementation Overview**

The implemented navigation used:

- `PerspectiveCamera` to access the existing camera.
- `Position` to move the camera through 3D space.
- `LookDirection` to calculate forward and backward movement.
- `UpDirection` to calculate vertical and right-direction movement.
- `Vector3D` for the movement calculations.
- `PreviewKeyDown` to respond to keyboard input.

The camera movement was kept separate from the star-loading and star-rendering code.

**Testing**

The application was built and tested in Visual Studio.

The following keyboard controls were confirmed to work:

- W and S moved the camera forward and backward.
- A and D moved the camera left and right.
- Q and E moved the camera up and down.

The existing mouse rotation, panning and zoom controls continued to work.

**Outcome**

Keyboard navigation was successfully added to the 3D star chart without introducing additional dependencies or changing the existing star model and collection classes.

**Reflection**

The initial AI responses proposed unverified HelixToolkit APIs and contained incorrect WPF camera code. By rejecting those suggestions and narrowing the task to standard WPF camera properties, I was able to develop a simpler implementation. This process helped me understand camera position, direction vectors, camera-relative movement and WPF keyboard event handling.

## 1.12 Feature 3.1 – Initial 3D Camera Animation Towards the Sun

| **Item**           | **Details**                                                                                 |
| ------------------ | ------------------------------------------------------------------------------------------- |
| **Feature**        | Feature 3 – 3D Movement                                                                      |
| **Task**           | Animate the initial 3D camera view towards the Sun (`Sol`)                                   |
| **AI system**      | Llama 3.2 3B Instruct                                                                        |
| **AI integration** | AI Studio extension in Visual Studio                                                         |
| **Framework**      | WPF with .NET 10                                                                             |
| **Library**        | HelixToolkit.Wpf 3.1.2                                                                       |
| **File**           | `MainWindow.xaml.cs`                                                                          |
| **Purpose**        | Smoothly move the initial camera towards the Sun while preserving normal camera interaction. |

### 1.12.1 Initial request to correct the 3D geometry

**Original AI Prompt**

```
The latest implementation of AnimateCameraTowardsSun() is still incorrect. Please correct its 3D geometry and WPF types.

My project uses WPF, .NET 10 and HelixToolkit.Wpf 3.1.2. It already has:
- _camera, a PerspectiveCamera
- _stars, a List<Star>
- Star.X, Star.Y and Star.Z
- using System.Windows.Media.Media3D;
- using System.Windows.Media.Animation;

Requirements:
1. Find the star named Sol in _stars.
2. Use its complete 3D position: new Point3D(sun.X, sun.Y, sun.Z).
3. Calculate the direction from the current camera position towards the Sun using WPF Vector3D.
4. Normalize that direction, checking for a zero-length vector first.
5. Calculate the final camera position exactly 3 coordinate units from the Sun, along the line between the current camera position and the Sun.
6. Calculate the final LookDirection so that the camera points directly towards the Sun.
7. Use Point3DAnimation for PerspectiveCamera.Position.
8. Use Vector3DAnimation for PerspectiveCamera.LookDirection.
9. Set each animation's From and To values explicitly.
10. Start both animations for 10 seconds using _camera.BeginAnimation() and the correct dependency properties.
11. Handle a null camera and a missing Sun safely.

Important:
- Use only WPF Point3D and Vector3D types.
- Do not use Vector3, Vector3.Distance, or Vector3D as a camera position.
- Do not calculate direction using only the X coordinate.
- Do not invent methods or properties.
- Do not modify other application methods.
- Return the complete corrected method and briefly explain the geometry.

Please check that the code is valid C# using standard WPF APIs.
```

**Complete AI Response – Generated Code**

```csharp
private void AnimateCameraTowardsSun()
{
    if (_camera == null)
        return;

    var sun = _stars.FirstOrDefault(s => s.Name == "Sol");
    if (sun == null)
    {
        return;
    }

    Vector3D currentPositionVector = new Vector3D(_camera.Position.X, _camera.Position.Y, _camera.Position.Z);
    Vector3D directionToSun = new Vector3D(sun.X - currentPositionVector.X, sun.Y - currentPositionVector.Y, sun.Z - currentPositionVector.Z);

    if (directionToSun.Length > 0)
        directionToSun.Normalize();

    Vector3D finalPosition = new Point3D(_camera.Position.X + 3 * directionToSun.X, _camera.Position.Y + 3 * directionToSun.Y, _camera.Position.Z + 3 * directionToSun.Z);
    Vector3D finalLookDirectionVector = directionToSun;

    if (sun.X < _camera.Position.X)
        finalLookDirectionVector *= -1;

    _camera.BeginAnimation(PerspectiveCamera.PositionProperty, new Point3DAnimation { From = _camera.Position, To = finalPosition });
    _camera.BeginAnimation(PerspectiveCamera.LookDirectionProperty, new Vector3DAnimation { From = currentPositionVector, To = finalLookDirectionVector });
}
```

**Developer Review and Identified Problems**

The response still mixed points and vectors. `finalPosition` was declared as `Vector3D` even though a camera position must be a `Point3D`, and it attempted to assign a `Point3D` to that vector variable. It also moved three units in the direction from the camera rather than placing the camera three units from the Sun. The `LookDirection` animation began from a position vector rather than the camera's current viewing direction. The X-coordinate comparison was not a valid way to determine the required 3D direction. The response also did not set the requested animation durations.

**Developer Decision**

I narrowed the geometry to the line joining the camera and the Sun. The final position needed to be calculated from the Sun's position by moving three units back along the normalized direction from the camera towards the Sun.

### 1.12.2 Specifying the exact mathematical approach

**Follow-up AI Prompt**

```
Please correct the latest AnimateCameraTowardsSun() method. There are still errors in the final camera position, data types and LookDirection animation.

Use this exact mathematical approach:
1. Create a Point3D sunPosition using the Sun's actual X, Y and Z coordinates.
2. Calculate Vector3D directionToSun = sunPosition - _camera.Position.
3. Check that directionToSun.Length is greater than a small epsilon (for example, 0.000001), then normalize it.
4. Calculate Point3D finalPosition = sunPosition - directionToSun * 3.0.
5. Calculate Vector3D finalLookDirection = sunPosition - finalPosition.

Animation requirements:
- Use Point3DAnimation for PositionProperty.
- Use Vector3DAnimation for LookDirectionProperty.
- Set From to the camera's current Position and current LookDirection, respectively.
- Set To to finalPosition and finalLookDirection, respectively.
- Set Duration to TimeSpan.FromSeconds(10) for both animations.
- Start both using _camera.BeginAnimation() with the correct dependency properties.

Also:
- Handle a null camera and missing Sol.
- Find Sol using FirstOrDefault().
- Use only standard WPF Point3D and Vector3D types.
- Do not use Vector3, Vector3.Distance, or Vector3D for a camera position.
- Do not use X-coordinate comparisons or reverse direction signs.
- Return the complete method and explain any required using directives.
- Do not modify any other application code.

Check that the returned C# code is compilable with .NET 10 WPF.
```

**Complete AI Response – Generated Code**

```csharp
private void AnimateCameraTowardsSun()
{
    if (_camera == null)
        return;

    var sun = _stars.FirstOrDefault(s => s.Name == "Sol");
    if (sun == null || sun.X == 0 || sun.Y == 0 || sun.Z == 0)
    {
        return;
    }

    Point3D sunPosition = new Point3D(sun.X, sun.Y, sun.Z);
    Vector3D directionToSun = sunPosition - _camera.Position;

    if (directionToSun.Length > 0.000001)
        directionToSun.Normalize();

    Point3D finalPosition = sunPosition - directionToSun * 3.0;
    Vector3D finalLookDirection = sunPosition - finalPosition;

    _camera.BeginAnimation(PerspectiveCamera.PositionProperty, new Point3DAnimation
    {
        From = _camera.Position,
        To = finalPosition,
        Duration = TimeSpan.FromSeconds(10)
    });

    _camera.BeginAnimation(PerspectiveCamera.LookDirectionProperty, new Vector3DAnimation
    {
        From = directionToSun,
        To = finalLookDirection,
        Duration = TimeSpan.FromSeconds(10)
    });
}
```

**Developer Review and Identified Problems**

This version improved the geometry and used the correct animation classes, but it incorrectly rejected Sol whenever any coordinate was zero. In the actual CSV data, Sol legitimately has `Y = 0` and `Z = 0`. It also used `directionToSun` as the starting value for the LookDirection animation instead of the camera's actual current `LookDirection`. Finally, it did not return when the direction vector was too small; it simply skipped normalization and continued with an invalid direction.

### 1.12.3 Correcting the Sun check, animation starting value and zero-length handling

**Follow-up AI Prompts**

The next prompts requested these incremental corrections, without changing unrelated code:

- Replace `if (sun == null || sun.X == 0 || sun.Y == 0 || sun.Z == 0)` with `if (sun == null)` because zero is a valid coordinate for Sol.
- Change the LookDirection animation's `From` value from `directionToSun` to `_camera.LookDirection`.
- Replace the conditional normalization with an early return when `directionToSun.Length <= 0.000001`, followed by `directionToSun.Normalize()`.

**AI Response – Final corrected geometry method at this stage**

```csharp
private void AnimateCameraTowardsSun()
{
    if (_camera == null)
        return;

    var sun = _stars.FirstOrDefault(s => s.Name == "Sol");
    if (sun == null)
    {
        return;
    }

    Point3D sunPosition = new Point3D(sun.X, sun.Y, sun.Z);
    Vector3D directionToSun = sunPosition - _camera.Position;

    if (directionToSun.Length <= 0.000001)
        return;

    directionToSun.Normalize();

    Point3D finalPosition = sunPosition - directionToSun * 3.0;
    Vector3D finalLookDirection = sunPosition - finalPosition;

    _camera.BeginAnimation(PerspectiveCamera.PositionProperty, new Point3DAnimation
    {
        From = _camera.Position,
        To = finalPosition,
        Duration = TimeSpan.FromSeconds(10)
    });

    _camera.BeginAnimation(PerspectiveCamera.LookDirectionProperty, new Vector3DAnimation
    {
        From = _camera.LookDirection,
        To = finalLookDirection,
        Duration = TimeSpan.FromSeconds(10)
    });
}
```

**Developer Review**

This version used the intended WPF point/vector types, calculated the final camera position three units from Sol, aimed the camera at Sol and returned safely if the camera was already at or extremely close to the Sun. It also used the camera's current viewing direction as the animation's starting value.

### 1.12.4 Integrating the animation into the existing startup sequence

**Original AI Prompt**

```
I am developing a WPF application named StellarExplorer1 using .NET 10 and HelixToolkit.Wpf 3.1.2.

I want to integrate AnimateCameraTowardsSun() into my existing MainWindow_Loaded() method.

Important existing behaviour:
- LoadStars() loads the CSV star catalogue.
- LoadStars() calls DisplayStars(true).
- DisplayStars(true) displays the stars and calls viewport.ZoomExtents().
- The camera is assigned after LoadStars() finishes.
- AnimateCameraTowardsSun() animates towards Sol over 10 seconds.

Preserve LoadStars(), DisplayStars() and all other working functionality. Do not change MainWindow.xaml, Star.cs or StarCollection.cs. Assign the PerspectiveCamera safely and schedule the animation only after the Loaded event and viewport layout have had an opportunity to complete. Avoid animation if the catalogue failed to load or the camera is null, and do not start it more than once.

Provide the revised MainWindow_Loaded(), any genuinely required field or using directive, explain execution order and state where AnimateCameraTowardsSun() belongs. Do not rewrite the application.
```

**Complete AI Response – First startup proposal**

The response proposed calling `DisplayStars(true)` and `viewport.ZoomExtents()` again inside a dispatcher callback, and also checked `viewport.IsFrozen`. This duplicated work already performed by `LoadStars()` and `DisplayStars(true)`, and `IsFrozen` was not required for this purpose. The proposal therefore did not preserve the existing startup sequence as requested.

**Follow-up AI Prompt – Preserve the existing startup structure**

```
Your previous MainWindow_Loaded() implementation introduced unnecessary duplicate calls.

My actual structure is:
- MainWindow_Loaded() calls LoadStars().
- LoadStars() already calls DisplayStars(true).
- DisplayStars(true) already calls viewport.ZoomExtents().

Keep LoadStars() as the first operation, assign _camera after it returns, show the existing camera error and return if _camera is null, and schedule AnimateCameraTowardsSun() using Dispatcher.BeginInvoke after the Loaded event/layout. Do not call DisplayStars() or ZoomExtents() again. Do not use viewport.IsFrozen. Prevent multiple animation starts using a class-level Boolean field if genuinely needed. Preserve catalogue loading and error handling. Return only the method and necessary field.
```

**AI Response – Intermediate startup versions and review**

Several intermediate responses still contained errors:

- One declared a local `isAnimationStarted` variable but then used `_isAnimationStarted` inconsistently.
- Another added a second, unrelated camera animation along the X axis after calling `AnimateCameraTowardsSun()`.
- Another declared the class-level field inside the method, which is invalid C#.
- One made the field `static`, contrary to the requested per-window instance field.
- One scheduled the callback but did not actually set the duplicate-start field when the callback began.
- One used `DispatcherPriority.Load`, which was not the requested named priority.

These responses were rejected because the startup method was intended only to schedule the existing animation method, not to contain camera geometry or create another animation.

**Final Follow-up AI Prompt**

```
Please make the final corrections to MainWindow_Loaded().

Use DispatcherPriority.Loaded. Declare the class-level field as:
private bool _isAnimationStarted = false;
Do not make it static.

Inside the Dispatcher.BeginInvoke callback:
- If _isAnimationStarted is already true, return.
- Otherwise set it to true.
- Then call AnimateCameraTowardsSun() exactly once.

Keep the existing checks for _camera == null and !_isCatalogueLoaded. Do not add other camera animations, call DisplayStars() or ZoomExtents() again, or change AnimateCameraTowardsSun() or any other method.

Return the complete method and class-level field only, using valid WPF .NET 10 APIs.
```

**Complete AI Response – Final startup code**

Class-level field (outside all methods):

```csharp
private bool _isAnimationStarted = false;
```

Revised `MainWindow_Loaded()`:

```csharp
private void MainWindow_Loaded(object sender, RoutedEventArgs e)
{
    LoadStars();
    _camera = viewport.Camera as PerspectiveCamera;

    if (_camera == null)
    {
        MessageBox.Show("The 3D viewport does not have a PerspectiveCamera.",
            "Camera Error", MessageBoxButton.OK, MessageBoxImage.Error);
        return;
    }

    if (!_isCatalogueLoaded)
    {
        return;
    }

    Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
    {
        if (_isAnimationStarted)
            return;

        _isAnimationStarted = true;
        AnimateCameraTowardsSun();
    }));
}
```

**Developer Review**

This version matched the existing application structure. `LoadStars()` remained the first operation and retained responsibility for loading the catalogue, displaying the stars and calling `ZoomExtents()`. The camera was obtained after loading. The null-camera and catalogue-success checks prevented an invalid animation request. The dispatcher callback used `DispatcherPriority.Loaded`, and the class-level Boolean prevented a repeated start. The callback called the existing animation method exactly once and did not contain a second animation.

The required imports for the animation implementation were:

```csharp
using System.Linq;
using System.Windows.Media.Animation;
```

### 1.12.5 Reviewing incorrect generated animation classes and correcting WPF types

During subsequent iterations, I supplied the actual `Star` class structure to the AI assistant. The class has `X`, `Y`, `Z` and `Name`; it does not have a `Position` property.

**Follow-up AI Prompt**

```
Please correct ONLY AnimateCameraTowardsSun(). My actual Star class has star.X, star.Y, star.Z and star.Name. It does NOT have a Position property.

Find Sol using _stars.FirstOrDefault(s => s.Name == "Sol"). Create Point3D sunPosition from sun.X, sun.Y and sun.Z. Calculate Vector3D directionToSun = sunPosition - _camera.Position. Return if its length is <= 0.000001, then normalize it. Calculate finalPosition = sunPosition - directionToSun * 3.0 and finalLookDirection = sunPosition - finalPosition.

Use Point3DAnimation for PositionProperty and Vector3DAnimation for LookDirectionProperty. Use the camera's current Position and LookDirection as the From values, finalPosition and finalLookDirection as the To values, and TimeSpan.FromSeconds(10) for both durations. Use BeginAnimation() with the correct dependency properties.

Do not use sun.Position, Point3DAngleAnimation, Vector3DAngleAnimation or Vector3. Do not change MainWindow_Loaded() or any other method/file. Return the complete method only and check standard WPF .NET 10 APIs.
```

**Complete AI Response – Incorrect generated method**

The assistant initially returned code using `DoubleAnimation` for both camera properties. A follow-up request correctly pointed out that these animations target scalar values and are not suitable for `Point3D` and `Vector3D` dependency properties.

**Follow-up AI Prompt – Correct only the animation objects**

```
In your previous method, the calculations are correct. However, you used the wrong animation classes.

For PerspectiveCamera.PositionProperty, use Point3DAnimation. For PerspectiveCamera.LookDirectionProperty, use Vector3DAnimation. Keep the existing From, To and Duration values unchanged. Do not change calculations, variable names or conditions, and do not modify any other method or file. Return the complete method only.
```

**AI Response – Correct animation object types**

The assistant changed the animation objects to `Point3DAnimation` and `Vector3DAnimation`, but accidentally changed the method name to `AnimateCameraTowardsSol()`. I explicitly requested that the method name be restored to `AnimateCameraTowardsSun()` without any other change. The assistant then returned the original method name.

**Developer Review and Identified Problems**

The iterations exposed several recurring generated-code errors: use of a nonexistent `Star.Position` property, incorrect `DoubleAnimation` types, invented HelixToolkit-style angle animation types, unnecessary method renaming and incorrect direction calculations. These were checked against the actual project model and standard WPF types before accepting a version.

### 1.12.6 Correcting the Vector3D normalization call

**Original AI Prompt**

```
In my WPF .NET 10 application, I received this compiler error:
"No overload for method 'Normalize' takes 1 arguments"

The problematic line is:
directionToSun = Vector3D.Normalize(directionToSun);

Please correct this line using the standard WPF System.Windows.Media.Media3D.Vector3D API. Use the correct instance method for normalizing a Vector3D. Do not change any other calculations or logic. Return the corrected line only and briefly explain why it fixes the compiler error.
```

**AI Response – First correction**

```csharp
directionToSun = new Vector3D(
    directionToSun.X / directionToSun.Length,
    directionToSun.Y / directionToSun.Length,
    directionToSun.Z / directionToSun.Length);
```

The explanation incorrectly claimed that WPF `Vector3D` did not provide an instance `Normalize()` method.

**Follow-up AI Prompt**

```
Your previous explanation was incorrect. The WPF System.Windows.Media.Media3D.Vector3D structure provides an instance method named Normalize(). Please confirm that this is the correct standard WPF syntax:

directionToSun.Normalize();

Explain why this is correct. Do not change any other code.
```

**AI Response – Corrected line**

```csharp
directionToSun.Normalize();
```

The assistant then correctly explained that `Normalize()` is an instance method that changes the vector's length to one. The final method checks the vector length before calling it, preventing normalization of a zero or extremely small vector.

### 1.12.7 Investigating mouse-wheel zoom after the animation

After the first camera animation worked, I tested the other camera controls. The camera moved smoothly towards Sol over approximately ten seconds and Sol remained near the centre of the view. However, mouse-wheel zoom in and out stopped working after the animation.

**Original AI Prompt – Investigate the likely cause**

```
My WPF .NET 10 application uses HelixToolkit.Wpf 3.1.2.

I implemented a 10-second camera animation using PerspectiveCamera.PositionProperty with Point3DAnimation and PerspectiveCamera.LookDirectionProperty with Vector3DAnimation, started with _camera.BeginAnimation(). The animation works correctly, but after it finishes, mouse-wheel zoom no longer works.

Please investigate the likely cause. Consider WPF animation FillBehavior.HoldEnd and how active animation clocks affect dependency properties that HelixToolkit may need to modify.

Explain why zoom might stop, recommend a solution that preserves the final camera position and LookDirection, and ensure both camera properties become available for normal modification after the animation completes. Preserve the 10-second animation. Do not modify code yet.
```

**AI Response – Initial explanation and incorrect recommendation**

The assistant identified animation clocks as a possible cause but incorrectly recommended `FillBehavior.HoldEnd`, claiming that it would allow the properties to revert to their pre-animation values. In WPF, `HoldEnd` keeps the animation's final value applied after the animation completes; it does not release the dependency property for ordinary changes. This recommendation was rejected.

**Follow-up AI Prompt – Alternative using FillBehavior.Stop**

```
Your previous recommendation to use FillBehavior.HoldEnd is incorrect. In WPF, HoldEnd keeps the animation's final value applied after the animation completes. This can prevent HelixToolkit from modifying the animated dependency properties normally.

Please investigate this alternative:
1. Calculate the final camera Position and LookDirection.
2. Set the underlying camera Position and LookDirection values to those final values before starting the animations.
3. Animate from the original camera values towards the final values.
4. Set FillBehavior.Stop on both Point3DAnimation and Vector3DAnimation.

Explain whether this preserves the smooth 10-second animation, leaves the camera at the intended final position and orientation, allows HelixToolkit to modify Position and LookDirection after the animations finish, and restores mouse-wheel zoom. Use standard WPF .NET 10 APIs. Do not modify code yet.
```

**AI Response – Revised technical explanation**

The assistant agreed with the alternative approach: save the original values, set the base camera properties to the final values, then animate from the original values to the final values using `FillBehavior.Stop`. The intended result is that the animation provides the visible transition, while the underlying dependency-property values already contain the final camera state. When the animation clock stops contributing its animated value, the base values remain the final values and the properties can be modified normally again.

### 1.12.8 Applying the final camera animation solution

**Follow-up AI Prompt**

```
Please revise my existing AnimateCameraTowardsSun() method to implement the approved WPF animation solution.

1. Preserve the existing null checks and Sol lookup.
2. Calculate sunPosition and directionToSun as currently implemented.
3. Normalize directionToSun using directionToSun.Normalize().
4. Calculate finalPosition and finalLookDirection as currently implemented.
5. Before changing the camera properties, save their original values as Point3D originalPosition and Vector3D originalLookDirection.
6. Set _camera.Position = finalPosition and _camera.LookDirection = finalLookDirection.
7. Create a Point3DAnimation with From = originalPosition, To = finalPosition, Duration = TimeSpan.FromSeconds(10), and FillBehavior = FillBehavior.Stop.
8. Create a Vector3DAnimation with From = originalLookDirection, To = finalLookDirection, Duration = TimeSpan.FromSeconds(10), and FillBehavior = FillBehavior.Stop.
9. Start both animations using the correct PerspectiveCamera dependency properties and BeginAnimation().
10. Do not modify any other method or file.

Use standard WPF .NET 10 APIs. Return the complete AnimateCameraTowardsSun() method only.
```

**AI Response – Revised method**

```csharp
private void AnimateCameraTowardsSun()
{
    if (_camera == null)
        return;

    var sun = _stars.FirstOrDefault(s => s.Name == "Sol");

    if (sun == null)
        return;

    Point3D sunPosition = new Point3D(sun.X, sun.Y, sun.Z);
    Vector3D directionToSun = new Vector3D(
        sunPosition.X - _camera.Position.X,
        sunPosition.Y - _camera.Position.Y,
        sunPosition.Z - _camera.Position.Z);

    if (directionToSun.Length <= 0.000001)
        return;

    directionToSun.Normalize();

    Point3D finalPosition = sunPosition - directionToSun * 3.0;
    Vector3D finalLookDirection = new Vector3D(
        sunPosition.X - finalPosition.X,
        sunPosition.Y - finalPosition.Y,
        sunPosition.Z - finalPosition.Z);

    Point3D originalPosition = _camera.Position;
    Vector3D originalLookDirection = _camera.LookDirection;

    _camera.Position = finalPosition;
    _camera.LookDirection = finalLookDirection;

    _camera.BeginAnimation(PerspectiveCamera.PositionProperty, new Point3DAnimation
    {
        From = originalPosition,
        To = finalPosition,
        Duration = TimeSpan.FromSeconds(10),
        FillBehavior = FillBehavior.Stop
    });

    _camera.BeginAnimation(PerspectiveCamera.LookDirectionProperty, new Vector3DAnimation
    {
        From = originalLookDirection,
        To = finalLookDirection,
        Duration = TimeSpan.FromSeconds(10),
        FillBehavior = FillBehavior.Stop
    });
}
```

**Developer Review**

The method preserved the null-camera and missing-Sol checks, used the actual `Star.X`, `Star.Y` and `Star.Z` properties, checked the direction length before normalizing, and calculated the final position and look direction using WPF `Point3D` and `Vector3D`. It saved the original camera values before assigning the final base values. Both animations used the matching WPF animation type and dependency property, with a ten-second duration and `FillBehavior.Stop`.

The key detail is the order of operations: the underlying camera properties are set to their final values before the animations begin. The animations then temporarily provide the interpolated values. With `FillBehavior.Stop`, the animated values stop contributing when the timeline completes, exposing the already-set final base values.

### 1.12.9 Integrating and testing Feature 3.1

The animation method was placed inside the existing `MainWindow` class in `MainWindow.xaml.cs`, alongside the other private methods such as `LoadStars()` and `DisplayStars()`. It was not placed inside another method. The existing imports required for this implementation were:

```csharp
using System.Linq;
using System.Windows.Media.Animation;
```

The class-level start guard was kept with the other fields:

```csharp
private bool _isAnimationStarted = false;
```

The final startup sequence remained responsible only for loading the catalogue, obtaining the camera, checking that the catalogue and camera were available, and scheduling the existing animation once. `LoadStars()` continued to call `DisplayStars(true)`, and `DisplayStars(true)` continued to call `viewport.ZoomExtents()`. Neither operation was duplicated in `MainWindow_Loaded()`.

**Build and Runtime Testing**

The final implementation built successfully in Visual Studio. The application opened, displayed the star chart, and smoothly animated the camera towards Sol over approximately ten seconds. The camera finished approximately three coordinate units from Sol and looked directly towards it. Sol remained near the centre of the view. After the animation completed, mouse-wheel zoom in and zoom out both worked again.

The successful build output was:

```
Build started at 9:22 PM...
========== Build: 0 succeeded, 0 failed, 1 up-to-date, 0 skipped ==========
========== Build completed at 9:22 PM and took 00.524 seconds ==========
```

**Outcome**

Feature 3.1 was implemented and tested. The initial view now animates smoothly towards the Sun while retaining the existing star chart and allowing mouse-wheel zoom to work after the animation.

**Reflection**

This task involved several rounds of prompt refinement and code review. The AI assistant repeatedly generated incorrect geometry, used nonexistent model properties, selected incompatible animation classes, and introduced unnecessary changes into the startup method. I compared the generated suggestions with the actual `Star` model and standard WPF APIs, corrected the point/vector calculations, and kept the startup method limited to scheduling the existing animation. Testing also revealed that the animation affected later mouse-wheel zoom. Investigating WPF animation clock behaviour led to the `FillBehavior.Stop` solution, with the camera's base values set to the final position and direction before the animation began. This process helped me understand 3D vector geometry, WPF dependency-property animations, dispatcher priorities, animation fill behaviour and the importance of testing the interaction between new features and existing controls.

## 1.13 Feature 3.2 – Continuous Dust Movement and Particle Recycling

| **Item** | **Details** |
|---|---|
| **Feature** | Feature 3 – 3D Movement |
| **Task** | Generate a scattered dust field, animate particles continuously towards the camera, recycle particles, and clean up the rendering event when the window closes |
| **AI system** | ChatGPT GPT-6 |
| **AI integration** | ChatGPT-assisted development and incremental code review |
| **Framework** | WPF with .NET 10 |
| **Library** | HelixToolkit.Wpf 3.1.2 |
| **File** | `MainWindow.xaml.cs` |
| **Purpose** | Create a continuous slow-speed travel illusion while retaining the existing star chart and camera controls. |

### 1.13.1 Choosing an implementation approach

Feature 3.2 was developed incrementally with ChatGPT rather than using the earlier AI Studio/Llama workflow. The existing `HelixViewport3D` and camera animation were retained. `PointsVisual3D` was selected to represent the dust particles. This avoided introducing a separate particle-system API and allowed the implementation to use the HelixToolkit visual already used elsewhere in the project.

The implementation was divided into small steps so that each change could be built and tested before continuing:

1. Add dust-animation state fields.
2. Subscribe to WPF rendering events and add a frame handler without moving particles yet.
3. Move particles towards the camera and recycle them when they approach it.
4. Unsubscribe from the rendering event when the window closes.

### 1.13.2 Step 1 – Add dust animation state fields

**AI Prompt**

```text
Let's implement continuous dust particle movement for Feature 3.2, incrementally, while preserving the currently working static dust implementation.
```

**AI Response – Implementation direction**

ChatGPT recommended keeping the existing static `PointsVisual3D` dust implementation intact and adding only the state required for a later animation step. The following fields were added to `MainWindow`:

```csharp
// Dust animation state.
private bool _isDustAnimationRunning = false;

private DateTime _lastDustUpdateTime;

// Controls how quickly dust particles move towards the camera.
private const double DustMovementSpeed = 2.0;
```

**Developer Review and Testing**

These fields represent whether the animation is running, the time of the previous update, and the movement speed. At this stage the fields were not yet used, so Visual Studio reported expected unused-field warnings. The project built successfully with one project up-to-date and no failed projects.

**Outcome**

The animation state was added without changing the appearance or behaviour of the existing static dust field.

### 1.13.3 Step 2 – Subscribe to rendering events and add the frame handler

**AI Prompt**

```text
The Step 1 code builds successfully. Continue to Step 2 and add the rendering event subscription and a frame-update handler, but do not implement particle movement yet. Preserve the existing static dust implementation.
```

**AI Response – Generated implementation**

ChatGPT instructed that, after adding the dust visual to the viewport in `InitializeDustVisual()`, the application should record the initial update time, subscribe to `CompositionTarget.Rendering`, and mark the animation as running:

```csharp
// Record the initial time for dust animation.
_lastDustUpdateTime = DateTime.Now;

// Start listening for viewport rendering events.
CompositionTarget.Rendering += DustAnimation_Rendering;

_isDustAnimationRunning = true;
```

A rendering handler was added. In this step it only calculated elapsed time and rejected invalid or unusually long frame intervals; particle movement was deliberately deferred:

```csharp
// Handles each rendering frame for the dust animation.
private void DustAnimation_Rendering(object? sender, EventArgs e)
{
    if (!_isDustAnimationRunning ||
        _dustVisual == null ||
        _camera == null)
    {
        return;
    }

    // Calculate elapsed time since the previous frame.
    DateTime currentTime = DateTime.Now;

    double elapsedSeconds =
        (currentTime - _lastDustUpdateTime).TotalSeconds;

    _lastDustUpdateTime = currentTime;

    // Ignore unusually large time intervals.
    if (elapsedSeconds <= 0 || elapsedSeconds > 0.1)
    {
        return;
    }

    // Particle movement was added in the next implementation step.
}
```

**Developer Review and Testing**

The event subscription was placed after the dust visual had been added to the viewport. The handler checked that the animation, dust visual and camera were available before proceeding. The code built successfully in Visual Studio.

**Outcome**

The application was now receiving rendering-frame notifications, but the static particles had not yet been moved. Keeping movement out of this step made it easier to isolate and test the event setup.

### 1.13.4 Step 3 – Implement continuous movement and particle recycling

**AI Prompt**

```text
The Step 2 code builds successfully. Continue to Step 3 and implement continuous dust movement and particle recycling.
```

**AI Response – Generated implementation**

ChatGPT supplied a replacement for `DustAnimation_Rendering()`. The handler obtains the camera's current forward, right and up directions, normalises these vectors, calculates the movement for the elapsed frame time, and updates each existing point.

Particles move towards the camera by subtracting the forward vector multiplied by the movement distance. The handler measures each particle's distance in front of the camera using a dot product. When the distance reaches 1.5 units or less, that particle is repositioned farther ahead with new random horizontal and vertical offsets.

The implemented method was:

```csharp
// Handles each rendering frame for the dust animation.
private void DustAnimation_Rendering(object? sender, EventArgs e)
{
    if (!_isDustAnimationRunning ||
        _dustVisual == null ||
        _camera == null)
    {
        return;
    }

    // Calculate elapsed time since the previous frame.
    DateTime currentTime = DateTime.Now;

    double elapsedSeconds =
        (currentTime - _lastDustUpdateTime).TotalSeconds;

    _lastDustUpdateTime = currentTime;

    // Ignore unusually large time intervals.
    if (elapsedSeconds <= 0 || elapsedSeconds > 0.1)
    {
        return;
    }

    // Get the camera's current viewing direction.
    Vector3D forward = _camera.LookDirection;
    Vector3D up = _camera.UpDirection;

    if (forward.LengthSquared < 0.000001 ||
        up.LengthSquared < 0.000001)
    {
        return;
    }

    forward.Normalize();
    up.Normalize();

    // Calculate the camera's right direction.
    Vector3D right = Vector3D.CrossProduct(forward, up);

    if (right.LengthSquared < 0.000001)
        return;

    right.Normalize();

    // Recalculate the up direction to maintain perpendicular axes.
    up = Vector3D.CrossProduct(right, forward);
    up.Normalize();

    // Calculate movement distance for this rendering frame.
    double movementDistance = DustMovementSpeed * elapsedSeconds;

    // Update every dust particle.
    for (int i = 0; i < _dustVisual.Points.Count; i++)
    {
        Point3D particlePosition = _dustVisual.Points[i];

        // Move the particle towards the camera.
        particlePosition -= forward * movementDistance;

        // Calculate the particle's distance in front of the camera.
        Vector3D cameraToParticle =
            particlePosition - _camera.Position;

        double distanceInFront =
            Vector3D.DotProduct(cameraToParticle, forward);

        // Recycle particles that have reached the camera.
        if (distanceInFront <= 1.5)
        {
            // Place the particle farther ahead.
            double newDistance =
                25 + Random.Shared.NextDouble() * 10;

            // Generate a new random horizontal offset.
            double horizontalSpread = newDistance * 0.8;

            double horizontalOffset =
                (Random.Shared.NextDouble() - 0.5) *
                2 * horizontalSpread;

            // Generate a new random vertical offset.
            double verticalSpread = newDistance * 0.45;

            double verticalOffset =
                (Random.Shared.NextDouble() - 0.5) *
                2 * verticalSpread;

            // Calculate the particle's new position.
            particlePosition =
                _camera.Position +
                forward * newDistance +
                right * horizontalOffset +
                up * verticalOffset;
        }

        // Update the particle in the visual collection.
        _dustVisual.Points[i] = particlePosition;
    }
}
```

**Implementation explanation**

- `CompositionTarget.Rendering` provides repeated rendering notifications while the WPF window is being rendered.
- Elapsed time is used so that movement is based on time rather than assuming a fixed frame rate.
- `DustMovementSpeed` controls the speed of the dust movement.
- The camera's current direction vectors define the local coordinate basis used for movement and particle placement.
- Each point is updated in the existing `Points` collection. Particles are recycled rather than repeatedly allocated or removed.
- `Random.Shared` supplies new offsets and distances when a particle is recycled.

**Developer Review and Testing**

The complete revised method was integrated into the existing `MainWindow.xaml.cs`. The existing `InitializeDustVisual()` method and the 200-particle scattered initial distribution were preserved.

The Visual Studio build output was:

```text
Build started at 5:59 PM...
========== Build: 0 succeeded, 0 failed, 1 up-to-date, 0 skipped ==========
========== Build completed at 5:59 PM and took 00.619 seconds ==========
```

The user then ran the application and confirmed that the dust moved continuously and recycled correctly. The initial camera animation and mouse-wheel zoom were also retained.

**Outcome**

Continuous dust movement and particle recycling were implemented and visually verified. The dust field now supports the intended slow-speed travel illusion.

### 1.13.5 Step 4 – Clean up the rendering event when the window closes

**AI Prompt**

```text
The dust movement and particle recycling are working correctly. Let's proceed with Step 4 and ensure the rendering event is unsubscribed when the application window closes.

I will provide my current MainWindow.xaml.cs. Please return the complete revised file, preserving the existing camera animation, star catalogue, keyboard navigation, static dust generation, continuous dust movement and particle recycling. Make only the changes required for rendering-event cleanup.
```

**AI Response – Generated implementation**

ChatGPT recommended subscribing to the window's `Closed` event in the constructor:

```csharp
// Clean up the dust animation when the window closes.
Closed += MainWindow_Closed;
```

It also added the following handler:

```csharp
// Stops the dust animation and releases its rendering event subscription.
private void MainWindow_Closed(object? sender, EventArgs e)
{
    if (_isDustAnimationRunning)
    {
        // Stop updating the dust particles.
        _isDustAnimationRunning = false;

        // Unsubscribe from the static rendering event.
        CompositionTarget.Rendering -= DustAnimation_Rendering;
    }
}
```

**Implementation explanation**

`CompositionTarget.Rendering` is a static event. Unsubscribing when the window closes prevents the event from continuing to hold a reference to the window through its event handler. Setting `_isDustAnimationRunning` to `false` also marks the animation as stopped. The cleanup does not remove or change the dust visual while the window is open and does not alter the particle movement logic.

**Developer Review and Testing**

The event handler was added to the existing `MainWindow` class, and the `Closed` subscription was added in the constructor. No changes were made to the camera animation, star rendering, initial dust distribution or recycling calculations.

The Visual Studio build output was:

```text
Build started at 6:03 PM...
========== Build: 0 succeeded, 0 failed, 1 up-to-date, 0 skipped ==========
========== Build completed at 6:03 PM and took 00.521 seconds ==========
```

The user then confirmed all three runtime checks:

1. The initial camera animation works – **Yes**.
2. Dust particles move continuously and recycle – **Yes**.
3. The application closes normally without errors – **Yes**.

**Outcome**

The rendering event cleanup was implemented, built successfully and tested at runtime. The window closes normally, and the continuous dust animation remains functional while the application is running.

### 1.13.6 Overall result and reflection

Feature 3.2's dust animation was implemented in four incremental coding steps after the static dust field had been established. The final implementation preserves the existing 200-particle `PointsVisual3D` field, moves particles towards the camera using elapsed frame time, recycles particles with new random positions, and unsubscribes from the WPF rendering event when the window closes.

The work was built and tested after each implementation stage. The final runtime checks confirmed that the initial camera animation still works, the dust particles move and recycle continuously, mouse-wheel zoom remains available, and the application closes without errors.

Using ChatGPT incrementally helped keep each change focused and made it easier to identify whether a problem came from event setup, particle movement or cleanup. I reviewed the proposed code against the existing WPF and HelixToolkit implementation rather than replacing working parts of the application. Testing was important: a successful build alone could not prove that the particles moved correctly or that the rendering event was cleaned up, so I also ran the application and checked each behaviour. This process improved my understanding of WPF rendering events, elapsed-time-based animation, 3D vector calculations, random particle recycling and event unsubscription.

**Feature 3.2 status:** Implemented, built successfully and runtime tested.


---

## 1.14 Feature 3.3 – Nearest-Star Navigation and Controlled Zoom

| **Item** | **Details** |
|---|---|
| **Feature** | Feature 3 – 3D Movement |
| **Task** | Identify nearby stars, display a selectable list, animate the camera towards a selected star and prevent excessive zoom-in |
| **AI assistant** | ChatGPT (GPT-6) |
| **Framework** | WPF with .NET 10 |
| **Library** | HelixToolkit.Wpf 3.1.2 |
| **Main file** | `MainWindow.xaml.cs` |
| **Purpose** | Allow the user to navigate to nearby stars and keep the selected target in view while zooming. |

### 1.14.1 Identifying the ten nearest stars to Sol

**AI Prompt**

```text
I am continuing Feature 3 – 3D Movement in my existing StellarExplorer1 WPF application.

Help me identify the ten nearest stars to Sol using the existing Star objects and their Distance property. Exclude Sol, invalid coordinates and invalid or non-positive distances. Sort the remaining stars by Distance and take the first ten. Keep the implementation in MainWindow.xaml.cs and do not change the Star or StarCollection models.
```

**AI Response – Implementation**

ChatGPT recommended adding a `List<Star>` field and a method that filters and sorts the already-loaded star collection:

```csharp
// Stores the 10 nearest stars to Sol.
private List<Star> _localStars = new List<Star>();

// Identifies the 10 nearest stars to Sol.
private void LoadLocalStars()
{
    _localStars = _stars
        .Where(star =>
            !string.Equals(
                star.Name,
                "Sol",
                StringComparison.OrdinalIgnoreCase) &&
            HasValidCoordinates(star) &&
            double.IsFinite(star.Distance) &&
            star.Distance > 0)
        .OrderBy(star => star.Distance)
        .Take(10)
        .ToList();
}
```

The method reuses the existing `HasValidCoordinates()` validation method. It does not add another star model or change the CSV-loading implementation.

**Developer Review and Implementation**

The method was integrated into `MainWindow.xaml.cs`. It is called after the CSV catalogue has been loaded, so it operates on the existing `_stars` collection. The nearest-star list is then assigned as the source for the interface list control.

**Testing**

The implementation built successfully in Visual Studio.

**Outcome**

The application can identify and store the ten closest valid catalogue stars to Sol, ordered by their recorded distance.

### 1.14.2 Displaying the nearest stars in the interface

**AI Prompt**

```text
The code that identifies the ten nearest stars to Sol has been added and builds successfully. Add a simple list to the existing WPF interface to display those stars and their distances in light-years. Use the existing LocalStarsListBox control and the _localStars collection. Keep the change focused and preserve the existing viewport and controls.
```

**AI Response – Implementation**

ChatGPT recommended assigning the list to the existing WPF `ListBox` after loading the stars:

```csharp
// Identify the 10 nearest stars to Sol.
LoadLocalStars();

// Display the nearest 10 stars in the interface.
LocalStarsListBox.ItemsSource = _localStars;
```

The XAML list was configured to show each star's name and distance. The data remained in the existing `Star` objects; no duplicate display model was introduced.

**Developer Review and Testing**

The list was integrated into the existing right-hand interface panel. The project built successfully, and the nearest-star list was available for selection.

**Outcome**

The ten nearest stars are presented in the application interface with their distances, providing the user with a set of nearby navigation targets.

### 1.14.3 Selecting a star and animating the camera towards it

**AI Prompt**

```text
Add selection handling for the nearest-star ListBox. When the user selects a Star, animate the existing PerspectiveCamera towards that star. Use the star's X, Y and Z coordinates, check for a null camera and valid coordinates, and preserve the existing camera animation approach using Point3DAnimation and Vector3DAnimation. Do not change the dust animation or star rendering.
```

**AI Response – Event handling**

ChatGPT recommended subscribing to the list's `SelectionChanged` event in the window constructor:

```csharp
LocalStarsListBox.SelectionChanged +=
    LocalStarsListBox_SelectionChanged;
```

The event handler checks that the camera exists and that the selected item is a `Star`, then starts the camera animation:

```csharp
private void LocalStarsListBox_SelectionChanged(
    object sender,
    SelectionChangedEventArgs e)
{
    if (_camera == null)
        return;

    if (LocalStarsListBox.SelectedItem is not Star selectedStar)
        return;

    AnimateCameraTowardsStar(selectedStar);
}
```

**AI Response – Camera animation approach**

The camera target is created from the selected star's coordinates. The direction from the current camera position to the star is normalised, and the final camera position is placed three coordinate units away from the target. The camera's final look direction points directly at the star. The position and look direction are animated over three seconds using the WPF animation classes already used by the application.

The key calculations are:

```csharp
Point3D targetPosition = new Point3D(
    selectedStar.X,
    selectedStar.Y,
    selectedStar.Z);

Vector3D directionToStar = new Vector3D(
    targetPosition.X - _camera.Position.X,
    targetPosition.Y - _camera.Position.Y,
    targetPosition.Z - _camera.Position.Z);

directionToStar.Normalize();

Point3D finalPosition =
    targetPosition - directionToStar * 3.0;

Vector3D finalLookDirection = new Vector3D(
    targetPosition.X - finalPosition.X,
    targetPosition.Y - finalPosition.Y,
    targetPosition.Z - finalPosition.Z);
```

The implementation uses `Point3DAnimation` for `PerspectiveCamera.PositionProperty` and `Vector3DAnimation` for `PerspectiveCamera.LookDirectionProperty`, with a three-second duration and `FillBehavior.Stop`.

**Developer Review and Testing**

The selection handler and animation method were integrated into the existing `MainWindow.xaml.cs`. The project built successfully. The user confirmed that the build completed without errors.

**Outcome**

Selecting an entry in the nearest-star list initiates a smooth camera movement towards that star while retaining the existing camera and viewport architecture.

### 1.14.4 Investigating a star disappearing during close zoom

After testing star navigation, the user reported that the selected star and its name disappeared when zooming in too far.

**Original AI Prompt**

```text
When I zoom in too much, the star and its name disappear. Help me investigate and correct this without changing the existing star rendering, labels, camera animation or dust animation.
```

**AI Response – Initial suggestion**

ChatGPT first suggested reducing the camera's near clipping distance:

```csharp
_camera.NearPlaneDistance = 0.01;
```

This setting was added after obtaining the `PerspectiveCamera` from `viewport.Camera`. The user tested the change and reported that the star still disappeared when zooming in too far. Therefore, the near-plane adjustment alone did not resolve the observed behaviour.

**Developer Review**

The failed test showed that changing the near clipping distance was insufficient. The camera's zoom behaviour needed to be controlled rather than relying only on the clipping plane.

### 1.14.5 Adding controlled mouse-wheel zoom

**Follow-up AI Prompt**

```text
The near-plane adjustment did not solve the problem. Please revise my complete current MainWindow.xaml.cs so that mouse-wheel zoom cannot move the camera through the point it is looking at. Preserve zoom in and zoom out, the existing camera animations, nearest-star selection, star rendering, dust animation and keyboard navigation. Keep the change focused and use standard WPF camera properties.
```

**AI Response – Implementation**

ChatGPT proposed handling the viewport's `PreviewMouseWheel` event and calculating the current look-at point from the camera position and look direction. It then applies a zoom factor and enforces a minimum distance of 0.5 coordinate units from that look-at point.

The event subscription added to the constructor is:

```csharp
viewport.PreviewMouseWheel +=
    Viewport_PreviewMouseWheel;
```

The main calculations in the handler are:

```csharp
Vector3D lookDirection = _camera.LookDirection;
double currentDistance = lookDirection.Length;

Point3D lookAtPoint =
    _camera.Position + lookDirection;

double zoomFactor = Math.Pow(
    0.8,
    e.Delta / 120.0);

double newDistance = currentDistance * zoomFactor;

newDistance = Math.Max(
    MinimumZoomDistance,
    newDistance);

lookDirection.Normalize();

Point3D newPosition =
    lookAtPoint - lookDirection * newDistance;

_camera.Position = newPosition;
_camera.LookDirection =
    lookDirection * newDistance;

e.Handled = true;
```

A class-level constant defines the minimum distance:

```csharp
private const double MinimumZoomDistance = 0.5;
```

The handler marks the mouse-wheel event as handled so that the default viewport handler does not apply a second zoom operation.

**Implementation Explanation**

The camera's look-at point is calculated before zooming. The viewing direction is normalised, and the camera position is recalculated along that same direction. The minimum-distance check prevents the camera from moving closer than the configured limit to the look-at point. The look direction is updated to match the new camera-to-target distance.

**Developer Review and Testing**

The complete revised `MainWindow.xaml.cs` was supplied with the new zoom handler while retaining the existing star catalogue, nearest-star list, selection animation, initial camera animation, dust movement and keyboard navigation. The user reported the following Visual Studio build result:

```text
Build started at 7:13 PM...
========== Build: 0 succeeded, 0 failed, 1 up-to-date, 0 skipped ==========
========== Build completed at 7:13 PM and took 00.749 seconds ==========
```

This output confirms that the solution built successfully with no failed projects. A separate detailed runtime confirmation of the minimum zoom behaviour has not yet been recorded in this log.

**Outcome**

The controlled mouse-wheel zoom implementation was integrated and the project built successfully. The change establishes a minimum camera-to-look-at-point distance while retaining both zoom directions in the custom handler.

### 1.14.6 Overall result and reflection

Feature 3.3 now includes the identification of the ten nearest valid stars to Sol, their display in a selectable list, and animated camera navigation towards a selected star. A controlled mouse-wheel handler was also added after the initial near-plane adjustment failed to resolve the excessive-zoom issue.

This work was completed incrementally in the existing `MainWindow.xaml.cs`. The implementation reused the existing `Star` model, `PerspectiveCamera`, WPF animation classes and HelixToolkit viewport rather than introducing new data models or dependencies. The build was checked after the changes, and Visual Studio reported zero failed projects.

The process demonstrated the importance of testing an initial fix rather than assuming it solved the problem. The near-plane adjustment did not resolve the disappearance, so the zoom behaviour was investigated and a minimum zoom distance was introduced. The code was kept focused on the camera and did not replace the existing dust or star-rendering implementation.

**Feature 3.3 status:** Nearest-star identification, list display, selection and camera animation implemented; controlled zoom code integrated and build successful. Runtime verification of the minimum zoom limit remains to be recorded.

---

## 1.14 Feature 3.3 – Nearest-Star Navigation, Camera Movement and Navigation Details

### Feature objective

The purpose of Feature 3.3 was to let the user navigate from the initial star system to nearby stars. The work extended the existing `StellarExplorer1` application rather than replacing its existing 3D viewport, star rendering, camera animation, keyboard/mouse navigation or dust animation.

The implementation was developed in small steps and tested in Visual Studio after changes. The existing `Star` class and loaded star catalogue were reused. The prompt blocks below are faithful reconstructions of the requests from the conversation, not claims of word-for-word transcript quotations; the implementation details and test results are recorded from the development history.

### 1.14.1 Finding the ten nearest stars to Sol

**User prompt (faithful reconstruction of the request in the development conversation)**

```text
Move on to the next part of Feature 3. I want to identify the 10 nearest stars to Sol using the existing star catalogue. Keep the existing project structure and working features intact.
```

**AI response and implementation**

The assistant reviewed the existing data model and recommended using the already-loaded star collection. The implementation:

- Excludes Sol itself.
- Excludes stars with invalid or missing coordinates.
- Excludes stars whose distance is not a finite positive value.
- Sorts the remaining stars by `Distance`, in ascending order.
- Takes the first ten entries.

A field was added to `MainWindow.xaml.cs`:

```csharp
private List<Star> _localStars = new List<Star>();
```

The method used the existing `Star` properties rather than introducing a new model:

```csharp
private void LoadLocalStars()
{
    _localStars = _stars
        .Where(star =>
            star.Id != 0 &&
            HasValidCoordinates(star) &&
            double.IsFinite(star.Distance) &&
            star.Distance > 0)
        .OrderBy(star => star.Distance)
        .Take(10)
        .ToList();
}
```

The method was called after the catalogue had been loaded. The code therefore reused `_stars` and the existing coordinate-validation logic; it did not change CSV parsing or the `Star` class.

**Developer action and test**

The user integrated the revised `MainWindow.xaml.cs` and built the project. The nearest-star identification step built successfully.

**Outcome**

The application had a collection containing the ten nearest valid stars to Sol, ordered by their catalogue distance.

### 1.14.2 Showing the nearest stars in the WPF interface

**User prompt (faithful reconstruction of the request in the development conversation)**

```text
Now display the 10 nearest stars in the existing interface. Show each star's name and distance in light-years. Keep the existing 3D viewport and controls.
```

**AI response and implementation**

The assistant recommended using a WPF `ListBox` in the existing right-hand panel. The XAML control was named `LocalStarsListBox`. Its item template displayed the star name and distance.

After `LoadLocalStars()` was called, the list was connected to the collection:

```csharp
// Identify the 10 nearest stars to Sol.
LoadLocalStars();

// Display the nearest 10 stars in the interface.
LocalStarsListBox.ItemsSource = _localStars;
```

This approach bound the existing `Star` objects directly to the list rather than creating a second collection of display-only objects.

**Developer action and test**

The user added the list to the existing interface and built the project successfully. The list appeared in the right-hand panel with star names and distances.

**Outcome**

The ten nearest stars could be viewed in the application and were available as selectable navigation targets.

### 1.14.3 Selecting a star and animating the camera towards it

**User prompt (faithful reconstruction of the request in the development conversation)**

```text
Implement the next step so that I can select a star from the nearest-stars list. When I select a star, animate the existing camera towards that star. Preserve the existing camera and dust animations and the rest of the application.
```

The user then provided the current `MainWindow.xaml.cs` and requested a revised complete version so that the new code could be integrated without losing existing functionality.

**AI response – selection event**

The assistant used the existing `LocalStarsListBox` and added a `SelectionChanged` handler. The handler checks that the camera is available and that the selected item is a `Star` before starting navigation:

```csharp
private void LocalStarsListBox_SelectionChanged(
    object sender,
    SelectionChangedEventArgs e)
{
    if (_camera == null)
        return;

    if (LocalStarsListBox.SelectedItem is not Star selectedStar)
        return;

    AnimateCameraTowardsStar(selectedStar);
}
```

**AI response – camera movement**

The assistant added `AnimateCameraTowardsStar(Star selectedStar)`. It uses the selected star's `X`, `Y` and `Z` coordinates to create the target `Point3D`. It calculates a direction from the camera to the target, normalises that direction and places the final camera position three coordinate units away from the star.

The camera's final look direction points towards the selected star. The existing WPF animation approach was reused: `Point3DAnimation` animates the camera position and `Vector3DAnimation` animates its look direction. The movement takes approximately three seconds and uses easing for a smooth transition. The implementation does not replace the initial camera animation or the dust-rendering code.

**Developer action and test**

The user built the application at 7:00 PM and reported:

```text
Build started at 7:00 PM...
1>------ Build started: Project: StellarExplorer1, Configuration: Debug Any CPU ------
...
========== Build: 1 succeeded, 0 failed, 0 up-to-date, 0 skipped ==========
```

The user confirmed that the build succeeded. During runtime testing, the user noticed that the selected star and its name disappeared when zooming in too far. This became the next issue to investigate.

**Outcome**

Selecting a star initiated camera animation towards its 3D catalogue position. Runtime testing also identified an excessive-zoom issue that required a separate correction.

### 1.14.4 Investigating the star and label disappearing during close zoom

**User report / prompt**

```text
When I zoom in too much, the star and its name disappear.
```

**AI response – first attempted correction**

The assistant suggested reducing the camera's near clipping distance:

```csharp
_camera.NearPlaneDistance = 0.01;
```

The intention was to allow objects closer to the camera to remain inside the camera's visible clipping range.

**Developer action and test**

The user applied the change and tested the application. The user reported that the star could still disappear when zooming in too far. The near-plane adjustment therefore did not solve the actual problem.

**Review**

The test showed that changing the near clipping distance alone was not sufficient. The zoom operation itself needed a lower distance limit so the camera could not move through the point it was viewing.

### 1.14.5 Implementing controlled mouse-wheel zoom

**User prompt (faithful reconstruction of the request in the development conversation)**

```text
The near-plane change did not solve the problem. This is my current MainWindow.xaml.cs. Give me the revised code so that zooming in cannot move the camera through the point it is looking at. Preserve zooming in and out and all existing features.
```

**AI response – approach**

The assistant supplied a revised complete `MainWindow.xaml.cs` and introduced a custom `PreviewMouseWheel` handler on the viewport. The handler calculates the current look-at point, applies a zoom factor and enforces a minimum camera distance.

The minimum zoom distance was defined as:

```csharp
private const double MinimumZoomDistance = 0.5;
```

The viewport event was subscribed in the constructor:

```csharp
viewport.PreviewMouseWheel += Viewport_PreviewMouseWheel;
```

The central calculation in the handler was:

```csharp
Vector3D lookDirection = _camera.LookDirection;
double currentDistance = lookDirection.Length;

Point3D lookAtPoint =
    _camera.Position + lookDirection;

double zoomFactor = Math.Pow(
    0.8,
    e.Delta / 120.0);

double newDistance = currentDistance * zoomFactor;

newDistance = Math.Max(
    MinimumZoomDistance,
    newDistance);

lookDirection.Normalize();

Point3D newPosition =
    lookAtPoint - lookDirection * newDistance;

_camera.Position = newPosition;
_camera.LookDirection =
    lookDirection * newDistance;

e.Handled = true;
```

The handler preserves the look-at point while moving the camera along its viewing direction. It also marks the mouse-wheel event as handled so the viewport's default wheel handling does not apply another zoom operation.

**Developer action and test**

The user built the revised project and reported:

```text
Build started at 7:13 PM...
========== Build: 0 succeeded, 0 failed, 1 up-to-date, 0 skipped ==========
========== Build completed at 7:13 PM and took 00.749 seconds ==========
```

The build reported no failures. The user then confirmed that the change worked.

**Outcome**

The custom mouse-wheel zoom handler was integrated while retaining zoom in and zoom out. The earlier near-plane-only attempt was not treated as a successful fix; the controlled zoom implementation was the subsequent correction.

### 1.14.6 Calculating distance, bearing and path for the selected star

**User prompt (faithful reconstruction of the request in the development conversation)**

```text
Next, implement the navigation calculations for a selected star. I need to display its distance in light-years, bearing in degrees and path in degrees. Use the star's existing X, Y and Z coordinates and its Distance property.
```

**AI response – calculation method**

The assistant recommended a dedicated method returning the three navigation values:

```csharp
private (double Distance, double Bearing, double Path)
    CalculateNavigationDetails(Star star)
{
    double horizontalDistance = Math.Sqrt(
        star.X * star.X + star.Z * star.Z);

    double bearing = Math.Atan2(
        star.X, star.Z) * (180.0 / Math.PI);

    bearing = (bearing + 360.0) % 360.0;

    double path = Math.Atan2(
        star.Y, horizontalDistance) * (180.0 / Math.PI);

    return (star.Distance, bearing, path);
}
```

**Explanation of the calculations**

- **Distance:** Uses the star's existing `Distance` property, which is displayed in light-years.
- **Bearing:** Uses the X and Z coordinates as the horizontal plane. `Math.Atan2(star.X, star.Z)` calculates the horizontal angle in radians; multiplying by `180 / PI` converts it to degrees. Adding 360 and applying modulo 360 normalises the result to the range from 0° to less than 360°.
- **Path:** Uses the Y coordinate as the vertical component and the horizontal distance in the XZ plane. `Math.Atan2(star.Y, horizontalDistance)` calculates the vertical angle relative to the horizontal plane, in degrees.

The bearing convention in this implementation is measured from the positive Z direction towards the X direction. It is a coordinate-system bearing; it should not be described as a geographic compass bearing unless the application's coordinate orientation is separately established.

**Developer action and test**

The user added the calculation method to `MainWindow.xaml.cs` and reported a successful build at 7:49 PM:

```text
Build started at 7:49 PM...
========== Build: 1 succeeded, 0 failed, 0 up-to-date, 0 skipped ==========
```

**Outcome**

The project compiled with the navigation calculation method in place. The next step was to add the corresponding information to the interface.

### 1.14.7 Adding the Navigation Details panel

**User prompt (faithful reconstruction of the request in the development conversation)**

```text
Now add a Navigation Details section to the existing right-hand panel. It should show the selected star's name, distance, bearing and path. Keep the existing nearest-stars list.
```

**AI response – XAML interface**

The assistant revised the existing XAML panel, keeping the `LocalStarsListBox` and adding text blocks for the selected star and its navigation values:

- `SelectedStarNameTextBlock` – initially displays `No star selected`.
- `DistanceTextBlock` – initially displays `Distance: -- LY`.
- `BearingTextBlock` – initially displays `Bearing: --°`.
- `PathTextBlock` – initially displays `Path: --°`.

The user integrated the XAML change and reported a successful build at 7:51 PM:

```text
Build started at 7:51 PM...
========== Build: 1 succeeded, 0 failed, 0 up-to-date, 0 skipped ==========
```

**AI response – connecting selection to the details**

The assistant then revised `LocalStarsListBox_SelectionChanged` so selecting a star both updates the navigation panel and starts the camera animation:

```csharp
private void LocalStarsListBox_SelectionChanged(
    object sender,
    SelectionChangedEventArgs e)
{
    if (_camera == null)
        return;

    if (LocalStarsListBox.SelectedItem is not Star selectedStar)
        return;

    var navigation = CalculateNavigationDetails(selectedStar);

    SelectedStarNameTextBlock.Text = selectedStar.Name;
    DistanceTextBlock.Text =
        $"Distance: {navigation.Distance:F2} LY";
    BearingTextBlock.Text =
        $"Bearing: {navigation.Bearing:F2}°";
    PathTextBlock.Text =
        $"Path: {navigation.Path:F2}°";

    AnimateCameraTowardsStar(selectedStar);
}
```

The user provided the current complete `MainWindow.xaml.cs` and requested the revised complete file. The assistant returned the full file with the selection update integrated into the existing implementation, rather than asking the user to replace the project with a new architecture.

**Developer action and test**

The user built the project at 8:02 PM and supplied the following result:

```text
Build started at 8:02 PM...
========== Build: 0 succeeded, 0 failed, 1 up-to-date, 0 skipped ==========
========== Build completed at 8:02 PM and took 01.056 seconds ==========
```

The application was then run. The user's screenshot showed the nearest-star list and the Navigation Details panel. With `Lalande 21185` selected, the interface displayed:

```text
Selected Star: Lalande 21185
Distance: 2.55 LY
Bearing: 306.81°
Path: 11.42°
```

The user subsequently selected another star and confirmed that the displayed navigation details updated and the camera animated towards the newly selected star.

**Outcome**

The selected-star details panel was connected to the existing selection event. Selecting a different star updates its name, distance, bearing and path, and triggers the camera animation.

### 1.14.8 Overall result and reflection

Feature 3.3 developed from a nearest-star data query into a working navigation workflow:

1. The application identifies the ten nearest valid stars to Sol, excluding Sol.
2. The nearest stars are displayed in the right-hand `LocalStarsListBox` with their distances.
3. Selecting a list item starts a smooth camera animation towards that star.
4. The excessive-zoom issue was investigated. The first near-plane adjustment did not solve it; a custom mouse-wheel handler with a minimum zoom distance was then integrated.
5. A calculation method supplies the selected star's distance, bearing and path.
6. The Navigation Details panel displays the selected star and updates when the selection changes.

The implementation reused the existing star catalogue, `Star` model, `PerspectiveCamera`, WPF animation classes and HelixToolkit viewport. The existing dust animation and star-rendering features were retained.

**Final testing status**

- Nearest-star identification and list display: implemented and build-tested.
- Star selection and camera animation: build-tested and confirmed working during runtime.
- Controlled mouse-wheel zoom: integrated; the user confirmed that the change worked.
- Distance, bearing and path calculations: build-tested.
- Navigation Details panel: build-tested and visually confirmed in the supplied screenshot.
- Changing the selected star: user confirmed that the details update and the camera animates towards the newly selected star.

**Feature 3.3 status:** The nearest-star navigation workflow and selected-star navigation details are implemented and confirmed working by the user.
