# Containerization

**ID:** INES-PLT-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** container

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** platform.

## Objetivo
Establecer decisiones reproducibles y verificables sobre containerization sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** imágenes base soportadas y fijadas por digest cuando la cadena de suministro lo requiera. `INES-PLT-001-C001`
2. **DEBE** build multi-stage, usuario no root si compatible, filesystem mínimo y sin secretos en layers. `INES-PLT-001-C002`
3. **DEBE** probes, signals, recursos, logging, SBOM/escaneo según riesgo. `INES-PLT-001-C003`
4. **DEBE** separar imagen de configuración y promover mismo digest entre entornos. `INES-PLT-001-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Dockerfile revisado, scan, build, arranque y shutdown controlado.

## Riesgos a registrar
- Secretos en imagen, privilegios excesivos.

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
| INES-PLT-001-C001 | manual_review | HIGH |
| INES-PLT-001-C002 | manual_review | HIGH |
| INES-PLT-001-C003 | manual_review | HIGH |
| INES-PLT-001-C004 | manual_review | HIGH |
| INES-PLT-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
