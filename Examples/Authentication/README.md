# Conspectre Example - User Management System

This example demonstrates how to use the Conspectre framework to build a terminal-based user management application with authentication.

## Features

- **Authentication System**: Simple admin login (admin/admin)
- **User List Management**: Browse through a list of users with navigation
- **User Details**: Drill down into individual user information
- **Interactive UI**: Rich terminal interface with keyboard navigation
- **Toast Notifications**: User feedback through toast messages

## How to Run

1. Navigate to the Example directory:
   ```bash
   cd Example
   ```

2. Build and run the application:
   ```bash
   dotnet run
   ```

## Usage

### Login
- Start the application and you'll see the login screen
- Use the credentials: **admin** / **admin**
- Use `TAB` to switch between username and password fields
- Press `ENTER` to login

### User List
- After login, you'll see a list of users
- Use `↑` and `↓` arrow keys to navigate through users
- Press `ENTER` to view detailed information about a selected user
- Press `L` to logout
- Press `ESC` to go back

### User Details
- View comprehensive user information
- Press `E` to simulate editing (shows toast notification)
- Press `T` to toggle user active status
- Press `R` to simulate password reset
- Press `ESC` to go back to the user list

## Key Components

### Authentication Service
- `IAuthenticationService` / `AuthenticationService`: Handles user authentication
- Simple hardcoded admin credentials for demonstration

### User Service
- `IUserService` / `UserService`: Manages user data
- Contains sample user data for demonstration

### Pages
- `LoginPage`: Authentication interface with input handling
- `UserListPage`: Displays users in a table with navigation
- `UserDetailPage`: Shows detailed user information and actions

### Models
- `User`: Represents a user entity with properties like ID, username, email, role, etc.

## Framework Features Demonstrated

1. **Page Navigation**: Stack-based navigation between login, list, and detail pages
2. **Input Handling**: Custom key bindings for different pages
3. **Dependency Injection**: Services injected into pages
4. **Toast Notifications**: Success, error, and info messages
5. **Rich UI Components**: Tables, panels, grids, and markup formatting
6. **State Management**: Maintaining user selection and authentication state

## Customization

You can extend this example by:
- Adding real database integration
- Implementing proper authentication (JWT, OAuth, etc.)
- Adding user creation/editing functionality
- Including pagination for large user lists
- Adding search and filtering capabilities
- Implementing role-based access control