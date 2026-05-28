# Registro de Estudiantes

Aplicación web de registro académico. Los estudiantes pueden registrarse, inscribirse en hasta 3 materias y consultar a sus compañeros de clase, con validación de conflictos por profesor aplicada desde el backend.

**Stack:** Angular 18 · .NET 8 · MySQL 8 · Docker

---

## Requisitos generales

- [Docker Desktop](https://www.docker.com/products/docker-desktop) — para correr todo con un solo comando y facilitar la demostración.

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) — solo si vas a correr el backend por separado
- [Node.js 20+](https://nodejs.org/) — solo si vas a correr el frontend por separado

---

## Script SQL

Si prefieres crear la base de datos manualmente sin Docker, el archivo `database/schema.sql` contiene todas las instrucciones para crear las tablas, índices y datos iniciales.

```bash
mysql -u root -p < database/schema.sql
```

---

## Opción 1 — Correr todo con Docker

La forma más rápida. No requiere instalar .NET ni Node.js.

```bash
docker-compose up --build
```

| Servicio  | URL                           |
|-----------|-------------------------------|
| Frontend  | http://localhost:8088         |
| API       | http://localhost:8085         |
| Swagger   | http://localhost:8085/swagger |
| MySQL     | localhost:3307                |

En el primer arranque, la API aplica automáticamente las migraciones y carga los datos iniciales (materias, profesores, tipos de documento).

Para detener los servicios:

```bash
docker-compose down
```

Para reconstruir un servicio específico después de hacer cambios:

```bash
docker-compose up -d --build api
docker-compose up -d --build frontend
```

---

## Opción 2 — Correr cada proyecto por separado

Útil para desarrollo local con hot reload.

### Base de datos (MySQL)

Levanta solo el contenedor de la base de datos:

```bash
docker-compose up -d db
```

MySQL quedará disponible en `localhost:3307` con usuario `root` y contraseña `root`.

---

### Backend (.NET 8)

**Requisitos:** .NET 8 SDK y MySQL corriendo (ver paso anterior).

```bash
cd backend
dotnet restore
dotnet run --project StudentRegistration.API
```

La API quedará disponible en `http://localhost:5000`.  
Swagger en `http://localhost:5000/swagger`.

La cadena de conexión por defecto apunta a `localhost:3307`. Puedes modificarla en:

```
backend/StudentRegistration.API/appsettings.Development.json
```

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3307;Database=registro_estudiantes;User=root;Password=root;"
  }
}
```

---

### Frontend (Angular 18)

**Requisitos:** Node.js 20+ y el backend corriendo.

```bash
cd frontend
npm install
npm start
```

El frontend quedará disponible en `http://localhost:4200` con hot reload activado.

Por defecto apunta a la API en `http://localhost:8085` (puerto Docker). Si corriste el backend por separado en el puerto 5000, actualiza el archivo:

```
frontend/src/environments/environment.ts
```

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api'
};
```

---

## Arquitectura

```
registro_estudiantes/
├── backend/
│   ├── StudentRegistration.Domain/         # Entidades del dominio
│   ├── StudentRegistration.Application/    # DTOs, interfaces, servicios
│   ├── StudentRegistration.Infrastructure/ # EF Core, DbContext, migraciones
│   └── StudentRegistration.API/            # Controladores, JWT, Swagger
├── frontend/
│   ├── src/app/core/        # AuthService, interceptor, guards, modelos
│   ├── src/app/features/    # Módulos: auth, inscripciones, estudiantes
│   └── src/app/shared/      # Sidebar
└── docker-compose.yml
```

**Frontend:** Angular 18 · PrimeNG 18 Aura/Blue · PrimeFlex · RemixIcon 4  
**Backend:** .NET 8 · EF Core 8 · Pomelo MySQL · JWT Bearer  
**Base de datos:** MySQL 8.0 esquema de base de datos, con indice para optimizar las consultas.

---

## Reglas de negocio

1. Un estudiante puede inscribirse en **máximo 3 materias** (9 créditos)
2. No se puede inscribir en **dos materias del mismo profesor**
3. Un estudiante solo puede ver el **nombre** de los compañeros que comparten cada una de sus materias, sin acceso a sus perfiles ni datos adicionales

---

## Datos de seed

**10 materias** distribuidas entre 5 profesores:

| Profesor               | Materias                            |
|------------------------|-------------------------------------|
| Prof. Carlos Mendoza   | Matemáticas, Estadística            |
| Prof. Ana Rodríguez    | Física, Química                     |
| Prof. Luis Herrera     | Programación, Estructuras de Datos  |
| Prof. María Torres     | Historia, Geografía                 |
| Prof. Jorge Ramírez    | Inglés, Comunicación                |

**Tipos de documento:** CC · TI · CE · PP
