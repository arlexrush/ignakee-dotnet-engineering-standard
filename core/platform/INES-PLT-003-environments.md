# Environment Management

**ID:** INES-PLT-003 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** delivery

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** platform.

## Objetivo
Establecer decisiones reproducibles y verificables sobre environment management sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** distinguir ramas feature/develop/staged/master de entornos local/preview/development/testing/staging/production. `INES-PLT-003-C001`
2. **DEBE** datos, secretos, redes y permisos aislados por entorno; nombres no garantizan aislamiento. `INES-PLT-003-C002`
3. **DEBE** preview environments efímeros sin credenciales productivas. `INES-PLT-003-C003`
4. **DEBE** promover artefactos inmutables verificados en vez de reconstruir por entorno cuando sea viable. `INES-PLT-003-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Matriz de permisos, inventario de variables y pruebas de promoción.

## Riesgos a registrar
- Cruce de credenciales, drift, datos reales en pruebas.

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
| INES-PLT-003-C001 | manual_review | HIGH |
| INES-PLT-003-C002 | manual_review | HIGH |
| INES-PLT-003-C003 | manual_review | HIGH |
| INES-PLT-003-C004 | manual_review | HIGH |
| INES-PLT-003-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
