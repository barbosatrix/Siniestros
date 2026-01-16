# ADR-002: EF Core con SQLite

## Contexto

La solución debe ser fácilmente ejecutable sin dependencias externas.

## Decisión

Se utiliza Entity Framework Core con SQLite como base de datos embebida.

## Consecuencias

- Ejecución local inmediata
- Persistencia real sin infraestructura adicional
- No recomendado para producción sin cambios
