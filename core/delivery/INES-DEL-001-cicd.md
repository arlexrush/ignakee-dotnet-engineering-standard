# CI/CD

**ID:** INES-DEL-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** delivery

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** delivery.

## Objetivo
Establecer decisiones reproducibles y verificables sobre ci/cd sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** pipeline: source checks, restore, build, unit/integration/architecture/security, package, publish, deploy, verify y audit. `INES-DEL-001-C001`
2. **DEBE** gitHub Actions o Azure Pipelines son adaptadores; permisos de runners, secretos y entornos requieren controles reales. `INES-DEL-001-C002`
3. **DEBE** checks requeridos deben demostrar ejecución y PASS, no tratar skipped como prueba exitosa. `INES-DEL-001-C003`
4. **DEBE** producción mediante pipeline protegido con aprobación humana cuando exige la política. `INES-DEL-001-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Resultados CI enlazados a commit y artefacto, logs depurados y revisión.

## Riesgos a registrar
- Supply-chain compromise, permisos excesivos, bypass de gates.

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
| INES-DEL-001-C001 | manual_review | HIGH |
| INES-DEL-001-C002 | manual_review | HIGH |
| INES-DEL-001-C003 | manual_review | HIGH |
| INES-DEL-001-C004 | manual_review | HIGH |
| INES-DEL-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
