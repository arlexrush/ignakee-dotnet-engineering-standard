# Kit INES: repositorio ya iniciado

1. Línea base sin reescribir código: inventario de perfiles reales, rama y revisión exactas, estado de CI, secretos y dependencias.
2. Evaluar con el catálogo calibrado: solo los MUST aplicables bloquean; los SHOULD se registran como brechas ordenadas por severidad.
3. Registro de brechas con propietario, riesgo y slice de cierre; cada slice entra por rama nueva y PR a `develop`.
4. Añadir AGENTS.md breve, INES_ADOPTION.md y CI de evidencia (build, tests, secretos, dependencias) antes de tocar funcionalidad.
5. Nivel H por modelo según evidencia en tareas reales; ante la duda H2, harness completo.
6. Medir coste por cambio verificado durante el piloto; si el coste de cumplimiento supera el error evitado, recortar baseline, no añadir papeles.
