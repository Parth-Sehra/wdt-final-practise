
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


## 10. Database Context and Fluent API

Create a Data folder and DbContext file from the repository root:

```bash
mkdir -p SchoolManagement/Data
touch SchoolManagement/Data/SchoolContext.cs
```

### Basic DbContext Structure

```csharp
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Models;

namespace SchoolManagement.Data;

public class SchoolContext : DbContext
{
    // Receive database configuration through DI.
    public SchoolContext(DbContextOptions<SchoolContext> options)
        : base(options)
    {
    }

    // Register each entity.
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
```

Add a DbSet for every entity in the database diagram.

DbContext manages database operations, entity mappings,
relationships and change tracking.

DbSet provides access to entities of a particular type.

DbContextOptions allows the same context to be configured
with different database providers, such as SQL Server and SQLite.

### EF Core Configuration Methods

Configuration precedence, highest to lowest:

1. Fluent API
2. Data annotations
3. Naming conventions

Use Fluent API inside OnModelCreating when explicit
database relationship or mapping configuration is needed.

### Explicit Table Mapping

```csharp
modelBuilder.Entity<Student>().ToTable("Student");
```

Sets the database table name explicitly.

### One-to-Many Relationship

```csharp
modelBuilder.Entity<Course>()
    .HasOne(c => c.Department)
    .WithMany(d => d.Courses)
    .HasForeignKey(c => c.DepartmentID);
```

- HasOne: Single navigation property.
- WithMany: Collection navigation property.
- HasForeignKey: Property storing the related entity ID.

### Optional One-to-Many Relationship

```csharp
modelBuilder.Entity<Department>()
    .HasOne(d => d.Administrator)
    .WithMany()
    .HasForeignKey(d => d.InstructorID)
    .IsRequired(false);
```

Use empty WithMany() when the opposite entity does not
contain a collection navigation property.

IsRequired(false) configures an optional relationship.

The foreign key must also be nullable for this pattern.

### One-to-One Relationship

```csharp
modelBuilder.Entity<OfficeAssignment>()
    .HasOne(o => o.Instructor)
    .WithOne(i => i.OfficeAssignment)
    .HasForeignKey<OfficeAssignment>(o => o.InstructorID);
```

Specify the dependent entity in HasForeignKey<T>().

This example uses InstructorID as a shared primary
and foreign key.

### Composite Primary Key

```csharp
modelBuilder.Entity<CourseAssignment>()
    .HasKey(ca => new { ca.CourseID, ca.InstructorID });
```

Alternative to the PrimaryKey class annotation.

Only one approach is necessary.

### Fluent API Quick Reference

| Method | Purpose |
|---|---|
| Entity<T>() | Select entity to configure |
| ToTable() | Specify database table name |
| HasKey() | Configure primary or composite key |
| HasOne() | Configure single navigation |
| WithOne() | Configure one-to-one relationship |
| WithMany() | Configure one-to-many relationship |
| HasForeignKey() | Specify foreign key |
| IsRequired(false) | Configure optional relationship |

### Important Reminders

- DbContext belongs inside the Data/ folder.
- Define a DbSet for every required entity.
- Pass DbContextOptions to the base constructor.
- Configure special relationships inside OnModelCreating.
- Conventional relationships may not need explicit configuration.
- Do not hardcode database credentials inside DbContext.
- Register DbContext in Program.cs before using it.
- A successful build does not verify actual database mappings.

### Verify

```bash
dotnet build
```


## 11. Database Connection and Dependency Injection

### 11.1. Configure SQL Server Connection

Add the ConnectionStrings section inside appsettings.json:

