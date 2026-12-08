# LetsGoLetsGetJacked
## Description
LetsGoLetsGetJacked is an ASP.NET Core MVC web application that helps users organize and track their workouts. Users can create workout sessions, record the exercises they perform, and save the weight and repetitions for each set. The application also allows users to create workout plans, manage personal exercises, and track their workout history.

## Features
### User Features
- User registration and login
- Create, View, Edit and Delete personal exercises
- Browse shared exercises
- Search and Filter exercises
- Paged exercise lists
- Create Workout sessions
- Record weight and reps for each set
- View workout history
- Create personal workout plans
- Add and Remove exercises from plans
- Private Workout sessions and plans for each user
- Form validation
### Administrator Features
- Administrator role and access to an Admin Area
- Admin dashboard with application statistics
- Manage shared exercises
- Shared exercises are available to all users
### Other Features
- Server-side and client-side form validation
- Custom error pages for 404 and 500 errors
- Database seeding for roles, administrator account, and default exercises
- Unit tests for application services
  
## Technologies
- C#
- ASP.NET Core MVC
- Razor Views
- Entity Framework Core
- Microsoft SQL Server LocalDB
- ASP.NET Core Identity
- Bootstrap
- AutoMapper
- Entity Framework Core InMemory
- xUnit

## Requirements
- Visual Studio 2022 or newer
- .NET SDK compatible with the project
- SQL Server LocalDB
- ASP.NET and web development workload

## Installation and Setup
1. Download the repository.
2. Open the solution in Visual Studio.
3. Check the database connection string in 'appsettings.json'.
4. Make sure SQL Server LocalDB is installed.
5. Open the Package Manager Console in Visual Studio.
6. Set the main application project as the default project.
7. Run 'Update-Database' to create or update the database.
8. Configure the administrator credentials in User Secrets using the settings expected by the admin seeder.
9. Run the application from Visual Studio.
The application automatically seeds the required roles, administrator account, and default exercises when it starts.

## Usage
1. Register a new account or log in.
2. Browse the available shared exercises or create personal exercises.
3. Use the search and pagination features to find exercises.
4. Create a workout session.
5. Add exercises and enter the weight and repetitions for each set.
6. View your workout history.
7. Create workout plans and add exercises to them.
Administrators can access the Admin Area to view application statistics and manage shared exercises.

## Authentication and Privacy
This web application uses ASP.NET Core Identity for registration and login. Each user can access their own workout sessions, keeping their data separate from other users.

## Project structure
- 'Areas/Identity' - Contains the authentication pages.
- 'Areas/Admin' - Contains the administrator section.
- 'Controllers' - Handles application requests and actions.
- 'Data' - Contains the database context.
- 'Data/Migrations' - Contains Entity Framework Core database migrations.
- 'Models' - Contains the application data models.
- 'Views' - Contains the Razor Views.
- 'ViewModels' - Transfer the required data between controllers and views.
- 'Repositories' - Handle database operations for exercises and workout plans.
- 'Services' - Contain application logic for workout plans, exercises, and workout sessions.
- 'Mapping' - Contains the AutoMapper profile used to map models and ViewModels.
- 'appsettings.json' - Contains application configuration.
- 'Program.cs' - Configures application services and request pipeline.
- 'LetsGoLetsGetJacked.Tests' - Contains the unit tests. 

## Validation and Security
- ASP.NET Core Identity handles user registration and authentication.
- Role-based authorization restricts administrator functionality.
- Users can access only their own workout sessions and workout plans.
- Users can manage their own personal exercises.
- Shared exercises are managed through the Admin Area.
- Forms use validation attributes and anti-forgery validation.
- Entity Framework Core is used for database queries and operations.

## Database
The application uses Microsoft SQL Server LocalDB with Entity Framework Core.
Main application models include:
- Exercise
- WorkoutSession
- WorkoutSet
- WorkoutPlan
- WorkoutPlanExercise
Database migrations are used to create and update the database. Seeders add the required roles, administrator account, and default exercises.

## Unit Testing
The project includes a separate xUnit testing project.
The tests use Entity Framework Core InMemory to test application functionality without using the main SQL Server database.
The tests cover:
- Retrieving workout plans belonging to a user
- Checking access to workout plans
- Adding and removing exercises from plans
- Preventing access to another user's data
- Adding, retrieving, updating, and deleting exercises
To run the tests, use:
- dotnet test

## Author
Created as an ASP.NET Core Advanced project.
