# Contact Manager

A console-based contact management application built with C# and .NET 8, implementing the Command Pattern for extensible and maintainable user interactions.

## Features

- **Add Contacts**: Create new contacts with name, phone, and email
- **View Contacts**: Display detailed information for individual contacts
- **List All Contacts**: Show all contacts in a compact format
- **Search Contacts**: Search across name, phone, and email fields
- **Filter by Domain**: Filter contacts by email domain
- **Edit Contacts**: Update existing contact information
- **Delete Contacts**: Remove contacts with confirmation
- **Save Data**: Persist contacts to JSON file
- **Exit Application**: Clean application termination

## Architecture

This application follows clean architecture principles with clear separation of concerns:

### Command Pattern Implementation
- **ICommand Interface**: Defines contract for all menu commands
- **Concrete Commands**: Each menu option is a separate command class
- **Menu (Invoker)**: Executes commands without knowing implementation details
- **ContactService (Receiver)**: Performs actual business logic operations

### Layer Structure
- **Models**: Contact entity with core properties
- **Data**: Repository pattern for JSON file persistence
- **Services**: Business logic layer with validation
- **Commands**: Command pattern implementations
- **UI**: Interactive menu system

## SOLID Principles Applied

- **Single Responsibility**: Each class has one responsibility (e.g., Service handles business logic, Repo handles storage).
- **Open/Closed**: New commands can be added without modifying existing code.
- **Liskov Substitution**: All commands implement ICommand interface.
- **Interface Segregation**: Separate interfaces for repository and service.
- **Dependency Inversion**: Service depends on IContactRepo abstraction.

## Project Structure

```
ContactManager/
├── Commands/           # Command pattern implementations
│   ├── ICommand.cs     # Command interface
│   ├── AddCmd.cs       # Add contact command
│   ├── EditCmd.cs      # Edit contact command
│   ├── DeleteCmd.cs    # Delete contact command
│   ├── ViewCmd.cs      # View contact command
│   ├── ListCmd.cs      # List all contacts command
│   ├── SearchCmd.cs    # Search contacts command
│   ├── FilterCmd.cs   # Filter by domain command
│   ├── SaveCmd.cs      # Save data command
│   └── ExitCmd.cs      # Exit application command
├── Data/               # Data access layer
│   ├── IContactRepo.cs # Repository interface
│   └── JsonContactRepo.cs # JSON file implementation
├── Models/             # Data models
│   └── Contact.cs      # Contact entity
├── Services/           # Business logic layer
│   ├── IContactService.cs # Service interface
│   └── ContactService.cs  # Service implementation
├── UI/                 # User interface
│   └── Menu.cs         # Interactive menu system
└── Program.cs          # Application entry point
```

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Windows, Linux, or macOS

### Installation
1. Clone the repository
2. Navigate to the project directory
3. Run the application:

```bash
dotnet restore
dotnet build
dotnet run
```

### Usage
1. The application starts by loading existing contacts from `contacts.json`
2. A numbered menu displays all available options
3. Enter the number corresponding to your desired action
4. Follow the prompts for each command
5. Use option 8 to save changes. Changes will not persist unless explicitly saved.

## Application Flow

1. Load contacts from JSON file
2. Display count of loaded contacts
3. Show main menu
4. Execute selected command
5. Return to menu

## Data Storage

Contacts are stored in a JSON file named `contacts.json` in the application's base directory. The file is automatically created on first run and includes:

```json
[
  {
    "Id": 1,
    "Name": "John Doe",
    "Phone": "+1234567890",
    "Email": "john@example.com",
    "CreatedAt": "2026-02-23T10:30:00"
  }
]
```

## Validation

The application includes comprehensive data validation:

- **Name**: Required field, cannot be empty or whitespace
- **Phone**: Required field, must contain only digits and optional '+'
- **Email**: Required field, must contain '@' and '.' symbols

## Design Patterns

### Command Pattern
Encapsulates user actions as command objects, providing:
- **Extensibility**: Easy to add new commands without modifying existing code
- **Testability**: Each command can be unit tested independently
- **Maintainability**: Clear separation of concerns
- **Flexibility**: Commands can be configured at runtime

### Repository Pattern
Abstracts data access logic, enabling:
- **Testability**: Easy mocking for unit tests
- **Flexibility**: Can switch storage implementations
- **Separation**: Business logic separated from data access

### Dependency Injection
Services receive dependencies through constructors, promoting:
- **Loose Coupling**: Components depend on abstractions
- **Testability**: Easy to inject mock dependencies
- **Flexibility**: Runtime configuration of implementations

## Error Handling

The application includes robust error handling:
- Invalid user input validation
- File I/O error handling
- Graceful handling of missing or corrupted data files
- User-friendly error messages

## Future Enhancements

Potential improvements for future versions:
- [ ] CSV export functionality
- [ ] Contact grouping and categories
- [ ] Advanced search filters
- [ ] Contact import from other formats
- [ ] Web API version
- [ ] Database storage option
- [ ] Contact history/audit trail

## Contributing

1. Fork the repository
2. Create a feature branch
3. Implement your changes
4. Add tests for new functionality
5. Submit a pull request
