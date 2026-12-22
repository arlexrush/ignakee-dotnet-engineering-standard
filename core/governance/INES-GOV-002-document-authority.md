# Autoridad y precedencia documental

**ID:** INES-GOV-002 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

- Fuente normativa por política: un único documento canónico identificado por ID.
- Los documentos resumidos históricos no pueden contradecir la política canónica.
- Un ADR aceptado es fuente de decisión del proyecto; cambiarlo requiere ADR sustituto y aprobación.
- Seguridad y permisos efectivos prevalecen sobre sugerencias y archivos de herramientas.
- Adapters contienen mapeos y limitaciones, nunca reglas que relajen Core/Protocol.
- Si dos políticas se contradicen, registrar incidencia y no ejecutar la acción sensible hasta decisión del mantenedor.
- Versiones de Core, Protocol y Adapters independientes, con compatibilidad explícita.

## Desarrollo operativo: Adopción y excepciones

### Escenario de referencia
Ejemplo: un proyecto que no usa Kubernetes no activa ese perfil; una excepción de seguridad requiere responsable, alcance, mitigación y caducidad.

### Casos de verificación
Pruebas: reglas aplicables, aprobaciones, evidencias y revisión de excepciones vencidas.



## Procedimiento común
Aplicar INES-GOV-003 para Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

El manifiesto de edición es el índice de fuentes y digest. La arquitectura de edición define la precedencia entre decisiones humanas y obligaciones; la excepción formal no relaja prohibiciones ni permisos técnicos.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-GOV-002-C801 | manual_review | HIGH |
| INES-GOV-002-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
