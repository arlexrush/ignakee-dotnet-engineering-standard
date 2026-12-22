# Política de arquitectura .NET

**ID:** INES-ARC-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** dotnet

Favorecer monolito modular si cumple requisitos de organización, escala y despliegue. No imponer microservicios, Clean Architecture, DDD táctico, CQRS, mensajería o mediadores sin valor justificado.

- Delimitar módulos por responsabilidad, contratos públicos, propiedad de datos y dependencias permitidas.
- Evitar dependencias cíclicas, acceso a implementaciones internas y lógica de negocio dispersa por infraestructura cuando el diseño adopte capas.
- APIs: validación, errores estables, evolución/versionado y compatibilidad contractual.
- EF Core: revisar migrations, transacciones, restricciones, índices, concurrencia, N+1 y comportamiento del proveedor.
- Mensajería: idempotencia, reintentos acotados, dead lettering y outbox cuando existe doble escritura con riesgo.
- Multitenencia: autorización por recurso/tenant en servidor, con pruebas de aislamiento; no confiar en filtros del cliente.
- Configuración: opciones validadas, secretos externos, privilegio mínimo.

Para decisiones relevantes: registrar opciones, coste, riesgos, compromisos, consecuencias y ADR aprobado. Un agente no puede sustituir un ADR por su cuenta.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-ARC-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
