## Contexto

Las consultas requieren filtros y paginación eficientes.

## Decisión

Las queries acceden directamente al DbContext a través de un contrato de lectura,
evitando repositorios innecesarios.

## Consecuencias

- Queries más simples y eficientes
- Application depende de contratos, no de infraestructura
- Trade-off consciente frente a una pureza arquitectónica estricta
