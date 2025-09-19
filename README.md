# ProductosApp - Sistema de Gestión de Inventario

Sistema completo de gestión de productos e inventario desarrollado en ASP.NET Core 8.0 con Entity Framework Core y SQL Server.

## 🚀 Características

- ✅ **Gestión de Productos**: CRUD completo para productos
- ✅ **Gestión de Categorías**: Organización por categorías
- ✅ **API REST**: Endpoints para integración
- ✅ **Interfaz Web**: UI responsive con Bootstrap 5
- ✅ **Control de Stock**: Alertas automáticas de stock bajo
- ✅ **Documentación API**: Swagger/OpenAPI integrado
- ✅ **Validaciones**: Cliente y servidor
- ✅ **Codificación UTF-8**: Soporte completo para caracteres especiales

## 🛠️ Tecnologías

- **Framework**: ASP.NET Core 8.0
- **Base de Datos**: SQL Server / Azure SQL Database
- **ORM**: Entity Framework Core
- **Frontend**: Bootstrap 5, jQuery
- **API**: RESTful con Swagger
- **Despliegue**: Azure App Service
- **CI/CD**: GitHub Actions
- **Repositorio**: GitHub

## 🔧 Instalación Local

### 1. Clonar el repositorio
```bash
git clone https://github.com/[TU_USUARIO]/ProductosApp.git
cd ProductosApp
```

### 2. Configurar base de datos
```bash
# Ejecutar script SQL para crear la base de datos
sqlcmd -S "(localdb)\mssqllocaldb" -i "SQL/01_CrearTablas.sql"
```

### 3. Ejecutar aplicación
```bash
dotnet run
```

La aplicación estará disponible en:
- **Web**: https://localhost:5001
- **API**: https://localhost:5001/swagger

## 🌐 Despliegue en Azure

### GitHub + Azure (Recomendado)
Ver archivo `GITHUB_AZURE_SETUP.md` para configurar GitHub Actions con deploy automático a Azure.

### Deploy Manual a Azure
Ver archivo `DESPLIEGUE_AZURE.md` para instrucciones de despliegue manual.

## 📚 API Endpoints

### Productos
- `GET /api/ProductosApi` - Listar productos
- `POST /api/ProductosApi` - Crear producto
- `PUT /api/ProductosApi/{id}` - Actualizar producto
- `DELETE /api/ProductosApi/{id}` - Eliminar producto
- `GET /api/ProductosApi/stock-bajo` - Productos con stock bajo

### Categorías
- `GET /api/CategoriasApi` - Listar categorías
- `POST /api/CategoriasApi` - Crear categoría
- `PUT /api/CategoriasApi/{id}` - Actualizar categoría
- `DELETE /api/CategoriasApi/{id}` - Eliminar categoría

## 📁 Estructura del Proyecto

```
ProductosApp/
├── .github/workflows/   # GitHub Actions CI/CD
├── Controllers/         # Controladores MVC y API
├── Data/               # Contexto de Entity Framework
├── Models/             # Modelos de datos
├── Views/              # Vistas Razor
├── wwwroot/            # Archivos estáticos
├── SQL/                # Scripts de base de datos
├── azure-pipelines.yml # Pipeline Azure DevOps (alternativo)
└── GITHUB_AZURE_SETUP.md # Guía configuración GitHub
```

## 🔄 CI/CD con GitHub Actions

El proyecto incluye un workflow completo de GitHub Actions:

### ✨ Características del Pipeline
- **🔨 Build automático** en cada push
- **🧪 Tests unitarios** con cobertura
- **🔒 Security scanning** automático
- **🚀 Deploy automático a Dev** desde `develop`
- **🎯 Deploy a Prod** con aprobación manual desde `main`
- **⚡ Performance testing** básico
- **🔍 Smoke tests** post-deployment

### 📋 Workflow Triggers
```yaml
on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main ]
```

### 🌍 Environments
- **Development**: Deploy automático desde `develop`
- **Production**: Deploy con aprobación manual desde `main`