```json
{
  "ConnectionStrings": {
    "SchoolContext": "YOUR_CONNECTION_STRING"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### SQL Server Connection String Format

```text
Server=rmit.australiaeast.cloudapp.azure.com;Database=s4130677_a1;User ID=s4130677_a1;Password=PASSWORD;Encrypt=True;TrustServerCertificate=True;
```

| Parameter | Purpose |
|---|---|
| Server | SQL Server address |
| Database | Name of the allocated database |
| User ID | SQL authentication username |
| Password | SQL authentication password |
| Encrypt | Encrypt communication with the database |
| TrustServerCertificate | Bypass normal server certificate validation |

Use the connection details and encryption settings provided by the university.

Never commit actual database credentials to GitHub.

### 11.2. Connect Using VS Code SQL Server Extension

Open the Command Palette (Cmd + Shift + P).

Search for:

```text
MS SQL: Connect
```

Enter the database connection details:

- Server name: University-provided server address.
- Port: 1433.
- Authentication type: SQL Login.
- Username: Allocated SQL username.
- Password: Allocated SQL password.
- Database name: Allocated database name.
- Encrypt: Mandatory.
- Trust server certificate: Checked, as permitted by RMIT.

Test the connection before connecting.

### Verify Current Database

Open a new SQL query from the SQL Server extension:

```sql
-- Confirm the currently connected database.
SELECT DB_NAME() AS CurrentDatabase;
```

### Inspect Existing Tables

```sql
-- List all visible base tables in the current database.
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE';
```

An empty result indicates no visible base tables.

Verify the target database before applying migrations.

### 11.3. Register DbContext in Program.cs

Add the required imports at the top of Program.cs:

```csharp
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data;
```

Add the following code after AddControllersWithViews()
and before builder.Build():

```csharp
// Retrieve the database connection string from configuration.
var connectionString = builder.Configuration
    .GetConnectionString("SchoolContext");

// Register SchoolContext with the SQL Server provider.
// Controllers can receive the context through dependency injection.
builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlServer(connectionString));
```

| Method | Purpose |
|---|---|
| GetConnectionString() | Retrieve a named connection string |
| AddDbContext<T>() | Register the database context as a service |
| UseSqlServer() | Configure the SQL Server database provider |
| builder.Build() | Build the application and service provider |

The name passed to GetConnectionString() must match
the configuration key inside ConnectionStrings.

### 11.4. Dependency Injection in Controllers

Example of receiving the registered DbContext:

```csharp
private readonly SchoolContext _context;

// ASP.NET Core automatically supplies the registered context.
public CoursesController(SchoolContext context)
{
    _context = context;
}
```

Dependency injection allows controllers to receive their
dependencies instead of constructing them manually.

Benefits:

- Centralised database configuration.
- Reduced coupling between components.
- Easier testing using alternative database providers.
- Automatic service lifetime management.

### Service Lifetimes

| Lifetime | Meaning |
|---|---|
| Transient | New instance every time requested |
| Scoped | One instance per scope, normally per HTTP request |
| Singleton | One instance throughout the application lifetime |

AddDbContext() registers a scoped service by default.

DbContext is not thread-safe and should not normally
be registered as a singleton.

### 11.5. Program.cs Configuration Order

```csharp
var builder = WebApplication.CreateBuilder(args);

// Register application services.
builder.Services.AddControllersWithViews();

// Register DbContext and other services here.

var app = builder.Build();

// Configure middleware and routing here.

app.Run();
```

| Before builder.Build() | After builder.Build() |
|---|---|
| AddControllersWithViews() | UseRouting() |
| AddDbContext() | UseAuthorization() |
| AddHttpClient() | MapControllerRoute() |
| AddSession() | UseSession() |
| AddHostedService() | app.Run() |

Register services before building the application.

### 11.6. Verify Database Context Configuration

Execute the following commands from the solution root:

```bash
# Verify that both projects compile.
dotnet build

# Verify that EF Core discovers our database context.
dotnet ef dbcontext list --project SchoolManagement

# Inspect database provider and connection configuration.
dotnet ef dbcontext info --project SchoolManagement

