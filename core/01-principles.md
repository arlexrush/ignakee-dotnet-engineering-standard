# INES Core: principios generales

**ID:** INES-CORE-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

**DEBE** indica obligación; **DEBERÍA** preferencia justificable; **PUEDE** opción.

- Comprender objetivos, riesgos, criterios de aceptación y límites antes de implementar cambios no triviales.
- Favorecer el menor diseño mantenible que funcione. No introducir abstracciones ni infraestructura por moda.
- Respetar decisiones arquitectónicas vigentes, límites de módulos, contratos y propiedad de datos.
- Tratar seguridad, privacidad, operación y pruebas como requisitos de ingeniería, no como pasos finales.
- Documentar decisiones duraderas en ADR y preservar compatibilidad o plan de evolución.
- Los resultados de compilación, pruebas, revisión y entorno deben apoyarse en evidencias reales.
- Mantener cambios limitados al alcance e incluir reversión cuando la operación pueda afectar datos o producción.
- Registrar excepciones de obligaciones con justificación, responsable, aprobación y revisión de caducidad.

**Definition of Done:** aceptación cumplida; tests relevantes con evidencia, riesgos y excepciones explícitos; contratos, datos y seguridad revisados cuando proceda; documentación actualizada y entrega revisable.

No todos los cambios requieren un expediente: la intensidad depende de riesgo T0-T3.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-CORE-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
