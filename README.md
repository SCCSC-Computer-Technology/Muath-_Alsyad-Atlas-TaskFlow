# Atlas TaskFlow

### Web-Based Task Management Application

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL_Server-A4262C?style=for-the-badge)
![Azure](https://img.shields.io/badge/Microsoft_Azure-0078D4?style=for-the-badge)

## Project Overview

Atlas TaskFlow is a web-based task management
application designed to help individuals and
teams organize their work, manage responsibilities,
and track their progress.

The project was developed as part of my academic
software development journey, with a focus on
applying real-world software engineering principles.

## Project Objectives

- Develop a structured web application.
- Apply the MVC architecture.
- Integrate frontend and backend development.
- Implement database persistence.
- Implement authentication and authorization.
- Use version control and cloud deployment.
- Apply software testing and engineering practices.

## Key Features

- User registration and authentication
- Administrator and member access
- Dashboard and task management
- Task creation, editing, and deletion
- Task priorities and due dates
- Task assignments
- Team and project management
- User profile and settings
- Notifications
- SQL Server database integration

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Backend development |
| ASP.NET Core MVC | Application framework |
| HTML | User interface structure |
| CSS | User interface styling |
| Razor | Dynamic web pages |
| Entity Framework Core | Database access |
| SQL Server | Data storage |
| ASP.NET Core Identity | Authentication |
| Git and GitHub | Version control |
| Microsoft Azure | Cloud deployment |

## System Architecture

The application follows the Model-View-Controller
(MVC) architectural pattern.

- Models: Define the structure of application data.
- Views: Display the user interface.
- Controllers: Handle requests and application logic.
- Data: Manages database access through DbContext.
- SQL Server: Stores persistent application data.

### Application Workflow

```mermaid
flowchart TD
    A[User / Browser] --> B[Controller]
    B --> C[Entity Framework Core / DbContext]
    C <--> D[(SQL Server)]
    E[Models] -. Data Structure .-> C
    B --> F[Razor View]
    F --> A
```

This architecture separates responsibilities
and makes the application easier to maintain,
test, and expand.

## Database Design

The application uses a relational SQL Server
database named AtlasTaskFlowDb.

The database includes tables such as:

- Tasks
- Projects
- TaskAssignments
- TeamMembers
- Notifications
- UserSettings
- AppUsers

ASP.NET Core Identity tables support user
authentication, account management, and roles.

## Security

Security is an important part of Atlas TaskFlow.

The application uses ASP.NET Core Identity
to support authentication and authorization.

The security design includes:

- User authentication
- Password hashing
- Role-based access
- Protected application pages
- Administrator invitation code validation

## Testing and Quality Assurance

Testing is an important part of the software
development process.

The main areas of testing include:

- User authentication
- Task management
- Database persistence
- Application navigation
- Access control
- Deployment configuration

## Deployment

Microsoft Azure is used as the cloud hosting
platform for Atlas TaskFlow.

GitHub is used to maintain the source code
and track the development history.

Sensitive configuration values and credentials
should not be stored in the repository.

## Current Version

Version 1.0

The primary goal of this version is to establish
a functional and maintainable foundation for
future development.

Some features may require additional
implementation, testing, and improvements.

## Future Improvements

- AI-powered task assistant
- Advanced reporting and analytics
- Real-time collaboration
- Automated task prioritization
- Mobile application support
- Improved performance and scalability

## What I Learned

Throughout this project, I gained practical
experience in software development and a
stronger understanding of how different
technologies work together.

I developed my knowledge of:

- Software architecture
- Frontend and backend development
- Relational database design
- Authentication and authorization
- Entity Framework Core
- Version control
- Software testing
- Cloud deployment
- Software engineering practices

This project helped me understand that software
engineering is not only about writing code,
but also about planning, designing, developing,
testing, and maintaining complete applications.

The experience I gained has prepared me for
future software development opportunities
and provided a stronger technical foundation
for my upcoming Capstone project.

## Developer

**Moath Alsyad**

Software Development Student

Passionate about Software Engineering,
Full-Stack Development, and Artificial Intelligence.

## Project Status

Academic Software Development Project — Version 1.0****
