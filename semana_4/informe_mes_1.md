# Informe del mes 1: IA con criterio, Git, el negocio de los servicios públicos y las PQR

**Leidy Marcela Flor López**<br>
Aprendiz SENA, Análisis y Desarrollo de Software<br>
Servicio Nacional de Aprendizaje (SENA)

**Presentado a:** Laura López y Franz Marín, jefes inmediatos

**Periodo:** semanas 1 a 4, del 23 de noviembre al 18 de diciembre de 2026

### Video resumen del mes

<a href="https://youtube.com/shorts/0t0o0TgHKgY"><img src="portada_youtube_vertical.jpg" alt="Video resumen del mes 1: Verificar" width="240"></a>

**[Ver en YouTube](https://youtube.com/shorts/0t0o0TgHKgY)**: video vertical de menos de 2 minutos, narrado con mi voz, con los personajes originales Clara Tinta y Gotita. Las imágenes de los personajes se generaron con IA y el video se armó con HyperFrames. El plan, el libreto y los prompts están en [prompt_video_mes_1.md](prompt_video_mes_1.md).

---

## Contenido

1. [Resumen](#1-resumen)
2. [Objetivos del mes y cumplimiento](#2-objetivos-del-mes-y-cumplimiento)
3. [Recorrido por semanas](#3-recorrido-por-semanas)
4. [Productos del mes](#4-productos-del-mes)
5. [Uso de la IA durante el mes](#5-uso-de-la-ia-durante-el-mes)
6. [Aprendizajes](#6-aprendizajes)
7. [Dificultades y cómo se resolvieron](#7-dificultades-y-cómo-se-resolvieron)
8. [Pendientes y próximo mes](#8-pendientes-y-próximo-mes)
9. [Documentos del mes](#9-documentos-del-mes)

---

## 1. Resumen

El primer mes tuvo cuatro frentes: usar la IA con criterio, trabajar con Git y GitHub, entender el negocio de acueducto y aseo, y conocer la regulación de las PQR. Al terminar el mes hay cuatro productos que funcionan:

- un programa en C# que calcula consumos de agua y marca anomalías,
- una plantilla de 5 prompts reutilizables,
- una librería pública de días hábiles y festivos de Colombia con 37 pruebas,
- una guía de 1 página para el trámite de una PQR.

El hilo que une las cuatro semanas es la **verificación**. En las semanas en que se usó IA para investigar o revisar código (1, 3 y 4), alguna dio al menos una respuesta incorrecta o imprecisa, y cada error se detectó comparando con la norma oficial o ejecutando el código (sección 5).

## 2. Objetivos del mes y cumplimiento

| Objetivo (README de la ruta) | Cumplimiento | Evidencia |
|---|---|---|
| Usar la IA con criterio: instrucciones claras, verificar en fuentes oficiales, detectar errores | Cumplido | Prompts con versión original y mejorada (S1), `prompts.md` con 5 plantillas probadas (S3), 7 errores de IA detectados en el mes (sección 5) |
| Trabajar con Git de forma profesional: ramas, commits, pull requests | Cumplido | Conflicto de merge resuelto (S2), una rama por semana, Conventional Commits y un commit por cambio (S3 y S4), repositorio público aparte con licencia MIT, README y CHANGELOG (S4) |
| Entender el negocio: lecturas, facturación, tarifas | Cumplido | Factura, estratos, subsidios e IPUF (S1); reglas de lectura, vuelta del medidor y desviación significativa (S3); programa `ConsumoAgua` |
| Conocer la regulación de las PQR | Cumplido | Trámite PQR (S1); arts. 152 a 159 de la Ley 142 verificados, silencio positivo y días hábiles (S4); guía de 1 página |
| C# desde cero (empieza en S3) | Iniciado | `ConsumoAgua` (S3); librería con clases, `record`, `DateOnly` y pruebas xUnit (S4) |

## 3. Recorrido por semanas

| Semana | Tema | Qué se hizo | Entregable |
|---|---|---|---|
| **1** | La IA y el negocio de los servicios públicos | Qué es un LLM y por qué alucina; anatomía de un buen prompt; vocabulario del servicio verificado frente a Copilot; factura, estratos, subsidios y trámite PQR; IPUF y consumo básico según la altitud | [Informe_Semana_1.md](../semana_1/Informe_Semana_1.md) |
| **2** | Git y GitHub | Ramas, pull requests y resolución de un conflicto de merge provocado a propósito; glosario y flujo de trabajo en el README | [semana_2/README.md](../semana_2/README.md) |
| **3** | Trabajar con IA, reglas de lectura y C# | Explicar, depurar y verificar código con IA; reglas de lectura del medidor (vuelta, desviación significativa, periodicidad bimestral); programa `ConsumoAgua`; 6 archivos CSV de casos de prueba; 5 plantillas de prompts | [semana_3.md](../semana_3/semana_3.md), [prompts.md](../semana_3/prompts.md), [ConsumoAgua](../semana_3/ConsumoAgua) |
| **4** | PQR, días hábiles y festivos | Arts. 152 a 159 de la Ley 142 y silencio positivo; festivos (Ley 51 de 1983, Pascua, Ley 2578 de 2026); licencias open source y documentación de un repositorio público; librería pública con pruebas; guía de PQR | [semana_4.md](semana_4.md), [guia_pqr.html](guia_pqr.html), [dias-habiles-colombia](https://github.com/LeidyFlor/dias-habiles-colombia) |

## 4. Productos del mes

### Programa ConsumoAgua (semana 3)

Programa de consola en C# que lee un CSV con columnas de una factura y, por cada suscriptor:

- calcula el consumo, incluida la vuelta del medidor de 4 o 5 dígitos,
- distingue la facturación mensual de la bimestral,
- marca lecturas menores a la anterior, consumo cero y consumo muy por encima del promedio, según la desviación significativa de la Resolución CRA 943 de 2021.

Se corrigieron 3 errores, cada uno documentado con su caso de prueba.

### Plantillas de prompts (semana 3)

Cinco plantillas reutilizables: explicar código, depurar, revisar código, generar casos de prueba e investigar. Cada una se probó en un caso real y se ajustó según el resultado. La plantilla 5 se usó para investigar los temas de la semana 4.

### Librería dias-habiles-colombia (semana 4)

Librería pública en C# (.NET 10, licencia MIT):

- calcula los festivos de Colombia desde 1984,
- indica si una fecha es día hábil (el sábado es configurable),
- suma días hábiles, por ejemplo para el vencimiento de una PQR.

Tiene 37 pruebas con xUnit, agrupadas por comportamiento, y README y CHANGELOG.

### Guía de 1 página para una PQR (semana 4)

Guía para el usuario con la ruta del trámite en 5 pasos, los plazos clave, el pago para recurrir, el silencio positivo y los días hábiles. El texto se verificó con la versión vigente de la ley antes de diseñarla.

## 5. Uso de la IA durante el mes

### Herramientas

| IA | Semanas | Para qué |
|---|---|---|
| Microsoft Copilot | 1 | Definiciones del vocabulario del servicio |
| Claude | 1 a 4 | Contexto del negocio, explicación de conceptos, investigación, diseño y código de los programas |
| Gemini | 3 y 4 | Explicar y revisar `ConsumoAgua`, generar casos de prueba, armar la página HTML de la guía |
| ChatGPT | 4 | Ilustraciones de la guía |
| HyperFrames | 4 | Armar el video resumen a partir de mi voz, las ilustraciones y las capturas reales |

### Errores de la IA detectados

| Semana | IA | Qué dijo | Qué era correcto | Cómo se detectó |
|---|---|---|---|---|
| 1 | Copilot | Definió el ANC sin advertir el cambio de indicador | La CRA usa el IPUF como indicador de pérdidas | Consulta a la CRA |
| 1 | Copilot | Dio fuentes que pedían descargas o contraseña | Una fuente que no se puede abrir no sirve para verificar | Revisión de cada enlace |
| 1 | Claude | Clasificó el consumo básico por clima frío, templado y cálido | La norma lo fija según la altitud promedio del municipio | Resolución CRA 750 de 2016 |
| 3 | Gemini | Afirmó que un `return` impedía imprimir el resultado | `return` solo sale del método en el que está | Ejecutando el programa con su propio ejemplo |
| 3 | Gemini | Consideró incorrecto el historial bimestral | Las columnas son periodos de facturación, no meses sueltos | Revisando el formato de la factura |
| 4 | Claude | Dijo que la apelación se presenta ante la Superservicios | Se presenta ante el gerente o representante legal de la empresa, que envía el expediente | Art. 159 de la Ley 142, modificado por la Ley 689 de 2001 |
| 4 | Claude | Citó "desde el día siguiente" como texto del art. 158 | El texto dice "contados a partir de la fecha de su presentación" | Texto vigente en el Gestor Normativo de la CRA |

Las IA también acertaron en lo más importante: la mayoría de las definiciones, el algoritmo de la Pascua, el diseño de la librería y los casos de prueba. Se usaron como punto de partida, y cada resultado que se iba a publicar se verificó.

### Cómo cambió la forma de usarlas

- **Semana 1:** se comparaba la respuesta tal cual con la fuente oficial.
- **Semana 3:** se pasó a plantillas que piden explicación antes que solución, fuentes con enlace y una sección final de "supuestos y fuentes".
- **Semana 4:** se repartió el trabajo entre varias IA según lo que hace bien cada una. Por ejemplo, las ilustraciones se pidieron sin texto, porque las IA de imágenes escriben mal el español.

## 6. Aprendizajes

- **Una IA puede sonar segura y estar equivocada.** Vale más preguntar "¿en qué se basa?" y revisarlo, que confiar en el tono de la respuesta.
- **Si no le explico a la IA qué significan los datos, los supone.** Gemini creyó que las columnas eran meses sueltos y marcó como error algo que estaba bien. Por eso las plantillas ahora piden describir los datos y sus reglas.
- **Ejecutar el código es la mejor verificación.** Una prueba que se hace fallar a propósito muestra que de verdad revisa algo.
- **Un conflicto de merge se resuelve entendiendo el contenido**, no solo eligiendo una versión.
- **Las normas cambian y tienen excepciones:** artículos subrogados, festivos nuevos, dos festivos en el mismo día. Por eso hay que citar la versión vigente y documentar la fuente.
- **En C#:** la diferencia entre solución, proyecto y namespace; `%` como residuo; ciclos `while` con contador; `[Fact]` y `[Theory]` en xUnit.

## 7. Dificultades y cómo se resolvieron

| Dificultad | Cómo se resolvió |
|---|---|
| Páginas de normas muy largas que se cortaban al consultarlas | Se buscó el texto de cada artículo por partes y se citó la versión vigente con sus modificaciones |
| Fuentes de la IA que no se podían abrir | Se reemplazaron por fuentes oficiales: CRA, Superservicios, Función Pública |
| Dudas de C# viniendo de Java (namespace, `%`, ciclos) | Explicaciones paso a paso con ejemplos del propio código y seguimiento de las variables en tablas |
| Una expectativa equivocada en un caso de prueba (+100 % en vez de +70 %) | Se recalculó a mano y se ajustó el caso, no el programa |
| Ordenar el trabajo en Git | Una rama por semana, un commit por cambio y mensajes con Conventional Commits, según las recomendaciones de los verificadores |

## 8. Pendientes y próximo mes

### Pendientes del mes 1

- La Ley 2578 de 2026 (festivo de la Virgen de Chiquinquirá) está demandada. Si la Corte la anula, hay que publicar una nueva versión de la librería.
- Mejora posible de la librería: constantes con los plazos de la Ley 142 (15 y 5 días). Se dejó por fuera para ajustarse a lo acordado.

### Mes 2: PostgreSQL con datos comerciales (semanas 5 a 8)

Según la ruta: modelar suscriptores, lecturas, facturas y PQR en PostgreSQL, y calcular indicadores como el IPUF. Lo trabajado este mes servirá de base:

- las reglas de lectura de `ConsumoAgua` se pueden llevar a consultas SQL,
- los plazos de las PQR y los días hábiles ayudan a modelar el control de vencimientos.

## 9. Documentos del mes

- Semana 1: [Informe_Semana_1.md](../semana_1/Informe_Semana_1.md)
- Semana 2: [semana_2/README.md](../semana_2/README.md)
- Semana 3: [semana_3.md](../semana_3/semana_3.md) y [prompts.md](../semana_3/prompts.md)
- Semana 4: [semana_4.md](semana_4.md), [guia_pqr.md](guia_pqr.md) y [guia_pqr.html](guia_pqr.html)
- Video resumen del mes: [YouTube](https://youtube.com/shorts/0t0o0TgHKgY) y su plan en [prompt_video_mes_1.md](prompt_video_mes_1.md)
- Librería: [github.com/LeidyFlor/dias-habiles-colombia](https://github.com/LeidyFlor/dias-habiles-colombia)

Las referencias normativas y técnicas están en el informe de cada semana.
