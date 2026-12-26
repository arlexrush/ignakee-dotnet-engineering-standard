# INES-HAR-001 | Harness mínimo y autonomía del agente (propuesta 0.8)

**Estado:** propuesta para la edición 0.8, no normativa en 0.7.0-review.
**Base de evidencia:** Freehand (Zeng et al., Microsoft Research, arXiv:2612.02442, diciembre 2026), preprint sin replicación externa. Sus cifras (+5,1 puntos, −49 % de coste, otros harness 17–62 % más lentos en 11 configuraciones) son afirmaciones de los autores y se adoptan aquí como hipótesis de diseño a validar en piloto propio, no como hechos.

## 1. Principio

El harness decide lo mínimo. INES prescribe resultados, límites duros y evidencia; no prescribe el proceso interno del agente.

Cada preset del harness es una decisión tomada por el modelo antes de ver la tarea. Con modelos frontera, esas decisiones cuestan más de lo que ahorran; con modelos débiles, ayudan. Por tanto la cantidad de prescripción es función de la capacidad demostrada del modelo, no una constante del estándar.

## 2. Qué da el harness (y solo esto)

1. **Shell**: una interfaz de ejecución general con timeout elegido por el agente dentro de un techo de seguridad. Las herramientas especializadas son opcionales y se justifican por evidencia, no por defecto.
2. **Memoria propia**: el agente gestiona su contexto (qué conservar, resumir o descartar) con acceso a su historial y a la memoria del proyecto. Sin compactación automática por umbral que decida por él; sí con límites duros de ventana y coste.
3. **Medidor**: tokens, coste, tiempo y presupuesto restante visibles para el agente en cada turno. Sin medidor no hay autonomía responsable: el agente no puede optimizar lo que no ve.

## 3. Qué sigue siendo límite duro (no es jaula, es guardarraíl)

La lección amarga aplica a la prescripción de proceso, no a la seguridad ni a la evidencia. Permanecen intactos y fuera de la discreción del agente:

- Permisos efectivos y denegación por defecto (INES-ACP-001/003). Un prompt nunca concede autorización.
- Sandbox y aislamiento de entorno proporcionales al riesgo T0–T3. Freehand no aporta sandbox; INES lo exige donde el riesgo lo pide.
- Evidencia real: NOT_RUN nunca es PASS; estados de trabajo, verificación y conformidad separados (INES-CNF-001).
- Sin push directo a ramas protegidas, sin autoaprobación ni fusión de ramas protegidas; PR a `develop` con alcance, riesgos y pruebas.
- Secretos fuera de prompts, logs y repositorio; datos de personas minimizados.

## 4. Qué deja de prescribirse

- Secuencias obligatorias de pasos para resolver la tarea. Las gates de INES verifican el resultado y la evidencia, no el orden interno de trabajo.
- Suites de herramientas fijas y timeouts fijos por operación.
- Prefijos estáticos largos repetidos en cada turno. La superficie de instrucciones del repo (AGENTS.md) debe ser breve (orden de 200–350 palabras) y apuntar a la fuente canónica, no copiarla.
- Recordatorios periódicos de flujo durante la ejecución, salvo alertas de seguridad o de presupuesto.

## 5. Niveles de capacidad

| Nivel | Modelo | Prescripción |
|---|---|---|
| H0 | Frontera demostrado en piloto | Harness mínimo: shell, memoria, medidor |
| H1 | Capaz con fallos de planificación | Harness mínimo + checklist de entrega y plantillas |
| H2 | Débil o no evaluado | Harness completo: flujo guiado, herramientas acotadas, gates paso a paso |

El nivel se asigna por evidencia en tareas reales del proyecto (tasa de éxito, coste por cambio verificado, retrabajo), se revisa al cambiar de modelo y se registra en INES_ADOPTION.md. Ante la duda, H2. Subir de nivel exige datos; bajar, un solo incidente grave.

## 6. Medición obligatoria

Todo piloto y toda adopción registran por tarea: nivel de riesgo, modelo y nivel H, tokens, coste, tiempo, resultado de verificación y retrabajo. Sin estos datos no se afirma que un harness sea mejor que otro, y la edición no se ratifica sobre impresiones.

## 7. Controles propuestos

- INES-HAR-001-C001 (MUST, agent): el harness expone shell, memoria propia y medidor de coste/tiempo al agente.
- INES-HAR-001-C002 (MUST, agent): ningún preset de proceso (flujo, herramientas, timeouts, compactación) se impone a un modelo H0 sin evidencia de que mejora el resultado en ese proyecto.
- INES-HAR-001-C003 (MUST, baseline): los límites duros de la sección 3 no se relajan por nivel de capacidad.
- INES-HAR-001-C004 (SHOULD, agent): instrucciones estáticas del repo ≤350 palabras, con referencias a la fuente canónica.
- INES-HAR-001-C005 (MUST, delivery): coste, tiempo y retrabajo por tarea registrados y revisables.
