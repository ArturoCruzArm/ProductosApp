# ProductosApp - Sistema de Gestión de Inventario

Sistema de gestión de productos e inventario para desarrollo local desarrollado en ASP.NET Core 8.0.

## 🚀 Características

- ✅ **Gestión de Productos**: CRUD completo
- ✅ **Gestión de Categorías**: Organización por categorías
- ✅ **API REST**: Endpoints con Swagger
- ✅ **Interfaz Web**: Bootstrap 5 responsive
- ✅ **Control de Stock**: Alertas de stock bajo
- ✅ **Base de Datos Local**: SQL Server LocalDB
- ✅ **Datos de Ejemplo**: Productos y categorías incluidos

## 🛠️ Tecnologías

- **Framework**: ASP.NET Core 8.0
- **Base de Datos**: SQL Server LocalDB
- **ORM**: Entity Framework Core
- **Frontend**: Bootstrap 5, jQuery
- **API**: RESTful con Swagger

## 🔧 Instalación Local

### 1. Requisitos
- .NET 8.0 SDK
- SQL Server LocalDB (incluido con Visual Studio)

### 2. Clonar el repositorio
```bash
git clone https://github.com/[TU_USUARIO]/ProductosApp.git
cd ProductosApp
```

### 3. Configurar base de datos
```bash
# Ejecutar script SQL para crear la base de datos
sqlcmd -S "(localdb)\mssqllocaldb" -i "SQL/01_CrearTablas.sql"
```

### 4. Ejecutar aplicación
```bash
dotnet run
```

### 5. Acceder a la aplicación
- **Aplicación Web**: https://localhost:5001
- **API Swagger**: https://localhost:5001/swagger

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
├── Controllers/         # Controladores MVC y API
├── Data/               # Contexto de Entity Framework
├── Models/             # Modelos de datos
├── Views/              # Vistas Razor
├── wwwroot/            # Archivos estáticos (CSS, JS, librerías)
├── SQL/                # Scripts de base de datos
└── README.md           # Documentación del proyecto
```

## 🗄️ Base de Datos

### Tablas Principales
- **Categorias**: Gestión de categorías de productos
- **Productos**: Inventario de productos con stock y precios

### Datos de Ejemplo
El proyecto incluye datos iniciales:
- 5 categorías (Electrónicos, Ropa, Hogar, Deportes, Libros)
- 12 productos de ejemplo con stock y precios

## 🔧 Desarrollo

### Comandos Útiles
```bash
# Ejecutar en modo desarrollo (con hot reload)
dotnet watch run

# Compilar el proyecto
dotnet build

# Limpiar archivos de compilación
dotnet clean

# Restaurar paquetes NuGet
dotnet restore
```

### Puertos por defecto
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001

## 🛠️ Características Técnicas

- **Responsive Design**: Compatible con dispositivos móviles
- **Validación**: Validación del lado cliente y servidor
- **CRUD Completo**: Crear, leer, actualizar y eliminar
- **Stock Management**: Control automático de inventario
- **API RESTful**: Endpoints para integración externa
- **UTF-8 Support**: Soporte completo para caracteres especiales

## 📸 Capturas de Pantalla

### Gestión de Productos
- Lista de productos con paginación
- Formularios de crear/editar productos
- Vista detallada de cada producto
- Alertas de stock bajo

### Gestión de Categorías
- CRUD completo de categorías
- Relación con productos
- Estadísticas por categoría

### API Documentation
- Swagger UI integrado
- Endpoints documentados
- Pruebas de API en tiempo real

## 🤝 Contribución

1. Fork el proyecto
2. Crear rama feature (`git checkout -b feature/nueva-funcionalidad`)
3. Commit cambios (`git commit -m 'Agregar nueva funcionalidad'`)
4. Push a la rama (`git push origin feature/nueva-funcionalidad`)
5. Crear Pull Request

## 📄 Licencia

Este proyecto es de código abierto y está disponible bajo la [Licencia MIT](LICENSE).
