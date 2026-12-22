# INES-AUD-001 | Auditoría, conformidad y evidencias

**ID:** INES-AUD-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

**Principio:** demostrar que decisiones, ejecuciones y entregas respetaron las políticas INES aplicables, sin depender de un proveedor de agentes o de almacenamiento concreto. No confundir cumplimiento de INES con certificación legal/regulatoria.

## 1. Evidencia obligatoria al nivel de riesgo aplicable
- Identidad o actor responsable (humano/agente/automatización), alcance, proyecto, entorno y revisión/artefacto.
- Requisitos/criterios y ADR aplicables, más versión adoptada de INES.
- Decisiones de permiso/aprobación vinculadas a acción y recurso; evitar autoaprobación.
- Evidencias de tests y gates (incluidos fallos, `NOT_RUN` y excepciones), PR/revisión y resultados de despliegue autorizados.
- Historial de incidencias, recuperaciones, cambios de dependencias y riesgos aceptados.
- Cadena verificable: **requisito → decisión/plan → cambio/commit → CI/test → revisión → entrega**.

## 2. Contrato de evidencia 0.6 (informativo, sustituido para intercambio por evidence.schema.json)
```yaml
schema_version: "ines.evidence.v1-draft"
evidence_id: "<id>"
kind: "<approval|test|review|decision|deployment|incident|dependency>"
subject_ref: "<task/PR/artefacto>"
source_system: "<nombre proveedor o CI>"
source_record_ref: "<referencia verificable>"
recorded_at: "<UTC ISO-8601>"
actor_ref: "<identidad autorizada/seudónima>"
policy_versions: "<ines-core/protocol/adapter>"
resource_ref: "<target>"
action: "<acción>"
result: "<estado de la fuente, no inferido>"
content_digest: "<hash si disponible>"
classification: "<public|internal|restricted>"
retention_policy_ref: "<configuración o no definida>"
```

## 3. Integridad y gobierno
- Evidencias referenciables mediante ID inmutable o enlace estable; hashing/firma/almacenamiento inmutable cuando el riesgo y las capacidades lo justifiquen.
- No dar por inmutable un log simplemente porque se guardó en Git. Distinguir evidencia originaria de resumen producido por un agente.
- Permisos de lectura/escritura segregados; retención, minimización, exportación y borrado según normativa y contrato aplicables.
- Registrar excepciones concretas (justificación, aprobador, mitigación, caducidad) y su cierre.
- Todos los productores deben declarar qué campos pudieron observar; faltantes se informan como tales.

## 4. Evaluación de conformidad
`COMPLIANT`, `NON_COMPLIANT`, `PARTIALLY_COMPLIANT`, `NOT_ASSESSED` por criterio con evidencia y versión de regla. La evaluación no debe producir un único resultado `COMPLIANT` si existen obligaciones críticas `NOT_ASSESSED`.

## 5. Auditoría y comparación de agentes
Se debe poder responder: qué intentó hacer cada herramienta, qué se permitió, qué se verificó con evidencia, qué quedó bloqueado y qué aprobó realmente una persona. Los resultados deben permitir auditoría cruzada sin almacenar conversaciones privadas completas ni valorar productividad individual de forma descontextualizada.

Un informe de conformidad INES mide cumplimiento del proceso **observado**, no la calidad intrínseca del modelo, ausencia absoluta de vulnerabilidades ni cumplimiento automático de regulaciones.

La semántica y agregación de conformidad, niveles de evidencia y excepciones se especifican en INES-CNF-001. No emitir una declaración global COMPLIANT si falta alguna obligación aplicable. Las estructuras v1-draft anteriores son ejemplos legados informativos; usar esquemas v0.7 de schemas/.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-AUD-001-C801 | mixed | CRITICAL |
| INES-AUD-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
