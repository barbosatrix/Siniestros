# Siniestros API

API REST desarrollada en .NET 8 para el registro y consulta de siniestros viales.
La solución fue construida como prueba técnica, priorizando claridad arquitectónica,
buenas prácticas y mantenibilidad.

---

## 🧩 Arquitectura

La solución implementa **Clean Architecture** con un enfoque **DDD táctico** y **CQRS**.

Capas:
- **Domain**: entidades, value objects y reglas de negocio.
- **Application**: casos de uso (Commands y Queries) y contratos.
- **Infrastructure**: persistencia con EF Core y SQLite.
- **Api**: exposición HTTP mediante controllers y middleware.

Las dependencias siguen la regla:

Api → Application → Domain
Infrastructure → Application → Domain

## 🚀 Tecnologías

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- MediatR
- xUnit + Moq

---

## 📌 Funcionalidades

- Registrar un siniestro vial
- Consultar siniestros con filtros por:
  - Departamento
  - Rango de fechas
  - Combinación de ambos
- Paginación de resultados
- Manejo centralizado de errores
- Pruebas unitarias en dominio y aplicación

---

## ▶️ Cómo ejecutar el proyecto

### Requisitos
- .NET SDK 8

### Pasos

dotnet restore
dotnet build
dotnet run --project src/Siniestros.Api

## 🧪 Ejecutar pruebas

dotnet test

## 📂 Base de datos

Se utiliza SQLite para facilitar la ejecución local.
El archivo siniestros.db está excluido del repositorio.

Las migraciones se incluyen en el repositorio.

Para aplicar migraciones:

dotnet ef database update --project src/Siniestros.Infrastructure --startup-project src/Siniestros.Api

## 🧠 Decisiones de diseño

Las principales decisiones arquitectónicas se documentan en la carpeta /docs/adr.

## ⏳ Alcance y consideraciones

Se aplicó DDD de forma pragmática.

CQRS se utiliza para separar lectura y escritura sin sobreingeniería.

Las consultas usan EF Core directamente para evitar repositorios artificiales.

La validación de inputs HTTP se maneja en la capa Application.

## ❌ Fuera de alcance

Por alcance y tiempo de la prueba, se dejaron fuera:
- Autenticación y autorización
- Tests de integración
- Persistencia productiva (se usa SQLite)
- Validaciones avanzadas con FluentValidation