# Configuración de Azure DevOps para ProductosApp

Esta guía te ayudará a configurar Azure DevOps para tu proyecto ProductosApp con CI/CD automático.

## 📋 Prerrequisitos

- Cuenta de Azure con suscripción activa
- Organización de Azure DevOps
- Permisos de administrador en Azure DevOps

## 🚀 Paso 1: Crear Proyecto en Azure DevOps

1. **Ir a Azure DevOps** (https://dev.azure.com)
2. **Crear nuevo proyecto:**
   - Nombre: `ProductosApp`
   - Descripción: `Sistema de Gestión de Inventario`
   - Visibilidad: `Private`
   - Version Control: `Git`
   - Work Item Process: `Agile`

## 📂 Paso 2: Subir Código al Repositorio

### Opción A: Desde línea de comandos
```bash
# En el directorio del proyecto ProductosApp
git add .
git commit -m "Initial commit - ProductosApp sistema de inventario"

# Configurar remote de Azure DevOps
git remote add origin https://[organization]@dev.azure.com/[organization]/ProductosApp/_git/ProductosApp

# Push inicial
git push -u origin main
```

### Opción B: Desde Visual Studio
1. Abrir proyecto en Visual Studio
2. Ir a **Team Explorer**
3. Conectar a Azure DevOps
4. Push del código al repositorio

## 🔧 Paso 3: Configurar Service Connections

1. **En Azure DevOps, ir a:**
   - Project Settings → Service connections

2. **Crear Azure Resource Manager connection:**
   - Connection name: `Azure-Subscription`
   - Subscription: Seleccionar tu suscripción
   - Resource group: Crear o seleccionar grupo de recursos
   - Otorgar permisos necesarios

## 🏗️ Paso 4: Configurar Pipeline Variables

1. **Ir a Pipelines → Library**
2. **Crear Variable Group: `ProductosApp-Variables`**

### Variables Requeridas:

#### Conexiones y Servicios
```
azureServiceConnection: Azure-Subscription
```

#### Desarrollo (Development)
```
appServiceNameDev: productosapp-dev-[tu-nombre]
sqlServerNameDev: productosapp-dev-sql.database.windows.net
sqlUsernameDev: productosapp-admin
sqlPasswordDev: [contraseña-segura] (marcar como secreta)
connectionStringDev: Server=tcp:productosapp-dev-sql.database.windows.net,1433;Initial Catalog=ProductosAppDB;User ID=productosapp-admin;Password=[contraseña];Encrypt=True;
```

#### Producción (Production)
```
appServiceNameProd: productosapp-prod-[tu-nombre]
sqlServerNameProd: productosapp-prod-sql.database.windows.net
sqlUsernameProd: productosapp-admin
sqlPasswordProd: [contraseña-segura] (marcar como secreta)
connectionStringProd: Server=tcp:productosapp-prod-sql.database.windows.net,1433;Initial Catalog=ProductosAppDB;User ID=productosapp-admin;Password=[contraseña];Encrypt=True;
```

## 🗄️ Paso 5: Crear Recursos de Azure

### Desarrollo
```bash
# Crear Resource Group
az group create --name ProductosApp-Dev --location "East US"

# Crear SQL Server
az sql server create --name productosapp-dev-sql --resource-group ProductosApp-Dev --location "East US" --admin-user productosapp-admin --admin-password [contraseña]

# Crear SQL Database
az sql db create --resource-group ProductosApp-Dev --server productosapp-dev-sql --name ProductosAppDB --service-objective Basic

# Crear App Service Plan
az appservice plan create --name ProductosApp-Dev-Plan --resource-group ProductosApp-Dev --sku F1

# Crear App Service
az webapp create --resource-group ProductosApp-Dev --plan ProductosApp-Dev-Plan --name productosapp-dev-[tu-nombre] --runtime "DOTNET|8.0"
```

### Producción
```bash
# Crear Resource Group
az group create --name ProductosApp-Prod --location "East US"

# Crear SQL Server
az sql server create --name productosapp-prod-sql --resource-group ProductosApp-Prod --location "East US" --admin-user productosapp-admin --admin-password [contraseña]

# Crear SQL Database
az sql db create --resource-group ProductosApp-Prod --server productosapp-prod-sql --name ProductosAppDB --service-objective S1

# Crear App Service Plan
az appservice plan create --name ProductosApp-Prod-Plan --resource-group ProductosApp-Prod --sku S1

# Crear App Service
az webapp create --resource-group ProductosApp-Prod --plan ProductosApp-Prod-Plan --name productosapp-prod-[tu-nombre] --runtime "DOTNET|8.0"
```

## 🔄 Paso 6: Configurar Pipeline

1. **Ir a Pipelines → Pipelines**
2. **Crear nuevo pipeline:**
   - Seleccionar **Azure Repos Git**
   - Seleccionar repositorio **ProductosApp**
   - Seleccionar **Existing Azure Pipelines YAML file**
   - Path: `/azure-pipelines.yml`

3. **Configurar Variables del Pipeline:**
   - Vincular Variable Group: `ProductosApp-Variables`

## 🌍 Paso 7: Configurar Environments

1. **Ir a Pipelines → Environments**

2. **Crear Environment: `ProductosApp-Dev`**
   - Tipo: No resources needed
   - Approval gates: Ninguno (automático)

3. **Crear Environment: `ProductosApp-Production`**
   - Tipo: No resources needed
   - Approval gates: Pre-deployment approvals
   - Approvers: Tu usuario + team leads

## 🚀 Paso 8: Configurar Branch Policies

1. **Ir a Repos → Branches**
2. **En rama `main`, configurar policies:**
   - ✅ Require a minimum number of reviewers: 1
   - ✅ Check for linked work items
   - ✅ Build validation: Seleccionar el pipeline
   - ✅ Automatically include code reviewers

## 📊 Paso 9: Flujo de Trabajo CI/CD

### Desarrollo
```
develop branch → Push → Build → Auto Deploy to Dev → Tests
```

### Producción
```
main branch → Push → Build → Manual Approval → Deploy to Prod → Smoke Tests
```

## 🔍 Paso 10: Verificar Despliegue

### URLs de la aplicación:
- **Dev**: `https://productosapp-dev-[tu-nombre].azurewebsites.net`
- **Prod**: `https://productosapp-prod-[tu-nombre].azurewebsites.net`

### Endpoints de verificación:
- **Health Check**: `/`
- **API Swagger**: `/swagger`
- **API Productos**: `/api/ProductosApi`
- **API Categorías**: `/api/CategoriasApi`

## 🛠️ Comandos Útiles

### Crear feature branch
```bash
git checkout -b feature/nueva-funcionalidad
git push -u origin feature/nueva-funcionalidad
```

### Merge a develop
```bash
git checkout develop
git merge feature/nueva-funcionalidad
git push origin develop
```

### Release a producción
```bash
git checkout main
git merge develop
git push origin main
```

## 🏷️ Versionado Automático

El pipeline automáticamente:
- ✅ Incrementa versión en cada build
- ✅ Crea tags de release
- ✅ Genera artifacts con número de versión
- ✅ Mantiene historial de deployments

## 📋 Checklist de Configuración

- [ ] Proyecto creado en Azure DevOps
- [ ] Código subido al repositorio
- [ ] Service connections configuradas
- [ ] Variables de pipeline configuradas
- [ ] Recursos de Azure creados (Dev + Prod)
- [ ] Pipeline YAML configurado
- [ ] Environments configurados
- [ ] Branch policies configuradas
- [ ] Primera ejecución exitosa
- [ ] URLs verificadas funcionando

## 🔧 Troubleshooting

### Error: "Service connection not found"
- Verificar que el service connection esté creado
- Comprobar permisos en la suscripción de Azure

### Error: "Database connection failed"
- Verificar firewall de SQL Server
- Comprobar cadenas de conexión
- Revisar credenciales de base de datos

### Error: "App Service deployment failed"
- Verificar configuración de App Service
- Comprobar que el runtime es .NET 8.0
- Revisar logs en Azure Portal

### Pipeline falla en tests
- Los tests son opcionales, el pipeline continuará
- Agregar proyecto de tests más adelante si es necesario

## 🎉 ¡Listo!

Tu aplicación ProductosApp ahora tiene:
- ✅ **CI/CD automático** con Azure DevOps
- ✅ **Despliegue a Dev** automático desde `develop`
- ✅ **Despliegue a Prod** con aprobación desde `main`
- ✅ **Monitoreo** y smoke tests
- ✅ **Versionado** automático
- ✅ **Rollback** capabilities

**URLs finales:**
- Dev: `https://productosapp-dev-[tu-nombre].azurewebsites.net`
- Prod: `https://productosapp-prod-[tu-nombre].azurewebsites.net`

¡Tu sistema de inventario está en la nube con DevOps profesional! 🚀