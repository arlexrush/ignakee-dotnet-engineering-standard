# Aplicar INES a un proyecto culminado, legado o en producción

**Objetivo:** conocer el estado de una entrega exacta y preparar mantenimiento seguro. INES no puede certificar retroactivamente actividades que no fueron registradas.

## Auditoría inicial

1. Definir si se audita una versión histórica, un producto desplegado o la última revisión mantenible. Identificar etiqueta, SHA, artefacto (digest cuando exista), versión y entorno; no asumir que repositorio y despliegue coinciden.
2. Obtener autorización para leer código, documentación y fuentes de evidencia. Usar copias, informes existentes y entornos aislados o de pruebas autorizados. No ejecutar pruebas intrusivas sobre producción como parte de una revisión documental.
3. Reconstruir inventario con dependencias, contratos, datos, permisos, operación, recuperación, incidentes, soporte y agentes cuando existan.
4. Verificar evidencia original de la entrega y los resultados actuales de comprobaciones autorizadas. Separar hechos históricos de mediciones posteriores; no alterar fechas ni elevar E0 por reconstrucción documental.
5. Revisar toda obligación aplicable y documentar ausencias. Si no existen pruebas históricas suficientes, marcar NOT_ASSESSED. Si una comprobación autorizada confirma fallo, registrar NON_COMPLIANT con revisión y entorno exactos.
6. Emitir informe, asignar responsables y decidir mantenimiento, modernización o retirada. No cambiar el estado histórico de la entrega ni declarar certificación.

## Plan de remediación

| Tipo de producto | Actuación |
|---|---|
| En producción con mantenimiento | Priorización por riesgos, ventanas y rollback; probar en entorno no productivo antes de una entrega autorizada |
| En producción sin mantenimiento | Identificar propietario y soporte, contener riesgos confirmados, acordar continuidad o retirada |
| Entregado, sin acceso a operación | Evaluar artefactos y evidencia autorizados; explicitar que el entorno productivo no fue verificado |
| Archivado o retirado | Preservar revisión, evidencias e inventario, verificar retención y revocación de accesos con responsables |

El resultado de una prueba de staging no acredita que el despliegue productivo ejerza el mismo control. Relaciona evidencia con su entorno sin transferirla artificialmente.

## Ejemplo

Un producto entregado, con API y base de datos, se revisa sobre un entorno de auditoría aislado. Una prueba independiente confirma un incumplimiento de autorización de recurso/tenant. El [assessment sintético de producto entregado](../../examples/adoption/assessment-delivered.json) produce NON_COMPLIANT en el control crítico INES-SEC-001-C801; no admite excepción. El informe no ordena un despliegue. El responsable gestiona el incidente, acuerda mitigaciones, verifica la corrección sobre una revisión nueva y decide la promoción.

## Entregables

- Identidad verificable de la versión auditada, alcance, entorno y responsables.
- Revisión integral y evidencias reales o limitaciones explícitas.
- Informe de conformidad con estados por control.
- Registro de riesgos y brechas, plan de remediación y criterio de reevaluación.
- Decisión del propietario sobre mantener, restringir, modernizar o retirar. Separar el informe de la autorización efectiva de operaciones.
