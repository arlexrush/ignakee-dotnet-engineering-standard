# Distributed Consistency

**ID:** INES-MSG-002 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** messaging

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** messaging.

## Objetivo
Establecer decisiones reproducibles y verificables sobre distributed consistency sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** evaluar transacción local antes de Saga; documentar límites de consistencia y ventanas de eventual consistency. `INES-MSG-002-C001`
2. **DEBE** outbox cuando persistencia y publicación deben ser fiables sin transacción distribuida; Inbox/idempotencia según consumidor. `INES-MSG-002-C002`
3. **DEBE** definir compensaciones de Saga y reconocer operaciones irreversibles. `INES-MSG-002-C003`
4. **DEBE** reintentos con backoff, límites y deduplicación; no repetir pagos o efectos externos sin idempotencia. `INES-MSG-002-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Pruebas de crash entre commit y publish, duplicados, recuperación y reconciliación.

## Riesgos a registrar
- Doble cargo, estado divergente, reintentos infinitos.

## Desarrollo operativo: Entrega y procesamiento fiable

### Escenario de referencia
Ejemplo: persistir un evento en Outbox junto con la operación de negocio; un relay publica y el consumidor deduplica por identificador estable. No afirmar exactly-once sin garantías comprobadas de extremo a extremo.

### Casos de verificación
Pruebas: duplicado, caída tras commit, reenvío, mensaje inválido a DLQ, orden fuera de secuencia y recuperación.



## Procedimiento común
Aplicar INES-GOV-003 para Controles transversales, Criterios de aceptación, Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-MSG-002-C001 | manual_review | HIGH |
| INES-MSG-002-C002 | manual_review | HIGH |
| INES-MSG-002-C003 | manual_review | HIGH |
| INES-MSG-002-C004 | manual_review | HIGH |
| INES-MSG-002-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
