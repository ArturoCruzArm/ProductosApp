# 🔐 Template de Secrets y Variables para GitHub

Este archivo contiene la plantilla de todos los secrets y variables que necesitas configurar en GitHub para que el CI/CD funcione correctamente.

## 📋 Repository Secrets

Ve a: **Settings → Secrets and variables → Actions → Secrets**

### 🔒 Secrets Requeridos

```
AZURE_WEBAPP_PUBLISH_PROFILE_DEV
```
**Valor**: [XML completo del publish profile de Development]
**Cómo obtenerlo**:
```bash
az webapp deployment list-publishing-profiles \
  --name productosapp-dev-[TU_NOMBRE] \
  --resource-group ProductosApp-Dev \
  --xml
```

```
AZURE_WEBAPP_PUBLISH_PROFILE_PROD
```
**Valor**: [XML completo del publish profile de Production]
**Cómo obtenerlo**:
```bash
az webapp deployment list-publishing-profiles \
  --name productosapp-prod-[TU_NOMBRE] \
  --resource-group ProductosApp-Prod \
  --xml
```

## 📝 Repository Variables

Ve a: **Settings → Secrets and variables → Actions → Variables**

### 🏷️ Variables Requeridas

```
AZURE_WEBAPP_NAME_DEV
```
**Valor**: `productosapp-dev-[TU_NOMBRE]`
**Ejemplo**: `productosapp-dev-juan`

```
AZURE_WEBAPP_NAME_PROD
```
**Valor**: `productosapp-prod-[TU_NOMBRE]`
**Ejemplo**: `productosapp-prod-juan`

## 🛠️ Comandos de Configuración Rápida

### 1. Crear Resources Groups
```bash
az group create --name ProductosApp-Dev --location "East US"
az group create --name ProductosApp-Prod --location "East US"
```

### 2. Crear App Services
```bash
# Development
az appservice plan create --name ProductosApp-Dev-Plan --resource-group ProductosApp-Dev --sku F1
az webapp create --resource-group ProductosApp-Dev --plan ProductosApp-Dev-Plan --name productosapp-dev-[TU_NOMBRE] --runtime "DOTNET|8.0"

# Production
az appservice plan create --name ProductosApp-Prod-Plan --resource-group ProductosApp-Prod --sku S1
az webapp create --resource-group ProductosApp-Prod --plan ProductosApp-Prod-Plan --name productosapp-prod-[TU_NOMBRE] --runtime "DOTNET|8.0"
```

### 3. Obtener Publish Profiles
```bash
# Development
az webapp deployment list-publishing-profiles --name productosapp-dev-[TU_NOMBRE] --resource-group ProductosApp-Dev --xml

# Production
az webapp deployment list-publishing-profiles --name productosapp-prod-[TU_NOMBRE] --resource-group ProductosApp-Prod --xml
```

## ✅ Checklist de Configuración

- [ ] Resource Groups creados en Azure
- [ ] App Services creados (Dev y Prod)
- [ ] SQL Databases creados y configurados
- [ ] Publish Profiles obtenidos
- [ ] Secrets configurados en GitHub
- [ ] Variables configuradas en GitHub
- [ ] Environments configurados en GitHub
- [ ] Primera ejecución de workflow exitosa

## 🔍 Verificación

Después de configurar todo, verifica que:

1. **GitHub Actions** se ejecute sin errores
2. **Development URL** funcione: `https://productosapp-dev-[TU_NOMBRE].azurewebsites.net`
3. **Production URL** funcione: `https://productosapp-prod-[TU_NOMBRE].azurewebsites.net`
4. **API Swagger** funcione en ambos environments: `/swagger`

## 🚨 Importante

- **NO subas** los publish profiles al repositorio
- **Usa nombres únicos** para evitar conflictos con otros usuarios
- **Mantén actualizados** los secrets si regeneras los publish profiles
- **Configura environments** en GitHub para aprobaciones de producción

## 🆘 Troubleshooting

### Error: "Secret not found"
- Verifica que el nombre del secret sea exacto (case-sensitive)
- Asegúrate de que esté en "Repository secrets", no "Environment secrets"

### Error: "App Service not found"
- Verifica que los nombres en las variables coincidan con los recursos reales
- Comprueba que los recursos existan en Azure

### Error: "Authentication failed"
- Regenera los publish profiles
- Actualiza los secrets con los nuevos valores

## 📞 Soporte

Si necesitas ayuda:
1. Revisa los logs en GitHub Actions
2. Verifica los recursos en Azure Portal
3. Comprueba la documentación en `GITHUB_AZURE_SETUP.md`