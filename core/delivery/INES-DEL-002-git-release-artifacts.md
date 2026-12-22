# Git, Releases & Artifacts

**ID:** INES-DEL-002 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** delivery

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** delivery.

## Objetivo
Establecer decisiones reproducibles y verificables sobre git, releases & artifacts sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** estrategia de ramas seleccionada por proyecto; feature/develop/staged/master es opción, no ley universal. `INES-DEL-002-C001`
2. **DEBE** pR con alcance, riesgos, pruebas, ADR y revisión según T0-T3. `INES-DEL-002-C002`
3. **DEBE** artefactos versionados y firmados/verificados según riesgo; promover mismo digest. `INES-DEL-002-C003`
4. **DEBE** cambios de DB y feature flags requieren compatibilidad y estrategia de rollback. `INES-DEL-002-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Historial de commit/PR, hash de imagen, notas de release, aprobaciones.

## Riesgos a registrar
- Divergencia entre ramas, release no reproducible.

## Desarrollo operativo: Promoción verificable

### Escenario de referencia
Ejemplo: una PR vinculada a una historia activa tests y escaneo; CI publica imagen con digest; staging la verifica y producción promueve el mismo artefacto mediante aprobación.

### Casos de verificación
Pruebas: branch protection, checks omitidos, artefacto alterado, secretos en runner, aprobación y rollback.



## Procedimiento común
Aplicar INES-GOV-003 para Controles transversales, Criterios de aceptación, Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-DEL-002-C001 | manual_review | HIGH |
| INES-DEL-002-C002 | manual_review | HIGH |
| INES-DEL-002-C003 | manual_review | HIGH |
| INES-DEL-002-C004 | manual_review | HIGH |
| INES-DEL-002-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
