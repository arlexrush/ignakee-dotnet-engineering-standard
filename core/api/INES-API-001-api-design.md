# API Design

**ID:** INES-API-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** web-api

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** api.

## Objetivo
Establecer decisiones reproducibles y verificables sobre api design sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** contrato HTTP documentado mediante OpenAPI cuando haya consumidores; diseñar recursos y operaciones coherentes. `INES-API-001-C001`
2. **DEBE** usar métodos HTTP, códigos de estado y Problem Details de forma consistente según convenciones aprobadas. `INES-API-001-C002`
3. **DEBE** definir validación, paginación, filtros, idempotencia, límites de carga y correlación. `INES-API-001-C003`
4. **DEBE** no exponer entidades de persistencia ni filtrar datos de otros tenants. `INES-API-001-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- OpenAPI validado, ejemplos de errores, pruebas de contrato y autorización.

## Riesgos a registrar
- Cambios incompatibles, filtración, errores inconsistentes.

## Desarrollo operativo: Contratos HTTP

### Escenario de referencia
Ejemplo: PATCH de un recurso existente exige autenticación, autorización por identificador y tenant, validación, respuesta de error estable, control de concurrencia cuando corresponda y OpenAPI actualizado.

### Casos de verificación
Pruebas: 2xx, 400, 401, 403, 404, 409, idempotencia cuando aplica, paginación y comparación de contratos.



## Procedimiento común
Aplicar INES-GOV-003 para Controles transversales, Criterios de aceptación, Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-API-001-C001 | manual_review | HIGH |
| INES-API-001-C002 | manual_review | HIGH |
| INES-API-001-C003 | manual_review | HIGH |
| INES-API-001-C004 | manual_review | HIGH |
| INES-API-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
