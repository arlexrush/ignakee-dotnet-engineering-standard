# Programa INES 0.8: de estándar en revisión a estándar operable

Objetivo: que INES se pueda aplicar en los repos ya iniciados y en los nuevos con coste proporcional, evidencia automática donde sea posible y harness mínimo para modelos frontera (INES-HAR-001). Estándar de clase mundial significa: pocos controles, bien calibrados, mayoritariamente automatizados, medidos en piloto real.

## Diagnóstico de partida (0.7.0-review, verificado 2026-12-26)

- 199 controles, todos MUST; 193 HIGH y 6 CRITICAL; 191 de revisión manual; 58 son revisión integral de política (C900).
- Baseline obligatorio: 56 controles. Perfil dotnet: 1 control.
- Evaluador de declaraciones estructuradas; no ingiere evidencia real de CI ni inspecciona el producto.
- Sin licencia, sin ratificación, sin piloto, 0 adaptadores verificados.

## Slice 1 — Harness y gobierno (este PR)

- INES-HAR-001: harness mínimo, niveles H0–H2, medidor obligatorio.
- Regla de entrega: PR siempre a `develop`.

## Slice 2 — Calibración del catálogo

- Severidad real: CRITICAL solo para seguridad/autorización/evidencia; HIGH/MEDIUM/LOW según impacto.
- Obligación real: MUST para límites duros; SHOULD con justificación de desviación para el resto.
- Atomizar los 58 C900 o degradarlos a informativos; ningún control «lee el documento y atestigua».
- Baseline reducido a lo que todo proyecto debe cumplir de verdad (objetivo: ≤25 controles); el resto a perfiles.
- Perfil dotnet con contenido ejecutable: analizadores, warnings-as-errors, arquitectura, EF Core, migraciones expand-contract.

## Slice 3 — Automatización de evidencia

- Workflow reutilizable de GitHub Actions: build, tests, cobertura de cambios, escaneo de secretos, auditoría de dependencias, enlaces Markdown, validación de esquemas y del registro.
- El evaluador ingiere evidencia real (resultados de CI, PR, checks) y deriva estados; la declaración manual queda para lo no automatizable, marcada como tal.
- Objetivo: ≥60 % de controles aplicables con método automático o mixto.

## Slice 4 — Kits de adopción

Repo nuevo: plantilla con AGENTS.md breve, INES_ADOPTION.md, workflow de CI, Dependabot, CODEOWNERS, .editorconfig, Directory.Build.props con analizadores, protección de ramas documentada.
Repo iniciado: auditoría de línea base, inventario de perfiles, registro de brechas ordenado por riesgo, adopción incremental por slices sin reescribir código.
Ambos: selección de nivel H por modelo, medidor de coste/tiempo por tarea.

## Slice 5 — Piloto medido y ratificación

- Piloto en un repo real (Ecommerce o Eleos Hope): tareas T1 y T2 con harness mínimo frente a flujo guiado.
- Métricas: éxito de verificación, coste por cambio verificado, tiempo, retrabajo, incidentes.
- Ratificación 0.8 solo con datos del piloto, licencia decidida y propietarios nombrados.

## Criterio de clase mundial

Un estándar es de clase mundial cuando un equipo pequeño puede cumplirlo sin teatro documental, un agente frontera trabaja sin jaula pero con guardarraíles, y cada afirmación de conformidad descansa en evidencia que una máquina o un tercero puede revalidar.
