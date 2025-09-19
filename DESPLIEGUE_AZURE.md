# Instrucciones para Desplegar ProductosApp en Azure

## Archivos Preparados para Despliegue

✅ **ProductosApp-Azure.zip** - Aplicación compilada lista para Azure App Service
✅ **SQL/03_Azure_Setup.sql** - Script para configurar Azure SQL Database
✅ **appsettings.Production.json** - Configuración para producción

## Paso 1: Crear Azure SQL Database

1. **Ir al Portal de Azure** (https://portal.azure.com)
2. **Crear un SQL Database:**
   - Buscar "SQL Database" y hacer clic en "Crear"
   - **Subscription**: Seleccionar tu suscripción
   - **Resource Group**: Crear nuevo o usar existente
   - **Database Name**: `ProductosAppDB`
   - **Server**: Crear nuevo servidor SQL
     - **Server Name**: `productosapp-server-[tu-nombre]`
     - **Admin Login**: `productosapp-admin`
     - **Password**: [Crear contraseña segura]
     - **Location**: Seleccionar región más cercana
   - **Pricing Tier**: Basic (para desarrollo) o Standard (para producción)
   - Hacer clic en "Review + Create"

3. **Configurar Firewall:**
   - Una vez creada la base de datos, ir a "Set Server Firewall"
   - Agregar tu IP actual
   - Habilitar "Allow Azure services to access server"

4. **Ejecutar Script SQL:**
   - Usar SQL Server Management Studio, Azure Data Studio o Query Editor
   - Conectar a la base de datos usando las credenciales creadas
   - Ejecutar el archivo `SQL/03_Azure_Setup.sql`

## Paso 2: Crear Azure App Service

1. **Crear App Service:**
   - Buscar "App Service" y hacer clic en "Crear"
   - **Subscription**: Tu suscripción
   - **Resource Group**: Usar el mismo del SQL Database
   - **Name**: `productosapp-[tu-nombre]`
   - **Runtime Stack**: .NET 8 (LTS)
   - **Operating System**: Windows
   - **Region**: Misma región que SQL Database
   - **Pricing Plan**: F1 (Gratis) para desarrollo, S1+ para producción
   - Hacer clic en "Review + Create"

## Paso 3: Configurar Variables de Entorno

1. **En el App Service creado:**
   - Ir a "Configuration" → "Application Settings"
   - Agregar las siguientes variables:

```
ASPNETCORE_ENVIRONMENT = Production

DefaultConnection = Server=tcp:[nombre-servidor].database.windows.net,1433;Initial Catalog=ProductosAppDB;Persist Security Info=False;User ID=[usuario];Password=[contraseña];MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

**Reemplazar:**
- `[nombre-servidor]`: Nombre de tu servidor SQL
- `[usuario]`: Usuario admin del SQL Server
- `[contraseña]`: Contraseña del SQL Server

2. **Guardar la configuración**

## Paso 4: Desplegar la Aplicación

### Opción A: Deployment Center (Recomendado)
1. En el App Service, ir a "Deployment Center"
2. Seleccionar "Local Git" o "ZIP Deploy"
3. Si usas ZIP Deploy:
   - Subir el archivo `ProductosApp-Azure.zip`
   - La aplicación se desplegará automáticamente

### Opción B: Kudu (Alternativo)
1. Ir a `https://[nombre-app].scm.azurewebsites.net`
2. Ir a "Tools" → "ZIP Push Deploy"
3. Arrastrar el archivo `ProductosApp-Azure.zip`

### Opción C: Visual Studio (Si tienes VS)
1. Clic derecho en el proyecto → "Publish"
2. Seleccionar "Azure App Service"
3. Seleccionar tu App Service creado
4. Hacer clic en "Publish"

## Paso 5: Verificar el Despliegue

1. **Acceder a la aplicación:**
   - URL: `https://[nombre-app].azurewebsites.net`

2. **Verificar funcionalidades:**
   - ✅ Página principal carga correctamente
   - ✅ Lista de productos funciona
   - ✅ CRUD de productos y categorías
   - ✅ API Swagger: `https://[nombre-app].azurewebsites.net/swagger`

3. **Probar API:**
   ```
   GET https://[nombre-app].azurewebsites.net/api/ProductosApi
   GET https://[nombre-app].azurewebsites.net/api/CategoriasApi
   ```

## Troubleshooting

### Error de Conexión a Base de Datos
- Verificar que la cadena de conexión sea correcta
- Comprobar configuración del firewall en SQL Server
- Revisar logs en App Service: "Log Stream"

### Error 500
- Verificar logs en "Log Stream"
- Comprobar que todas las variables de entorno estén configuradas
- Revisar que el script SQL se ejecutó correctamente

### Problemas de Codificación
- Verificar que los datos se insertaron con codificación UTF-8
- Usar el endpoint `/api/ProductosApi/corregir-codificacion` si es necesario

## Costos Estimados (USD/mes)

- **SQL Database Basic**: ~$5/mes
- **App Service F1 (Free)**: $0/mes
- **App Service S1 (Standard)**: ~$15/mes

## URLs de la Aplicación

Una vez desplegada:
- **Aplicación Web**: `https://[nombre-app].azurewebsites.net`
- **API Swagger**: `https://[nombre-app].azurewebsites.net/swagger`
- **API Productos**: `https://[nombre-app].azurewebsites.net/api/ProductosApi`
- **API Categorías**: `https://[nombre-app].azurewebsites.net/api/CategoriasApi`

## Características de la Aplicación Desplegada

✅ **Frontend Web**: Interfaz completa para gestión de productos y categorías
✅ **API REST**: Endpoints para integración con otras aplicaciones
✅ **Swagger UI**: Documentación interactiva de la API
✅ **Base de Datos**: Azure SQL Database con datos de ejemplo
✅ **Codificación UTF-8**: Soporte completo para caracteres especiales
✅ **Responsive Design**: Compatible con dispositivos móviles
✅ **Gestión de Stock**: Alertas automáticas de stock bajo
✅ **Validaciones**: Validación de datos del lado cliente y servidor

¡Tu aplicación ProductosApp estará lista en Azure! 🚀