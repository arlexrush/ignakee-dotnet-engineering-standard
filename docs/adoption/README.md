# Guía de adopción de INES

Esta guía es informativa. Describe cómo implantar la edición 0.7.0-review y la implementación de referencia .NET 10 sin convertir una propuesta de revisión en una certificación. Las políticas canónicas están identificadas en [el manifiesto](../../registry/manifest.json), y los criterios verificables en [el catálogo de controles](../../registry/controls.json).

INES se aplica al proyecto de software y a las tareas ejecutadas por humanos o agentes. El evaluador C# funciona como herramienta auxiliar aunque el producto use otro lenguaje o una versión anterior de .NET.

## Escoge tu punto de partida

| Estado del producto | Guía | Primera entrega | Qué no hacer |
|---|---|---|---|
| Aún no existe | [Proyecto nuevo](01-proyecto-nuevo.md) | Adopción aprobada, perfiles iniciales, arquitectura y pipeline básico | Sobrediseñar o activar perfiles que no corresponden |
| Desarrollo activo | [Proyecto en curso](02-proyecto-en-curso.md) | Línea base evaluada, brechas y plan incremental | Reescribir todo o bloquear cambios por controles históricos no evaluados sin un plan |
| Entregado, legado o en producción | [Proyecto culminado](03-proyecto-culminado.md) | Informe de revisión de una versión exacta y plan de mantenimiento | Confundir entrega anterior con conformidad, o modificar producción para realizar una auditoría |

Continúa con [integración práctica](04-integracion-y-ci.md), [ejemplos ejecutables](05-ejemplos.md) y [operación y seguimiento](06-operacion-y-evidencias.md).

## Flujo mínimo común

1. **Fijar la edición.** Seleccionar un commit revisado de este repositorio; guardar su SHA, el hash SHA-256 de `registry/manifest.json`, la versión de componentes y la revisión de implementación. No consumir una rama flotante durante una evaluación.
2. **Identificar sujeto.** Proyecto, revisión inmutable (SHA real o identificador de artefacto con trazabilidad), entorno, periodo, responsable y alcance. Diferenciar evaluación de proyecto, tarea y adaptador.
3. **Inventariar capacidades.** Declarar baseline y perfiles según código, infraestructura, despliegues y uso real de IA. Contrastar perfiles detectados con los declarados. La unión y las implicaciones de perfiles determinan los controles.
4. **Clasificar el riesgo.** T0 a T3 por impacto real, reversibilidad, datos, autorización efectiva y entorno. Aplicar el máximo relevante. No declarar un riesgo menor porque la herramienta no tiene información.
5. **Determinar obligaciones.** Leer las políticas completas y el catálogo, separar MUST de SHOULD, registrar por qué un requisito condicional no procede. Los controles C900 exigen evaluación integral de cláusulas, no una casilla genérica.
6. **Capturar evidencia.** Ejecutar comprobaciones autorizadas; documentar alcance, revisión, fuente, identidad, inspección, fecha y limitaciones. El evaluador autorizado contrasta la evidencia original.
7. **Evaluar y decidir.** Crear assessment.json; ejecutar la CLI. Clasificar brechas, asignar responsables y fechas; registrar decisión del propietario. El programa no otorga permisos ni certifica el producto.
8. **Repetir.** Evaluar cambios de alcance, perfiles, riesgo, edición, despliegue o evidencia afectada.

### Perfiles de referencia

| Capacidad real | Perfil |
|---|---|
| Cualquier proyecto | baseline (siempre) |
| Aplicación .NET, independientemente de su versión | dotnet |
| Agentes con herramientas | agent |
| API HTTP, interfaz, persistencia | web-api, frontend, data según corresponda |
| Mensajería y servicios/modelos IA | messaging, ai según corresponda |
| Consumo o exposición MCP | mcp-client, mcp-server |
| Contenedores, Aspire/Compose, Kubernetes, IaC | container, orchestration, kubernetes, iac según corresponda |
| CI/CD, entornos, despliegues | delivery |
| Computación científica y GPU/bajo nivel | scientific, low-level |

La lista no sustituye al registro. Kubernetes implica container y delivery; orchestration implica container; iac implica delivery. La CLI incorpora esas implicaciones. Los perfiles no indican una puntuación; un control obligatorio fallido no se compensa con otros éxitos.

## Responsabilidades

| Rol | Responsabilidad |
|---|---|
| Propietario técnico / producto | Aprobar alcance, edición, priorización y decisiones de adopción |
| Ejecutor humano o agente | Implementar y entregar evidencia de la acción autorizada |
| Evaluador | Inspeccionar evidencia y asegurar identidad, independencia y revisión según riesgo |
| Aprobador autorizado | Aprobar excepciones admitidas y acciones sensibles dentro de su autoridad |
| Responsable de seguridad y operaciones | Validar permisos efectivos, incidentes, recuperación y cambios de producción |

En equipos pequeños una persona puede asumir varios roles cuando el riesgo y las políticas lo admiten. No eliminar la independencia requerida por evidencia E2/E3, controles críticos o aprobaciones sensibles.

## Artefactos de adopción

Usa [INES_ADOPTION.md](../../templates/INES_ADOPTION.md), la [lista inicial](../../templates/adoption/checklist.md), el [inventario de perfiles](../../templates/adoption/profile-inventory.md), el [registro de brechas](../../templates/adoption/gap-register.md), el [modelo de decisión](../../templates/adoption/adoption-decision.md) la [plantilla de instrucciones para agentes](../../templates/adoption/AGENTS.example.md) y la [revisión integral de política](../../templates/policy-review.md). Son formatos auxiliares, no evidencia por sí mismos. Los contratos mecanizables están en [schemas](../../schemas/).

Una adopción documental no autoriza automáticamente una acción sobre producción. La transición de observación a bloqueo exige propietario, gates efectivos, política aprobada y ruta de remediación.
