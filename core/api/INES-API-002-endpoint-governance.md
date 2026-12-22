# Endpoint Governance

**ID:** INES-API-002 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** web-api

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** api.

## Objetivo
Establecer decisiones reproducibles y verificables sobre endpoint governance sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** cada endpoint tiene dueño, contrato, permisos por operación y recurso, versionado y observabilidad. `INES-API-002-C001`
2. **DEBE** separar rutas públicas, administrativas y internas; aplicar rate limits y cuotas por riesgo. `INES-API-002-C002`
3. **DEBE** revisar BOLA/BFLA, propiedades sensibles, input validation, abuso y SSRF en operaciones externas. `INES-API-002-C003`
4. **DEBE** no considerar ocultación de botones frontend como autorización backend. `INES-API-002-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Matriz de permisos, tests 401/403/404 según política, tests cross-tenant.

## Riesgos a registrar
- Acceso no autorizado, abuso de endpoints, inventario desactualizado.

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
| INES-API-002-C001 | manual_review | HIGH |
| INES-API-002-C002 | manual_review | HIGH |
| INES-API-002-C003 | manual_review | HIGH |
| INES-API-002-C004 | manual_review | HIGH |
| INES-API-002-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
