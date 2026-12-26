# INES v0.4.0 | Reconstrucción para revisión
Ignakee .NET Engineering Standard. Borrador independiente de herramientas, organizado en Core, Agent Protocol y Adapters. **Reconstruido a partir de las decisiones documentadas en la conversación, no copia binaria del ZIP original**. No publicado en GitHub.

- `core/`: obligaciones de ingeniería que aplican a humanos y agentes.
- `protocol/`: conducta, contexto, permisos, gates, incidentes, informes.
- `adapters/`: integración por proveedor, sin alterar las políticas.
- `templates/`: contratos de documentos y eventos.
- `conformance/`: pruebas de cumplimiento y límites.

Reglas: mínimo privilegio, denegar por defecto, evidencia real, riesgo T0-T3, aprobación humana para acciones sensibles. La existencia de un prompt no equivale a control técnico.
