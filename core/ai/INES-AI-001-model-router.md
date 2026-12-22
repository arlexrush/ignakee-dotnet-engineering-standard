# AI Model Router

**ID:** INES-AI-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** ai

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** ai.

## Objetivo
Establecer decisiones reproducibles y verificables sobre ai model router sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** router decide proveedor/modelo por capacidad, residencia de datos, latencia, coste, disponibilidad y política del tenant. `INES-AI-001-C001`
2. **DEBE** separar selección del modelo de los casos de negocio y del MCP tool gateway. `INES-AI-001-C002`
3. **DEBE** no permitir fallback a otro proveedor si viola consentimiento, residencia, clasificación o contrato de salida. `INES-AI-001-C003`
4. **DEBE** normalizar metadatos de respuesta, consumo y errores sin borrar capacidades específicas necesarias. `INES-AI-001-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Pruebas de routing por política, fallo, cuota, costes, privacidad y fallback denegado.

## Riesgos a registrar
- Fuga de datos, dependencia de proveedor, coste imprevisto.

## Desarrollo operativo: Inferencia gobernada

### Escenario de referencia
Ejemplo: un servicio de extracción estructurada pide capacidad JSON, presupuesto y región al router; la salida se valida antes de aplicar reglas del dominio. Si el proveedor falla, no cambiar a otro que incumpla residencia de datos.

### Casos de verificación
Pruebas: schema inválido, timeout, cuota, cambio de modelo, fallback bloqueado, fuga de datos y evaluación con casos de referencia.



## Procedimiento común
Aplicar INES-GOV-003 para Controles transversales, Criterios de aceptación, Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-AI-001-C001 | manual_review | HIGH |
| INES-AI-001-C002 | manual_review | HIGH |
| INES-AI-001-C003 | manual_review | HIGH |
| INES-AI-001-C004 | manual_review | HIGH |
| INES-AI-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
