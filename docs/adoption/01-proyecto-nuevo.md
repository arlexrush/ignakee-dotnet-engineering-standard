# Aplicar INES a un proyecto nuevo

**Objetivo:** usar INES desde la primera decisión de ingeniería y mantener la complejidad proporcional al producto. No se requiere arquitectura distribuida, servidor de IA ni motor de auditoría central.

## Etapas

| Momento | Trabajo | Entregable y condición de salida |
|---|---|---|
| Inicio | Definir problema, alcance, usuarios, datos y criterios de aceptación; nombrar responsables | Ficha de proyecto, riesgo inicial e inventario de capacidades |
| Diseño | Revisar arquitectura mínima, contratos, amenazas, autorización, persistencia y ADR si procede | Decisiones revisadas; perfiles y edición aprobados |
| Primer incremento | Crear solución y control de versiones, restore/build/test reproducibles, pruebas negativas de seguridad aplicables | PR de la base técnica, pruebas reales y política de secretos |
| Desarrollo | Context Gate, Permission Gate, planificación, implementación, revisión, verificación y entrega | Cada cambio tiene alcance, gates y evidencias trazables |
| Antes de desplegar | Revisar seguridad, aceptación, dependencias, cambios de datos, recuperación, rollback y entorno | Informe de conformidad, verificación y aprobación del flujo de entrega |
| Operación | Revisar telemetría, incidentes, dependencias, accesos, cambios de perfiles y riesgo | Evidencias de operación y reevaluación por revisión/entorno |

Consulta [los principios](../../core/01-principles.md), [el ciclo de ingeniería](../../core/02-engineering-lifecycle.md) y [el protocolo de ejecución](../../protocol/03-execution.md). Para tareas con agentes, ninguna instrucción del repositorio amplía permisos efectivos de herramientas.

## Ejemplo: API de inventario .NET 10

Suposición ilustrativa: API HTTP con persistencia SQL, CI/CD y agentes con herramientas. Perfiles: baseline, dotnet, web-api, data, delivery y agent. No activar Kubernetes o MCP sin esas capacidades. Si se introduce contenedor, mensajería o interfaz, actualizar inventario antes de evaluar.

1. Definir los contratos HTTP y la propiedad de los datos. Escoger una organización modular sencilla si las necesidades no justifican mayor complejidad.
2. Crear la estructura mínima del producto (por ejemplo `src/Inventory.Api/`, `tests/Inventory.Tests/`, `docs/adr/`).
3. Añadir los archivos de adopción fuera del código de negocio, en `.ines/`.
4. Configurar CI con restauración bloqueada cuando existan archivos de bloqueo, compilación, análisis y tests. Ejecutar pruebas de autorización sobre recurso y tenant si procede.
5. Abrir la primera evaluación con el [ejemplo pendiente](../../examples/adoption/assessment-new-project.json). Sustituir todos los datos sintéticos, incluyendo sujeto y revisión. Una solución vacía no es COMPLIANT.
6. Revisar cada política aplicable. Generar findings y evidence con los criterios del catálogo; el primer informe normalmente contiene NOT_ASSESSED.
7. Autorizar los primeros gates para cambios de alto impacto. Aumentar automatización cuando exista evidencia y una ruta de resolución.

## Criterio de primera entrega

- Edición, alcance, perfiles, riesgos y propietarios aceptados.
- Pipeline reproducible con evidencia real; pruebas no ejecutadas identificadas.
- Evaluación de obligaciones y brechas registradas. Ningún fallo crítico tratado como una excepción.
- Antes de afirmar entrega completa o conformidad, verificar las condiciones de INES-CNF-001 y aprobar aceptación y entrega por el flujo real.

No usar el resultado sintético de este repositorio como evidencia de tu aplicación.
