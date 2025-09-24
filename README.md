# Real-Time Chat and Collaboration App

A modern real-time chat and collaboration application built with ASP.NET Core and React.

## 🚀 Features

### 🔐 Authentication & Authorization
- JWT-based authentication system
- User registration and login
- Role-based access control (Admin, Moderator, User)
- Secure password hashing with BCrypt

### 👤 User Profiles
- Complete user profile management
- Profile picture upload and deletion
- Bio and personal information
- Password change functionality

### 💬 Real-Time Chat Infrastructure
- SignalR infrastructure ready for real-time messaging
- Authentication-integrated chat hubs
- Scalable real-time communication setup

### 🛡️ Security Features
- JWT token authentication
- Protected API endpoints
- Role-based route protection
- Secure file upload handling
- CORS configuration for secure cross-origin requests

## 🛠️ Technology Stack

### Backend
- **ASP.NET Core 8.0** - Web API framework
- **Entity Framework Core 9.0.9** - Database ORM with SQL Server
- **SignalR 1.2.0** - Real-time communication
- **JWT Bearer Authentication 8.0.11** - Token-based auth
- **BCrypt.Net-Next 4.0.3** - Password hashing
- **SQL Server Express** - Production database

### Frontend
- **React 18** with TypeScript
- **React Router DOM** - Client-side routing
- **React Bootstrap** - UI components
- **Axios** - HTTP client
- **Bootstrap 5** - CSS framework

## 📦 Prerequisites

- **.NET 8.0 SDK**
- **Node.js** (v16 or higher)
- **SQL Server Express** (or SQL Server)
- **Visual Studio Code** or **Visual Studio**

## 🔧 Setup Instructions

### 1. Clone the Repository
```bash
git clone <repository-url>
cd "real_time_chat_collaboration app"
```

### 2. Backend Setup
```bash
cd backend

# Configure database connection
cp appsettings.example.json appsettings.json
# Edit appsettings.json with your database connection string and JWT secret

# Install dependencies (automatically restored)
dotnet restore

# Run database migrations
dotnet ef database update

# Start the backend server
dotnet run
```
Backend will be available at: `http://localhost:5209`

### 3. Frontend Setup
```bash
cd frontend

# Install dependencies
npm install

# Configure environment variables
cp .env.example .env
# Edit .env if needed (default settings should work)

# Start the development server
npm start
```
Frontend will be available at: `http://localhost:3000`

## 👤 Default Admin Account



## 📚 API Documentation

When running in development mode:
- **Swagger UI**: `http://localhost:5209/swagger`
- **API Base URL**: `http://localhost:5209/api`

### Key Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - User login
- `GET /api/auth/me` - Get current user info
- `GET /api/auth/check-username/{username}` - Check username availability
- `GET /api/auth/check-email/{email}` - Check email availability

### User Profile
- `GET /api/userprofile` - Get user profile
- `PUT /api/userprofile` - Update user profile
- `POST /api/userprofile/upload-picture` - Upload profile picture
- `DELETE /api/userprofile/delete-picture` - Delete profile picture
- `PUT /api/userprofile/change-password` - Change password

### Admin (Admin role required)
- `GET /api/admin/users` - Get all users
- `PUT /api/admin/users/{id}/role` - Update user role
- `DELETE /api/admin/users/{id}` - Delete user

### Real-Time Features (SignalR Hub)
- `/chatHub` - WebSocket connection for real-time chat
  - `SendMessage(message)` - Send chat message
  - `ReceiveMessage(username, message, timestamp)` - Receive messages
  - `UserJoined(username)` - User join notifications
  - `UserLeft(username)` - User leave notifications
  - `UpdateOnlineUsers(users)` - Online users list updates

## 🗂️ Project Structure

```
├── backend/                 # ASP.NET Core Web API
│   ├── Controllers/         # API controllers
│   ├── Models/             # Entity models
│   ├── DTOs/               # Data transfer objects
│   ├── Services/           # Business logic services
│   ├── Data/               # Database context and migrations
│   ├── Hubs/               # SignalR hubs
│   └── wwwroot/uploads/    # User uploaded files (excluded from Git)
├── frontend/               # React TypeScript application
│   ├── src/
│   │   ├── components/     # React components
│   │   ├── contexts/       # React contexts (Auth, etc.)
│   │   ├── services/       # API service layer
│   │   └── types/          # TypeScript type definitions
│   └── public/             # Static assets
└── README.md
```
## 🎯 Current Features

### ✅ Completed
- [x] User authentication (Register/Login)
- [x] JWT token management
- [x] User profile management
- [x] Profile picture upload/delete
- [x] Role-based access control
- [x] Protected routes and API endpoints
- [x] SQL Server database integration
- [x] Responsive React UI with Bootstrap
- [x] Admin panel access

### 🚧 Ready for Extension
- [ ] Real-time chat implementation
- [ ] Chat rooms and direct messaging
- [ ] File sharing in chats
- [ ] User presence indicators
- [ ] Push notifications

## 🔒 Security Features

- **JWT Authentication** with configurable expiry
- **Password Hashing** using BCrypt with salt rounds
- **Role-based Authorization** policies
- **Input Validation** on all API endpoints
- **File Upload Security** with type and size validation
- **CORS Configuration** for secure cross-origin requests
- **SQL Injection Protection** via Entity Framework parameterized queries

## 🔧 Development

### Environment Configuration

**Backend (`appsettings.json`)**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your SQL Server connection string"
  },
  "JwtSettings": {
    "SecretKey": "Your secure JWT secret key",
    "ExpiryMinutes": 60
  }
}
```

**Frontend (`.env`)**:
```env
REACT_APP_API_URL=http://localhost:5209/api
```

### Database Migrations
```bash
# Create new migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Remove last migration
dotnet ef migrations remove
```

## 🎨 UI Features

- **Responsive Design** - Works on desktop, tablet, and mobile
- **Bootstrap Components** - Professional UI components
- **Profile Pictures** - Circular profile images with fallback initials
- **Navigation** - Clean navigation with user dropdown
- **Dashboard** - Overview of user information and features
- **Forms** - Validated forms for registration, login, and profile updates

## 🧪 Testing

### Manual Testing Checklist
- [ ] User registration with validation
- [ ] User login with correct/incorrect credentials
- [ ] Profile picture upload and display
- [ ] Profile information updates
- [ ] Password changes
- [ ] Admin panel access
- [ ] Protected route navigation

## 🐛 Troubleshooting

### Common Issues

1. **Database Connection Errors**
   - Ensure SQL Server Express is running
   - Verify connection string in `appsettings.json`
   - Check if database exists (`dotnet ef database update`)

2. **API Connection Issues**
   - Verify backend is running on port 5209
   - Check CORS settings in backend
   - Confirm API URL in frontend `.env` file

3. **Profile Pictures Not Loading**
   - Check static file serving is enabled
   - Verify uploads directory permissions
   - Check image URL resolution in browser dev tools

4. **JWT Token Issues**
   - Check JWT secret key configuration
   - Verify token expiry settings
   - Clear browser localStorage if needed

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

## 🙏 Acknowledgments

- ASP.NET Core team for the excellent framework
- React team for the powerful frontend library
- SignalR for real-time communication capabilities
- Bootstrap for the responsive UI components
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.