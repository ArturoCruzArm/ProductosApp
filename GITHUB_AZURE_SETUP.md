# 🚀 Configurar GitHub + Azure para ProductosApp

Esta guía te ayudará a configurar **GitHub** como repositorio de código con **GitHub Actions** para CI/CD automático hacia **Azure App Service**.

## 📋 Lo que tendrás al final

- ✅ **Código en GitHub** con historial completo
- ✅ **CI/CD automático** con GitHub Actions
- ✅ **Deploy a Azure** desde GitHub
- ✅ **Environments** Development y Production
- ✅ **Aprovaciones manuales** para producción
- ✅ **Tests y security scans** automáticos

## 🏗️ Paso 1: Crear Recursos en Azure

Primero necesitamos crear los recursos de Azure donde se desplegará la aplicación.

### 1.1 Crear Resource Groups
```bash
# Development
az group create --name ProductosApp-Dev --location "East US"

# Production
az group create --name ProductosApp-Prod --location "East US"
```

### 1.2 Crear SQL Servers y Databases
```bash
# Development SQL Server
az sql server create \
  --name productosapp-dev-sql \
  --resource-group ProductosApp-Dev \
  --location "East US" \
  --admin-user productosapp-admin \
  --admin-password [TU_CONTRASEÑA_SEGURA]

# Development Database
az sql db create \
  --resource-group ProductosApp-Dev \
  --server productosapp-dev-sql \
  --name ProductosAppDB \
  --service-objective Basic

# Production SQL Server
az sql server create \
  --name productosapp-prod-sql \
  --resource-group ProductosApp-Prod \
  --location "East US" \
  --admin-user productosapp-admin \
  --admin-password [TU_CONTRASEÑA_SEGURA]

# Production Database
az sql db create \
  --resource-group ProductosApp-Prod \
  --server productosapp-prod-sql \
  --name ProductosAppDB \
  --service-objective S1
```

### 1.3 Configurar Firewall SQL
```bash
# Permitir servicios de Azure
az sql server firewall-rule create \
  --resource-group ProductosApp-Dev \
  --server productosapp-dev-sql \
  --name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0

az sql server firewall-rule create \
  --resource-group ProductosApp-Prod \
  --server productosapp-prod-sql \
  --name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0
```

### 1.4 Crear App Services
```bash
# Development App Service Plan
az appservice plan create \
  --name ProductosApp-Dev-Plan \
  --resource-group ProductosApp-Dev \
  --sku F1 \
  --is-linux false

# Development App Service
az webapp create \
  --resource-group ProductosApp-Dev \
  --plan ProductosApp-Dev-Plan \
  --name productosapp-dev-[TU_NOMBRE] \
  --runtime "DOTNET|8.0"

# Production App Service Plan
az appservice plan create \
  --name ProductosApp-Prod-Plan \
  --resource-group ProductosApp-Prod \
  --sku S1 \
  --is-linux false

# Production App Service
az webapp create \
  --resource-group ProductosApp-Prod \
  --plan ProductosApp-Prod-Plan \
  --name productosapp-prod-[TU_NOMBRE] \
  --runtime "DOTNET|8.0"
```

### 1.5 Configurar App Settings
```bash
# Development
az webapp config appsettings set \
  --resource-group ProductosApp-Dev \
  --name productosapp-dev-[TU_NOMBRE] \
  --settings ASPNETCORE_ENVIRONMENT=Development

# Production
az webapp config appsettings set \
  --resource-group ProductosApp-Prod \
  --name productosapp-prod-[TU_NOMBRE] \
  --settings ASPNETCORE_ENVIRONMENT=Production
```

### 1.6 Configurar Connection Strings
```bash
# Development
az webapp config connection-string set \
  --resource-group ProductosApp-Dev \
  --name productosapp-dev-[TU_NOMBRE] \
  --connection-string-type SQLAzure \
  --settings DefaultConnection="Server=tcp:productosapp-dev-sql.database.windows.net,1433;Initial Catalog=ProductosAppDB;Persist Security Info=False;User ID=productosapp-admin;Password=[TU_CONTRASEÑA];MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

# Production
az webapp config connection-string set \
  --resource-group ProductosApp-Prod \
  --name productosapp-prod-[TU_NOMBRE] \
  --connection-string-type SQLAzure \
  --settings DefaultConnection="Server=tcp:productosapp-prod-sql.database.windows.net,1433;Initial Catalog=ProductosAppDB;Persist Security Info=False;User ID=productosapp-admin;Password=[TU_CONTRASEÑA];MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
```

## 📂 Paso 2: Crear Repositorio en GitHub

