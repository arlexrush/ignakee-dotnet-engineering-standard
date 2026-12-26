# Decisiones pendientes del mantenedor

Estado a 2026-12-26. Nada de esto se simula ni se decide por el agente.

## Decidido: licencia

Licencia propietaria exclusiva de Arlex Guzman Aguilar (archivo `LICENSE`):
todos los derechos reservados, uso exclusivo del titular, sin concesión a
terceros salvo autorización escrita expresa. No queda pendiente.

## Pendiente 1: ratificación de la edición

Decisión: aprobar INES como edición ratificada (0.8) o mantenerla en revisión.
Opciones: (a) ratificar tras el piloto medido; (b) ratificar ya el núcleo de
límites duros y dejar el resto en revisión; (c) seguir en revisión indefinida.
Recomendación: (a). Ratificar sin piloto convierte en norma un coste no medido.
Requisitos previos: PR de harness y correcciones fusionados, CI verde,
propietarios y aprobadores nombrados, política de retención fijada.

## Pendiente 2: piloto medido

Decisión: repo y ventana del piloto. Plan listo para ejecutar:
- Repo: IgnakeeEcommerce-BackEnd (en curso, con deuda real) o eleos-hope.
- Tareas: 4 T1 (localizadas reversibles) y 2 T2 (transversales/API/datos),
  cada una con harness mínimo H0/H1 frente a flujo guiado H2 en tareas
  comparables.
- Métricas por tarea: éxito de verificación, tokens, coste, tiempo,
  retrabajo, incidentes, controles MUST en NOT_ASSESSED al cierre.
- Criterio de éxito: coste por cambio verificado no superior al flujo actual
  y cero incidentes de autorización/evidencia; si cuesta más de lo que ahorra,
  se recorta baseline antes de ratificar.
- Evidencia: jobs de CI importados con `import-ci`, no declaraciones manuales.

## Pendiente 3: adaptadores verificados

Decisión: qué dos plataformas se verifican primero con la suite ADP-T01..T14
(`templates/adapter-verification.md`). Hasta ejecutarla en plataformas reales,
adaptadores verificados: 0 y ninguna homologación declarada.
