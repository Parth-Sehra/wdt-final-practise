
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


## 8. Entity Framework Core Setup

From the solution root, navigate into the MVC project:

```bash
cd SchoolManagement
```

Install the required NuGet packages:

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.12
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.12
```

| Package | Purpose |
|---|---|
| Microsoft.EntityFrameworkCore.SqlServer | EF Core provider for SQL Server and Azure SQL Server |
| Microsoft.EntityFrameworkCore.Design | Design-time support for EF Core CLI and migrations |

Keep all EF Core packages on the same compatible version.

Verify installed packages:

```bash
dotnet list package
```

Return to the solution root and build:

```bash
cd ..
dotnet build
```

### Code First Development Order

1. Install EF Core packages.
2. Create entity models.
3. Add data annotations and navigation properties.
4. Create DbContext.
5. Configure database connection and dependency injection.
6. Generate migrations.
7. Update the database.
8. Seed initial data.

### Database Terminology

| Concept | Meaning |
|---|---|
| Model | C# class representing an entity |
| Primary key | Uniquely identifies a record |
| Foreign key | References a related entity's primary key |
| Navigation property | Provides access to related objects |
| Composite key | Combination of properties uniquely identifying a record |
| DbContext | Manages database operations and entity mapping |
| DbSet | Represents a collection of entities |
| Migration | Describes changes to the database schema |


## 9. Code First Models and Data Annotations

Create entity classes inside the MVC project's Models/ folder.

### Required imports

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
```

Only include imports required by the individual model.

### Data Annotations

| Annotation | Purpose |
|---|---|
| [Key] | Primary key |
| [Required] | Mandatory value |
| [StringLength(50)] | Maximum string length |
| [StringLength(50, MinimumLength = 3)] | Minimum and maximum length |
| [Range(0, 5)] | Inclusive numeric range |
| [RegularExpression(...)] | Pattern validation |
| [Display(Name = "...")] | User-friendly display label |
| [DataType(DataType.Date)] | Date presentation |
| [DataType(DataType.Currency)] | Currency presentation |
| [Column(TypeName = "decimal(18,2)")] | SQL column type |
| [ForeignKey(nameof(Property))] | Explicit foreign key mapping |
| [NotMapped] | Exclude calculated property from database |
| [PrimaryKey(...)] | Composite primary key |

### Primary Key

```csharp
[Key]
public int ID { get; set; }
```

### Required String with Length Validation

```csharp
[Required]
[StringLength(50, MinimumLength = 3)]
public string Name { get; set; } = string.Empty;
```

### Regular Expression Validation

```csharp
[Required]
[StringLength(50)]
[RegularExpression(@"^[A-Z][A-Za-z]*$",
    ErrorMessage = "Must start with an uppercase letter and contain only letters.")]
public string Name { get; set; } = string.Empty;
```

- ^ : Start of string
- [A-Z] : One uppercase letter
- [A-Za-z]* : Zero or more alphabetical characters
- $ : End of string

### Date Formatting

```csharp
[DataType(DataType.Date)]
[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}",
    ApplyFormatInEditMode = true)]
public DateTime StartDate { get; set; }
```

MM means month; mm means minutes.

### Currency

```csharp
[DataType(DataType.Currency)]
[Column(TypeName = "decimal(18,2)")]
public decimal Budget { get; set; }
```

Decimal is preferable to double for monetary values.

### Numeric Range

```csharp
[Range(0, 5)]
public int Credits { get; set; }
```

### Calculated Property

```csharp
[NotMapped]
public string FullName => $"{FirstName} {LastName}";
```

NotMapped prevents creation of an unnecessary database column.

### Required Foreign Key and Navigation Property

```csharp
public int DepartmentID { get; set; }

public Department Department { get; set; } = null!;
```

Foreign key stores the related entity ID.
Navigation property provides access to the related object.

null! suppresses nullable compiler warnings.
Related data must still be loaded before accessing it.

### Optional Foreign Key and Navigation Property

```csharp
public int? InstructorID { get; set; }

[ForeignKey(nameof(InstructorID))]
public Instructor? Administrator { get; set; }
```

The ? indicates an optional value or relationship.

ForeignKey explicitly associates the navigation property with its FK.

### Collection Navigation Property

```csharp
public ICollection<Course> Courses { get; set; }
    = new List<Course>();
```

Represents the many side of a relationship.

Initialise the collection to avoid null references.

### One-to-One Relationship (Shared Primary Key)

```csharp
[Key]
[ForeignKey(nameof(Instructor))]
public int InstructorID { get; set; }

public Instructor Instructor { get; set; } = null!;
```

The same property is both the primary key and foreign key.

The opposite navigation property can be optional:

```csharp
public OfficeAssignment? OfficeAssignment { get; set; }
```

### Composite Primary Key

Place the PrimaryKey annotation above the class:

```csharp
[PrimaryKey(nameof(CourseID), nameof(InstructorID))]
public class CourseAssignment
{
    public int CourseID { get; set; }
    public int InstructorID { get; set; }

    public Course Course { get; set; } = null!;
    public Instructor Instructor { get; set; } = null!;
}
```

Requires Microsoft.EntityFrameworkCore.

Alternatively, configure HasKey using Fluent API in DbContext.

Do not place separate Key annotations on both properties.

### Nullable Enum

```csharp
public enum Grade
{
    A, B, C, D, E, F
}

public Grade? Grade { get; set; }
```

Enums are stored as integers by default.
Use ? when the value is optional.

### Relationship Quick Reference

| Relationship | Implementation |
|---|---|
| One-to-many | FK and single navigation on dependent; collection on principal |
| One-to-one | Unique FK or shared primary key; single navigation properties |
| Many-to-many | Junction entity containing both foreign keys |
| Optional relationship | Nullable FK and nullable navigation property |

### Important Reminders

- Follow entity and property names in the provided diagram.
- Create all related model classes before building.
- Use meaningful validation error messages.
- Initialise collection navigation properties.
- Data annotations do not all become SQL constraints.
- Range and regex validation are primarily application-level validation.
- Include and ThenInclude load related entities when querying.

### Verify Models

```bash
dotnet build
```

Reference the commented model classes in Models/ for complete
working examples of these patterns.
