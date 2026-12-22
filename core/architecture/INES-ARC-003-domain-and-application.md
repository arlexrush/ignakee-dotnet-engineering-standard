# Domain & Application Architecture

**ID:** INES-ARC-003 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** architecture.

## Objetivo
Establecer decisiones reproducibles y verificables sobre domain & application architecture sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** definir bounded contexts y lenguaje ubicuo solo cuando el dominio lo justifique; no confundir entidades EF con agregados de negocio. `INES-ARC-003-C001`
2. **DEBE** ubicar invariantes en el componente propietario; preservar atomicidad y validar entradas en el límite del caso de uso. `INES-ARC-003-C002`
3. **DEBE** separar modelos de transporte, persistencia y dominio cuando sus ciclos de vida difieran. `INES-ARC-003-C003`
4. **DEBE** usar interfaces en fronteras que requieran sustitución o pruebas, no como decoración de cada clase. `INES-ARC-003-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Mapa de módulos, ownership de datos, ADR de límites, pruebas de invariantes y dependencias prohibidas.

## Riesgos a registrar
- Acoplamiento transversal, modelos anémicos por accidente, transacciones excesivas.

## Desarrollo operativo: Límites arquitectónicos

### Escenario de referencia
Ejemplo: el módulo APU mantiene sus invariantes y publica contratos; otro módulo no accede a sus tablas internas ni a sus clases de infraestructura.

### Casos de verificación
Pruebas: invariantes, referencias prohibidas, contratos, concurrencia y pruebas de arquitectura derivadas de ADR.



## Procedimiento común
Aplicar INES-GOV-003 para Controles transversales, Criterios de aceptación, Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-ARC-003-C001 | manual_review | HIGH |
| INES-ARC-003-C002 | manual_review | HIGH |
| INES-ARC-003-C003 | manual_review | HIGH |
| INES-ARC-003-C004 | manual_review | HIGH |
| INES-ARC-003-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
