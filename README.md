# ExplainThisCodeAgent

[![.NET](https://img.shields.io/badge/.NET-10.0-blue)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/React-19.2.0-blue)](https://reactjs.org/)
[![License](https://img.shields.io/badge/License-MIT-green)](LICENSE)

A full-stack web application that leverages AI to explain code snippets. Built with modern technologies and clean architecture principles.

## Features

- **AI-Powered Code Explanations**: Uses Ollama cloud API to generate detailed code explanations in Markdown format
- **Multiple Detail Levels**: Choose from short, medium, or deep explanations
- **Multi-Language Support**: Supports C#, JavaScript, TypeScript, Python, Java, and SQL
- **Clean Architecture**: Follows SOLID principles with clear separation of concerns
- **Modern UI**: Responsive React interface with fast Vite build
- **API-First Design**: RESTful API with OpenAPI documentation

## Tech Stack

### Backend
- **Framework**: ASP.NET Core (.NET 10)
- **Architecture**: Clean Architecture (Domain -> Application -> Infrastructure -> API)
- **AI Integration**: Ollama Cloud API with Bearer token authentication
- **Patterns**: Dependency Injection, Async/Await, Cancellation Tokens

### Frontend
- **Framework**: React 19
- **Build Tool**: Vite
- **Styling**: Custom CSS with dark/light theme support

##  Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/) (v18 or higher)
- [Git](https://git-scm.com/)
- Ollama API Key (sign up at [ollama.com](https://ollama.com))

##  Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/jsrinivasangit/ExplainThisCodeAgent.git
   cd ExplainThisCodeAgent
   ```

2. **Backend Setup**
   ```bash
   # Navigate to API project
   cd src/ExplainThisCode.Api
   
   # Update appsettings.json with your Ollama API key
   # Edit the "ApiKey" field in appsettings.json
   
   # Run the backend
   dotnet run
   ```
   The API will be available at `http://localhost:5026`

3. **Frontend Setup**
   ```bash
   # In a new terminal, navigate to UI directory
   cd ui
   
   # Install dependencies
   npm install
   
   # Start development server
   npm run dev
   ```
   The UI will be available at `http://localhost:5173`

##  Usage

1. Open the application in your browser
2. Select your programming language
3. Choose explanation depth (short/medium/deep)
4. Paste your code snippet
5. Add optional context
6. Click "Explain" to get AI-generated analysis

The explanation includes:
- Summary
- What the code does
- How it works
- Issues and edge cases
- Improvements
- Suggested tests

##  Architecture

This project follows **Clean Architecture** principles:

```
ExplainThisCodeAgent/
├── Domain/           # Core business entities and rules
├── Application/      # Use cases and business logic
├── Infrastructure/   # External concerns (AI API, HTTP clients)
├── API/             # REST API endpoints
└── UI/              # React frontend
```

### Key Design Patterns
- **Dependency Inversion**: Abstractions in Application, implementations in Infrastructure
- **Single Responsibility**: Each class has one clear purpose
- **SOLID Principles**: Interface segregation, open/closed principle
- **Async Programming**: Proper async/await with cancellation support