# Start the MVC application.
dotnet run --project SchoolManagement
```

### Expected DbContext Information

```text
Type: SchoolManagement.Data.SchoolContext
Provider name: Microsoft.EntityFrameworkCore.SqlServer
Database name: YOUR_DATABASE
Data source: YOUR_SERVER
Options: EngineType=SqlServer
```

| Command | Purpose |
|---|---|
| dotnet build | Verify compilation |
| dbcontext list | Discover registered database contexts |
| dbcontext info | Inspect context and provider configuration |
| --project | Specify the project containing the context |
| dotnet run | Start the MVC application |

Open the localhost URL displayed in the terminal.

Press Ctrl+C to stop the application.

These commands verify configuration and application startup,
but do not guarantee actual EF Core database connectivity.

Database connectivity and schema creation will be verified
when applying migrations.

### 11.7. Common Warning

```text
Failed to determine the https port for redirect.
```

Occurs when running the application using an HTTP launch
profile while HTTPS redirection middleware is enabled.

This does not prevent local HTTP development or affect
database connectivity.

### 11.8. Important Reminders

- Register DbContext before builder.Build().
- Match the connection string configuration key.
- Use SQL Server for the main MVC application.
- Use SQLite for isolated automated tests.
- Keep the DbContext constructor provider-independent.
- Verify the target database before applying migrations.
- Do not delete the allocated database itself.
- Never commit passwords or database credentials.
- A successful build does not guarantee database connectivity.
- A successful application startup does not mean tables exist.


## 12. Additional Code First Modelling Patterns

### 12.1. Database-Generated Primary Key

```csharp
[Key]
public int ID { get; set; }
```

EF Core normally configures a conventional integer primary
key as database-generated.

SQL Server generates the ID when inserting a record.

Explicit alternative:

```csharp
[Key]
[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
public int ID { get; set; }
```

Do not manually supply IDs for normal identity inserts.

### 12.2. Non-Database-Generated Primary Key

```csharp
using System.ComponentModel.DataAnnotations.Schema;
```

```csharp
[Key]
[DatabaseGenerated(DatabaseGeneratedOption.None)]
public int CourseID { get; set; }
```

The application must explicitly assign the primary key.

Useful when the question specifies identifiers that must
be preserved exactly.

Example:

```csharp
var course = new Course
{
    CourseID = 1001,
    Title = "Web Development",
    Credits = 4,
    DepartmentID = 1
};
```

### Database Generation Options

| Option | Purpose |
|---|---|
| None | Application supplies the value |
| Identity | Database generates value on insert |
| Computed | Database calculates the value as configured |

Follow the key generation strategy specified in the question.

### 12.3. Date Without Time Component

Recommended approach using DateOnly:

```csharp
[DataType(DataType.Date)]
[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}",
    ApplyFormatInEditMode = true)]
public DateOnly StartDate { get; set; }
```

DateOnly represents a date without hours, minutes or seconds.

EF Core maps DateOnly to the SQL Server date column type.

Alternative using DateTime:

```csharp
[Column(TypeName = "date")]
[DataType(DataType.Date)]
[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}",
    ApplyFormatInEditMode = true)]
public DateTime StartDate { get; set; }
```

Column(TypeName = "date") removes the time component
from SQL Server storage.

DataType and DisplayFormat alone control presentation,
not the underlying database column type.

### Working with DateOnly

| Operation | Syntax |
|---|---|
| Specific date | new DateOnly(2026, 3, 15) |
| Today's date | DateOnly.FromDateTime(DateTime.Today) |
| Parse string | DateOnly.Parse("2026-03-15") |
| Format | date.ToString("yyyy-MM-dd") |
| Add days | date.AddDays(7) |

### Example Seed Data

```csharp
var student = new Student
{
    FirstMidName = "John",
    LastName = "Smith",
    EnrollmentDate = new DateOnly(2026, 3, 15)
};
```

### Important Reminders

- Database-generated keys should normally not be assigned manually.
- Non-generated keys must be assigned before saving.
- Use DateOnly when no time component is required.
- MM means month; mm means minutes.
- Verify generated column types in migration files.
- Follow the actual question's model requirements.


## 14. Database Seeding

Create a SeedData.cs file inside the MVC project's Data/ folder.

From the solution root:

```bash
touch SchoolManagement/Data/SeedData.cs
```

### 14.1. Basic Seeding Structure

```csharp
using SchoolManagement.Models;

namespace SchoolManagement.Data;

