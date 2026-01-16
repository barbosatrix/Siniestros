# ADR-001: Clean Architecture y CQRS

## Contexto

La prueba requiere una solución mantenible, con separación clara de responsabilidades
y facilidad para evolucionar el sistema.

## Decisión

Se implementa Clean Architecture con un enfoque CQRS simple:

- Commands para escritura
- Queries para lectura

## Consecuencias

- Mejor aislamiento del dominio
- Casos de uso explícitos
- Mayor claridad en el flujo de dependencias
- Mayor código inicial, pero más mantenible
