# url-shortener-
# 🔗 URL Shortener Service

A modern, full-stack URL shortening service built with ASP.NET Core and Vue.js, featuring Docker containerization and automated CI/CD deployment.

## ✨ Features

### Core Functionality
- ⚡ Fast URL shortening with unique code generation
- 🔄 Automatic redirection to original URLs
- 📊 Click tracking and statistics
- 📝 URL history management with search and filtering
- 🗑️ Delete URLs you no longer need
- ✅ Input validation and error handling

### Technical Features
- 🐳 Fully Dockerized application
- 🚀 CI/CD pipeline with GitHub Actions
- 📦 Multi-stage Docker builds for optimized images
- 🎨 Responsive Vue.js frontend
- 🔒 RESTful API with ASP.NET Core
- 💾 SQL Server database with Entity Framework Core
- ✅ Unit and integration testing
- 📱 Mobile-friendly design

## 🛠️ Technology Stack

### Backend
- **Framework:** ASP.NET Core 8.0
- **Database:** SQL Server 2022
- **ORM:** Entity Framework Core
- **Testing:** xUnit
- **API Documentation:** Swagger/OpenAPI

### Frontend
- **Framework:** Vue 3 (Composition API)
- **Build Tool:** Vite
- **HTTP Client:** Axios
- **Styling:** Custom CSS with gradients
- **Testing:** Vitest

### DevOps
- **Containerization:** Docker & Docker Compose
- **CI/CD:** GitHub Actions
- **Hosting:** Render.com (or your choice)
- **Container Registry:** Docker Hub

## 📋 Prerequisites

- .NET 8.0 SDK
- Node.js 18+
- Docker Desktop
- SQL Server 2022 (for local development)
- Git

## 🚀 Quick Start

### Option 1: Run with Docker (Recommended)
```bash
# Clone the repository
git clone https://github.com/YOUR-USERNAME/url-shortener.git
cd url-shortener

# Start all services
docker-compose up --build

# Access the application
# Frontend: http://localhost:3000
# Backend API: http://localhost:8080
# Swagger: http://localhost:8080/swagger
```

### Option 2: Run Locally (Development)

#### Backend
```bash
cd UrlShortener.API
dotnet restore
dotnet ef database update
dotnet run
```

#### Frontend
```bash
cd url-shortener-ui
npm install
npm run dev
```

## 📁 Project Structure
```
url-shortener/
├── UrlShortener.API/           # Backend API
│   ├── Controllers/            # API endpoints
│   ├── Services/               # Business logic
│   ├── Models/                 # Data models
│   ├── Data/                   # Database context
│   ├── DTOs/                   # Data transfer objects
│   └── Migrations/             # Database migrations
│
├── url-shortener-ui/           # Frontend Vue app
│   ├── src/
│   │   ├── components/         # Vue components
│   │   ├── assets/             # Styles and images
│   │   ├── App.vue             # Root component
│   │   └── main.js             # Entry point
│   ├── Dockerfile              # Frontend container
│   └── nginx.conf              # Web server config
│
├── Dockerfile                  # Backend container
├── docker-compose.yml          # Multi-container setup
├── .github/workflows/          # CI/CD pipelines
└── README.md
```

## 🔌 API Endpoints

### URL Management
- `POST /api/urls/shorten` - Create shortened URL
- `GET /api/urls` - Get all URLs
- `GET /api/urls/{shortCode}/stats` - Get URL statistics
- `GET /api/urls/{id}` - Get URL by ID
- `DELETE /api/urls/{shortCode}` - Delete URL

### Redirection
- `GET /{shortCode}` - Redirect to original URL
- `GET /preview/{shortCode}` - Preview URL without redirect

## 🧪 Testing

### Run Backend Tests
```bash
cd UrlShortener.API.Tests
dotnet test
```

### Run Frontend Tests
```bash
cd url-shortener-ui
npm run test:unit
```

## 🐳 Docker Commands
```bash
# Build images
docker-compose build

# Start services
docker-compose up

# Start in background
docker-compose up -d

# Stop services
docker-compose down

# View logs
docker-compose logs -f

# Rebuild and start
docker-compose up --build
```

## 🔧 Configuration

### Backend Configuration
Edit `UrlShortener.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your-SQL-Server-Connection-String"
  }
}
```

### Frontend Configuration
Create `url-shortener-ui/.env`:
```env
VITE_API_URL=http://localhost:8080
```

## 📊 Database Schema

### Urls Table
| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary key (auto-increment) |
| OriginalUrl | nvarchar(2048) | The original long URL |
| ShortCode | nvarchar(10) | Unique short code |
| CreatedAt | datetime2 | Creation timestamp |
| ClickCount | int | Number of clicks |

## 🚀 Deployment

### Automated Deployment (CI/CD)
Push to `main` branch triggers automatic deployment:
1. GitHub Actions runs tests
2. Builds Docker images
3. Pushes to Docker Hub
4. Deploys to production

### Manual Deployment
```bash
# Build production images
docker build -t your-dockerhub-username/url-shortener-api:latest .
docker build -t your-dockerhub-username/url-shortener-ui:latest ./url-shortener-ui

# Push to Docker Hub
docker push your-dockerhub-username/url-shortener-api:latest
docker push your-dockerhub-username/url-shortener-ui:latest
```

## 🎯 Features Roadmap

- [ ] User authentication and authorization
- [ ] Custom short code creation
- [ ] URL expiration dates
- [ ] QR code generation
- [ ] Analytics dashboard
- [ ] Rate limiting
- [ ] Redis caching
- [ ] Microservices architecture

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👤 Author

**Your Name**
- GitHub: [@YOUR-USERNAME](https://github.com/YOUR-USERNAME)

## 🙏 Acknowledgments

- Built as part of AMD201 course assignment
- Inspired by Bitly and TinyURL
- Thanks to the ASP.NET Core and Vue.js communities

---

**⭐ Star this repo if you find it helpful!**"# url-shortener" 
