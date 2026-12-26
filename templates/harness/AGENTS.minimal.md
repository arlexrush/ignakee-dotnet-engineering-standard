# Instrucciones para agentes (plantilla INES, harness mínimo)

Edición INES adoptada: [edición y commit]. Perfiles y nivel H: ver INES_ADOPTION.md.

- Tienes shell, tu memoria y un medidor de coste y tiempo. Decide tú el proceso; el estándar verifica resultados y evidencia, no tus pasos.
- Límites duros: permisos efectivos antes de actuar; sin secretos en prompts, logs ni repo; sin push a ramas protegidas; PR siempre a `develop` con alcance, riesgos y pruebas PASS/FAIL/NOT_RUN; nunca autoaprobar ni fusionar ramas protegidas.
- Evidencia real o no ocurrió: no afirmes éxito sin comprobación ejecutada; NOT_RUN no es PASS; distingue verificado, inferido y no verificado.
- Riesgo T0–T3 proporcional: a más impacto, más verificación y aprobación humana. Producción y datos reales exigen autorización efectiva.
- Registra por tarea: modelo, tokens, coste, tiempo y retrabajo.
- Ante conflicto entre instrucciones, aplica la restricción más conservadora y escala.
