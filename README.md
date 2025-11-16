# AiCademy 🎓🤖

An educational platform for introducing programming and artificial intelligence, designed for interactive and self-paced learning.

### 📋 About the Project

AiCademy is a modern educational course that enables students to master the fundamentals of programming and artificial intelligence through an intuitive and interactive approach. The platform was developed to provide a quality educational foundation that will help students in their further academic and professional development.

### 🤖 Virtual Assistant

Personalized learning support
Real-time answers to questions
Help with problem-solving

### 🛠️ Technologies

### Backend

- ASP.NET Core - Web application framework 
- C# - Primary programming language
- Entity Framework Core - ORM for database management
- REST API - RESTful controllers for API endpoints

### AI Integration

- Google Gemini AI - Virtual assistant and intelligent tutoring system

### Frontend

- HTML5 - Structure and content
- JavaScript - Interactive functionality and dynamic content
- CSS - Styling and responsive design

### 🚀 Installation

Prerequisites

- .NET 6.0 SDK or later
- SQL Server (or your preferred database)
- Google Gemini API Key

Setup steps 
```bash
# Clone the repository
git clone https://github.com/Andrej123a/AiCademy.git

# Navigate to the project directory
cd AiCademy

# Restore NuGet packages
dotnet restore

# Update database connection string in appsettings.json
# Add your Gemini API key to appsettings.json or user secrets

# Apply database migrations
dotnet ef database update

# Run the application
dotnet run
```

### 💻 Usage

- Navigate to https://localhost:5001 (or your configured port) in your web browser
- Create an account or log in
- Browse available courses and lessons
- Complete interactive quizzes to test your knowledge
- Use the AI-powered virtual assistant for help and guidance

### 🏗️ Architecture

- MVC Pattern - Clean separation of concerns
- RESTful API - Standard HTTP methods for CRUD operations
- Entity Framework Core - Code-first database approach
- Gemini AI Integration - Real-time intelligent assistance
