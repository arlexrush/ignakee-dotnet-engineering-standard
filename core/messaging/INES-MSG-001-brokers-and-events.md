# Brokers & Messaging

**ID:** INES-MSG-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** messaging

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** messaging.

## Objetivo
Establecer decisiones reproducibles y verificables sobre brokers & messaging sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** seleccionar broker según semántica de entrega, throughput, orden, retención, coste y operación. `INES-MSG-001-C001`
2. **DEBE** separar eventos de dominio internos, eventos de integración y comandos; no publicar todo evento interno. `INES-MSG-001-C002`
3. **DEBE** versionar contratos, correlation ID, tenant scope, errores y políticas de retry/DLQ. `INES-MSG-001-C003`
4. **DEBE** consumidores deben tolerar duplicados si el transporte no garantiza exactamente una ejecución. `INES-MSG-001-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Tests de duplicados, reintentos, DLQ, contratos y observabilidad por mensaje.

## Riesgos a registrar
- Mensajes perdidos, poison messages, orden asumido.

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
| INES-MSG-001-C001 | manual_review | HIGH |
| INES-MSG-001-C002 | manual_review | HIGH |
| INES-MSG-001-C003 | manual_review | HIGH |
| INES-MSG-001-C004 | manual_review | HIGH |
| INES-MSG-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
