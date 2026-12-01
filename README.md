# Calculate AMR

A Windows Forms desktop application written in C# that calculates Basal Metabolic Rate (BMR) and estimates Active Metabolic Rate (AMR) from user-entered personal measurements and an activity level.

## Features

- Enter a name, age, weight, and height
- Select the formula option for male or female calculations
- Calculate BMR using the formulas implemented in the application
- Estimate daily energy needs using an activity multiplier
- Display the entered details and calculated results in a separate results window
- Clear the form and customize the name field's font and text color

## Calculation Logic

The application uses the following BMR equations in its source code:

- **Male:** `66.47 + (13.75 × weight in kg) + (5.003 × height in cm) − (6.755 × age)`
- **Female:** `655.1 + (9.563 × weight in kg) + (1.850 × height in cm) − (4.676 × age)`

The estimated AMR is calculated as:

`AMR = BMR × activity multiplier`

Activity multipliers implemented in the application:

| Activity option | Multiplier |
|---|---:|
| Sedentary | 1.2 |
| Light activity | 1.375 |
| Moderate activity | 1.55 |
| Very active | 1.725 |

These are the values currently implemented in the code. Results are estimates and should not be treated as medical advice.

## Technology Stack

- C#
- Windows Forms
- .NET Framework 4.7.2
- Visual Studio solution (`PQ.sln`)

## Getting Started

1. Install Visual Studio with the .NET desktop development workload.
2. Clone this repository.
3. Open `PQ.sln` in Visual Studio.
4. Build the solution.
5. Run the application.

## Project Structure

- `PQ.sln` — Visual Studio solution
- `PQ/Form1.cs` — input form and calculation logic
- `PQ/Form2.cs` — results form
- `PQ/Resources/` — application resources

## Project Status

This is a small desktop application project intended to demonstrate Windows Forms development and basic calculation logic.
