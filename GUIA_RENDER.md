# 🚀 Guía Completa: Desplegar en Render

## 📋 Paso 1: Subir Cambios a GitHub

Primero, sube los archivos de configuración:

```bash
git add .
git commit -m "Add: Configuración para Render con Docker"
git push origin main
```

## 🌐 Paso 2: Crear Cuenta en Render

1. Ve a: **https://render.com/**
2. Clic en **"Get Started"** o **"Sign Up"**
3. Selecciona **"Sign in with GitHub"**
4. Autoriza Render para acceder a tu GitHub

## 🎯 Paso 3: Crear Nuevo Web Service

1. En el dashboard de Render, clic en **"New +"**
2. Selecciona **"Web Service"**
3. Clic en **"Build and deploy from a Git repository"**
4. Clic en **"Next"**

## 🔗 Paso 4: Conectar Repositorio

1. Busca tu repositorio: **`lab14-Dotnet`**
2. Si no aparece, clic en **"Configure account"** y da acceso
3. Una vez visible, clic en **"Connect"** junto a tu repositorio

## ⚙️ Paso 5: Configurar el Servicio

Llena los campos así:

### Información Básica:
```
Name: api-notas-dotnet
Region: Oregon (US West)
Branch: main
```

### Build Settings:
```
Runtime: Docker
Dockerfile Path: ./Dockerfile
Docker Command: (dejar vacío, usa el ENTRYPOINT del Dockerfile)
```

### Plan:
```
Instance Type: Free
```

## 🔧 Paso 6: Variables de Entorno

Scroll hasta **"Environment Variables"** y agrega:

### Variable 1:
```
Key: ASPNETCORE_ENVIRONMENT
Value: Production
```

### Variable 2:
```
Key: ASPNETCORE_URLS
Value: http://+:10000
```

### Variable 3:
```
Key: ConnectionStrings__DefaultConnection
Value: Host=localhost;Port=5432;Database=notasdb;Username=postgres;Password=postgres
```

**Nota:** Para producción real, necesitarías una base de datos PostgreSQL. Por ahora, esto es para demo.

## 🚀 Paso 7: Deploy

1. Scroll hasta abajo
2. Clic en **"Create Web Service"**
3. Render comenzará a:
   - Clonar tu repositorio
   - Construir la imagen Docker
   - Desplegar la aplicación

**Tiempo estimado:** 5-10 minutos (primera vez)

## 📊 Paso 8: Monitorear el Deploy

Verás los logs en tiempo real:

```
==> Cloning from https://github.com/RedDeadth/lab14-Dotnet...
==> Building Docker image...
==> Step 1/12 : FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
==> Step 2/12 : WORKDIR /src
...
==> Step 12/12 : ENTRYPOINT ["dotnet", "lab14-AlarconAnderson.dll"]
==> Successfully built
==> Deploying...
==> Your service is live 🎉
```

## ✅ Paso 9: Obtener la URL

Una vez desplegado, Render te dará una URL como:

```
https://api-notas-dotnet.onrender.com
```

## 🧪 Paso 10: Verificar que Funciona

### Probar endpoint raíz:
```
https://api-notas-dotnet.onrender.com/
```

Deberías ver:
```json
{
  "message": "API de Notas - .NET 9",
  "version": "1.0.0",
  "swagger": "/swagger",
  "endpoints": { ... }
}
```

### Probar Swagger:
```
https://api-notas-dotnet.onrender.com/swagger
```

### Probar API de notas:
```
https://api-notas-dotnet.onrender.com/api/notas
```

## 📸 Capturas de Pantalla Requeridas

### Captura 1: Dashboard de Render
Muestra:
- Nombre del servicio: "api-notas-dotnet"
- Estado: "Live" (verde)
- URL pública

### Captura 2: Logs de Deploy
Muestra:
- Building Docker image
- Successfully built
- Your service is live

### Captura 3: Configuración
Muestra:
- Runtime: Docker
- Branch: main
- Variables de entorno configuradas

### Captura 4: Swagger UI Funcionando
Muestra:
- URL de Render en el navegador
- Swagger UI cargado
- Los 5 endpoints visibles

### Captura 5: Endpoint Respondiendo
Muestra:
- Ejecutar GET /api/notas desde Swagger
- Respuesta: 200 OK con []

## ⚠️ Importante: Plan Free de Render

El plan gratuito de Render tiene estas características:

✅ **Incluye:**
- 750 horas de servicio por mes
- SSL/HTTPS automático
- Deploy automático desde GitHub
- Logs en tiempo real

⚠️ **Limitaciones:**
- El servicio se "duerme" después de 15 minutos de inactividad
- Primera petición después de dormir tarda ~30 segundos
- 512 MB de RAM

💡 **Solución:** Para mantenerlo activo, puedes usar un servicio de "ping" como UptimeRobot.

## 🔄 Deploy Automático

Cada vez que hagas `git push origin main`:
1. GitHub notifica a Render
2. Render reconstruye la imagen Docker
3. Render despliega la nueva versión automáticamente

## 🐛 Troubleshooting

### Error: "Build failed"
**Solución:** Revisa los logs. Probablemente un error de compilación en el código.

### Error: "Service unavailable"
**Solución:** El servicio está "despertando". Espera 30 segundos y recarga.

### Error: "Database connection failed"
**Solución:** Normal, no tenemos base de datos real. Los endpoints GET funcionarán pero POST/PUT/DELETE fallarán.

### Swagger no carga
**Solución:** Verifica que la URL sea correcta: `https://TU-URL.onrender.com/swagger`

## 🎯 Agregar Base de Datos PostgreSQL (Opcional)

Si quieres una base de datos real:

1. En Render, clic en **"New +"**
2. Selecciona **"PostgreSQL"**
3. Configura:
   ```
   Name: notasdb
   Database: notasdb
   User: postgres
   Region: Oregon
   Plan: Free
   ```
4. Clic en **"Create Database"**
5. Copia la **"Internal Database URL"**
6. En tu Web Service, actualiza la variable:
   ```
   ConnectionStrings__DefaultConnection = [URL copiada]
   ```
7. Render redesplegará automáticamente

## ✅ Checklist Final

- [ ] Código subido a GitHub con Dockerfile
- [ ] Cuenta de Render creada
- [ ] Web Service creado y configurado
- [ ] Variables de entorno agregadas
- [ ] Deploy completado exitosamente
- [ ] URL pública funcionando
- [ ] Swagger accesible
- [ ] Endpoint / respondiendo
- [ ] 5 capturas de pantalla tomadas

## 🎉 ¡Listo!

Tu API está desplegada en Render y accesible públicamente.

**URL de tu API:** https://api-notas-dotnet.onrender.com
**Swagger:** https://api-notas-dotnet.onrender.com/swagger

---

**Siguiente paso:** Sube los cambios a GitHub y ve a Render para crear el servicio.