public static class SeedData
{
    public static void Initialize(SchoolContext context)
    {
        // Skip seeding if the database already contains data.
        if (context.Students.Any())
        {
            return;
        }

        var students = new Student[]
        {
            new Student
            {
                FirstMidName = "John",
                LastName = "Smith",
                EnrollmentDate = new DateOnly(2026, 3, 1)
            }
        };

        context.Students.AddRange(students);
        context.SaveChanges();
    }
}
```

For multiple related tables, check all relevant DbSets
before seeding an empty database.

### 14.2. Important EF Core Methods

| Method | Purpose |
|---|---|
| Any() | Check whether records exist |
| Add(entity) | Track one new entity |
| AddRange(entities) | Track multiple new entities |
| SaveChanges() | Persist tracked changes to the database |

Add and AddRange do not immediately insert records.
SaveChanges performs the actual database operation.

### 14.3. Seeding Related Entities

Insert independent entities before dependent entities.

Example:

```csharp
var department = new Department
{
    Name = "Computer Science",
    Budget = 150000.00m,
    StartDate = new DateOnly(2026, 1, 1)
};

context.Departments.Add(department);
context.SaveChanges();

// SaveChanges populates the generated department ID.
var course = new Course
{
    CourseID = 1001,
    Title = "Web Development",
    Credits = 4,
    DepartmentID = department.DepartmentID
};

context.Courses.Add(course);
context.SaveChanges();
```

Use the actual generated primary key when setting foreign keys.
Do not assume automatically generated IDs start at 1.

### 14.4. Key Generation During Seeding

Database-generated key:

```csharp
var student = new Student
{
    FirstMidName = "John",
    LastName = "Smith",
    EnrollmentDate = new DateOnly(2026, 3, 1)
};
```

Do not explicitly supply the generated ID.

Non-database-generated key:

```csharp
var course = new Course
{
    CourseID = 1001,
    Title = "Web Development",
    Credits = 4,
    DepartmentID = department.DepartmentID
};
```

Manually assigned keys must be supplied.

### 14.5. Common Seed Value Syntax

| Data type | Example |
|---|---|
| String | "John" |
| Integer | 1001 |
| Decimal | 150000.00m |
| DateOnly | new DateOnly(2026, 3, 1) |
| Enum | Grade.A |
| Optional value | null |
| Boolean | true |

The m suffix specifies a decimal literal.

### 14.6. Transactions (Optional Reliability Improvement)

```csharp
using var transaction = context.Database.BeginTransaction();

// Add and save related entities in the correct order.

transaction.Commit();
```

A transaction allows multiple SaveChanges operations
to succeed or fail together.

If an exception occurs before Commit(), disposing the
transaction rolls back the uncommitted changes.

### 14.7. Automatic Seeding on Application Startup

In Program.cs, after builder.Build():

```csharp
var app = builder.Build();

// Create a temporary scope for startup database operations.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<SchoolContext>();

    SeedData.Initialize(context);
}
```

| Method | Purpose |
|---|---|
| CreateScope() | Create a temporary service scope |
| GetRequiredService<T>() | Retrieve a registered dependency |
| SeedData.Initialize() | Execute the seed data method |

DbContext is scoped by default.
Create a scope manually when using it during startup.

### 14.8. Verify Seed Data

From the solution root:

```bash
dotnet build
dotnet run --project SchoolManagement
```

Inspect database records using the SQL Server extension.

```sql
SELECT COUNT(*) FROM Student;
SELECT COUNT(*) FROM Course;
```

Run the application again and confirm that duplicate
seed records are not inserted.

### Important Reminders

- Use the exact seed values specified in the question.
- Insert independent entities before dependent entities.
- Retrieve generated primary keys after SaveChanges().
- Supply manually assigned primary keys explicitly.
- Check whether data already exists before seeding.
- Register DbContext before builder.Build().
- Run seeding after builder.Build().
- Apply migrations before running startup seeding.
- Do not mix EnsureCreated() with normal migrations.
- Use EF Core rather than raw SQL to insert records.
- Acknowledge all resources used, including AI assistance.

See Data/SeedData.cs for a complete example containing
seven related entities and 35 seed records.


## 15. MVC Controllers, Razor Views and Displaying Data

Reference: RMIT WDT Week 9 Lectorial, MvcMovie example.
Practice implementation and explanations assisted by OpenAI ChatGPT.

### 15.1. MVC Naming Conventions

Controller:

Controllers/CoursesController.cs

Corresponding view:

Views/Courses/Index.cshtml

Controller suffix is omitted from the Views folder name.

Default route:

{controller=Home}/{action=Index}/{id?}

Examples:

- /Courses -> CoursesController.Index()
- /Courses/Index -> CoursesController.Index()
- /Courses/Edit/1001 -> CoursesController.Edit(1001)

### 15.2. Basic Controller Structure

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data;

namespace SchoolManagement.Controllers;

public class CoursesController : Controller
{
    private readonly SchoolContext _context;

    // Receive DbContext through dependency injection.
    public CoursesController(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Retrieve records and related data.
        var courses = await _context.Courses
            .Include(c => c.Department)
            .AsNoTracking()
            .OrderBy(c => c.CourseID)
            .ToListAsync();

        return View(courses);
    }
}
```

