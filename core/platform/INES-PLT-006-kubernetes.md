# Kubernetes

**ID:** INES-PLT-006 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** kubernetes

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** platform.

## Objetivo
Establecer decisiones reproducibles y verificables sobre kubernetes sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** justificar Kubernetes por escala, resiliencia, despliegue o gobernanza antes de adoptarlo. `INES-PLT-006-C001`
2. **DEBE** definir Deployment/StatefulSet/Job según carga, Services/Gateway, storage y política de red. `INES-PLT-006-C002`
3. **DEBE** rBAC mínimo, ServiceAccounts, Pod Security Standards, Secrets externos cuando proceda, requests/limits y probes. `INES-PLT-006-C003`
4. **DEBE** versionar Helm/Kustomize/manifests y evaluar GitOps o CI push con controles de promoción. `INES-PLT-006-C004`
5. **DEBE** revisar backups de estado y cluster, upgrades, coste y ownership de operaciones. `INES-PLT-006-C005`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Validación de manifiestos, políticas de seguridad, smoke test de rollout, restauración y rollback.

## Riesgos a registrar
- Privilegios de cluster, network policy sin CNI compatible, pérdida de volúmenes.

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
| INES-PLT-006-C001 | manual_review | HIGH |
| INES-PLT-006-C002 | manual_review | HIGH |
| INES-PLT-006-C003 | manual_review | HIGH |
| INES-PLT-006-C004 | manual_review | HIGH |
| INES-PLT-006-C005 | manual_review | HIGH |
| INES-PLT-006-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
