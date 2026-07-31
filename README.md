# ATM Simulator

An ATM simulation built with C# and Windows Forms. Models basic banking operations like deposits, withdrawals, transfers, and PIN-based authentication.

## What It Does

- PIN-based login with validation
- Check balance, deposit, withdraw, and transfer between accounts
- Transaction history
- Menu-driven Windows Forms interface that walks through an ATM-style flow

## Tech Used

- C# / .NET Framework
- Windows Forms (GUI)
- Visual Studio

## Setup

1. Clone the repo:
   ```bash
   git clone https://github.com/fotzis/ATM.git
   cd ATM
   ```
2. Open `ATMForm.sln` in Visual Studio (2019 or later, with .NET desktop workload)
3. Press `F5` to build and run

## Project Structure

```
ATM/
├── ATMForm/
│   ├── Form1.cs              # Main form and UI logic
│   ├── Form1.Designer.cs     # UI layout (auto-generated)
│   ├── Program.cs            # Entry point
│   └── Properties/
├── ATMForm.sln               # Solution file
├── .gitattributes
├── .gitignore
└── README.md
```

## Notes

This was built as a university project to practise OOP concepts: encapsulation, event-driven programming, input validation, and managing state across multiple forms. It's a console-style banking simulation wrapped in a desktop GUI.

## Author

Tomas Vaiciulis — [GitHub](https://github.com/fotzis) · [LinkedIn](https://linkedin.com/in/tomas-vaiciulis-a4b5971a1)
