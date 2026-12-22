# INES-OBS-001 | Observabilidad y telemetría de ingeniería

**ID:** INES-OBS-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

**Objetivo:** definir eventos, métricas, logs y correlación de forma **independiente del proveedor y del backend de telemetría**. La implementación podrá usar OpenTelemetry, pipelines de CI, repositorios de evidencias o tecnologías alternativas si preservan el contrato.

## 1. Ámbitos de observación (mantenerlos separados)
1. **Aplicación .NET:** errores, rendimiento, disponibilidad, activaciones, integraciones, DB, colas y flujos de negocio según criticidad.
2. **Proceso de ingeniería:** tareas, cambios, revisiones, despliegues, gates, incidentes y defectos vinculados a una revisión.
3. **Actividad de agentes:** contexto leído y verificado, autorizaciones y denegaciones, herramientas invocadas, resultados y estado final, costes si son observables.

No mezclar trazas operativas de aplicación con puntuaciones de productividad de desarrolladores. No medir «calidad» con una sola cifra.

## 2. Contrato de evento 0.6 (informativo, sustituido para intercambio por telemetry.schema.json)
```yaml
schema_version: "ines.telemetry.v1-draft"
event_id: "<id estable>"
event_type: "<task.started|context.checked|action.requested|action.denied|gate.result|test.result|incident.opened|task.completed|deployment.result>"
occurred_at: "<UTC ISO-8601>"
project_id: "<id>"
repository_ref: "<repo id autorizado>"
task_id: "<issue/task id>"
actor_kind: "human|agent|automation"
actor_id: "<seudonimo o identity autorizada>"
provider_adapter: "<copilot|claude|codex|none>"
policy_version: "<core/protocol/adapter>"
environment: "<development|testing|staging|production>"
risk_tier: "<T0|T1|T2|T3>"
revision_ref: "<commit/artefacto>"
trace_id: "<correlacion si disponible>"
action: "<acción normalizada>"
outcome: "<PASS|FAIL|NOT_RUN|INCONCLUSIVE|BLOCKED>"
evidence_refs: ["<referencias depuradas>"]
source: "<adaptor|ci|manual>"
```
Campos ausentes no se fabrican: registrar `not_available` o documentar por qué no aplica. El productor debe validar esquema, reloj, identificadores y cardinalidad, y evitar texto libre confidencial.

## 3. Señales e instrumentación
- **Logs/eventos:** hechos significativos y decisiones de gate en formato estructurado; sin prompts completos, tokens, secretos, contenido de ficheros confidenciales ni payloads privados por defecto.
- **Métricas:** conteos y distribuciones con definición de numerador/denominador, conjunto de muestras, ventana y exclusiones.
- **Trazas:** relación causal entre tarea, invocaciones autorizadas, CI y resultados. Usar contexto de correlación estable cuando el sistema lo soporte; no exigir trazabilidad de razonamiento interno del modelo.
- **Retención/acceso:** configurable por riesgo, privacidad y necesidad de investigación. Acceso por rol, minimización, borrado y auditoría; reglas concretas por organización.

## 4. KPIs objetivos recomendados (no como ranking de personas)
| Indicador | Definición y advertencia |
|---|---|
| Gate completion rate | Gates obligatorios ejecutados y exitosos / gates obligatorios aplicables; `NOT_RUN` nunca cuenta como éxito |
| Evidence completeness | Resultados de gates con enlace verificable / resultados que lo requieren |
| Rework rate | PR/cambios reabiertos por corrección / PR/cambios elegibles; declarar ventana y criterio |
| Architectural violations | Hallazgos confirmados contra ADR de alcance / cambios revisados; interpretación contextual |
| Escalation rate | Tareas con incidente/escalamiento / tareas con protocolo activo; no penalizar escalamiento prudente |
| Agent intervention share | Acciones ejecutadas y verificadas por agente / acciones capturadas, con cobertura de captura explícita |
| Change failure rate | Despliegues que generan incidente/rollback según criterio aprobado / despliegues evaluables |
| Recovery effectiveness | Incidentes resueltos con evidencia y sin recurrencia durante ventana definida / incidentes elegibles |
| Task completion integrity | Entregas declaradas COMPLETED con aceptación y verificación suficientes / entregas COMPLETED auditadas |
| Cost per verified change | Coste reportado y atribuido / cambios verificados; solo comparable si los proveedores reportan costes equivalentes |

Si no hay datos completos y comparables, informar `INSUFFICIENT_DATA`; no inferir calidad por velocidad, volumen de tokens o cantidad de commits. Comparaciones entre proveedores deben controlar tipo de tarea T0-T3, tamaño/impacto, herramientas y cobertura de datos; evitar rankings automáticos basados en muestras no comparables.

## 5. Conformidad
- Cada aplicación/proyecto DEBE especificar señales realmente requeridas y destino/configuración, según riesgos. `INES-OBS-001-C201`
- Cada adaptador DEBE mapear eventos posibles, indicar `SUPPORTED`, `PARTIAL`, `UNSUPPORTED` o `NOT_VERIFIED`, y no inventar acciones invisibles. `INES-OBS-001-C202`
- Verificar exportación, integridad del esquema, correlación y redacción de información sensible.
- Los detalles de OpenTelemetry de generative AI evolucionan: no asumir estabilidad universal de nombres de atributos. Versionar el mapeo y consultar especificación vigente.

## Evolución del contrato en 0.7
Distinguir observable (capacidad), capturado (registro local), exportado (destino confirmado) y evidenciado (registro autenticado y asociado al control). No inferir el último a partir del primero. El esquema anterior v1-draft es legado informativo; usar telemetry.schema.json. La correlación puede combinar task_id, action_id y evidence_id sin exigir trace_id donde no exista. La exportación de contenido sensible permanece deshabilitada por defecto. Versionar mappings y retener versiones previas sin sobrescribir evidencia.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-OBS-001-C201 | manual_review | HIGH |
| INES-OBS-001-C202 | manual_review | HIGH |
| INES-OBS-001-C801 | mixed | HIGH |
| INES-OBS-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