### 15.3. Common EF Core Query Methods

| Method | Purpose |
|---|---|
| Include(x => x.Navigation) | Eager load related entities |
| AsNoTracking() | Disable tracking for read-only queries |
| Where(x => condition) | Filter records |
| OrderBy(x => x.Property) | Sort ascending |
| OrderByDescending(x => x.Property) | Sort descending |
| ToListAsync() | Execute query and retrieve a list |
| Any() | Check whether records exist |

Use await with asynchronous database operations.

Use Task<IActionResult> for asynchronous MVC actions.

Include() loads navigation properties needed by the View.

### 15.4. Basic Razor Listing View

```razor
@model IEnumerable<SchoolManagement.Models.Course>

@{
    ViewData["Title"] = "Courses";
}

<h1>Courses</h1>

<table class="table table-striped table-hover">
    <thead>
        <tr>
            <th>
                @Html.DisplayNameFor(model => model.Title)
            </th>
            <th>Department</th>
        </tr>
    </thead>
    <tbody>
        @foreach (var item in Model)
        {
            <tr>
                <td>
                    @Html.DisplayFor(modelItem => item.Title)
                </td>
                <td>@item.Department.Name</td>
            </tr>
        }
    </tbody>
</table>

@if (!Model.Any())
{
    <p>No records found.</p>
}
```

### 15.5. Razor Syntax

| Syntax | Purpose |
|---|---|
| @model | Declare expected model type |
| Model | Access data passed by the Controller |
| @{ } | Execute C# statements |
| @foreach | Iterate over a collection |
| @if | Conditional rendering |
| @item.Property | Display property value |
| @Html.DisplayNameFor() | Display property heading |
| @Html.DisplayFor() | Display formatted property value |
| ViewData["Title"] | Set page title |
| @* comment *@ | Razor server-side comment |

### 15.6. Optional Navigation Properties

```razor
@(instructor.OfficeAssignment?.Location ?? "Not assigned")
```

?. accesses a property only when the object is not null.

?? supplies a fallback value when the result is null.

Useful when displaying optional relationships.

### 15.7. Navbar and Tag Helpers

Modify Views/Shared/_Layout.cshtml.

Add links inside the navbar's unordered list.

```razor
<li class="nav-item">
    <a class="nav-link text-dark"
       asp-controller="Courses"
       asp-action="Index">Courses</a>
</li>
```

Tag Helpers:

| Attribute | Purpose |
|---|---|
| asp-controller | Target controller |
| asp-action | Target action |
| asp-route-id | Supply route ID |

Example link passing an ID:

```razor
<a asp-action="Edit"
   asp-route-id="@item.CourseID">Edit</a>
```

### 15.8. Bootstrap UI Classes

| Class | Purpose |
|---|---|
| table | Standard table styling |
| table-striped | Alternating row shading |
| table-hover | Highlight hovered rows |
| text-muted | Subdued text |
| btn | Base button styling |
| btn-primary | Primary action button |
| btn-secondary | Secondary action button |
| btn-danger | Destructive action button |

Bootstrap is included in the MVC template.

### 15.9. Common MVC Action Results

| Result | Purpose |
|---|---|
| View() | Render Razor view |
| View(model) | Render view with data |
| NotFound() | HTTP 404 |
| BadRequest() | HTTP 400 |
| RedirectToAction() | Redirect to another action |

### 15.10. Verify

```bash
dotnet build
dotnet run --project SchoolManagement
```

Visit the relevant controller route.

Important reminders:

- Controller retrieves data and passes it to View.
- Views should not directly query DbContext.
- Use Include() to retrieve required related entities.
- Handle nullable navigation properties.
- Match controller, action and view names.
- Add navbar links for required pages.
- Acknowledge all sources actually used.
