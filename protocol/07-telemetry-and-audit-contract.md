# INES Agent Protocol | Telemetría y auditoría obligatorias

**ID:** INES-ACP-006 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** agent

**Dependencias normativas:** `core/11-observability-telemetry.md` y `core/12-audit-compliance.md`.

1. Antes de actuar comprobar capacidades de captura del adaptador y nivel exigido por proyecto/riesgo; no desplegar colectores sin autorización.
2. En cada acción significativa capturar intención, decisión de permiso, entorno, identificador de tarea, fuente y revisión; no prometer trazas inaccesibles.
3. Tras cada gate emitir resultado real o `NOT_RUN`/`INCONCLUSIVE`, con evidencia verificable o limitación.
4. Al escalar un incidente informar código, severidad, dueño del siguiente paso y registro vinculado.
5. En el handoff enlazar procedimientos, artefactos y observabilidad; el nuevo agente no da por verificadas las pruebas pasadas sin comprobar revision/estado.
6. Toda exportación de prompts, contenido de repositorios o trazas de conversación está deshabilitada por defecto. Habilitarla requiere evaluación específica de privacidad, seguridad y permisos.
7. Si la plataforma carece de eventos/gates verificables, reportar brecha `NOT_VERIFIED`; para operaciones sensibles la ausencia de controles adecuados impide la ejecución autónoma.

La semántica y la autorización de los eventos son vendor-neutral. El adaptador es responsable del mapeo fiel a sus APIs/logs reales y del límite de observabilidad.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-ACP-006-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
