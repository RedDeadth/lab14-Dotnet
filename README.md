# API CRUD de Notas - .NET 9 + PostgreSQL

API REST completa para gestión de notas con Entity Framework Core, PostgreSQL y Swagger.

## 🚀 Características

- ✅ CRUD completo de notas
- ✅ Entity Framework Core con PostgreSQL
- ✅ Documentación automática con Swagger
- ✅ GitHub Actions para CI/CD
- ✅ Despliegue automático

## 📋 Requisitos

- .NET 9.0 SDK
- PostgreSQL 12+
- Git

## 🛠️ Instalación Local

### 1. Clonar el repositorio

```bash
git clone https://github.com/TU_USUARIO/TU_REPOSITORIO.git
cd TU_REPOSITORIO
```

### 2. Configurar PostgreSQL

```sql
CREATE DATABASE notasdb;

\c notasdb

CREATE TABLE notas (
    id SERIAL PRIMARY KEY,
    titulo VARCHAR(200) NOT NULL,
    contenido TEXT NOT NULL,
    fecha_creacion TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fecha_modificacion TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);
```

### 3. Configurar cadena de conexión

Edita `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=notasdb;Username=TU_USUARIO;Password=TU_PASSWORD"
}
```

### 4. Ejecutar la aplicación

```bash
cd lab14-AlarconAnderson
dotnet restore
dotnet run
```

### 5. Acceder a Swagger

Abre tu navegador en: `https://localhost:5001/swagger`

## 📡 Endpoints API

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/notas` | Obtener todas las notas |
| GET | `/api/notas/{id}` | Obtener nota por ID |
| POST | `/api/notas` | Crear nueva nota |
| PUT | `/api/notas/{id}` | Actualizar nota |
| DELETE | `/api/notas/{id}` | Eliminar nota |

### Ejemplo de uso

**Crear nota:**
```bash
curl -X POST https://localhost:5001/api/notas \
  -H "Content-Type: application/json" \
  -d '{
    "titulo": "Mi primera nota",
    "contenido": "Este es el contenido de la nota"
  }'
```

**Obtener todas las notas:**
```bash
curl https://localhost:5001/api/notas
```

## 📦 Publicación

### Desde Rider

1. Clic derecho en el proyecto → **Publish**
2. Selecciona **Folder** como destino
3. Configuration: **Release**
4. Clic en **Publish**

### Desde terminal

```bash
dotnet publish -c Release -o ./publish
```

## 🔄 CI/CD con GitHub Actions

El proyecto incluye workflows automáticos:

- **Build y Test**: Se ejecuta en cada push
- **Deploy**: Despliega automáticamente a servidor via SCP

Ver `INSTRUCCIONES_GITHUB_ACTIONS.md` para configuración completa.

## 📚 Documentación

- [Instrucciones de Setup](INSTRUCCIONES_SETUP.md)
- [Configuración GitHub Actions](INSTRUCCIONES_GITHUB_ACTIONS.md)

## 🏗️ Estructura del Proyecto

```
lab14-AlarconAnderson/
├── Data/
│   └── AppDbContext.cs          # Contexto de EF Core
├── DTOs/
│   └── NotaDto.cs               # Data Transfer Objects
├── Models/
│   └── Nota.cs                  # Modelo de datos
├── Program.cs                   # Configuración y endpoints
├── appsettings.json             # Configuración
└── lab14-AlarconAnderson.csproj # Proyecto .NET
```

## 🔧 Tecnologías

- .NET 9.0
- Entity Framework Core 9.0
- PostgreSQL (Npgsql)
- Swashbuckle (Swagger)
- GitHub Actions

## 📝 Licencia

Este proyecto es de código abierto para fines educativos.
