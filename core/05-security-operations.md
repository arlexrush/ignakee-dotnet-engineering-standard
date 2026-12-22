# Seguridad y operabilidad

**ID:** INES-SEC-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

- Autenticación no sustituye autorización: verificar permiso por recurso y tenant.
- No incluir credenciales, tokens ni datos personales reales en repositorios, prompts, logs o resultados de agentes.
- Gestión de secretos, privilegio mínimo, revisión de datos y cumplimiento jurídico aplicable.
- Validación de inputs, SQL parametrizado, límites de abuso, autenticación de webhooks, replays e idempotencia cuando corresponda.
- Revisar dependencias, escaneo de secretos y vulnerabilidades en CI según capacidad del proyecto; excepciones visibles.
- Instrumentar errores, logs estructurados depurados, correlación, métricas y health checks.
- Definir recuperación, retención, backups y ensayo de restauración; despliegues con migración y estrategia de reversión.

La ejecución y permisos DEL AGENTE se regulan separadamente en `protocol/02-capabilities-permissions.md`.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-SEC-001-C801 | mixed | CRITICAL |
| INES-SEC-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
