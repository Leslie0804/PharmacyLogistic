# Fase 1 — Ingeniería Informática

**Proyecto:** PharmacyLogistics — Sistema de gestión logística y ruteo dinámico de envíos para una cadena de farmacias
**Materias:** Ingeniería de Software (IFE-1015) · Estructura de Datos (AED-1026)
**Institución:** Tecnológico Nacional de México — Ingeniería Informática, 3er semestre
**Documento:** Sección 1 del reporte técnico

## Índice

1. [Estudio de viabilidad](#1-estudio-de-viabilidad)
2. [Análisis costo/beneficio](#2-análisis-costobeneficio)
3. [Matriz de riesgos cuantitativa](#3-matriz-de-riesgos-cuantitativa)
4. [Cronograma (diagrama de Gantt)](#4-cronograma-diagrama-de-gantt)
5. [Especificación de requerimientos (IEEE 830)](#5-especificación-de-requerimientos-ieee-830)
6. [Casos de uso](#6-casos-de-uso)

### Convenciones

- **[SUPUESTO]** marca toda cifra, fecha o condición que no proviene de una fuente medida, sino que se propone para
  fines del análisis académico.
- **[A VERIFICAR CON FUENTE OFICIAL]** marca toda referencia legal o normativa. Se mencionan solo marcos generales;
  antes de cualquier uso real deben consultarse las versiones vigentes publicadas por la autoridad correspondiente.
- Los nombres de clases y estructuras se escriben en inglés, tal como aparecerán en el código.

---

## 1. Estudio de viabilidad

### 1.1 Descripción del sistema

PharmacyLogistics es una aplicación de escritorio (Windows Forms, .NET 10) que apoya al personal de logística de una
cadena de farmacias en cuatro procesos:

1. **Pedidos y despacho:** registro de pedidos de medicamentos y despacho priorizado (Express antes que Estándar y,
   a igual prioridad, el más antiguo primero), con bitácora de auditoría y reversión de operaciones.
2. **Catálogo y búsqueda:** consulta del inventario y catálogo de medicamentos (lotes, caducidad, tipo de
   almacenamiento) y búsqueda de envíos por número de guía.
3. **Rutas:** cálculo de la ruta más corta en la red Fábrica → Almacén → Farmacia.
4. **Ordenamiento y benchmarks:** ordenamiento masivo de paquetes y medición empírica del rendimiento de las
   estructuras y algoritmos.

El sistema es un **prototipo académico**: trabaja solo con datos en memoria generados de forma determinista y no está
destinado a operar con datos reales de pacientes ni a sustituir los registros sanitarios oficiales.

### 1.2 Viabilidad técnica

| Aspecto | Evaluación | Conclusión |
|---|---|---|
| Plataforma | C# 14, .NET 10 y Windows Forms, disponibles sin costo. El SDK 10.0.401 y Visual Studio 2026 Community ya están instalados y la solución compila (Fase 0). | Viable |
| Dependencias | No se requieren bibliotecas externas: las estructuras de datos (`PriorityQueue`, `Stack`, `HashTable`, `BinarySearchTree`, grafo) y los algoritmos (Dijkstra, QuickSort) se implementan desde cero. Esto elimina riesgos de licencias y de versiones. | Viable |
| Rendimiento | Las operaciones críticas tienen complejidad adecuada al volumen esperado: búsqueda por guía O(1) promedio, catálogo O(log n) promedio, despacho O(log n), Dijkstra O((V + E) log V) y QuickSort O(n log n) promedio. Con 37 nodos, 55 medicamentos y benchmarks de hasta 100,000 elementos, un equipo personal actual responde en segundos. | Viable |
| Interfaz | Los procesos largos (animaciones, benchmarks) se ejecutan de forma asíncrona con cancelación, de modo que la interfaz no se congela. | Viable |
| Persistencia | Por restricción del proyecto, los datos viven solo en memoria y se regeneran al abrir el programa. Es suficiente para un prototipo; un uso real exigiría base de datos (fuera de alcance). | Viable con limitación documentada |
| Pruebas | xUnit permite pruebas unitarias automatizadas en un proyecto aparte de la misma solución (ya configurado). | Viable |
| Conocimientos | Requiere dominio de POO, estructuras de datos y programación asíncrona en C#, temas de 3er semestre reforzados durante el proyecto. | Viable con curva de aprendizaje |

### 1.3 Viabilidad operativa

| Aspecto | Evaluación |
|---|---|
| Usuarios | Un solo actor: el **operador logístico**, que realiza todas las funciones desde un único equipo. |
| Facilidad de uso | Un formulario principal con cuatro pestañas ("Pedidos y Despacho", "Catálogo y Búsqueda", "Rutas", "Ordenamiento y Benchmarks"), interfaz y mensajes completamente en español. |
| Capacitación | Se estima una sesión breve de capacitación **[SUPUESTO: 4 horas]** para un operador con conocimientos básicos de computación. |
| Integración con procesos | El despacho priorizado y el ruteo reflejan prácticas reales: atender primero los envíos urgentes y minimizar los kilómetros recorridos. La marca de medicamentos **refrigerados** y **controlados** permite que el operador los identifique al preparar los envíos. |
| Instalación | Aplicación de escritorio autónoma: no requiere servidor, base de datos ni conexión a internet. |
| Limitaciones | Al ser un prototipo en memoria, la información no se conserva al cerrar; no registra temperatura real ni se integra con sistemas de inventario existentes. |

**Conclusión:** el sistema es operativamente viable como prototipo de apoyo a la decisión y como herramienta
didáctica.

### 1.4 Viabilidad económica

El desarrollo usa herramientas sin costo de licencia y un equipo de cómputo existente. El análisis detallado del
apartado 2 estima, con cifras supuestas, un periodo de recuperación menor a un año y un valor presente neto
positivo para la cadena hipotética. **Conclusión:** viable, sujeto a la validez de los supuestos.

### 1.5 Viabilidad legal (México, nivel general)

> Todas las referencias de este apartado son **marcos generales [A VERIFICAR CON FUENTE OFICIAL]**. No se citan
> artículos ni números de norma. Este análisis es académico y no sustituye la asesoría de un profesional del
> derecho sanitario.

| Marco general | Relación con el sistema |
|---|---|
| **Ley General de Salud** [A VERIFICAR CON FUENTE OFICIAL] | Regula la venta, el suministro y el control de medicamentos, incluidos los medicamentos **controlados** (estupefacientes y psicotrópicos), que requieren controles adicionales de registro y resguardo. |
| **Reglamento de Insumos para la Salud** [A VERIFICAR CON FUENTE OFICIAL] | Detalla las condiciones de almacenamiento, distribución y control de los insumos para la salud. |
| **COFEPRIS** (autoridad sanitaria federal) [A VERIFICAR CON FUENTE OFICIAL] | Emite licencias, avisos y permisos para los establecimientos y para el manejo de medicamentos controlados, y vigila el cumplimiento de las buenas prácticas. |
| **Farmacopea de los Estados Unidos Mexicanos y sus suplementos para farmacias y almacenes** [A VERIFICAR CON FUENTE OFICIAL] | Establecen buenas prácticas de almacenamiento y distribución, entre ellas la **cadena de frío** para medicamentos refrigerados (rango típico de refrigeración de 2 °C a 8 °C [A VERIFICAR CON FUENTE OFICIAL]). |
| **Normas Oficiales Mexicanas aplicables** [A VERIFICAR CON FUENTE OFICIAL] | Existen normas sobre buenas prácticas, etiquetado y manejo de medicamentos. Sus números y su vigencia deben consultarse en el Diario Oficial de la Federación. |
| **Ley de protección de datos personales en posesión de los particulares** [A VERIFICAR CON FUENTE OFICIAL] | Un sistema real que guarde nombres y domicilios de clientes debe contar con aviso de privacidad y medidas de seguridad. El prototipo usa solo datos ficticios generados. |
| **Ley Federal del Derecho de Autor** [A VERIFICAR CON FUENTE OFICIAL] | Protege el software como obra; el código del proyecto es de autoría propia. |
| **Licencias de herramientas** [A VERIFICAR CON FUENTE OFICIAL] | .NET es de código abierto y Visual Studio Community tiene términos que permiten el uso académico e individual; deben revisarse si el sistema se comercializara. |

**Implicaciones de diseño:**

- Los medicamentos se clasifican por tipo de almacenamiento (ambiente, refrigerado, controlado) para hacer visibles
  las restricciones de cadena de frío y de control.
- La bitácora de auditoría registra cada operación de despacho, lo que ejemplifica la trazabilidad que la normativa
  exige para los controlados. **No sustituye** los libros de control oficiales.
- Se usan nombres genéricos de medicamentos (sin marcas comerciales) y datos personales ficticios.

**Conclusión:** como prototipo académico con datos ficticios, el proyecto es legalmente viable. Su uso en producción
requeriría revisar formalmente el cumplimiento sanitario y de protección de datos.

### 1.6 Dictamen de viabilidad

| Tipo | Dictamen |
|---|---|
| Técnica | ✅ Viable |
| Operativa | ✅ Viable (prototipo) |
| Económica | ✅ Viable según supuestos (apartado 2) |
| Legal | ✅ Viable como prototipo; ⚠️ requiere revisión formal para uso real |

---

## 2. Análisis costo/beneficio

### 2.1 Escenario

Se evalúa el sistema como si se desarrollara para una cadena **hipotética** de farmacias, "Farmacias Ejemplo"
**[SUPUESTO: empresa ficticia]**, con un almacén central, 9 centros de acopio y unas 50 entregas a domicilio por día.
Para la demostración, la red de ejemplo tiene 2 fábricas, 10 almacenes y 25 farmacias de Monterrey (ver Fase 7, §15).

> **Todas las cifras de este apartado son supuestos en pesos mexicanos (MXN)**, propuestos con fines académicos.
> No provienen de cotizaciones ni de mediciones reales.

### 2.2 Costos

| Concepto | Cálculo | Monto (MXN) |
|---|---|---|
| Desarrollo | 90 h (total del cronograma, apartado 4) × $350/h **[SUPUESTO: tarifa de desarrollador junior]** | **[SUPUESTO]** $31,500 |
| Equipo de cómputo | Equipo existente; prorrateo de su uso durante el proyecto | **[SUPUESTO]** $3,000 |
| Licencias de software | .NET y Visual Studio Community, sin costo para desarrollador individual [A VERIFICAR CON FUENTE OFICIAL] | **[SUPUESTO]** $0 |
| Capacitación del operador | 4 h × $350/h | **[SUPUESTO]** $1,400 |
| Contingencia (10 %) | 10 % de $35,900 | **[SUPUESTO]** $3,590 |
| **Inversión inicial** | | **[SUPUESTO] $39,490** |
| Mantenimiento anual | 15 % del costo de desarrollo | **[SUPUESTO]** $4,725 por año |

### 2.3 Beneficios anuales esperados

| Beneficio | Cálculo | Monto anual (MXN) |
|---|---|---|
| Ahorro en combustible y desgaste por rutas óptimas | 400 km/día × 8 % de reducción × $3.00/km × 300 días | **[SUPUESTO]** $28,800 |
| Menor merma de medicamentos refrigerados | Merma de $5,000/mes × 30 % de reducción × 12 meses | **[SUPUESTO]** $18,000 |
| Menos errores de despacho (reenvíos) | 20 errores/mes × 50 % de reducción × $250 por reenvío × 12 meses | **[SUPUESTO]** $30,000 |
| Ahorro de tiempo administrativo | 1 h/día × 50 % × $80/h × 300 días | **[SUPUESTO]** $12,000 |
| **Beneficio bruto anual** | | **[SUPUESTO] $88,800** |
| **Beneficio neto anual** | $88,800 − $4,725 de mantenimiento | **[SUPUESTO] $84,075** |

### 2.4 Indicadores financieros (horizonte de 3 años)

Tasa de descuento **[SUPUESTO: 12 % anual]**. Factor de valor presente de una anualidad de 3 años al 12 %:
(1 − 1.12⁻³) / 0.12 ≈ 2.4018.

| Indicador | Cálculo | Resultado |
|---|---|---|
| Valor presente de los beneficios brutos | $88,800 × 2.4018 | **[SUPUESTO]** $213,283 |
| Valor presente de los costos | $39,490 + $4,725 × 2.4018 | **[SUPUESTO]** $50,839 |
| **Valor presente neto (VPN)** | $213,283 − $50,839 | **[SUPUESTO] $162,444** |
| **Relación beneficio/costo** | $213,283 / $50,839 | **[SUPUESTO] 4.20** |
| **ROI a 3 años (sin descontar)** | (3 × $84,075 − $39,490) / $39,490 | **[SUPUESTO] 538.7 %** |
| **Periodo de recuperación** | $39,490 / $84,075 × 12 meses | **[SUPUESTO] ≈ 5.6 meses** |

### 2.5 Análisis de sensibilidad

| Escenario | Beneficio neto anual | Recuperación | VPN 3 años |
|---|---|---|---|
| Base | **[SUPUESTO]** $84,075 | ≈ 5.6 meses | **[SUPUESTO]** $162,444 |
| Pesimista (beneficios −50 %) | **[SUPUESTO]** $39,675 | ≈ 11.9 meses | **[SUPUESTO]** $55,803 |

Aun si los beneficios fueran la mitad de lo supuesto, la inversión se recuperaría en menos de un año y el VPN sería
positivo. **Conclusión:** el proyecto es económicamente conveniente bajo los supuestos planteados. La validez del
resultado depende de medir, en un caso real, los kilómetros, la merma y los errores actuales.

---

## 3. Matriz de riesgos cuantitativa

### 3.1 Escalas

| Valor | Probabilidad (P) | Impacto (I) |
|---|---|---|
| 1 | Muy baja (< 10 %) | Insignificante: sin efecto en entregables |
| 2 | Baja (10–30 %) | Menor: retrabajo de horas |
| 3 | Media (30–50 %) | Moderado: retraso de una fase o funcionalidad degradada |
| 4 | Alta (50–70 %) | Mayor: funcionalidad clave incompleta o falla en la presentación |
| 5 | Muy alta (> 70 %) | Crítico: el proyecto no se entrega o no funciona |

**Severidad = P × I.** Nivel: **Bajo** (1–6), **Medio** (8–12), **Alto** (15–25).

### 3.2 Matriz

| ID | Tipo | Riesgo | P | I | Sev. | Nivel | Mitigación (preventiva) | Contingencia (si ocurre) |
|---|---|---|---|---|---|---|---|---|
| R-01 | Tecnológico | Desbordamiento de pila en QuickSort con 100,000 elementos | 2 | 4 | 8 | Medio | Pivote por mediana de tres; recursión sobre la partición menor e iteración sobre la mayor; prueba con 100,000 elementos ordenados e inversos | Sustituir la recursión por una pila explícita propia |
| R-02 | Tecnológico | La interfaz se congela durante benchmarks o animaciones | 3 | 4 | 12 | Medio | `async`/`await`, `Task.Run` y `CancellationToken`; prohibir `Thread.Sleep` y `Application.DoEvents()` | Reducir el tamaño por defecto y añadir el botón "Cancelar" |
| R-03 | Tecnológico | Fugas de memoria (nodos sin liberar, eventos sin desuscribir) | 2 | 3 | 6 | Bajo | Liberar referencias al eliminar nodos; `IDisposable` y desuscripción de eventos | Revisar con el diagnóstico de memoria de Visual Studio y corregir |
| R-04 | Tecnológico | Función hash propia con muchas colisiones | 2 | 3 | 6 | Bajo | Función polinomial con multiplicador primo; redimensionado por factor de carga | Cambiar el multiplicador o la capacidad prima y volver a medir |
| R-05 | Tecnológico | Un formulario deja de abrir en el diseñador de Visual Studio | 2 | 4 | 8 | Medio | `.Designer.cs` solo con código del formato del diseñador; dibujos en controles propios | Restaurar la versión anterior desde Git |
| R-06 | Tecnológico | Error en Dijkstra o en la reconstrucción del camino | 2 | 5 | 10 | Medio | Pruebas con el grafo de verificación (A–E) y con un nodo inalcanzable | Depurar con la traza paso a paso del algoritmo |
| R-07 | Tecnológico | Políticas del sistema operativo bloquean herramientas de compilación (ocurrió con Smart App Control en la Fase 0) | 3 | 3 | 9 | Medio | Verificar el entorno al inicio de cada fase | Ajustar la configuración del sistema o compilar en otro equipo |
| R-08 | Proyecto | Pérdida del código fuente | 1 | 5 | 5 | Bajo | Commit y push al repositorio remoto al cierre de cada etapa; tags por fase | Clonar desde GitHub |
| R-09 | Proyecto | Retraso del cronograma por la carga de otras materias | 4 | 4 | 16 | **Alto** | Planear 6 h diarias con holgura; priorizar las reglas duras sobre los extras | Recortar funciones opcionales (animaciones, tamaños extra en la gráfica) |
| R-10 | Proyecto | Subestimación de horas de una fase | 3 | 4 | 12 | Medio | Dividir cada fase en etapas pequeñas con verificación | Reasignar horas de documentación y simplificar la interfaz |
| R-11 | Proyecto | Uso involuntario de colecciones o métodos prohibidos (List, LINQ, Array.Sort…) | 3 | 4 | 12 | Medio | Búsqueda global en el código de producción antes de cada commit | Reemplazar por las estructuras propias |
| R-12 | Operativo | Datos de ejemplo poco realistas o grafo no conexo | 2 | 3 | 6 | Bajo | Generador con semilla fija 2026 que garantice la conexidad | Ajustar los parámetros del generador |
| R-13 | Operativo | El operador no comprende la interfaz | 2 | 2 | 4 | Bajo | Pestañas por módulo, etiquetas claras y validaciones en español | Ajustar textos y agregar mensajes de ayuda |
| R-14 | Operativo | Uso del prototipo con datos reales sin cumplir la normativa | 2 | 5 | 10 | Medio | Documentar que es un prototipo académico con datos ficticios | Suspender el uso y hacer una revisión legal formal |
| R-15 | Tecnológico | Resultados de benchmark no reproducibles | 2 | 3 | 6 | Bajo | Semilla fija, calentamiento, repeticiones con promedio y configuración Release | Repetir las corridas y reportar la variación |
| R-16 | Proyecto | Falla técnica durante la presentación o la grabación del video | 2 | 4 | 8 | Medio | Ensayo previo y compilación Release verificada | Usar el video pregrabado y capturas de respaldo |

### 3.3 Mapa de calor

| Impacto ↓ / Probabilidad → | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| **5** | R-08 | R-06, R-14 | | | |
| **4** | | R-01, R-05, R-16 | R-02, R-10, R-11 | **R-09** | |
| **3** | | R-03, R-04, R-12, R-15 | R-07 | | |
| **2** | | R-13 | | | |
| **1** | | | | | |

**Resumen:** 1 riesgo alto (R-09), 9 medios y 6 bajos. El riesgo principal es de calendario; se atiende con la
planeación por etapas del apartado 4 y con la priorización de las reglas obligatorias.

---

## 4. Cronograma (diagrama de Gantt)

### 4.1 Supuestos del cronograma

- **[SUPUESTO]** Fecha de inicio: viernes 20 de noviembre de 2026. Fecha de entrega: viernes 4 de diciembre de 2026
  (15 días naturales).
- **[SUPUESTO]** Una sola persona realiza todas las fases (roles A y B), con una dedicación promedio de 6 horas diarias,
  incluidos los fines de semana.
- **[SUPUESTO]** Total estimado: **90 horas**, mismo valor usado para el costo de desarrollo del apartado 2.
- Al haber una sola persona, las fases se ejecutan en secuencia aunque algunas solo dependan lógicamente de la Fase 2.
- La preparación del repositorio (Fase 0) está incluida en las horas de la Fase 1.

### 4.2 Estimación por fase

| Fase | Nombre | Dependencia lógica | Horas [SUPUESTO] | Inicio | Fin |
|---|---|---|---|---|---|
| 1 | Ingeniería Informática | — | 10 | 20-11-2026 | 21-11-2026 |
| 2 | Arquitectura y TDAs | Fase 1 | 14 | 22-11-2026 | 23-11-2026 |
| 3 | Despacho priorizado y auditoría | Fase 2 | 12 | 24-11-2026 | 25-11-2026 |
| 4 | Catálogo e indexación | Fase 2 | 14 | 26-11-2026 | 27-11-2026 |
| 5 | Red logística y ruteo | Fase 2 | 16 | 28-11-2026 | 30-11-2026 |
| 6 | Ordenamiento masivo y benchmarks | Fases 2 y 4 (compara la búsqueda en `HashTable` y `BinarySearchTree`) | 14 | 01-12-2026 | 02-12-2026 |
| 7 | Pruebas, refactorización y cierre | Fases 3, 4, 5 y 6 | 10 | 03-12-2026 | 04-12-2026 |
| | **Total** | | **90** | | |

### 4.3 Diagrama

```mermaid
gantt
    title PharmacyLogistics — Cronograma de una persona (fechas y horas supuestas)
    dateFormat YYYY-MM-DD
    axisFormat %d-%m

    section Planeación
    Fase 1 Ingeniería Informática (10 h)           :f1, 2026-11-20, 2d

    section Construcción
    Fase 2 Arquitectura y TDAs (14 h)              :f2, after f1, 2d
    Fase 3 Despacho priorizado y auditoría (12 h)  :f3, after f2, 2d
    Fase 4 Catálogo e indexación (14 h)            :f4, after f3, 2d
    Fase 5 Red logística y ruteo (16 h)            :f5, after f4, 3d
    Fase 6 Ordenamiento masivo y benchmarks (14 h) :f6, after f5, 2d

    section Cierre
    Fase 7 Pruebas, refactorización y cierre (10 h) :f7, after f6, 2d
    Entrega final                                   :milestone, entrega, 2026-12-04, 0d
```

Cada fase concluye con su hito: compilación y pruebas exitosas, commit, push y tag `fase-N` en el repositorio.

---

## 5. Especificación de requerimientos (IEEE 830)

### 5.1 Introducción

**Propósito.** Definir los requerimientos funcionales y no funcionales de PharmacyLogistics como base del diseño,
la construcción y las pruebas.

**Alcance.** Aplicación de escritorio para Windows que gestiona en memoria pedidos, despacho priorizado, catálogo de
medicamentos, búsqueda de envíos, ruteo en una red logística y benchmarks de ordenamiento y búsqueda.
Queda fuera de alcance: persistencia en base de datos, operación multiusuario, integración con sistemas externos,
facturación y monitoreo real de temperatura.

**Definiciones.**

| Término | Definición |
|---|---|
| Pedido (`Order`) | Solicitud de medicamentos de una farmacia de la red, con prioridad Express o Estándar. |
| Paquete (`Package`) | Unidad física de envío con número de guía, peso y destino. |
| Número de guía | Identificador único de un paquete, usado como clave de búsqueda. |
| Lote (`Batch`) | Conjunto de unidades de un medicamento con la misma fecha de caducidad. |
| Nodo de distribución (`DistributionNode`) | Fábrica, almacén o farmacia de la red. |
| Arista vial (`RoadEdge`) | Conexión entre dos nodos con su distancia en kilómetros. |
| Tipo de almacenamiento | Ambiente, refrigerado (cadena de frío) o controlado. |

**Restricciones generales.** C# 14, .NET 10 y Windows Forms; sin bibliotecas externas; estructuras de datos propias;
datos solo en memoria; interfaz en español.

### 5.2 Requerimientos funcionales

Prioridad: **Alta** (obligatorio para la entrega), **Media** (deseable).

| ID | Requerimiento | Prioridad | Criterio de aceptación |
|---|---|---|---|
| RF-01 | Al iniciar, el sistema genera datos de ejemplo deterministas (semilla 2026): 37 nodos (2 fábricas, 10 almacenes y 25 farmacias de Monterrey), 55 medicamentos (uno por nombre genérico) con lotes, pedidos de farmacias, paquetes y flota vehicular; la cola de despacho arranca vacía. | Alta | Con la misma semilla se obtienen los mismos datos; la red es conexa. |
| RF-02 | El sistema permite registrar un pedido indicando la farmacia, medicamentos, cantidades y prioridad (Express o Estándar). | Alta | El pedido queda en el buffer de recepción con su orden de llegada. |
| RF-03 | El sistema valida los datos del pedido y muestra los errores en español. | Alta | Un pedido sin farmacia o sin medicamentos se rechaza con un mensaje claro. |
| RF-04 | El sistema despacha el siguiente pedido por prioridad; a igual prioridad, el más antiguo. | Alta | Entradas (P1, Estándar, 1), (P2, Express, 2), (P3, Estándar, 3), (P4, Express, 4) salen como P2, P4, P1, P3. |
| RF-05 | El sistema informa cuando no hay pedidos por despachar. | Alta | Despachar con la cola vacía muestra un aviso, sin error no controlado. |
| RF-06 | El sistema registra en una bitácora de auditoría cada operación (registro y despacho de pedidos). | Alta | La bitácora muestra las operaciones de la más reciente a la más antigua. |
| RF-07 | El sistema permite revertir la última operación registrada. | Alta | Al revertir un despacho, el pedido vuelve a la cola en su posición de prioridad. |
| RF-08 | El sistema informa cuando no hay operaciones por revertir. | Alta | Revertir con la bitácora vacía muestra un aviso. |
| RF-09 | El sistema asigna a cada paquete un número de guía único. | Alta | No existen dos paquetes con la misma guía; un duplicado se rechaza. |
| RF-10 | El sistema busca un envío por número de guía. | Alta | Una guía existente devuelve el paquete; una inexistente muestra "no encontrado". |
| RF-11 | El sistema muestra el catálogo de medicamentos ordenado alfabéticamente. | Alta | El listado proviene del recorrido in-order del `BinarySearchTree`. |
| RF-12 | El sistema busca un medicamento del catálogo por su clave. | Alta | Devuelve nombre, lotes, caducidades, tipo de almacenamiento, peso y precio. |
| RF-13 | El sistema permite dar de alta y de baja medicamentos del catálogo. | Alta | Tras una baja, el medicamento ya no aparece; una clave duplicada se rechaza. |
| RF-14 | El sistema identifica los medicamentos refrigerados y controlados. | Alta | La consulta muestra el tipo de almacenamiento de cada medicamento. |
| RF-15 | El sistema calcula la ruta más corta entre dos nodos de la red. | Alta | Con el grafo de verificación, la distancia de A a E es 10 y la ruta es A→C→B→D→E. |
| RF-16 | El sistema muestra el costo total en kilómetros y la secuencia de nodos de la ruta. | Alta | Se muestran la secuencia y el total. |
| RF-17 | El sistema muestra la traza paso a paso del algoritmo de Dijkstra. | Alta | Se lista cada nodo visitado y cada distancia actualizada. |
| RF-18 | El sistema informa cuando un destino es inalcanzable. | Alta | Un nodo sin conexión produce el resultado "sin ruta", sin excepción no controlada. |
| RF-19 | El sistema dibuja la red logística y resalta la ruta calculada. | Media | La ruta se distingue visualmente del resto de la red. |
| RF-20 | El sistema ordena los paquetes por peso, código postal o urgencia. | Alta | El resultado queda ordenado según el criterio elegido. |
| RF-21 | El sistema ejecuta benchmarks de QuickSort (datos aleatorios, ordenados e inversos) y de búsqueda (`HashTable`, `BinarySearchTree` y secuencial) con 10,000, 50,000 y 100,000 elementos. | Alta | Se muestran algoritmo, n, tipo de datos, tiempo promedio, comparaciones, intercambios y complejidad teórica. |
| RF-22 | El sistema permite cancelar un benchmark en curso. | Alta | Al cancelar, el proceso se detiene sin errores y la interfaz sigue respondiendo. |
| RF-23 | El sistema grafica la curva teórica contra la empírica de los benchmarks. | Alta | La gráfica muestra ambas curvas para los tamaños medidos. |
| RF-24 | ~~El sistema permite agregar un cliente~~ (retirado por los cambios del profesor: los pedidos los hacen las 25 farmacias de la red; ver Fase 7 §15). | — | — |
| RF-25 | El sistema importa pedidos desde un archivo JSON (farmacia, nivel de servicio, guía y renglones) al buffer de recepción. | Alta | Si el archivo trae más pedidos de los que caben en el buffer, se rechaza completo; una guía repetida (en el archivo o ya registrada) rechaza solo esa línea y las demás continúan. |
| RF-26 | El sistema lee y escribe archivos JSON con métodos genéricos `Load<T>` ("Cargar") y `Save<T>` ("Guardar"). | Alta | Un archivo inexistente o mal formado produce un mensaje en español. |
| RF-27 | El sistema surte cada renglón por FEFO: primero el lote con la caducidad más próxima y nunca un lote caducado. | Alta | Sin existencia vigente suficiente, el pedido manual se rechaza completo; en la importación solo se rechaza esa línea. |
| RF-28 | El sistema muestra el estado del medicamento (Disponible/Agotado) y del paquete (En almacén/En camino/Entregado), y permite marcar un despacho como entregado. | Alta | Un medicamento sin existencia vigente aparece "Agotado"; la entrega se puede revertir. |
| RF-29 | El sistema muestra el estado (Disponible/En ruta) y la ubicación de cada vehículo y solo asigna pedidos a vehículos disponibles. | Alta | Sin vehículos disponibles, el pedido sigue en la cola con un aviso; la etiqueta muestra "Vehículos disponibles: N de M". |
| RF-30 | El sistema exporta los pedidos despachados a un archivo JSON. | Media | El archivo contiene pedido, guía, farmacia, vehículo, estado y peso. |

### 5.3 Requerimientos no funcionales

| ID | Categoría | Requerimiento | Criterio de aceptación |
|---|---|---|---|
| RNF-01 | Rendimiento | La búsqueda por guía es O(1) promedio y la búsqueda en el catálogo O(log n) promedio. | En el benchmark, ambas superan a la búsqueda secuencial con 100,000 elementos. |
| RNF-02 | Rendimiento | QuickSort ordena 100,000 elementos en unos pocos segundos sin desbordar la pila. | Prueba unitaria con 100,000 elementos aleatorios, ordenados e inversos. |
| RNF-03 | Usabilidad | La interfaz nunca se congela durante procesos largos. | Durante un benchmark se puede mover la ventana y presionar "Cancelar". |
| RNF-04 | Robustez | Cerrar la ventana durante un proceso no produce errores. | Cerrar a mitad de un benchmark termina el programa limpiamente. |
| RNF-05 | Usabilidad | Toda la interfaz, los mensajes y las validaciones están en español. | Revisión de todos los textos visibles. |
| RNF-06 | Usabilidad | La ventana es redimensionable y sus controles se ajustan al tamaño. | Al maximizar, los controles se reacomodan. |
| RNF-07 | Restricción de diseño | Las estructuras de datos se implementan desde cero; el código de producción no usa colecciones de .NET ni LINQ. | Búsqueda global sin ocurrencias de los tipos prohibidos. |
| RNF-08 | Restricción de diseño | Los datos residen solo en memoria, sin archivos de datos ni base de datos. | El programa no lee ni escribe archivos de datos. |
| RNF-09 | Confiabilidad | No hay fugas de memoria: se liberan referencias de nodos eliminados y se desuscriben eventos. | Revisión de código y diagnóstico de memoria sin crecimiento anómalo. |
| RNF-10 | Mantenibilidad | El código sigue Clean Code: funciones de máximo 20 líneas, nombres en inglés y comentarios en español. | Revisión con la lista de verificación del proyecto. |
| RNF-11 | Verificabilidad | Cada estructura y algoritmo tiene pruebas unitarias xUnit con los valores de verificación. | `dotnet test` sin fallos. |
| RNF-12 | Portabilidad | Se ejecuta en Windows 10/11 con el runtime de .NET 10. | La aplicación inicia en un equipo con el runtime instalado. |
| RNF-13 | Mantenibilidad | Los formularios se pueden abrir y editar en el diseñador de Visual Studio. | Abrir cada formulario sin errores del diseñador. |
| RNF-14 | Documentación | Cada estructura y algoritmo documenta su complejidad temporal y espacial. | Comentarios XML con notación O() en los métodos públicos. |

### 5.4 Matriz de trazabilidad (requerimientos ↔ casos de uso)

| Caso de uso | Requerimientos |
|---|---|
| CU-01 Registrar pedido | RF-02, RF-03, RF-06, RF-09, RF-27 |
| CU-14 Importar pedidos desde JSON | RF-25, RF-26, RF-27 |
| CU-15 Marcar pedido como entregado | RF-28, RF-29 |
| CU-16 Exportar despachados a JSON | RF-26, RF-30 |
| CU-02 Despachar pedido priorizado | RF-04, RF-05, RF-06, RF-29 |
| CU-03 Revertir última operación | RF-07, RF-08 |
| CU-04 Buscar envío por número de guía | RF-10 |
| CU-05 Consultar inventario y catálogo de medicamentos | RF-11, RF-12, RF-14 |
| CU-06 Administrar catálogo de medicamentos | RF-13 |
| CU-07 Calcular ruta óptima | RF-15, RF-16, RF-18, RF-19 |
| CU-08 Ver traza de Dijkstra | RF-17 |
| CU-09 Ordenar paquetes | RF-20 |
| CU-10 Ejecutar benchmark | RF-21, RF-23 |
| CU-11 Cancelar benchmark | RF-22 |
| CU-12 Registrar operación en bitácora | RF-06 |
| CU-13 Iniciar sistema con datos de ejemplo | RF-01 |

---

## 6. Casos de uso

### 6.1 Diagrama de casos de uso

El sistema tiene un único actor, el **Operador logístico**, que realiza todas las funciones.

```plantuml
@startuml PharmacyLogistics_CasosDeUso
left to right direction
skinparam packageStyle rectangle
skinparam actorStyle awesome

actor "Operador logístico" as Operator

rectangle "PharmacyLogistics" {
  usecase "CU-13 Iniciar sistema\ncon datos de ejemplo" as UC13

  package "Pedidos y Despacho" {
    usecase "CU-01 Registrar pedido" as UC01
    usecase "CU-02 Despachar pedido\npriorizado" as UC02
    usecase "CU-03 Revertir última\noperación" as UC03
    usecase "CU-12 Registrar operación\nen bitácora" as UC12
  }

  package "Catálogo y Búsqueda" {
    usecase "CU-04 Buscar envío por\nnúmero de guía" as UC04
    usecase "CU-05 Consultar inventario y\ncatálogo de medicamentos" as UC05
    usecase "CU-06 Administrar catálogo\nde medicamentos" as UC06
  }

  package "Rutas" {
    usecase "CU-07 Calcular ruta óptima" as UC07
    usecase "CU-08 Ver traza de Dijkstra" as UC08
  }

  package "Ordenamiento y Benchmarks" {
    usecase "CU-09 Ordenar paquetes" as UC09
    usecase "CU-10 Ejecutar benchmark" as UC10
    usecase "CU-11 Cancelar benchmark" as UC11
  }
}

Operator --> UC13
Operator --> UC01
Operator --> UC02
Operator --> UC03
Operator --> UC04
Operator --> UC05
Operator --> UC06
Operator --> UC07
Operator --> UC09
Operator --> UC10

UC01 ..> UC12 : <<include>>
UC02 ..> UC12 : <<include>>
UC06 ..> UC05 : <<include>>
UC08 ..> UC07 : <<extend>>
UC11 ..> UC10 : <<extend>>
@enduml
```

### 6.2 Resumen de casos de uso

| ID | Nombre | Descripción breve |
|---|---|---|
| CU-01 | Registrar pedido | Captura un pedido y lo encola para despacho. |
| CU-02 | Despachar pedido priorizado | Extrae el pedido de mayor prioridad y más antiguo. |
| CU-03 | Revertir última operación | Deshace la operación más reciente de la bitácora. |
| CU-04 | Buscar envío por número de guía | Localiza un paquete por su guía. |
| CU-05 | Consultar inventario y catálogo de medicamentos | Lista el catálogo ordenado y muestra el detalle de un medicamento. |
| CU-06 | Administrar catálogo de medicamentos | Da de alta o de baja medicamentos. |
| CU-07 | Calcular ruta óptima | Obtiene la ruta más corta entre dos nodos. |
| CU-08 | Ver traza de Dijkstra | Muestra paso a paso la ejecución del algoritmo (extiende CU-07). |
| CU-09 | Ordenar paquetes | Ordena paquetes por peso, código postal o urgencia. |
| CU-10 | Ejecutar benchmark | Mide el rendimiento de ordenamiento y búsqueda. |
| CU-11 | Cancelar benchmark | Detiene un benchmark en curso (extiende CU-10). |
| CU-12 | Registrar operación en bitácora | Guarda una operación para auditoría y reversión (incluido por CU-01 y CU-02). |
| CU-13 | Iniciar sistema con datos de ejemplo | Genera los datos deterministas al abrir el programa. |

### 6.3 Especificación de los casos de uso principales

#### CU-01 Registrar pedido

| Campo | Contenido |
|---|---|
| **Actor** | Operador logístico |
| **Descripción** | El operador registra un pedido de medicamentos de una farmacia, que queda en espera de despacho. |
| **Precondiciones** | El sistema inició con datos de ejemplo (CU-13). |
| **Postcondiciones** | El pedido está en la cola de despacho con su prioridad y orden de llegada; la operación quedó en la bitácora. |
| **Requerimientos** | RF-02, RF-03, RF-06, RF-09 |

**Flujo principal**
1. El operador abre la pestaña "Pedidos y Despacho" y elige "Registrar pedido".
2. El sistema muestra los campos: farmacia, medicamentos, cantidades y prioridad.
3. El operador captura los datos y confirma.
4. El sistema valida los datos.
5. El sistema crea el pedido, le asigna un orden de llegada y genera el paquete con un número de guía único.
6. El sistema agrega el pedido a la cola de despacho.
7. El sistema registra la operación en la bitácora (CU-12).
8. El sistema actualiza la lista de pedidos pendientes y confirma el registro.

**Flujos alternos y de excepción**
- **4a. Datos incompletos o inválidos:** el sistema indica en español el campo con error y regresa al paso 3.
- **5a. Número de guía duplicado:** el sistema rechaza la operación con un mensaje que explica el motivo; el pedido
  no se registra.
- **3a. El operador cancela:** no se registra nada y el caso de uso termina.

#### CU-02 Despachar pedido priorizado

| Campo | Contenido |
|---|---|
| **Actor** | Operador logístico |
| **Descripción** | El operador despacha el siguiente pedido según la prioridad (Express antes que Estándar) y la antigüedad. |
| **Precondiciones** | El sistema está en ejecución. |
| **Postcondiciones** | El pedido salió de la cola y se registró como despachado; la operación quedó en la bitácora. |
| **Requerimientos** | RF-04, RF-05, RF-06 |

**Flujo principal**
1. El operador presiona "Despachar siguiente".
2. El sistema extrae de la cola de prioridad el pedido de mayor prioridad y, a igual prioridad, el más antiguo.
3. El sistema marca el pedido como despachado.
4. El sistema registra la operación en la bitácora (CU-12).
5. El sistema muestra el pedido despachado y actualiza los pendientes.

**Flujos alternos y de excepción**
- **2a. No hay pedidos pendientes:** el sistema muestra "No hay pedidos por despachar" y el caso de uso termina sin
  cambios.

#### CU-03 Revertir última operación

| Campo | Contenido |
|---|---|
| **Actor** | Operador logístico |
| **Descripción** | El operador deshace la operación más reciente registrada en la bitácora. |
| **Precondiciones** | El sistema está en ejecución. |
| **Postcondiciones** | El estado vuelve al que había antes de la operación revertida, que se retira de la bitácora. |
| **Requerimientos** | RF-07, RF-08 |

**Flujo principal**
1. El operador presiona "Revertir última operación".
2. El sistema toma la operación más reciente de la bitácora (último en entrar, primero en salir).
3. El sistema aplica la operación inversa: si fue un despacho, el pedido vuelve a la cola de despacho; si fue un
   registro, el pedido se retira de la cola.
4. El sistema actualiza la bitácora y la lista de pendientes y confirma la reversión.

**Flujos alternos y de excepción**
- **2a. La bitácora está vacía:** el sistema muestra "No hay operaciones por revertir" y el caso de uso termina.
- **3a. La operación ya no puede revertirse** (por ejemplo, el pedido registrado ya fue despachado): el sistema
  explica el motivo y no modifica el estado.

#### CU-04 Buscar envío por número de guía

| Campo | Contenido |
|---|---|
| **Actor** | Operador logístico |
| **Descripción** | El operador localiza un paquete a partir de su número de guía. |
| **Precondiciones** | Existen paquetes registrados. |
| **Postcondiciones** | Se muestra el paquete o el aviso de que no existe. No cambia el estado del sistema. |
| **Requerimientos** | RF-10 |

**Flujo principal**
1. El operador abre la pestaña "Catálogo y Búsqueda" y captura un número de guía.
2. El operador presiona "Buscar".
3. El sistema busca la guía en la tabla hash.
4. El sistema muestra los datos del paquete: destino, peso, pedido asociado y estado.

**Flujos alternos y de excepción**
- **1a. Guía vacía o con formato inválido:** el sistema muestra un mensaje de validación y regresa al paso 1.
- **3a. La guía no existe:** el sistema muestra "No se encontró ningún envío con esa guía".

#### CU-05 Consultar inventario y catálogo de medicamentos

| Campo | Contenido |
|---|---|
| **Actor** | Operador logístico |
| **Descripción** | El operador consulta el catálogo ordenado de medicamentos y el detalle de inventario de uno en particular. |
| **Precondiciones** | El sistema inició con el catálogo de ejemplo (CU-13). |
| **Postcondiciones** | Se muestra la información solicitada. No cambia el estado del sistema. |
| **Requerimientos** | RF-11, RF-12, RF-14 |

**Flujo principal**
1. El operador abre la pestaña "Catálogo y Búsqueda".
2. El sistema muestra el catálogo completo en orden alfabético (recorrido in-order del árbol binario de búsqueda).
3. El operador captura la clave o el nombre de un medicamento y presiona "Buscar".
4. El sistema busca el medicamento en el árbol binario de búsqueda.
5. El sistema muestra nombre genérico, tipo de almacenamiento (ambiente, refrigerado o controlado), lotes con
   cantidad y fecha de caducidad, peso y precio.

**Flujos alternos y de excepción**
- **3a. Campo de búsqueda vacío:** el sistema muestra un mensaje de validación.
- **4a. El medicamento no existe:** el sistema muestra "Medicamento no encontrado" y conserva el listado.
- **5a. El medicamento es refrigerado o controlado:** el sistema lo resalta para advertir sus condiciones especiales
  de manejo.

#### CU-07 Calcular ruta óptima

| Campo | Contenido |
|---|---|
| **Actor** | Operador logístico |
| **Descripción** | El operador obtiene la ruta de menor distancia entre dos nodos de la red logística. |
| **Precondiciones** | La red logística está cargada (CU-13). |
| **Postcondiciones** | Se muestran la ruta, su costo en kilómetros y, si se solicita, la traza (CU-08). No cambia el estado del sistema. |
| **Requerimientos** | RF-15, RF-16, RF-18, RF-19 |

**Flujo principal**
1. El operador abre la pestaña "Rutas" y selecciona el nodo de origen y el de destino.
2. El operador presiona "Calcular ruta".
3. El sistema ejecuta el algoritmo de Dijkstra desde el origen, usando un min-heap propio.
4. El sistema reconstruye de forma recursiva el camino mínimo hasta el destino.
5. El sistema muestra la secuencia de nodos y la distancia total en kilómetros.
6. El sistema resalta la ruta en el dibujo de la red.

**Flujos alternos y de excepción**
- **1a. Origen y destino iguales:** el sistema muestra una ruta de un solo nodo con distancia 0.
- **1b. Falta seleccionar un nodo:** el sistema muestra un mensaje de validación.
- **4a. El destino es inalcanzable:** el sistema muestra "Sin ruta disponible hacia el destino" sin generar una
  excepción no controlada.
- **5a. El operador solicita la traza:** se ejecuta CU-08 (extensión).

#### CU-10 Ejecutar benchmark

| Campo | Contenido |
|---|---|
| **Actor** | Operador logístico |
| **Descripción** | El operador mide el rendimiento de QuickSort y de la búsqueda (tabla hash, árbol binario de búsqueda y búsqueda secuencial). |
| **Precondiciones** | El sistema está en ejecución y no hay otro benchmark en curso. |
| **Postcondiciones** | La tabla de resultados y la gráfica muestran los tiempos medidos. |
| **Requerimientos** | RF-21, RF-22, RF-23 |

**Flujo principal**
1. El operador abre la pestaña "Ordenamiento y Benchmarks" y elige los tamaños (10,000, 50,000 y 100,000).
2. El operador presiona "Iniciar benchmark".
3. El sistema genera los datos con semilla fija y entrega copias idénticas a cada algoritmo.
4. El sistema realiza una corrida de calentamiento que no se cuenta.
5. El sistema ejecuta varias repeticiones en segundo plano, verifica el ordenamiento de cada corrida y actualiza la
   barra de progreso.
6. El sistema muestra en la tabla el algoritmo, n, el tipo de datos, el tiempo promedio, las comparaciones, los
   intercambios y la complejidad teórica.
7. El sistema dibuja la gráfica de la curva teórica contra la empírica.

**Flujos alternos y de excepción**
- **5a. El operador presiona "Cancelar":** se ejecuta CU-11; el proceso se detiene, la interfaz sigue respondiendo y
  se conservan los resultados ya obtenidos.
- **5b. Una corrida no queda ordenada:** el sistema marca el resultado como error en la tabla.
- **5c. El operador cierra la ventana durante el benchmark:** el proceso se cancela y el programa termina sin errores.
