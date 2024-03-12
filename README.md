# Time-Tracking API  Employee Management System ⏲⌚
 ![](https://github.com/Tenece-BEZAO/TimeTracking_API/blob/feature-employeeClaims/Screenshot%20(643).png?raw=true)

The Time-Tracking API Employee Management System is  developed using ASP.NET Core to efficiently organize, track, and manage employee attendance and day to day tasks. We have the Employee Claims, Admin claims and Authentication.

## Deliverables
Implemented N-Tier software architecture(Business Access Layer and Data Access layers where implemented) I also used the repository design pattern for this project 😅

I implemented the **__EmployeeClaims__**:

* Employee Clocks-In
* Employee create Tasks
* Employee starts a Task for the day
* Employee gets summary for the daily tasks
* Employee Imports Pending Tasks
* Employee Stops Tasks in Progress.
* Employee Clocks out.

## Background services
* Custom error handling
* Authentication and Authorization: Secure access to API endpoints with user authentication and role-based authorization.
* Validation: Input data validation to ensure data integrity.
* Documentation: API documentation for easy integration using Swagger.

## Technology
ASP.NET Core 6.0,
Entity Framework Core 6.0.22

### Prerequisites
.NET 6 SDK
Visual Studio
Getting Started
Follow these steps to set up and run the API locally:

**__Clone this repository_**:

```dotnetcli
 git clone https://github.com/Tenece-BEZAO/TimeTracking_API.git
 cd TimeTracking_API
```


Provide database connection string in appsettings.json or Leave as is to user in-app database
Apply database migrations to create the database:
Packager Manager : Update-Database
Build and run the API:
dotnet run
The API should be accessible at http://localhost:5103 (or https://localhost:7258 for HTTPS).

## API Endpoints 🔚
For detailed information about available API endpoints and their usage, refer to the API Documentation section or navigate to /swagger when the API is running locally.

## Authentication
To access protected endpoints, you must obtain an authentication token. Refer to the API documentation for authentication details.

##  Swagger Documentation
API documentation can be found at /swagger when the API is running locally. For additional documentation and usage examples, please refer to API Documentation.

## Security
This project follows security best practices to protect against common vulnerabilities. Regularly update dependencies to address security concerns.

## Authors
👤 kendrick chukwuka

👤 chukwuma Akunyili

👤 Guidness

### My profile
* GitHub: @kendrickchibueze
* Twitter: @kendrickchukwu2
* LinkedIn: kendrick chukwuka
* Contributing: Contributions are welcome!

License
This project is licensed under the MIT License.
