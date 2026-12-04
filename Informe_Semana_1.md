# La IA y el negocio de los servicios públicos

**Informe de la Semana 1**

**Leidy Marcela Flor López**<br>
Aprendiz SENA, Análisis y Desarrollo de Software<br>
Servicio Nacional de Aprendizaje (SENA)

**Presentado a:** Laura López y Franz Marín, jefes inmediatos

**Fecha:** 24 de noviembre de 2026

---

## ¿Qué es un LLM y por qué alucina?

Un LLM (modelo de lenguaje de gran tamaño) es un modelo de aprendizaje profundo que se preentrena con una gran cantidad de datos (Amazon Web Services [AWS], s.f.). De sus usos quisiera destacar la capacidad textual: clasifica textos, completa oraciones, responde a partir de referencias y, lo que ha cambiado la forma de trabajar de varias empresas, genera código e incluso consultas SQL. Aun así, es prudente revisar sus respuestas, porque puede presentar información falsa como si fuera cierta; a esto se le llama alucinar (Ultralytics, s.f.-b).

Una causa es que adivinar le da más posibilidades de acertar que decir que no sabe, algo similar a lo que nos pasa en las pruebas ICFES: es mejor marcar una respuesta con un 25 % de probabilidad que dejarla en blanco y no obtener puntos. Otra es la adulación o *sycophancy*, la tendencia a darle la razón al usuario (Ultralytics, s.f.-a). En abril de 2025, OpenAI revirtió a los pocos días una actualización de GPT-4o por este motivo y afirmó que estos problemas deben bloquear un lanzamiento igual que otros riesgos de seguridad (OpenAI, 2025).

## Anatomía de un buen prompt

Entre más específico sea un prompt, más precisa será la respuesta. Un buen prompt incluye (a) rol, por ejemplo, «actúa como un QA sénior»; (b) contexto: quién pregunta y para quién es la respuesta; (c) tarea, con verbos precisos como comparar o resumir; (d) formato de salida y lo que no debe incluir; (e) tono, pues la IA no adivina la audiencia, y (f) dos o tres ejemplos del resultado esperado.

## Artículo 5.3 de la Ley 142 de 1994

Según este numeral, a los municipios les corresponde «disponer el otorgamiento de subsidios a los usuarios de menores ingresos, con cargo al presupuesto del municipio, de acuerdo con lo dispuesto en la Ley 60/93 y la presente Ley» (Congreso de la República de Colombia, 1994, art. 5.3). Por eso, en parte, un mismo consumo se cobra distinto según el estrato.

## Prueba con Copilot

La Tabla 1 muestra, tal cual, las definiciones de Microsoft Copilot, mi verificación y las referencias oficiales con las que la hice.

**Prompt enviado a Copilot:**

> Investiga los siguientes términos en el contexto de una empresa que factura y administra servicios públicos, la información debe ser verídica y consisa, debes aportar los enlaces de donde sacas la información oficial: suscriptor, estrato, uso, ciclo, lectura, consumo m³, cargo fijo, PQRS, ANC

*Aclaración:* en este caso no generé una versión mejorada del prompt, porque el objetivo era conservar la respuesta tal cual la generó Copilot.

**Tabla 1**

*Vocabulario del servicio de acueducto según Microsoft Copilot*

