# Calibración del catálogo de controles (corrección 0.8)

Corrección aplicada sobre 0.7.0-review a partir de la evaluación del 2026-12-26: el catálogo declaraba 199 controles MUST, 193 HIGH y 191 de revisión manual, sin capacidad de priorizar.

## Reglas aplicadas (deterministas y auditables)

1. Controles C900 (revisión integral de política): SHOULD, MEDIUM, manual. La norma comprobable son los controles atomizados; la revisión integral es recomendada, no un gate.
2. MUST solo para límites duros: familias ACP, SEC, CNF, AUD, REC, DEL, QA; gobierno de perfiles y autoridad; flujo de ramas; y cualquier requisito que toque autorización, secretos, permisos, evidencia, tenancy, idempotencia, migraciones, restauración, cifrado, autenticación, vulnerabilidades o producción.
3. Severidad: CRITICAL se conserva en los 6 controles de autorización, evidencia y secretos. HIGH para MUST de seguridad, datos, entrega, calidad, conformidad, auditoría, MCP y API. MEDIUM para el resto de MUST y SHOULD sustantivos. LOW para SHOULD de tecnología, UX, frontend y planificación.
4. Método: mixed cuando la evidencia puede venir de CI o pruebas (entrega, dependencias, calidad, API, datos, mensajería, plataforma, contratos, frontend, IA, MCP, arquitectura, ramas, secretos, conformidad), añadiendo test_result a la evidencia requerida. manual_review solo donde el juicio humano es el método real.

## Resultado

| Métrica | Antes | Después |
|---|---|---|
| MUST | 199 | 56 |
| SHOULD | 0 | 143 |
| CRITICAL / HIGH / MEDIUM / LOW | 6 / 193 / 0 / 0 | 6 / 28 / 145 / 20 |
| manual_review / mixed | 191 / 8 | 85 / 114 |
| Baseline obligatorio (MUST) | 56 | 15 |

El evaluador ya agregaba solo controles MUST; los SHOULD se informan aparte y su desviación exige justificación registrada, no bloquea la entrega. El digest del registro en el manifiesto se actualizó en el mismo cambio. Validación de esquema del registro: PASS. Suite .NET: la ejecuta CI sobre el PR.
