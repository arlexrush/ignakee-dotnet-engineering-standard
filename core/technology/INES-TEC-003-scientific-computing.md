# Wolfram, MATLAB & Scientific Computing

**ID:** INES-TEC-003 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** scientific

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** technology.

## Objetivo
Establecer decisiones reproducibles y verificables sobre wolfram, matlab & scientific computing sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** seleccionar Wolfram/Mathematica, MATLAB/Simulink, Python, F# o bibliotecas .NET según cálculo simbólico/numérico y requisitos. `INES-TEC-003-C001`
2. **DEBE** definir precisión, tolerancias, unidades, estabilidad, validación matemática y reproducibilidad. `INES-TEC-003-C002`
3. **DEBE** aislar motores mediante Mathematical Services y adaptadores, sin lógica de negocio duplicada. `INES-TEC-003-C003`
4. **DEBE** revisar licencias comerciales, ejecución en servidor, costes y dependencia de proveedor. `INES-TEC-003-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Casos de referencia, error numérico medido, tests de regresión, licencias y coste.

## Riesgos a registrar
- Errores de precisión, resultados irreproducibles, licencias no aptas.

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
| INES-TEC-003-C001 | manual_review | HIGH |
| INES-TEC-003-C002 | manual_review | HIGH |
| INES-TEC-003-C003 | manual_review | HIGH |
| INES-TEC-003-C004 | manual_review | HIGH |
| INES-TEC-003-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
