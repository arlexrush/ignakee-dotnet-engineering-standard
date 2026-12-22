# INES-REC-001: bloqueo, escalamiento y recuperación

**ID:** ALIAS-INES-REC-001 | **Edición:** 0.7.0-review | **Estado:** Informativo (resumen legado) | **Perfiles:** agent

Este documento es una guía informativa de lectura. La fuente normativa es `protocol/policies/INES-REC-001-failure-recovery.md`. La edición 0.6.0 permanece conservada en el historial; aplicar los estados y reglas de la edición 0.7 cuando difieran.


**Resultado de tarea:** COMPLETED, PARTIALLY_COMPLETED, BLOCKED, NOT_VERIFIED. **Verificación independiente:** VERIFIED, FAILED, NOT_RUN, INCONCLUSIVE. Un slice verificado no transforma entrega parcial en completa.

| Evento | Respuesta |
|---|---|
| TEST_UNAVAILABLE | Registrar comando/causa; buscar CI o entorno autorizado; marcar NOT_RUN |
| ARCH_CONFLICT | Conservar ADR, detener cambio incompatible, proponer ADR sustituto |
| SECURITY_FINDING | Contener, no publicar datos sensibles, escalar a seguridad |
| REQ_AMBIGUOUS | Registrar interpretaciones, no inventar aceptación |
| DEPENDENCY_UNAVAILABLE | Diagnóstico y reintentos acotados e idempotentes, no burlar permisos |
| TASK_INCOMPLETE | Entregar trabajo parcial, tests y pendientes reproducibles |
| DECISION_INVALID | Justificar con evidencias y proponer nueva decisión, no reescribir historia |
| PERMISSION_DENIED / CONTEXT_MISSING | Bloquear operación sensible y escalar |

Severidad S1 (crítica), S2 (alta), S3 (media), S4 (baja), separada de resultado. No toda incidencia bloquea trabajo independiente.

**Algoritmo:** detectar → contener → registrar evidencia → evaluar recuperación segura → continuar solo slices independientes → escalar a rol dueño → handoff → renovar contexto/permisos → volver a probar. No reintentos infinitos ni vueltas a producción no autorizadas.

**Recovery Gate:** causa objetivamente resuelta, aprobación específica si aplica, contexto actualizado, consecuencias de cambios parciales revisadas y tests afectados repetidos. Informe: ID, tipo, severidad, estado, entorno, commit/branch, evidencia depurada, impacto, trabajo realizado, pendientes, propietario de decisión y condiciones de reanudación.
