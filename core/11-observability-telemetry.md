# INES-OBS-001 | Observabilidad y telemetría
Tres ámbitos separados: aplicación .NET (logs/métricas/trazas), proceso de ingeniería (tareas/gates/PR/CI/incident), agentes (acciones/denegaciones/resultados). Contratos independientes del proveedor; OpenTelemetry es opción, no obligación.

Evento mínimo: schema_version, event_id, event_type, occurred_at, project_id, task_id, actor_kind, actor_id, provider_adapter, policy_version, environment, risk_tier, revision_ref, action, outcome, evidence_refs, source; trace_id si está disponible. Nunca inventar campos. No capturar prompts completos, secretos, contenido confidencial o razonamiento interno por defecto.

KPIs con denominadores y ventana: gate completion rate, evidence completeness, rework rate, architectural violations, escalation rate, change failure rate, recovery effectiveness, task completion integrity, cost per verified change cuando sea comparable. No hacer rankings de personas ni proveedores con datos no equivalentes. Informar INSUFFICIENT_DATA cuando falte cobertura. Retención, permisos y minimización por organización.