### 2.1 Crear repositorio en GitHub
1. Ir a [GitHub.com](https://github.com)
2. Crear nuevo repositorio:
   - **Nombre**: `ProductosApp`
   - **Descripción**: `Sistema de Gestión de Inventario - ASP.NET Core 8.0`
   - **Tipo**: Privado o Público (tu elección)
   - **NO inicializar** con README, .gitignore o license

### 2.2 Subir código al repositorio
```bash
# En el directorio ProductosApp
git remote add origin https://github.com/[TU_USUARIO]/ProductosApp.git
git branch -M main
git push -u origin main
```

## 🔐 Paso 3: Configurar Secrets y Variables en GitHub

### 3.1 Obtener Publish Profiles
```bash
# Development
az webapp deployment list-publishing-profiles \
  --name productosapp-dev-[TU_NOMBRE] \
  --resource-group ProductosApp-Dev \
  --xml

# Production
az webapp deployment list-publishing-profiles \
  --name productosapp-prod-[TU_NOMBRE] \
  --resource-group ProductosApp-Prod \
  --xml
```

### 3.2 Configurar Secrets en GitHub
1. **Ir al repositorio en GitHub**
2. **Settings → Secrets and variables → Actions**
3. **Agregar Repository secrets:**

```
AZURE_WEBAPP_PUBLISH_PROFILE_DEV
[Pegar contenido XML del publish profile de Development]

AZURE_WEBAPP_PUBLISH_PROFILE_PROD
[Pegar contenido XML del publish profile de Production]
```

### 3.3 Configurar Variables en GitHub
1. **En la misma página, ir a Variables**
2. **Agregar Repository variables:**

```
AZURE_WEBAPP_NAME_DEV = productosapp-dev-[TU_NOMBRE]
AZURE_WEBAPP_NAME_PROD = productosapp-prod-[TU_NOMBRE]
```

## 🗄️ Paso 4: Configurar Base de Datos

### 4.1 Ejecutar Scripts SQL
Usar Azure Data Studio, SSMS o Azure Portal Query Editor:

```sql
-- Conectar a la base de datos Development
-- Ejecutar el archivo SQL/03_Azure_Setup.sql

-- Conectar a la base de datos Production
-- Ejecutar el archivo SQL/03_Azure_Setup.sql
```

## 🌍 Paso 5: Configurar Environments en GitHub

### 5.1 Crear Environments
1. **Ir a Settings → Environments**
2. **Crear Environment: `Development`**
   - **No protection rules** (deploy automático)

3. **Crear Environment: `Production`**
   - **✅ Required reviewers**: Agregar tu usuario
   - **✅ Wait timer**: 0 minutes
   - **✅ Prevent self-review**: Unchecked (si eres el único reviewer)

## 🔄 Paso 6: Configurar Branch Protection

### 6.1 Proteger rama main
1. **Settings → Branches**
2. **Add rule para `main`:**
   - ✅ **Require a pull request before merging**
   - ✅ **Require status checks to pass**
   - ✅ **Require branches to be up to date**
   - ✅ **Require conversation resolution before merging**

## 🚀 Paso 7: Flujo de Trabajo

### 7.1 Development Workflow
```bash
# Crear rama de feature
git checkout -b feature/nueva-funcionalidad

# Hacer cambios y commit
git add .
git commit -m "feat: agregar nueva funcionalidad"

# Push a GitHub
git push origin feature/nueva-funcionalidad

# Crear Pull Request a develop (opcional)
# O merge directo a develop para auto-deploy
```

### 7.2 Production Workflow
```bash
# Cuando develop esté listo para producción
git checkout main
git merge develop

# Push para trigger producción (con aprobación manual)
git push origin main
```

## 📊 Paso 8: Monitoreo y URLs

### 8.1 URLs de la aplicación
- **Development**: `https://productosapp-dev-[TU_NOMBRE].azurewebsites.net`
- **Production**: `https://productosapp-prod-[TU_NOMBRE].azurewebsites.net`

### 8.2 Endpoints importantes
- **Health Check**: `/`
- **API Swagger**: `/swagger`
- **API Products**: `/api/ProductosApi`
- **API Categories**: `/api/CategoriasApi`

### 8.3 Monitoreo en GitHub
- **Actions → All workflows**: Ver estado de deployments
- **Environments**: Ver historial de deployments
- **Security → Code scanning**: Ver security scans

## 🛠️ Troubleshooting

### Error: "Publish profile secret not found"
- Verificar que los secrets estén configurados correctamente
- Regenerar publish profiles si es necesario

### Error: "Database connection failed"
- Verificar connection strings en App Service
- Comprobar firewall rules en SQL Server
- Verificar credenciales de base de datos

### Error: "GitHub Actions workflow failed"
- Revisar logs en la pestaña Actions
- Verificar que todas las variables estén configuradas
- Comprobar que los nombres de recursos sean correctos

### Error: "Environment not found"
- Crear environments en GitHub repository settings
- Verificar nombres en el workflow YAML

## ✅ Checklist de Configuración

- [ ] Recursos de Azure creados (Dev + Prod)
- [ ] Repositorio GitHub creado
- [ ] Código subido a GitHub
- [ ] Secrets configurados en GitHub
- [ ] Variables configuradas en GitHub
- [ ] Environments configurados
- [ ] Branch protection configurado
- [ ] Base de datos configurada con scripts SQL
- [ ] Primera ejecución de workflow exitosa
- [ ] URLs verificadas funcionando

## 🎉 ¡Resultado Final!

Tendrás un setup profesional con:

- ✅ **GitHub** como repositorio principal
- ✅ **GitHub Actions** para CI/CD automático
- ✅ **Azure App Service** para hosting
- ✅ **Azure SQL Database** para datos
- ✅ **Environments** separados (Dev/Prod)
- ✅ **Approvals** manuales para producción
- ✅ **Security scanning** automático
- ✅ **Performance testing** básico
- ✅ **Smoke tests** post-deployment

**¡Tu ProductosApp estará en GitHub con deploy automático a Azure!** 🚀

### 🌟 Comandos de emergencia

```bash
# Rollback rápido (si algo sale mal)
git revert HEAD
git push origin main

# Verificar estado de recursos
az webapp show --name productosapp-prod-[TU_NOMBRE] --resource-group ProductosApp-Prod

# Ver logs de la aplicación
az webapp log tail --name productosapp-prod-[TU_NOMBRE] --resource-group ProductosApp-Prod
```