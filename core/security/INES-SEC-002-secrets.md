# Secrets Management

**ID:** INES-SEC-002 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** security.

## Objetivo
Establecer decisiones reproducibles y verificables sobre secrets management sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** secretos nunca en Git, imagen, prompt ni logs; referencias y gestores separados por entorno. `INES-SEC-002-C001`
2. **DEBE** ciclo de vida: emitir, distribuir, utilizar, rotar, revocar y auditar; credenciales de corta duración si es posible. `INES-SEC-002-C002`
3. **DEBE** cI debe usar identidades federadas o credenciales limitadas cuando proveedor lo permita. `INES-SEC-002-C003`
4. **DEBE** rotación y respuesta ante exposición probadas; proteger archivos de estado IaC y backups. `INES-SEC-002-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Inventario sin valores, scan de secretos, controles de acceso y ensayo de revocación.

## Riesgos a registrar
- Exfiltración, privilegios persistentes, secretos en logs.

## Desarrollo operativo: Control de privilegios

### Escenario de referencia
Ejemplo: un pipeline de staging puede leer solo secretos de staging; la ejecución de una herramienta de agente no hereda permisos de producción.

### Casos de verificación
Pruebas: acceso denegado, secreto revocado, rotación, permisos por entorno, logs depurados y recuperación.



## Procedimiento común
Aplicar INES-GOV-003 para Controles transversales, Criterios de aceptación, Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-SEC-002-C001 | manual_review | HIGH |
| INES-SEC-002-C002 | manual_review | HIGH |
| INES-SEC-002-C003 | manual_review | HIGH |
| INES-SEC-002-C004 | manual_review | HIGH |
| INES-SEC-002-C801 | mixed | CRITICAL |
| INES-SEC-002-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
