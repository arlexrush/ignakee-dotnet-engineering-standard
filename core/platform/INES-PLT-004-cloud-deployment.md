# Cloud Deployment

**ID:** INES-PLT-004 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** delivery

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** platform.

## Objetivo
Establecer decisiones reproducibles y verificables sobre cloud deployment sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** evaluar PaaS, VM, contenedores y Kubernetes gestionado en Azure/AWS/GCP/Hetzner por coste, residencia, RTO/RPO y operación. `INES-PLT-004-C001`
2. **DEBE** definir red, TLS, firewall, DNS, backups, logging, despliegue y rollback. `INES-PLT-004-C002`
3. **DEBE** no asumir servicios gestionados equivalentes entre proveedores. `INES-PLT-004-C003`
4. **DEBE** la migración de proveedor requiere ADR, inventario de dependencias y plan de salida. `INES-PLT-004-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Runbook de despliegue, restauración, smoke tests y telemetría.

## Riesgos a registrar
- Vendor lock-in, SPOF, costes inesperados.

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
| INES-PLT-004-C001 | manual_review | HIGH |
| INES-PLT-004-C002 | manual_review | HIGH |
| INES-PLT-004-C003 | manual_review | HIGH |
| INES-PLT-004-C004 | manual_review | HIGH |
| INES-PLT-004-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
