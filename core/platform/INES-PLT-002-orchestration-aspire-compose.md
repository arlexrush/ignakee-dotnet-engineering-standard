# Orchestration, Aspire & Compose

**ID:** INES-PLT-002 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** orchestration

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** platform.

## Objetivo
Establecer decisiones reproducibles y verificables sobre orchestration, aspire & compose sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** seleccionar Compose, Aspire, Kubernetes o PaaS por requisitos operativos, no por moda. `INES-PLT-002-C001`
2. **DEBE** aspire AppHost sirve para modelar y facilitar desarrollo; validar mecanismo real de despliegue por destino. `INES-PLT-002-C002`
3. **DEBE** compose en VM es opción si RTO/RPO, escala y operación lo permiten. `INES-PLT-002-C003`
4. **DEBE** documentar dependencias, networking, readiness, volúmenes, configuración y recuperación. `INES-PLT-002-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Pruebas de arranque, caída de dependencia, configuración por entorno y despliegue.

## Riesgos a registrar
- Confundir AppHost con orquestador de producción, SPOF no aceptado.

## Desarrollo operativo: Operación por entorno

### Escenario de referencia
Ejemplo: el mismo digest de imagen pasa de staging a producción con distinta configuración inyectada; el despliegue valida readiness y permite revertir sin asumir que los cambios de datos son reversibles.

### Casos de verificación
Pruebas: caída de contenedor, ausencia de secreto, network isolation, upgrade, smoke test, restauración y rollout fallido.



## Procedimiento común
Aplicar INES-GOV-003 para Controles transversales, Criterios de aceptación, Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-PLT-002-C001 | manual_review | HIGH |
| INES-PLT-002-C002 | manual_review | HIGH |
| INES-PLT-002-C003 | manual_review | HIGH |
| INES-PLT-002-C004 | manual_review | HIGH |
| INES-PLT-002-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
