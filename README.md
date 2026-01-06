# Library Minimal API

A simple REST API built with **ASP.NET Core Minimal API** and **Entity Framework Core (SQLite)**. This project manages three entities: `Author`, `Book`, and `Copy`. It is designed to pass a specific set of automated frontend unit tests.

## 📋 Prerequisites

* [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
* Git

## 🚀 Installation & Setup

1.  **Clone the repository** (or create the project folder):
    ```bash
    git clone <your-repo-url>
    cd LibraryMinimalAPI
    ```

2.  **Navigate to the project directory**:
    ```bash
    cd LibraryMinimalAPI
    ```

3.  **Restore dependencies**:
    ```bash
    dotnet restore
    ```

4.  **Setup the Database**:
    The application is configured to automatically apply migrations and create the SQLite database (`library.db`) upon startup. You do **not** need to run `dotnet ef database update` manually.

## 🏃‍♂️ Running the Application

1.  **Run the application**:
    ```bash
    dotnet run
    ```

2.  **Check the Output**:
    Look for the console output to find the listening port:
    ```text
    Now listening on: http://localhost:5243
    ```
    *(Note: Your port might be different, e.g., 5000, 5100, etc.)*

## 🧪 Running the Tests

The project includes a `wwwroot` folder serving a static HTML test file. To run the validation tests:

1.  Ensure the application is running (see step above).
2.  Open your web browser.
3.  Navigate to the following URL (replace `PORT` with your actual port):
    ```text
    http://localhost:PORT/index.html
    ```
    *Example:* `http://localhost:5243/index.html`

4.  **Verify Results**: You should see a list of tests with status **✔ Sukces** (Success) in green.

## 📂 Project Structure

```text
LibraryMinimalAPI/
├── LibraryMinimalAPI.sln
├── .gitignore
└── LibraryMinimalAPI/
    ├── LibraryMinimalAPI.csproj
    ├── Program.cs                 # Main entry point & API Endpoints
    ├── appsettings.json           # DB Connection String
    ├── Data/
    │   └── ApplicationDbContext.cs
    ├── Models/
    │   ├── Author.cs
    │   ├── Book.cs
    │   └── Copy.cs
    ├── DTOs/                      # Data Transfer Objects
    │   ├── AuthorDTOs.cs
    │   ├── BookDTOs.cs
    │   └── CopyDTOs.cs
    └── wwwroot/                   # Static files for testing
        ├── index.html
        └── main.js
