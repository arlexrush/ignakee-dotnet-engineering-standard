# INES-CNF-001 | Evaluación de conformidad

**ID:** INES-CNF-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

## 1. Objeto y sujetos

La conformidad se evalúa para un proyecto, tarea/revisión, adaptador o evaluador. El catálogo incluido y el evaluador de referencia cubren proyecto/tarea; la evaluación de adaptadores exige la suite de INES-ADP-001. No transferir estatus de uno a otro. El informe identifica edición exacta, catálogo, perfiles, sujeto, revisión, entorno, periodo, responsable, alcance y método.

## 2. Registro y aplicabilidad

Cada control tiene ID persistente, referencia a política canónica, requisito, obligatoriedad, perfil, severidad, método, evidencia y criterio de aceptación. No reciclar IDs. Las políticas con prosa extensa requieren revisión integral con lista de cláusulas y evidencias; el registro inicial atomiza las enumeraciones normativas explícitas y algunos controles fundamentales. Esta revisión no equivale a automatización de todas las cláusulas.

Baseline siempre activo. Incorporar perfiles declarados y aquellos detectados con evidencia de capacidades reales; la unión activa los controles. Los requisitos condicionales dentro de un control se evalúan dentro de su alcance: cada caso no aplicable exige motivo y revisión en la evidencia, sin ocultar el resto. Si no se conoce aplicabilidad, no emitir COMPLIANT. No usar NOT_APPLICABLE para falta de herramienta o información.

## 3. Evaluación de evidencia

- E0: afirmación no comprobada; insuficiente para PASS.
- E1: evidencia revisada por evaluador, con referencia a registro original, identidad y revisión.
- E2: evidencia de fuente independiente y controlada (CI o revisión segregada), verificada en origen.
- E3: evidencia independiente con integridad/autenticidad comprobada por mecanismo adecuado al riesgo.

T0/T1: E1 como mínimo. T2/T3 o control crítico: E2 como mínimo; E3 si el proyecto o contrato lo exige. No se asigna un nivel por la mera presencia de un hash. Un resumen del agente no sustituye un registro originario. Revalidar fuente, revisión, fecha, entorno, control y alcance; si cambia la revisión, repetir las comprobaciones afectadas. La persona responsable verifica evidencias externas, firma o integridad donde aplique. La herramienta de referencia no tiene acceso a esas fuentes y recibe una declaración explícita de la inspección.

PASS exige todas las comprobaciones obligatorias de un control satisfechas, revisión del alcance y evidencia suficiente. FAIL acredita incumplimiento. NOT_RUN o INCONCLUSIVE no equivalen a éxito. Una evidencia conflictiva bloquea COMPLIANT hasta reconciliación.

## 4. Estados y agregación

| Estado por control | Significado |
|---|---|
| COMPLIANT | PASS con evidencia suficiente para el control completo |
| NON_COMPLIANT | Incumplimiento confirmado |
| PARTIALLY_COMPLIANT | Hay evidencia suficiente de parte, quedan comprobaciones pendientes |
| NOT_ASSESSED | Falta evidencia válida, datos o evaluación |
| NOT_APPLICABLE | El control queda fuera de los perfiles/alcance aprobados |
| EXCEPTION_ACCEPTED | Incumplimiento con excepción válida, declarada de forma separada |

El evaluador no recibe un estado de conformidad autoasignado: lo deriva de resultados declarados y referencias. Precedencia para obligaciones aplicables: NON_COMPLIANT vence a NOT_ASSESSED; si no hay incumplimiento pero hay alguna evaluación faltante, el resultado es NOT_ASSESSED cuando no hay ningún control satisfecho, PARTIALLY_COMPLIANT si hay avance; una excepción válida produce PARTIALLY_COMPLIANT y nunca COMPLIANT. Los controles recomendados se informan aparte. No promediar un fallo crítico con otros éxitos.

Una integración requiere todos los controles obligatorios satisfechos o excepciones admitidas y verificadas, ninguna obligación pendiente, gates requeridas satisfechas y aprobación del flujo de entrega. Una excepción no autoriza ejecutar una acción prohibida. El evaluador declara elegibilidad documental, no desbloquea el pipeline ni concede permiso.

## 5. Excepciones

Un registro identifica control, sujeto, revisión, entorno, responsable y aprobador autorizado diferente del ejecutor, justificación, mitigación, riesgo residual, vencimiento UTC y evidencia de aprobación independiente. Vencimiento, revocación, evidencia no verificable o cambio de alcance invalidan. Denegación técnica, falsificación de evidencia, exposición deliberada de secretos y ausencia de autorización efectiva no son excepcionables. Los controles CRITICAL del catálogo inicial no admiten excepción. Una excepción aceptada no cambia FAIL en PASS.

## 6. Verificación y mantenimiento

Revisar el catálogo con el estándar; validar IDs únicos, referencias válidas, perfiles, versión y criterio. Publicar escenarios positivos, negativos y de falta de datos. Proteger identidad de evidencias, segregación del aprobador y revisión de versiones. Registrar qué checks son automáticos, manuales o mixtos y qué no es verificable. Los informes pueden almacenarse en cualquier soporte con integridad y permisos adecuados.

El evaluador incluido implementa el subconjunto estructurado de esta política (aplicabilidad por perfiles, resultados, evidencias declaradas y excepciones). Su resultado se limita a ese alcance. Las evaluaciones integrales y fuentes externas son responsabilidad del evaluador autorizado.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-CNF-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