| Término | Definición dada por Copilot | Verificación | Referencias |
|---|---|---|---|
| Suscriptor | Persona natural o jurídica con la cual la empresa prestadora celebra el contrato de condiciones uniformes para la prestación del servicio público. No necesariamente es el propietario del inmueble. | Correcta | [Gestor Normativo de la CRA - Concepto 27681 de 2023 CRA](https://normas.cra.gov.co/gestor/docs/concepto_cra_0027681_2023.htm)<br>[Gestor Normativo de la CRA - Concepto 2613 de 2000 CRA](https://normas.cra.gov.co/gestor/docs/concepto_cra_0002613_2000.htm) |
| Estrato | Clasificación socioeconómica de los inmuebles residenciales utilizada para aplicar subsidios y contribuciones en las tarifas de los servicios públicos. Los estratos van del 1 al 6. | Correcta | [Gestor Normativo de la CRA - Concepto 122091 de 2019 CRA](https://normas.cra.gov.co/gestor/docs/concepto_cra_0122091_2019.htm)<br>[DANE - Estratificación Socioeconómica](https://www.dane.gov.co/index.php/sistema-estadistico-nacional-sen/normas-y-estandares/lineamientos?id=468:estratificacion-socioeconomica) |
| Uso | Destinación o actividad asociada al inmueble o al servicio. Generalmente se clasifica como residencial, comercial, industrial, oficial o especial, y afecta la tarifa aplicada. Basado en la clasificación de usuarios establecida en la regulación tarifaria. | Correcta | [La Regulación de los Servicios Públicos Domiciliarios \| Comisión de Regulación de Agua Potable y Saneamiento Básico](https://www.cra.gov.co/regulacion-los-servicios-publicos-domiciliarios) |
| Ciclo | Período o ruta programada por la empresa para realizar lecturas, facturación y distribución de facturas a un grupo de usuarios. Permite organizar la operación comercial del servicio. | Correcta | [Gestor Normativo de la CRA - Facturación - facturas](https://normas.cra.gov.co/gestor/aseo_cto_facturacion_facturas.html) |
| Lectura | Registro del volumen marcado por el medidor en una fecha determinada. Es la base para calcular el consumo facturable de agua del usuario. | Correcta | [Gestor Normativo de la CRA - Facturación - facturas](https://normas.cra.gov.co/gestor/aseo_cto_facturacion_facturas.html)<br>[Prensa Jurídica - CRA: factores para el cálculo de la tarifa de cargo fijo y tarifa de consumo para los suscriptores comerciales](https://www.prensajuridica.com/details/item/29411-cra-factores-para-el-c%C3%A1lculo-de-la-tarifa-de-cargo-fijo-y-tarifa-de-consumo-para-los-suscriptores-comerciales.html) |
| Consumo m³ | Cantidad de agua utilizada por el usuario durante un período de facturación, expresada en metros cúbicos (m³). Se obtiene de la diferencia entre dos lecturas consecutivas del medidor. | No verificada | [Prensa Jurídica - CRA aclaró alcance y aplicación del cargo fijo y facturación de los servicios públicos domiciliarios](https://www.prensajuridica.com/details/item/30883-cra-aclar%C3%B3-alcance-y-aplicaci%C3%B3n-del-cargo-fijo-y-facturaci%C3%B3n-de-los-servicios-p%C3%BAblicos-domiciliarios.html) |
| Cargo fijo | Valor cobrado mensualmente al suscriptor para recuperar costos administrativos de disponibilidad y gestión del servicio, independientemente del volumen consumido. Se expresa en pesos por suscriptor al mes ($/suscriptor/mes). | Correcta | [¿Cómo se calcula el cargo fijo de los servicios de acueducto y alcantarillado? \| Comisión de Regulación de Agua Potable y Saneamiento Básico](https://www.cra.gov.co/preguntas/como-se-calcula-cargo-fijo-los-servicios-acueducto-alcantarillado) |
| PQRS | Sigla de Peticiones, Quejas, Reclamos y Sugerencias. Son los mecanismos mediante los cuales los usuarios pueden solicitar información, manifestar inconformidades o pedir correcciones frente al servicio prestado. | Correcta | [PQRSF - Superservicios Del Magdalena](https://ssmagdalena.co/pqrsf/) |
| ANC (Agua No Contabilizada) | Diferencia entre el volumen de agua producida o suministrada al sistema y el volumen efectivamente medido y facturado. Incluye pérdidas técnicas (fugas) y pérdidas comerciales (fraudes, errores de medición o facturación). | Incompleta | [Agua No Contabilizada \| OSE](https://www.ose.com.uy/observatorio/agua-no-contabilizada) |

*Nota.* Definiciones generadas por Copilot (Microsoft, 2026). Verificación propia.

Copilot acertó en la mayoría de las definiciones, pero no advirtió que la CRA reemplazó el ANC por el Índice de Pérdidas por Suscriptor Facturado, IPUF (Comisión de Regulación de Agua Potable y Saneamiento Básico [CRA], 2026). Además, varios enlaces llevaban a Prensa Jurídica, que obligaban a descargar el documento, y la fuente del consumo en m³ pedía usuario y contraseña, así que no la pude comprobar. La IA es un buen apoyo, pero sus respuestas deben verificarse en fuentes oficiales.

## Factura

La factura es la cuenta que la empresa entrega al usuario por el consumo y los demás servicios del contrato de servicios públicos. Cuando la firma el representante legal de la empresa y cumple los requisitos de ley, funciona como un título ejecutivo: demuestra por sí sola una deuda que la empresa puede cobrar judicialmente durante cinco años, un plazo más amplio que los tres años de un título valor como la factura cambiaria. En el servicio de acueducto, la factura tiene dos cargos principales. El cargo fijo cubre los costos de mantener el servicio disponible, sin importar si el usuario lo utiliza o no. El cargo por consumo depende de los metros cúbicos usados en el periodo, que se calculan restando la lectura anterior del medidor a la lectura actual. Sobre el consumo se aplica un subsidio o una contribución según el uso y el estrato del inmueble: los inmuebles residenciales de estratos 1, 2 y, bajo ciertas condiciones, 3 reciben un subsidio sobre el consumo básico, con topes más altos en zona rural; el estrato 4 y el uso oficial pagan la tarifa plena, y los estratos 5 y 6 y los usos comercial e industrial pagan un aporte adicional.

## PQR

PQR significa peticiones, quejas y recursos. Una petición sirve para solicitar algo a la empresa prestadora del servicio, por ejemplo, información o una copia del contrato. Una queja expresa una inconformidad, por ejemplo, cuando el servicio no se presta en óptimas condiciones; en esta categoría también entran los reclamos por cobros de la factura, que deben presentarse dentro de los cinco meses siguientes a su expedición. La empresa debe responder cualquier PQR en un plazo de 15 días hábiles. Si no responde, opera el silencio administrativo positivo: la solicitud se entiende resuelta a favor del usuario y la empresa tiene 72 horas para cumplir lo que este pidió. Mientras el reclamo esté en trámite, la empresa no puede exigir el pago de la suma discutida ni suspender el servicio por esa deuda, aunque el usuario sí debe pagar los valores que no reclama. Por último, si el usuario no está de acuerdo con la respuesta, tiene cinco días hábiles para presentar, en un mismo escrito, el recurso de reposición y, en subsidio, el de apelación. Primero la empresa revisa su decisión, y si la mantiene, debe enviar el caso a la Superintendencia de Servicios Públicos Domiciliarios (Superservicios), que lo resuelve de forma definitiva.

## Aclaraciones posteriores: IPUF y consumo básico

### Nombre del IPUF

En la normativa de la CRA el IPUF aparece con dos nombres. La definición, compilada en la Resolución CRA 943 de 2021 a partir del artículo 3 de la Resolución CRA 688 de 2014 (adicionado por la Resolución CRA 735 de 2015), lo llama «Índice de Pérdidas por Suscriptor Facturado» y lo define como el volumen de pérdidas de agua por suscriptor, medido en m³/suscriptor/mes (CRA, 2021). En cambio, al describir las variables de las fórmulas, la misma Comisión lo nombra «índice de pérdidas por usuario facturado» (CRA, 2020). Por eso ambos términos se encuentran en documentos oficiales; en este informe se usa el de la definición.

### Consumo básico según la altitud

La Resolución CRA 750 de 2016 fija los rangos de consumo de acueducto y alcantarillado en función de la altitud promedio de la ciudad o municipio, no de si el inmueble está en zona rural o urbana (CRA, 2016a). Estos rangos hoy están integrados en el artículo 2.6.1.3 de la Resolución CRA 943 de 2021.

**Tabla 2**

*Rangos de consumo según la altitud promedio del municipio (m³/suscriptor/mes)*

| Altitud promedio del municipio | Consumo básico | Consumo complementario | Consumo suntuario |
|---|---|---|---|
| Por encima de 2.000 m s. n. m. | 11 | Más de 11 y hasta 22 | Más de 22 |
| Entre 1.000 y 2.000 m s. n. m. | 13 | Más de 13 y hasta 26 | Más de 26 |
| Por debajo de 1.000 m s. n. m. | 16 | Más de 16 y hasta 32 | Más de 32 |

*Nota.* Adaptado del artículo 3 de la [Resolución CRA 750 de 2016](https://normas.cra.gov.co/gestor/docs/resolucion_cra_0750_2016.htm) (CRA, 2016a).

En la conversación del Anexo A, Claude describió estos rangos como de «clima frío, templado y cálido». Esa no es la forma en que lo dice la norma: el criterio legal es la altitud promedio del municipio. La CRA solo usó la categorización climática del Instituto Geográfico Agustín Codazzi (IGAC), que también se basa en la altitud, para analizar cómo el clima influye en los hábitos de consumo (CRA, 2016b).

Lo que sí depende de si la zona es rural o urbana es el porcentaje máximo de subsidio, como se menciona en la sección Factura: en zona urbana los topes son 70 %, 40 % y 15 % para los estratos 1, 2 y 3 (Superintendencia de Servicios Públicos Domiciliarios, 2026), y en zonas rurales, insulares y áreas no municipalizadas suben a 80 %, 50 % y 30 % (CRA, 2024).

## Referencias

Amazon Web Services. (s.f.). *¿Qué es un LLM (modelo de lenguaje de gran tamaño)?* https://aws.amazon.com/es/what-is/large-language-model/

Comisión de Regulación de Agua Potable y Saneamiento Básico. (2016a). *Resolución CRA 750 de 2016: Por la cual se modifica el rango de consumo básico*. Diario Oficial No. 49.795. https://normas.cra.gov.co/gestor/docs/resolucion_cra_0750_2016.htm

Comisión de Regulación de Agua Potable y Saneamiento Básico. (2016b). *Concepto CRA 78361 de 2016*. https://normas.cra.gov.co/gestor/docs/concepto_cra_0078361_2016.htm

Comisión de Regulación de Agua Potable y Saneamiento Básico. (2020). *Concepto CRA 91821 de 2020*. https://normas.cra.gov.co/gestor/docs/concepto_cra_0091821_2020.htm

Comisión de Regulación de Agua Potable y Saneamiento Básico. (2021). *Resolución CRA 943 de 2021* (textos originales subrogados). https://normas.cra.gov.co/gestor/docs/resolucion_cra_0943_2021-originales.htm

Comisión de Regulación de Agua Potable y Saneamiento Básico. (2024). *Concepto CRA 15571 de 2024*. https://normas.cra.gov.co/gestor/docs/concepto_cra_0015571_2024.htm

Comisión de Regulación de Agua Potable y Saneamiento Básico. (2026). *Concepto CRA 96361 de 2026*. https://normas.cra.gov.co/gestor/docs/concepto_cra_0096361_2026.htm

Congreso de la República de Colombia. (1994, 11 de julio). *Ley 142 de 1994: Por la cual se establece el régimen de los servicios públicos domiciliarios y se dictan otras disposiciones*. Diario Oficial No. 41.433. https://www.funcionpublica.gov.co/eva/gestornormativo/norma.php?i=2752

Microsoft. (2026). *Copilot* [Modelo de lenguaje de gran tamaño]. https://copilot.microsoft.com/

OpenAI. (2025, 2 de mayo). *Expanding on what we missed with sycophancy*. https://openai.com/index/expanding-on-sycophancy/

Superintendencia de Servicios Públicos Domiciliarios. (2026). *Concepto Superservicios 14 de 2026*. https://normas.cra.gov.co/gestor/docs/concepto_superservicios_0000014_2026.htm

Ultralytics. (s.f.-a). *AI sycophancy*. https://www.ultralytics.com/es/glossary/ai-sycophancy

Ultralytics. (s.f.-b). *Hallucination (in LLMs)*. https://www.ultralytics.com/es/glossary/hallucination-in-llms

---

## Anexo A. Facturación por estrato, refactorización, artículos 155 y 156 y trámite PQR

Conversación con Claude en la que pedí contexto para el sistema de facturación y el trámite de las PQR. Los prompts y las respuestas se transcriben tal cual.

*Cómo leer los anexos:* los recuadros de color resumen qué revisar en cada respuesta, y el símbolo 📌 marca dentro de la respuesta el punto exacto al que se refieren.

### 1. Prompt original y respuesta

**Prompt original:**

> soy un empleado en prácticas en esta empresa que factura y admistra los ervicios publicos de una ciudad. Yo como empleado de software, qué aspectos debería de tener en cuenta al momento de hacer una refactorización del sistema, y quiero que desarrolles la idea del sistema de facturación, que vi que dependiente del estrato de la persona, varía el coste de consumo, siempre teniendo en cuenta la documentación oficial, y tomate el tiempo de desarrollar adecuadamente la explicación para alguien que recién está contextualizandose en este entorno. También debes explicarme mejor el art 155, 156 de la ley 142. y en pqrs que significa que funcione como un titulo valor y que la empresa la pueda cobrar judicialmente? Y si fui yo la que se equivocó, busca de nuevo y expande la explicacion hacerca de la PQR como se realiza el tramite de esta en palabras mas sencillas.

**Respuesta de Claude:**

> [!IMPORTANT]
> **Puntos clave para revisar**
> - Claude corrige mi pregunta: lo que funciona como título ejecutivo es la **factura**, no la PQRS, y el estrato es del **inmueble**, no de la persona.
> - El subsidio solo cubre el **consumo básico**; lo que se consuma por encima se paga completo.
> - La tabla de porcentajes de subsidio y contribución (art. 125 de la Ley 1450 de 2011) es el dato cuyo enlace de respaldo dio **error 404** (ver punto 2).
> - Factura: es **título ejecutivo**, no título valor; la empresa puede cobrarla judicialmente durante 5 años.
> - Art. 155: el usuario debe pagar lo que **no** discute, y no se le puede exigir lo que está reclamando.
> - Art. 156: los recursos proceden por **violación de la ley o del contrato** de condiciones uniformes.
> - Trámite PQR: reposición y apelación en subsidio se presentan **juntas, ante la empresa**, dentro de 5 días hábiles.

> 📌 **Una corrección antes de empezar.** En mi respuesta anterior lo que funciona como "título ejecutivo y no un título valor" es la **factura**, no la PQRS. La diferencia entre los dos términos importa, y la explico en la parte 3. Otra precisión: el estrato no es de la persona, es del **inmueble**. También lo explico abajo.
>
> ---
>
> #### 1. Cómo funciona la facturación por estrato
>
> ##### La idea base: solidaridad
>
> La tarifa no es igual para todos por un principio legal. Según el artículo 87 de la Ley 142, el régimen tarifario estará orientado por los criterios de eficiencia económica, neutralidad, solidaridad, redistribución, entre otros. En la práctica, los usuarios de los estratos altos y los usuarios comerciales e industriales, ayuden a los consumidores de los estratos bajos a pagar las tarifas de los servicios que cubran sus necesidades básicas.
>
> ##### Paso 1: el estrato es del inmueble
>
> El artículo 102 dice que los inmuebles residenciales se clasificarán máximo en seis (6) estratos socioeconómicos (1, bajo-bajo; 2, bajo; 3, medio-bajo; 4, medio; 5, medio-alto; 6, alto). El DANE lo aclara: se deben estratificar los inmuebles residenciales y no los hogares.
>
> ¿Quién asigna el estrato? La empresa no. Es deber de cada municipio clasificar en estratos los inmuebles residenciales que deben recibir servicios públicos. Y es deber indelegable del alcalde realizar la estratificación respectiva. Además, el alcalde adoptará mediante decreto los resultados de la estratificación.
>
> **Para el software:** el estrato es un atributo del predio que llega de un decreto de la alcaldía y puede cambiar con el tiempo. El sistema debe guardar el historial (qué estrato tenía el predio en cada periodo), no solo el valor actual.
>
> ##### Paso 2: el costo de referencia ("tarifa plena")
>
> Cada empresa calcula su costo aplicando la metodología de la comisión de regulación (CRA para agua y aseo, CREG para energía y gas). Como vimos, la CRA no fija ni aprueba tarifas individuales. Esa función corresponde a cada prestador, quien debe aplicar las metodologías de la CRA.
>
> ##### Paso 3: el consumo básico
>
> 📌 El subsidio no cubre todo lo que consumes, solo un "consumo básico". Para agua, la Resolución CRA 750 de 2016 fijó para ciudades de clima frío en 11 m3/suscriptor/mes, ciudades de clima templado 13 m3/suscriptor/mes y en ciudades de clima cálido 16 m3/suscriptor/mes. Hoy ese texto está compilado en la Resolución CRA 943 de 2021. Lo que pasa del consumo básico no tiene subsidio: la CRA habla de los metros cúbicos que no sean subsidiados, es decir, los que se consuman después del consumo básico.
>
> ##### Paso 4: subsidios (estratos 1, 2 y 3) y contribuciones (estratos 5, 6, comercio e industria)
>
> 📌 **Acueducto, alcantarillado y aseo** (artículo 125 de la Ley 1450 de 2011, zona urbana):
>
> | Quién | Qué pasa | Porcentaje |
> |---|---|---|
> | Estrato 1 | Recibe subsidio | Hasta 70% |
> | Estrato 2 | Recibe subsidio | Hasta 40% |
> | Estrato 3 | Recibe subsidio | Hasta 15% |
> | Estrato 4 y uso oficial | Paga tarifa plena | Ni subsidio ni contribución |
> | Estrato 5 | Aporta | Desde 50% |
> | Estrato 6 | Aporta | Desde 60% |
> | Comercial | Aporta | 50% |
> | Industrial | Aporta | 30% |
>
> Fuente: Estrato 1: Hasta 70% Estrato 2: Hasta 40% Estrato 3: Hasta 15% Estrato 4 Uso Oficial Estrato 5: Desde 50% Estrato 6: Desde 60% Uso Comercial: 50% Uso Industrial: 30% Sin subsidio ni contribución Art. 125 Ley 1450 de 2011.
>
> 📌 En zonas rurales los topes de subsidio suben: Estrato 1: Hasta 80% Estrato 2: Hasta 50% Estrato 3: Hasta 30%.
>
> Ojo con dos detalles:
>
> - **"Hasta" quiere decir máximo.** El porcentaje real lo define cada municipio. Por ejemplo, en Medellín en acueducto, el estrato 1 recibe un 60% de subsidio, el estrato 2 un 40%, y el estrato 3 un 12.5%. Por eso el porcentaje nunca debe ir "quemado" en el código.
> - **El estrato 3 tiene condiciones.** La ley dice que los subsidios sólo se otorgarán a los usuarios de inmuebles residenciales y a las zonas rurales de los estratos 1 y 2; las comisiones de regulación definirán las condiciones para otorgarlos al estrato 3.
>
> **Energía y gas por red** tienen otros topes. Por la Ley 1117 de 2006 (modificada por la Ley 1428 de 2010), el subsidio en ningún caso el porcentaje del subsidio será superior al 60% del costo de la prestación del servicio para el estrato 1 y al 50% de este para el estrato 2, y para el estrato 3 se mantendrá en el régimen establecido en la Ley 142 de 1994. El porcentaje exacto de contribución en energía no lo pude confirmar en una fuente oficial, así que no te lo doy.
>
> ##### Paso 5: un ejemplo con números inventados
>
> Supón una ciudad de clima templado (consumo básico de 13 m³), un costo de referencia de **$3.000 por m³** (dato inventado), y que el concejo aprobó los topes máximos. Cada usuario consume 20 m³:
>
> | Usuario | Cálculo | Total consumo |
> |---|---|---|
> | Estrato 1 (subsidio 70%) | 13 × 3.000 × 0,30 = 11.700 + 7 × 3.000 = 21.000 | **$32.700** |
> | Estrato 4 (tarifa plena) | 20 × 3.000 | **$60.000** |
> | Estrato 6 (contribución 60%) | 20 × 3.000 × 1,60 | **$96.000** |
> | Comercial (contribución 50%) | 20 × 3.000 × 1,50 | **$90.000** |
>
> En una factura real también hay un **cargo fijo**. No verifiqué cómo se le aplican el subsidio y la contribución, así que ese dato hay que sacarlo de la metodología vigente con el área comercial o regulatoria.
>
> En pseudocódigo, la idea sería algo así:
>
> ```python
> from decimal import Decimal
>
> def liquidar_consumo(m3, estrato, uso, periodo, municipio):
>     p = parametros_vigentes(municipio, periodo)   # versionados por fecha, nunca constantes
>     costo = p.costo_referencia_m3
>     basico = p.consumo_basico_m3                  # 11, 13 o 16 según clima
>
>     if uso == "residencial" and estrato in p.factor_subsidio:   # estratos 1, 2 y quizá 3
>         f = p.factor_subsidio[estrato]                           # p. ej. Decimal("0.70")
>         m3_basico = min(m3, basico)
>         return (m3_basico * costo * (1 - f)) + (max(m3 - basico, 0) * costo)
>
>     if (uso, estrato) in p.factor_contribucion:  # estratos 5 y 6, comercial, industrial
>         f = p.factor_contribucion[(uso, estrato)]
>         return m3 * costo * (1 + f)
>
>     return m3 * costo                             # estrato 4, oficial
> ```
>
> ---
>
> #### 2. Qué tener en cuenta al refactorizar el sistema
>
> **Sobre las reglas de negocio**
> 1. **No mezcles la refactorización con cambios de comportamiento.** Una factura mal calculada genera reclamos, y si la empresa pierde un reclamo por no responder a tiempo, opera el silencio positivo a favor del usuario. Antes de tocar nada, guarda facturas reales ya emitidas (anonimizadas) y verifica que el sistema nuevo dé exactamente el mismo resultado (pruebas "golden master" o una corrida en paralelo).
> 2. **Todo parámetro con vigencia.** Tarifas, porcentajes de subsidio, consumo básico y estrato cambian por resolución, acuerdo del concejo o decreto. Modélalos con fecha de inicio y fin, y guarda en cada factura qué versión de cada parámetro se usó.
> 3. **Dinero en `Decimal`, nunca en `float`**, y con las reglas de redondeo documentadas.
> 4. **Totales separados por servicio.** El artículo 147 obliga a totalizar por separado cada servicio, cada uno de los cuales se puede pagar de manera independiente. El modelo de datos debe permitir pagos parciales por servicio.
> 5. **El formato de la factura debe ser configurable.** Los requisitos formales de la factura se deben establecer en las condiciones uniformes del contrato de servicios públicos, y esas condiciones pueden cambiar.
> 6. **Una factura emitida no se edita.** Las correcciones van como ajustes o notas, porque ese documento puede terminar en un juzgado (ver parte 3).
>
> **Sobre las PQR**
> 7. **Calendario de días hábiles colombiano** con festivos para calcular los 15 días hábiles de respuesta, los 5 días de los recursos y las 72 horas del silencio positivo, más alertas antes de cada vencimiento.
> 8. **Validaciones legales:** rechazar reclamos contra facturas de más de 5 meses (art. 154) y **bloquear el corte o la suspensión** mientras haya un recurso pendiente (art. 155).
>
> **Sobre los reportes y los datos**
> 9. **El SUI no se puede romper.** Hay reportes obligatorios, por ejemplo una resolución específica para el reporte de información de los derechos de petición, quejas y recursos, presentados por los suscriptores o usuarios a través del Sistema Único de Información (SUI). Si cambias la base de datos, los archivos que salen al SUI deben quedar idénticos.
> 10. **Datos personales:** el sistema maneja nombres, direcciones y consumos, así que aplica la Ley 1581 de 2012 de protección de datos. No uses datos reales en ambientes de prueba sin anonimizarlos.
> 11. **Factura electrónica:** no verifiqué qué obligaciones con la DIAN aplican a tu empresa. Pregúntale al área contable o tributaria antes de tocar ese módulo.
> 12. **Cuando una regla sea ambigua, pregunta al área jurídica o comercial.** Interpretar la norma no le corresponde a quien programa.
>
> ---
>
> #### 3. Factura: "título ejecutivo" vs. "título valor"
>
> 📌 La Superservicios es clara: la factura expedida por los prestadores de servicios públicos domiciliarios es considerada, por expresa disposición legal, como título ejecutivo y no como título valor.
>
> - **Título valor:** un documento hecho para circular y negociarse, como un cheque, una letra de cambio o la factura cambiaria de comercio. La Superservicios lo contrasta así: la factura cambiaria es considerada por nuestro ordenamiento jurídico como título valor, por ende, la prescripción de la acción cambiaría por expresa remisión del artículo 789 del Código de Comercio es de tres años.
> - **Título ejecutivo:** un documento que prueba por sí solo una deuda, de modo que se puede ir directo a cobrarla sin un juicio previo para demostrar que existe. Son títulos ejecutivos que, de conformidad con el artículo 422 del Código General del Proceso, pueden demandarse ejecutivamente al ser obligaciones claras, expresas y exigibles.
>
> **"La empresa la puede cobrar judicialmente"** quiere decir que las facturas de servicios públicos expedidas por la empresa y firmada por su representante legal, se constituyen como títulos ejecutivos que pueden ser cobradas ante la jurisdicción ordinaria mediante un proceso ejecutivo, o por cobro coactivo, según el tipo de empresa: la competencia para tramitar y conocer del proceso de cobro por la facturación de servicios públicos que se encuentre en mora, la determina la naturaleza de la empresa (pública oficial, mixta o privada). El plazo para cobrar es más largo que en un título valor: la acción ejecutiva de las obligaciones contenidas en la factura de servicios públicos como título ejecutivo es de 5 años contados a partir de su expedición.
>
> **Ejemplo:** un usuario debe 8 meses de agua. La empresa no tiene que demostrarle a un juez que hubo un contrato y un consumo. Presenta las facturas firmadas y pide que se libre mandamiento de pago, y si no se paga puede llegar al embargo. Por eso el sistema tiene que generar facturas correctas y que no se puedan alterar después de emitidas: si una factura tiene errores, el deudor puede alegar falta de título ejecutivo.
>
> ---
>
> #### 4. Los artículos 155 y 156, explicados
>
> ##### Art. 155: "no te pueden obligar a pagar lo que estás discutiendo"
>
> El artículo protege tres cosas:
>
> 1. La empresa no puede exigir el pago como condición para atender un reclamo. El texto empieza: "Ninguna empresa de servicios públicos podrá exigir la cancelación de la factura como requisito para atender un recurso relacionado con ésta.
> 2. Mientras el recurso esté en trámite, la empresa no puede cortar ni suspender el servicio por esa deuda, salvo en los casos de suspensión en interés del servicio.
> 3. 📌 **Lo que sí debe pagar el usuario es lo que no discute.** La Corte Constitucional (Sentencia C-558 de 2001) lo dejó así: el usuario debe pagar las sumas que acepta deber y que no son objeto del recurso, pero no puede condicionarse el recurso al pago de la suma que se discute. Y sobre el "promedio de los últimos cinco periodos" que menciona la ley: si el usuario discute ese promedio, puede reclamar y recurrir sin pagarlo. Solo debe pagarlo previamente si reconoce que lo debe.
>
> **Ejemplo:** la factura trae $120.000. El usuario dice que el consumo correcto era de $50.000 y que los otros $70.000 son un error. Debe pagar los $50.000 que acepta, no los $70.000 que discute, y mientras se resuelve no le pueden cortar el servicio por esa diferencia. Este caso pasa de verdad: un usuario tuvo un recurso de queja declarado improcedente por no haber cancelado las sumas no objeto de reclamo.
>
> **En el software:** el sistema debe poder separar en una factura el "valor en reclamo" del "valor aceptado", y la orden de corte debe consultar si hay un recurso abierto antes de ejecutarse.
>
> ##### Art. 156: "¿por qué razones puedo reclamar?"
>
> El artículo dice dos cosas:
>
> 1. 📌 **Las causales:** "Los recursos pueden interponerse por violación de la ley o de las condiciones uniformes del contrato." Es decir, el usuario puede reclamar cuando la empresa incumple la ley (por ejemplo, le cobra un consumo que no midió) o cuando incumple el propio contrato que firmó con él.
> 2. **El trámite:** las condiciones uniformes deben indicar el trámite y los funcionarios que resuelven. Cada empresa tiene que escribir en su contrato cómo se tramitan los recursos y quién los decide.
>
> **Ejemplo:** el contrato de condiciones uniformes dice que la lectura del medidor se hace mensualmente, pero la empresa facturó tres meses por promedio sin justificación. El usuario puede recurrir alegando que se violó el contrato.
>
> ---
>
> #### 5. La PQR, paso a paso y en palabras sencillas
>
> **Paso 1: presentar la PQR ante la empresa.** Primero se va a la empresa, no a la Superservicios. La guía oficial dice: identifica tu empresa prestadora y presenta ante ella, por alguno de sus canales de atención habilitados el reclamo. Puede ser de manera virtual, telefónica o presencial. Conviene incluir descripción clara de los motivos de la petición, queja o reclamo. Relación de los documentos que anexa, si los hubiese, nombre, firma e identificación de quien presenta. No hace falta abogado. Recuerda el límite: el reclamo debe presentarse dentro de los 5 meses siguientes a la factura.
>
> **Paso 2: la empresa responde en 15 días hábiles.** Si no responde a tiempo, el reclamo se entiende resuelto a favor del usuario (silencio administrativo positivo) y la empresa tiene 72 horas para aplicarlo.
>
> 📌 **Paso 3: si el usuario no está de acuerdo, presenta los recursos.** Debe presentar, en un mismo escrito y ante la misma empresa, el Recurso de Reposición y Subsidiariamente el de Apelación ante el gerente o representante legal de la empresa, dentro de los cinco (5) días hábiles siguientes a la notificación de la decisión.
> - **Reposición:** se le pide a la misma empresa que aclare, modifique, adicione o revoque una decisión.
> - **Apelación "en subsidio":** quiere decir "por si acaso". No se puede presentar sola: siempre es obligatorio presentar el recurso de reposición, y de manera simultánea el de apelación.
>
> **Paso 4: si la empresa mantiene su decisión, el caso sube a la Superservicios.** Si ante el recurso de reposición la empresa mantiene su decisión inicial, tiene la obligación de enviar el caso a la Superservicios para que resuelva el recurso de apelación.
>
> **Paso 5 (excepcional): recurso de queja.** Si la empresa se niega a tramitar la apelación, el usuario puede presentar ante esta Superintendencia, de manera directa, el recurso de queja, dentro de los cinco (05) días hábiles.
>
> ```
> Usuario ──► PQR a la empresa ──► Respuesta (≤15 días hábiles)
>                                    │  └─ sin respuesta ► silencio positivo (72 h para aplicarlo)
>                                    ▼
>                ¿No está de acuerdo? ► Reposición + apelación en subsidio (≤5 días hábiles)
>                                    ▼
>                Empresa confirma su decisión ► envía el expediente a la Superservicios (apelación)
>                Empresa niega la apelación ► usuario presenta recurso de queja ante la Superservicios
> ```
>
> **En el software:** cada caso puede modelarse como una máquina de estados (radicada → respondida → en reposición → en apelación → cerrada) con un temporizador por estado. Así el sistema avisa antes de que venza un plazo legal, y se generan solos los datos que hay que reportar al SUI.
>
> ---
>
> La guía oficial de la Superservicios para presentar reclamaciones (2026) sirve para validar estos flujos: <https://www.superservicios.gov.co/sites/default/files/inline-files/ABC-para-presentar-reclamaciones-de-servicios-publicos-2026.pdf>. Tenlo como material de estudio. Para cualquier decisión real del sistema, confirma las reglas con el área jurídica de tu empresa.

### 2. Qué cambié y por qué (página no encontrada)

Al revisar las fuentes de la respuesta, el enlace que respaldaba los porcentajes tope de subsidio y contribución, una presentación del Ministerio de Vivienda en el portal SINAS, abría una página no encontrada (error 404): <https://sinas.minvivienda.gov.co/SINAS/AsistenciaTecnica/Archivos/20240515084719_PRESENTACI%C3%93N%20SUBSIDIOS.pdf>. Como no podía comprobar el dato, en el siguiente prompt pregunté de dónde salía esa referencia para obtener una fuente oficial que siguiera activa. En el mismo mensaje confirmé que ya había entendido el proceso de la PQR y pedí el vocabulario del servicio de agua con sus referencias.

### 3. Prompt mejorado y nueva respuesta

**Prompt mejorado:**

> De donde sacas la referenica del porcentaje  tope de pago de servisios? abrí el lik y me apareció como page not found. Ya entendí mejor el proceso de la PQR. Ahora necesito que busques los siguientes términos, todos referentes al servicio público de agua, necesito que seas concreto y claro con los terminos y referenciando cada uno de estos Vocabulario: suscriptor, estrato, uso, ciclo, lectura, consumo m³, cargo fijo, PQRS, ANC

**Nueva respuesta de Claude:**

> [!IMPORTANT]
> **Puntos clave para revisar**
> - Claude reconoce que el dato venía de una presentación del Ministerio de Vivienda (portal SINAS) que ya no existe, y lo reemplaza por la **norma** y por conceptos oficiales activos.
> - Topes de subsidio: urbanos 70 / 40 / 15 % y rurales 80 / 50 / 30 %.
> - Los porcentajes de contribución no se pudieron volver a verificar en una página activa.
> - El IANC ya no es el indicador regulatorio: fue reemplazado por el **IPUF** (Resolución CRA 688 de 2014).

> #### El porcentaje rural (80 / 50 / 30)
>
> 📌 Ese dato salió de una presentación del Ministerio de Vivienda (portal SINAS) que aparecía en mis búsquedas de ayer. Hoy ese enlace da error 404, como viste. Debí citar desde el principio la norma, no una presentación. Esta es la fuente oficial que sigue activa:
>
> - 📌 **Norma:** el porcentaje lo fija el parágrafo adicionado al artículo 125 de la Ley 1450 de 2011 por la Ley 2294 de 2023 (Plan Nacional de Desarrollo 2022-2026). Según ese texto, los municipios pueden dar subsidios a suscriptores residenciales de las zonas rurales, zonas insulares y áreas no municipalizadas con estos topes: 80 % (estrato 1), 50 % (estrato 2) y 30 % (estrato 3).
> - **Dónde verificarlo:** Concepto CRA 15571 de 2024, en https://normas.cra.gov.co/gestor/docs/concepto_cra_0015571_2024.htm
> - Los topes urbanos (70 / 40 / 15) los confirma la Superservicios en un concepto de 2026: para acueducto, alcantarillado y aseo, los subsidios en ningún caso serán superiores al setenta por ciento (70%) del costo del suministro para el estrato 1, cuarenta por ciento (40%) para el estrato 2 y quince por ciento (15%) para el estrato 3. Fuente: https://normas.cra.gov.co/gestor/docs/concepto_superservicios_0000014_2026.htm
>
> Los porcentajes de contribución (estrato 5: 50 %, estrato 6: 60 %, comercial: 50 %, industrial: 30 %) también venían de esa presentación caída. El mismo concepto de la Superservicios confirma que el artículo 125 de la Ley 1450 fija mínimos de aporte (por ejemplo, Suscriptores Residenciales de estrato 5: cincuenta por ciento (50%)). Los demás valores no los pude volver a verificar en una página que funcione, así que confírmalos en el texto de la Ley 1450 antes de usarlos.
>
> ---
>
> #### Vocabulario del servicio de acueducto
>
> **1. Suscriptor**
> - **Definición:** la Ley 142, art. 14.31, dice: Persona natural o jurídica con la cual se ha celebrado un contrato de condiciones uniformes de servicios públicos.
> - **No es lo mismo que usuario.** El usuario (art. 14.33) es la persona que se beneficia con la prestación de un servicio público, bien como propietario del inmueble en donde éste se presta o como receptor directo del mismo. Al que recibe el servicio directamente se le llama también consumidor.
> - **Ejemplo:** el dueño de un apartamento firmó el contrato (suscriptor) y lo arrienda a una familia que gasta el agua (usuarios).
>
> **2. Estrato**
> - **Definición:** según la Ley 142, art. 102, los inmuebles residenciales se clasificarán máximo en seis (6) estratos socioeconómicos (1, bajo-bajo; 2, bajo; 3, medio-bajo; 4, medio; 5, medio-alto; 6, alto). Se estratifican los inmuebles residenciales y no los hogares.
> - **Quién lo asigna:** el alcalde, por decreto (art. 101.1 y 101.3). La empresa solo lo aplica.
> - **Ejemplo:** si la familia se muda, el estrato se queda con la casa, no viaja con ella.
>
> **3. Uso**
> - **Definición:** el uso es la clase de servicio según para qué se destina el inmueble. El glosario del Decreto 302 de 2000 (hoy compilado en el art. 2.3.1.1.1 del Decreto 1077 de 2015) define el servicio residencial como el que se presta para cubrir las necesidades de vivienda de las personas, y además tiene categorías de servicio comercial, industrial, oficial, especial, provisional, temporal y de agua en bloque.
> - **Por qué importa:** el estrato solo se aplica al uso residencial. Los demás usos se liquidan como no residenciales (comercial e industrial pagan contribución; oficial paga tarifa plena).
> - **Ejemplo:** una casa estrato 2 donde montan una panadería puede pasar a uso comercial. El ABC de facturación de la Superservicios trata este caso en su sección Clasificación de Uso del Predio (Cambio de Uso).
>
> **4. Ciclo (de facturación)**
> - **Definición:** la ciudad se divide en zonas que se leen y facturan juntas. El Acueducto de Bogotá lo explica así: tiene dividida la ciudad ciclos de facturación, que son porciones geográficas, donde se realiza la lectura del consumo registrado en los medidores.
> - **Periodicidad:** la facturación de acueducto y alcantarillado debe corresponder a un período de facturación mensual o bimestral, y la facturación debe coincidir en la periodicidad de su lectura.
> - **Ejemplo:** el barrio A es el ciclo 3, se lee los días 5 y se factura cada dos meses.
>
> **5. Lectura**
> - **Definición:** según el Decreto 1077, LECTURA: Registro del consumo que marca el medidor.
> - **Dónde encaja:** la facturación es el conjunto de actividades que se realizan para emitir la factura, que comprende: lectura, determinación de consumos, revisión previa en caso de consumos anormales, liquidación de consumos, elaboración y entrega de la factura.
> - **Ejemplo:** el lector anota 1.250 en el medidor. Las facturas reales muestran si la lectura fue real o estimada (en el ABC aparece un campo TIPO LECTURA Real).
>
> **6. Consumo (m³)**
> - **Definición:** el consumo medido es el que se determina con base en la diferencia entre la lectura actual y la lectura anterior del medidor, o en la información de consumos que este registre.
> - **Regla y excepción:** la regla general en materia de medición del consumo es que se realiza mediante la diferencia de lecturas que arroja el medidor individual entre un periodo de facturación y otro, siendo excepcional el uso de promedios o aforos (Ley 142, art. 146).
> - **Ejemplo:** lectura anterior 1.230 y actual 1.250 dan 20 m³ (1 m³ = 1.000 litros).
>
> **7. Cargo fijo**
> - **Definición:** la Ley 142, art. 90, fija como elementos de las fórmulas tarifarias: a) un cargo por unidad de consumo, b) un cargo fijo y c) un cargo por aportes de conexión. El cargo fijo refleja los costos de garantizar la disponibilidad permanente del servicio para el usuario, independientemente del nivel de uso.
> - **Cómo se calcula:** la metodología de la CRA genera un valor de cargo fijo y un valor de cargo por consumo (Resolución CRA 943 de 2021, arts. 2.1.2.1.6.1 y 2.1.2.1.6.2).
> - **Ejemplo:** una casa vacía que consume 0 m³ igual paga el cargo fijo, porque la red está disponible para ella.
>
> **8. PQRS / PQR**
> - **Definición:** en la Ley 142 el término legal es **PQR** (peticiones, quejas y recursos). Es de la esencia del contrato de servicios públicos que el suscriptor o usuario pueda presentar a la empresa peticiones, quejas y recursos relativos al contrato (art. 152), y cada empresa debe tener una 'Oficina de Peticiones, Quejas y Recursos' (art. 153). "PQRS" (con la S de sugerencias) es una sigla de atención al ciudadano, no un término de la Ley 142.
> - **Ejemplo práctico:** el ABC de la Superservicios recomienda indicar claramente el concepto que objetas (ejemplo: alto consumo, lectura estimada, cobro por visita no solicitada) y adjuntar una foto clara al medidor (donde se vea el número de serie y la lectura actual).
>
> **9. ANC (Agua No Contabilizada)**
> - **Definición:** es el agua que la empresa produce pero no logra facturar, por fugas en la red (pérdidas técnicas) o por conexiones ilegales y errores de medición (pérdidas comerciales). Las pérdidas totales de agua, corresponde a la suma de las pérdidas comerciales y las pérdidas técnicas. Su indicador es el **IANC**, que se calcula como un porcentaje: (agua producida − agua facturada) ÷ agua producida. La fórmula oficial está en el Anexo 2 de la Resolución CRA 315 de 2005.
> - 📌 **Aviso importante:** el IANC ya no es el indicador regulatorio. Las metodologías tarifarias vigentes no emplean el IANC como indicador regulatorio para efectos del reconocimiento tarifario de pérdidas, en razón a que este fue reemplazado por el Índice de Pérdidas por Suscriptor Facturado - IPUF. Ese cambio lo hizo la Resolución CRA 688 de 2014, y el estándar de eficiencia para el IPUF debe ser menor igual a 6 ms/suscriptor/mes. Aun así, muchas empresas siguen usando el IANC: en un taller del sector se verificó que aún es muy utilizado el Índice de Agua No Contabilizada (IANC) que no es el indicador vigente establecido por la CRA.
> - **Ejemplo:** la planta entrega 100.000 m³ en el mes y se facturan 70.000 m³, así que el IANC es del 30 %. Para el IPUF, esas 30.000 m³ perdidas se dividen entre el número de suscriptores facturados. Si tu sistema calcula "ANC", vale la pena preguntar si también debe reportar el IPUF.

---

## Anexo B. Factura y trámite PQR con mis palabras

El propósito de este ejercicio era repasar con mis palabras estos dos términos, según lo que había entendido de las explicaciones de Claude y de lo que leí en las fuentes compartidas. Le pedí que corrigiera y puliera mis textos basándose solo en fuentes oficiales.

### 1. Prompt original y respuesta

**Prompt original:**

> Bueno para completar el documento tengo que decir con mis palabras que es una factura y un trámite PQR, entonces teniendo en cuanta y basándote exclusivamente de las fuentes oficiales que consultaste me vas a corregir de ser necesario y a pulir lo que escriba para ponerlo en el archivo final, debes se muy exigente.
> Factura: Es un título ejecutivo, es decir el subcriptor del contrato (nombre de la persona que aparece en la factura) representa una deuda que tiene por pagar por un servicio público. Tiene un tiempo de cobro mas amplio que un título valor, en la factura está indicado la tarifa fija que sirve para el mantenimiento y disponibilidad del servicio, por ejemplo de agua y servicio de acueducto sin importar si la persona lo utiliza o no. Y está el tarifa de consumo que dependiendo de lo consumido en el mes, se mide en m3 segun entiendo se resta el valor calculado del mes pasado menos el actual, dependiendo si es rural o urbano, el trato o fin del inmueble el subscriptor recibe un subsidio (estrato 1,2 y a veces el 3), paga la tarifa plena (estrato 4) o aportar (estrato 5,6, uso comercial o industrial ), no me quedó del todo claro pero tambien se toma el valor del agua no consumida y se reparte el coste entre los suscriptores de la zona.  Al usuario no se le puede cobrar una visita técnica de mantenimiento (el usuario no la programó) o por comprobar una un sobre costo en la tarifa. eso si el usuario tiene la obligación de pagar las facturas y valores que no esté reclamando

**Respuesta de Claude:**

> [!WARNING]
> **Errores que corrigió Claude en mi definición de factura**
> - La deuda la prueba el **documento** (la factura), no la persona suscriptora.
> - El consumo es la **lectura actual menos la anterior**; yo lo había escrito al revés y en pesos.
> - Lo correcto es **cargo fijo** y **cargo por consumo**, no «tarifa».
> - El reparto del agua no consumida entre suscriptores de la zona **no tiene respaldo** en las fuentes, así que se omitió.
> - El cobro por visita no solicitada no es una prohibición general; es un ejemplo de lo que se puede reclamar.

> Revisé tu texto frase por frase contra las fuentes que consultamos. Tiene varios errores de fondo, sobre todo en el título ejecutivo, la resta de las lecturas y el agua no contabilizada.
>
> #### Correcciones
>
> 1. 📌 **"El suscriptor representa una deuda".** Es incorrecto. Quien prueba la deuda es el documento (la factura), no la persona. Según la Ley 142 (art. 14.9), la factura es la cuenta que la empresa entrega al usuario por el consumo y los demás servicios del contrato. Además, no toda factura sirve para cobrar: para la Superservicios es título ejecutivo cuando la expide la empresa, la firma su representante legal y cumple los requisitos de ley.
>
> 2. **"Tiempo de cobro más amplio que un título valor".** Es correcto, pero precísalo: son 5 años desde que se expide la factura, frente a 3 años de la factura cambiaria, que es un título valor.
>
> 3. **"Tarifa fija para el mantenimiento".** Hay dos errores:
>    - El término legal es **cargo fijo**. La Ley 142 (art. 90) distingue entre cargo fijo y cargo por unidad de consumo, y ninguno se llama "tarifa".
>    - La ley no dice "mantenimiento". El cargo fijo cubre los costos de garantizar que el servicio esté disponible siempre, sin importar cuánto se use.
>    - Además, "agua y servicio de acueducto" es redundante, porque el acueducto es el servicio de agua.
>
> 4. 📌 **"Se resta el valor del mes pasado menos el actual".** Está invertido, y lo que se resta son lecturas, no valores en pesos. El consumo es la lectura actual menos la lectura anterior del medidor. El periodo tampoco es siempre un mes: puede ser mensual o bimestral. Los promedios solo se usan de forma excepcional (art. 146).
>
> 5. **Subsidios y contribuciones.** La idea general está bien, pero faltan precisiones:
>    - El subsidio es solo para inmuebles **residenciales**. El estrato 3 lo recibe bajo condiciones que define la comisión de regulación.
>    - El subsidio solo cubre el **consumo básico**. Lo que pase de ahí se paga completo.
>    - Los porcentajes son topes máximos. El porcentaje real lo fija cada municipio, y en zona rural los topes son más altos.
>    - "Trato o fin del inmueble" se dice **uso**. Además del estrato 4, el uso oficial también paga tarifa plena.
>
> 6. 📌 **"El agua no consumida se reparte entre los suscriptores de la zona".** Esto no lo respalda ninguna fuente que consultamos, así que no lo incluiría. Lo que sí está verificado: el agua que se pierde no es "agua no consumida", es agua producida que no se factura. La CRA solo reconoce en la tarifa las pérdidas hasta un estándar de eficiencia, medido con el IPUF. No encontré ninguna regla que reparta esas pérdidas "por zona". Como tú misma dices que no te quedó claro, lo más seguro es omitirlo.
>
> 7. 📌 **"No se puede cobrar una visita técnica no programada o por comprobar un sobrecosto".** No lo afirmes como regla. El ABC de la Superservicios menciona el "cobro por visita no solicitada" solo como ejemplo de un concepto que el usuario puede reclamar. No dice que esté prohibido en todos los casos. Lo que sí dice la ley (art. 155) es que la empresa no puede exigir el pago de lo que se está discutiendo para tramitar el reclamo, ni suspender el servicio mientras el recurso esté en trámite.
>
> 8. **"Tiene la obligación de pagar lo que no esté reclamando".** Es correcto: lo confirmó la Corte Constitucional en la Sentencia C-558 de 2001. Pero este punto es del trámite de PQR, no de la definición de factura. Te sugiero moverlo a esa parte.
>
> #### Versión pulida (conserva tu voz)
>
> **Factura**
>
> La factura es la cuenta que la empresa entrega al usuario por el consumo y los demás servicios del contrato de servicios públicos. Cuando la firma el representante legal de la empresa y cumple los requisitos de ley, funciona como un título ejecutivo: demuestra por sí sola una deuda que la empresa puede cobrar judicialmente durante cinco años, un plazo más amplio que los tres años de un título valor como la factura cambiaria. En el servicio de acueducto, la factura tiene dos cargos principales. El cargo fijo cubre los costos de mantener el servicio disponible, sin importar si el usuario lo utiliza o no. El cargo por consumo depende de los metros cúbicos usados en el periodo, que se calculan restando la lectura anterior del medidor a la lectura actual. Sobre el consumo se aplica un subsidio o una contribución según el uso y el estrato del inmueble: los inmuebles residenciales de estratos 1, 2 y, bajo ciertas condiciones, 3 reciben un subsidio sobre el consumo básico, con topes más altos en zona rural; el estrato 4 y el uso oficial pagan la tarifa plena, y los estratos 5 y 6 y los usos comercial e industrial pagan un aporte adicional.
>
> **Para la parte de PQR** (lo que movería desde tu texto):
>
> Mientras el usuario tenga un reclamo en trámite, la empresa no puede exigirle el pago de la suma que discute ni suspenderle el servicio por esa deuda; sin embargo, el usuario sí debe pagar los valores que no está reclamando.
>
> ---
>
> Te faltan dos cosas por resolver:
>
> - **La definición del trámite PQR.** No la incluiste en tu mensaje. Escríbela con tus palabras y la reviso igual de exigente.
> - **El límite de 2 páginas.** El informe ya ocupa las 2 páginas de contenido, y esta definición suma casi tres cuartos de página a doble espacio. Cuando tengas las dos definiciones, dime si recorto otra sección (por ejemplo, la anatomía del prompt) o si se aceptan como anexo, y las integro al archivo.

### 2. Qué cambié y por qué (faltaba la definición del trámite PQR)

En el primer prompt solo incluí mi definición de factura, aunque pedí revisar la factura y el trámite PQR. Claude corrigió la factura y me indicó que faltaba mi definición del trámite PQR. Por eso, en el siguiente prompt escribí con mis palabras qué es una PQR y cómo se tramita, y le indiqué que por ahora no se preocupara por el límite de páginas.

### 3. Prompt mejorado y nueva respuesta

**Prompt mejorado:**

> Un PQR por sus siglas significa Petición, queja y Recurso. La peticion para solicitar algo a la empresa prestadora del servicio, una queja es para ser una reclamación de que por ejemplo no se está prestando un servicio en óptimas condiciones la empresa debe de contestar en 15 días hábiles si esta no da respuesta significa que es una respuesta positiva a favor del usuario y la empresa tiene 72 horas para brindarle lo que estaba apelando, y un recurso es cuando ya la empresa no da la solución esperada por el usuario entonces el recurso junto con la apelaicón pasa a manos de supervigilancia para resolverle el caso al usuario, este último tiene 5 días para hacer este trámite. Y lo del límite no te preocupes por ahora

**Nueva respuesta de Claude:**

> [!WARNING]
> **Errores que corrigió Claude en mi definición de PQR**
> - El plazo de 15 días hábiles aplica a **toda PQR**, no solo a las quejas.
> - El término correcto es **silencio administrativo positivo**.
> - El recurso **no pasa directo** a la Superservicios: primero la empresa resuelve la reposición y solo si mantiene su decisión envía la apelación.
> - La entidad es la **Superservicios**; los 5 días hábiles son del **usuario**.

> La estructura que armaste (petición, queja, recurso) es buena. Pero tiene cinco errores que un jefe con conocimiento del sector notaría.
>
> #### Correcciones
>
> 1. 📌 **El plazo de 15 días hábiles no es solo para las quejas.** Así como lo escribiste, parece que aplica solo a la queja, pero el artículo 158 lo fija para toda PQR: peticiones, quejas y recursos. Se cuenta desde que el usuario la presenta.
>
> 2. 📌 **"Respuesta positiva" no es el término correcto.** Se llama **silencio administrativo positivo**: si la empresa no responde a tiempo, la solicitud se entiende resuelta a favor del usuario.
>
> 3. **"Las 72 horas para brindarle lo que estaba apelando" mezcla conceptos.** "Apelar" es un recurso específico, no cualquier solicitud. La empresa tiene 72 horas para reconocer los efectos del silencio, es decir, para darle al usuario lo que pidió.
>
> 4. 📌 **El recurso no pasa directamente a la Superservicios.** Ese es el error más importante. "Supervigilancia" tampoco existe: la entidad se llama **Superintendencia de Servicios Públicos Domiciliarios (Superservicios)**. El orden correcto es este:
>    - El usuario presenta en un mismo escrito, ante la misma empresa, el **recurso de reposición** y, en subsidio, el de **apelación**.
>    - Primero la empresa revisa su propia decisión (reposición).
>    - Solo si la mantiene, envía el caso a la Superservicios para que resuelva la apelación.
>
> 5. **"Este último tiene 5 días" es ambiguo.** Puede leerse como si fueran 5 días para la Superservicios. Son 5 días **hábiles** para el **usuario**, contados desde que se le notifica la decisión de la empresa.
>
> **Un detalle opcional:** la queja de tu ejemplo está bien. Pero falta mencionar el caso más común en una empresa que factura: el reclamo por la factura. Ese reclamo solo procede si la factura tiene menos de 5 meses (art. 154). Si te cabe, inclúyelo.
>
> #### Versión pulida (conserva tu voz)
>
> **Trámite PQR**
>
> PQR significa peticiones, quejas y recursos. Una petición sirve para solicitar algo a la empresa prestadora del servicio, por ejemplo, información o una copia del contrato. Una queja expresa una inconformidad, por ejemplo, cuando el servicio no se presta en óptimas condiciones; en esta categoría también entran los reclamos por cobros de la factura, que deben presentarse dentro de los cinco meses siguientes a su expedición. La empresa debe responder cualquier PQR en un plazo de 15 días hábiles. Si no responde, opera el silencio administrativo positivo: la solicitud se entiende resuelta a favor del usuario y la empresa tiene 72 horas para cumplir lo que este pidió. Mientras el reclamo esté en trámite, la empresa no puede exigir el pago de la suma discutida ni suspender el servicio por esa deuda, aunque el usuario sí debe pagar los valores que no reclama. Por último, si el usuario no está de acuerdo con la respuesta, tiene cinco días hábiles para presentar, en un mismo escrito, el recurso de reposición y, en subsidio, el de apelación. Primero la empresa revisa su decisión, y si la mantiene, debe enviar el caso a la Superintendencia de Servicios Públicos Domiciliarios (Superservicios), que lo resuelve de forma definitiva.
>
> ---
>
> Ya están pulidas las definiciones de factura y de PQR. Si quieres, las agrego al archivo Word como una nueva sección, "Conceptos clave: factura y trámite PQR", con las citas en APA. Después vemos el tema del límite de páginas.
