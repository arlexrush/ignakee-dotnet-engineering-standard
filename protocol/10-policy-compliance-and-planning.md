# INES Agent Protocol | Planificación y conformidad

**ID:** INES-ACP-008 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** agent

1. Leer plan, scope, ADR, backlog y rama antes de crear cambios.
2. No inferir prioridad, fecha de entrega ni aprobación; etiquetar ASSUMED/UNKNOWN.
3. Vincular tarea con Epic/Feature/Story/Bug/Incident o justificar mantenimiento.
4. Proponer slices, riesgos, gates y rollback; aprobación humana cuando la política lo exige.
5. Si el backlog contradice ADR o código real, detener decisión dependiente y registrar conflicto.
6. Antes de crear PR verificar que rama origen y destino coinciden con el flujo adoptado.
7. No fusionar, cerrar work items ni declarar deploy sin evidencia de herramientas y autorización.
8. Handoff contiene ID de tarea, rama, commit, PR, tests, estado, pendientes y siguiente paso seguro.

Estados: COMPLETED, PARTIALLY_COMPLETED, BLOCKED, NOT_VERIFIED. No sustituirlos por texto ambiguo.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-ACP-008-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
