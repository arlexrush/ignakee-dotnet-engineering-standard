# Contratos canónicos de INES Agent Protocol

**ID:** INES-ACP-007 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** agent

## Task Request
`task_id`, `project_id`, `repository`, `revision`, `intent`, `acceptance_criteria`, `risk_tier`, `core_version`, `protocol_version`, `adapter_version`, `environment`.

## Context Brief
`inspected_sources`, `accepted_adrs`, `requirements`, `affected_modules`, `contracts`, `unknowns`, `conflicts`, `readiness`.

## Authorization Decision
`actor`, `action`, `resource`, `environment`, `decision`, `approval_ref`, `scope`, `expiry`, `policy_version`.

## Test Evidence
`check_id`, `command`, `environment`, `source_revision`, `result`, `evidence_ref`, `limitations`.

## Delivery/Handoff
`task_state`, `verification_state`, `artifacts`, `criteria_status`, `risks`, `incident_refs`, `next_safe_step`.

El adaptador traduce formatos, nunca resultados. Si faltan datos se declara `NOT_VERIFIED`/`NOT_AVAILABLE` y se bloquean acciones sensibles que dependan de ellos.

## Autoridad del contrato 0.7
Los listados superiores son descripciones de campos legados. Las estructuras de intercambio de esta edición se validan con los esquemas JSON de schemas/. Una estructura válida no demuestra que sus afirmaciones sean verdaderas. No convertir ausencia en PASS; rechazar versiones no compatibles y preservar el resultado de origen.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-ACP-007-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.

## Correspondencia 0.7
| Artefacto | Esquema |
|---|---|
| Adopción | adoption.schema.json |
| Solicitud de tarea | task-request.schema.json |
| Context Brief | context-brief.schema.json |
| Aprobación | approval.schema.json |
| Decisión de autorización | authorization-decision.schema.json |
| Resultado de gate | gate-result.schema.json |
| Evidencia de test | test-evidence.schema.json |
| Evidencia normalizada | evidence.schema.json |
| Entrega/handoff | delivery-handoff.schema.json |
| Incidente | incident.schema.json |
| Telemetría | telemetry.schema.json |
| Adaptador | adapter-manifest.schema.json |
| Registro de controles | control-registry.schema.json |
| Evaluación de declaraciones | assessment.schema.json |
| Informe | conformance-report.schema.json |

Las evidencias embebidas en assessment heredan la edición del contenedor. Los esquemas validan estructura, tipos y algunas invariantes de estados, no validan por sí mismos firmas, autenticidad, vigencia de aprobaciones o autorización real. Una aprobación exige la verificación contextual de INES-ACP-003. El evaluador requiere comprobar la fuente antes de emitir informes reales.
