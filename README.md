
# WDT — Final Programming Challenge Reference

## 1. Repository Setup

Create the repository through the GitHub UI:

- Select the required organisation.
- Use the repository name specified in the question.
- Do not initialise README, .gitignore or license.

Clone and navigate into the repository:

```bash
git clone <repository-url>
cd <repository-name>
```

Verify the remote repository:

```bash
git remote -v
```

An empty repository warning is normal.

## 2. ASP.NET Core MVC Project Setup

Run all the following commands from the repository root.

### Create .gitignore

```bash
dotnet new gitignore
```

Excludes generated files and folders such as bin/ and obj/ from Git.

### Create solution

```bash
dotnet new sln -n SchoolManagement
```

Creates SchoolManagement.slnx.

A solution groups multiple related projects together.

### Create MVC project

```bash
dotnet new mvc -n SchoolManagement -f net10.0
```

- mvc: ASP.NET Core MVC website template.
- -n: Name of the project.
- -f: Target framework.
- net10.0: .NET 10.0.

Generates a functional MVC application with its default files and folders.

### Add MVC project to solution

```bash
dotnet sln add SchoolManagement/SchoolManagement.csproj
```

Registers the MVC project within the solution.

Creating a project does not automatically add it to the solution.

### Project Structure

| File / Folder | Purpose |
|---|---|
| Models/ | Entity classes and data definitions |
| Controllers/ | Handle requests and application logic |
| Views/ | Razor (.cshtml) pages |
| wwwroot/ | Static CSS, JavaScript and images |
| Properties/ | Launch configuration |
| Program.cs | Application startup and service registration |
| appsettings.json | Application configuration |
| .csproj | Project dependencies, references and framework settings |
| .slnx | Groups related projects into a solution |
| bin/ | Compiled build output |
| obj/ | Intermediate build files |

## 3. Testing Project Setup

### Create testing project

Run from the solution root:

```bash
dotnet new console -n SchoolManagement.Tests -f net10.0
```

Creates a console project for installing xUnit v3 manually,
following the course's testing approach.

### Add testing project to solution

```bash
dotnet sln add SchoolManagement.Tests/SchoolManagement.Tests.csproj
```

### Navigate inside testing project

```bash
cd SchoolManagement.Tests
```

### Install xUnit v3

```bash
dotnet add package xunit.v3 --version 4.0.0
```

Installs the automated testing framework.

- dotnet add package: Adds a NuGet dependency.
- --version: Specifies the package version.
- xunit.v3: Version 4.0.0 or later is required.

### Remove default console entry point

```bash
rm Program.cs
```

xUnit provides its own entry point for executing tests.

IMPORTANT: Only delete Program.cs from the testing project.

### Reference MVC project

```bash
dotnet add reference ../SchoolManagement/SchoolManagement.csproj
```

Allows the testing project to access the models, controllers
and other classes from the MVC project.

../ refers to the parent directory.

### Install SQLite

```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.12
```

Provides an isolated database provider for testing.

Tests must not use the actual Azure SQL Server database.

### Return to solution root

```bash
cd ..
```

### Configure Microsoft Testing Platform v2

Create global.json in the solution root:

```bash
touch global.json
```

Contents of global.json:

```json
{
  "test": {
    "runner": "Microsoft.Testing.Platform"
  }
}
```

Configures dotnet test to use Microsoft Testing Platform
instead of the legacy VSTest platform.

## 4. Complete Initial Setup — Quick Reference

Run from the repository root after cloning.

Replace SchoolManagement with the project name specified
in the actual question.

```bash
# Create solution and MVC project
dotnet new gitignore
dotnet new sln -n SchoolManagement
dotnet new mvc -n SchoolManagement -f net10.0
dotnet sln add SchoolManagement/SchoolManagement.csproj

# Create testing project
dotnet new console -n SchoolManagement.Tests -f net10.0
dotnet sln add SchoolManagement.Tests/SchoolManagement.Tests.csproj

# Configure testing project
cd SchoolManagement.Tests
dotnet add package xunit.v3 --version 4.0.0
rm Program.cs
dotnet add reference ../SchoolManagement/SchoolManagement.csproj
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.12
cd ..

# Create testing platform configuration
touch global.json
```

Populate global.json with the configuration from Section 3.

## 5. Build, Run and Test

Run from the solution root.

### List registered projects

```bash
dotnet sln list
```

Verifies that both projects have been added to the solution.

### Restore dependencies

```bash
dotnet restore
```

Downloads required NuGet dependencies.

### Build solution

```bash
dotnet build
```

Compiles all projects registered in the solution.

A successful build confirms compilation, not functional correctness.

### Run MVC application

```bash
dotnet run --project SchoolManagement
```

Builds and starts the MVC web server.

Alternatively, from inside the MVC project directory:

```bash
dotnet run
```

Open the localhost URL displayed in the terminal.

Press Ctrl+C to stop the web server.

### Execute tests

```bash
dotnet test
```

Executes automated tests using the configured testing platform.

### Open repository in VS Code

```bash
code .
```

## 6. Git Development Workflow

### Initial commit and push

```bash
git status
git add .
git commit -m "feat: initialise MVC solution and testing project"
git push -u origin main
```

The -u option establishes upstream tracking between
the local and remote branches.

### Subsequent commits

```bash
git status
git add .
git commit -m "description of changes"
git push
```

### Useful Git commands

| Command | Purpose |
|---|---|
| `git status` | Inspect modified and untracked files |
| `git add .` | Stage all eligible changes |
| `git add filename` | Stage a specific file |
| `git diff` | Inspect unstaged changes |
| `git diff --cached` | Inspect staged changes before committing |
| `git commit -m "message"` | Commit staged changes |
| `git push` | Upload commits to remote repository |
| `git log --oneline` | Display concise commit history |
| `git log --oneline -5` | Display latest five commits |
| `git remote -v` | Verify remote repository |

### Important reminders

- Minimum five meaningful commits.
- Commit regularly throughout development.
- Build and verify functionality before committing.
- Never commit passwords, database credentials or tokens.

## 7. Initial Solution Structure

```
Repository/
├── .gitignore
├── global.json
├── README.md
├── SchoolManagement.slnx
│
├── SchoolManagement/
│   ├── Controllers/
│   ├── Models/
│   ├── Views/
│   ├── Properties/
│   ├── wwwroot/
│   ├── Program.cs
│   ├── appsettings.json
│   └── SchoolManagement.csproj
│
└── SchoolManagement.Tests/
    └── SchoolManagement.Tests.csproj
```
