# Technical-Assessment

using n-ary tree for problem 2 more than 3 employees can be on the same level

using first child, next sibling approach as there is no fixed amount of children in a normal employee hierarchy. This allows for more than two employees to be on the same level of the hierarchy 
Used the following resource to help: https://www.geeksforgeeks.org/dsa/creating-tree-left-child-right-sibling-representation/ 

## SETUP INSTRUCTIONS
### Prerequisites
- .NET 10 SDK
- Python 3.12
- Visual Studio Code 
### VS Code Extensions
- C# Dev Kit (Microsoft)
- Python (Microsoft)
- Jupyter (Microsoft)
- SQLite (alexcvzz)

## Getting Started
- Clone the repo or extract the zip file and open in the root directory in vs code
## Problem 2 - C# NTree
Open a terminal in the root directory and execute the following command
- dotnet restore
- dotnet build
- dotnet run --project Problem2
### To run the unit tests
- From the root directory, execute:
- dotnet test Problem2.Tests/Problem2.Tests.csproj
## Problem 3 SQL and ERD
### To run the SQL Query
- Open the Problem3 directory.
- Press Ctrl + Shift + P in Visual Studio Code.
- Select SQLite: Open Database.
- Select the supplied .db file.
- Open the supplied SQL query file.
- Right-click inside the SQL file and select Run Query.
- Select the supplied database if prompted.
The database has already been populated
## Problem 4 Python Jupyter Notebook
- Go to problem 4 directory
- Create python virtual env: python -m venv .venv
- Install the dependencies: .\.venv\Scripts\python.exe -m pip install -r requirements.txt