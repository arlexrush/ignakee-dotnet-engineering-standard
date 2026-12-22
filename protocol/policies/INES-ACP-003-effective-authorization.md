# INES-ACP-003 | Decisión efectiva de autorización

**ID:** INES-ACP-003 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** agent

La evaluación intersecta restricciones técnicas, política adoptada, tarea, identidad y aprobación. Denegar ante falta de información, conflicto o ausencia de control independiente. La decisión final ALLOW o DENY se distingue de la clasificación ALLOW, CONDITIONAL, HUMAN_APPROVAL o DENY de ACP-001.

1. Resolver identidad autenticada, acción normalizada, recurso exacto, entorno efectivo, tenant cuando aplique, revisión y alcance.
2. Consultar política vigente y permisos técnicos reales. DENY prevalece. Si se desconoce el resultado del control técnico, DENY.
3. Evaluar condiciones, contexto, riesgo, vigencia y capacidad efectiva. Un CONDITIONAL sin condición satisfecha se deniega.
4. Si requiere HUMAN_APPROVAL, comprobar aprobador autorizado distinto del ejecutor, intención, acción, recurso/tenant, entorno, revisión, alcance, vigencia y no revocación. Una aprobación no elimina un DENY y se invalida si cambian los parámetros vinculados.
5. Emitir Authorization Decision con referencias a política y evidencia, razón, timestamp y vencimiento. Ejecutar mediante enforcement independiente de texto del agente. Revalidar inmediatamente antes de ejecutar; evitar reutilización fuera de alcance.
6. Registrar resultado real y, ante denegación, no buscar rutas alternativas para eludirla.

No se concede autonomía por existir una herramienta. El agente puede preparar una propuesta de acción reservada; el ejecutor humano o pipeline protegido se autoriza de forma separada. El contrato de decisión es un registro, no una credencial.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-ACP-003-C801 | mixed | CRITICAL |
| INES-ACP-003-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
