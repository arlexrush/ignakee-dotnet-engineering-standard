# Contrato de ejecución y gates

**ID:** INES-ACP-004 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** agent

1. **Context Gate:** Context Brief READY o READY_WITH_ASSUMPTIONS permitido para tarea reversible.
2. **Permission Gate:** acción y recursos autorizados por ACP-001; decisiones humanas si corresponde.
3. **Planning Gate:** criterios de aceptación, riesgo T0-T3, slices, pruebas y rollback.
4. **Execution Gate:** cambios mínimos en superficie permitida; no sobrescribir trabajo ajeno.
5. **Verification Gate:** evidencias reales; FAIL/NOT_RUN no se convierten en éxito.
6. **Delivery Gate:** diff y revisión, documentación, informe, PR cuando autorizado.

Contratos de entrada: proyecto/versión INES, issue/alcance, branch, intención, permisos y decisiones. Salida: artefactos/commit, criterios cumplidos, pruebas con resultados, riesgos, estado de trabajo y handoff. Plan no es autorización. El agente no completa tareas sensibles fingiendo conformidad.

Para cada sesión: recuperar estado, confirmar rama/commit y resultados; registrar siguiente operación segura.

Antes de Context Gate, evaluar permiso de cada lectura. Revalidar Permission Gate antes de cada acción relevante y al cambiar contexto. La reanudación requiere Recovery Gate según INES-REC-001. Los estados canónicos de trabajo, verificación y entrega se definen en architecture.md.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-ACP-004-C801 | mixed | CRITICAL |
| INES-ACP-004-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
