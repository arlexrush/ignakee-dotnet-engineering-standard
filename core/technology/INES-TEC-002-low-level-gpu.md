# CUDA, Assembly & Low-level Computing

**ID:** INES-TEC-002 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** low-level

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** technology.

## Objetivo
Establecer decisiones reproducibles y verificables sobre cuda, assembly & low-level computing sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** exigir benchmark reproducible y perfil antes de añadir CUDA o Assembly. `INES-TEC-002-C001`
2. **DEBE** evaluar alternativas de alto nivel, intrinsics y librerías mantenidas. `INES-TEC-002-C002`
3. **DEBE** cUDA: comprobar GPU, compute capability, toolkit, driver, contenedores y fallback CPU. `INES-TEC-002-C003`
4. **DEBE** assembly/FFI: documentar ABI, ownership de memoria, arquitectura, compilador y pruebas multiplataforma. `INES-TEC-002-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Benchmarks con baseline, compatibilidad y test funcional equivalente.

## Riesgos a registrar
- Lock-in hardware, corrupción de memoria, fragilidad de ABI.

## Desarrollo operativo: Selección y portabilidad

### Escenario de referencia
Ejemplo: usar C# para API, TypeScript para frontend y Python solo para un componente ML justificado; integración mediante contrato estable y pruebas de compatibilidad.

### Casos de verificación
Pruebas: soporte de SDK, integración entre lenguajes, benchmark cuando se invoca rendimiento y licencia.



## Procedimiento común
Aplicar INES-GOV-003 para Controles transversales, Criterios de aceptación, Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-TEC-002-C001 | manual_review | HIGH |
| INES-TEC-002-C002 | manual_review | HIGH |
| INES-TEC-002-C003 | manual_review | HIGH |
| INES-TEC-002-C004 | manual_review | HIGH |
| INES-TEC-002-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
