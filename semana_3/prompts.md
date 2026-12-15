# Prompts reutilizables

**Semana 3**

Un prompt es la instrucción que se le da a la IA. Estas plantillas tienen espacios entre corchetes, como `[pega aquí el código]`, para llenarlos y reutilizarlas sin escribirlas desde cero.

Todas terminan pidiendo una sección de **Supuestos y fuentes**. Si la respuesta no la trae, la IA dejó de seguir la instrucción. Si la trae, muestra qué asumió y de dónde sacó cada dato, que es donde se detectan las alucinaciones.

No pegar contraseñas, datos reales de suscriptores ni información interna de la empresa.

---

## 1. Explicar código línea a línea

**Cuándo usarlo:** antes de usar código que no escribí yo, o que no entiendo del todo.

```text
Soy aprendiz de programación. Mi nivel: primer contacto con C#; en Java llegué hasta clases, y python hasta métodos.

Explícame este código línea por línea, en lenguaje sencillo:
[pega aquí el código]

- Si algo se parece a Java o Python, compáralo.
- No lo reescribas ni lo mejores; solo explícalo.
- Al final, hazme 2 preguntas para comprobar que lo entendí.
- Termina con "Supuestos y fuentes": qué asumiste y la documentación oficial (con links) de lo que explicas.
```

**Prueba real**

- Uso esta semana (semana_3): Se pidió explicación del método RevisarPromedio
- ¿Me sirvió?: Si,  se le pidió a la IA Gemini que explicara el método, reemplazando el [pega aquí el código], por todo el método de Revisar Promedio
- ¿Qué le cambiaría?: Aunque la IA Gemini referenció sus explicaciones, no proporcinó los links para revisarlos directamente, entonces ahora agregé explicitamente que se coloquen los links. Y en caso de que se pidiera explicación de todo el código sería bueno tener como guía las lineas de código, pero al no pasar esto siempre, puede llevar a confusiones ya que por ejemplo en el código total revisar promedio está en la linea 198 y en el programa de explicación sería el 1, lo cual generaría confusión, entoences por ese motivo es mejor no agregarlo.

---

## 2. Depurar un error

**Cuándo usarlo:** cuando algo falla o se comporta distinto a lo esperado.

```text
Necesito entender un error antes de corregirlo.

Quería que: [lo que esperaba]
Pero pasó: [lo que pasó]
Error completo: [pega aquí el error, con el número de línea]
Datos de entrada: [qué le di al programa]
Código: [pega aquí el trozo más pequeño que todavía falla]
Ya intenté: [lo que probé]

- Explícame primero la causa y después la corrección.
- Si no es un error, dímelo.
- Si te falta información, pregúntamela en vez de suponer.
- Termina con "Supuestos y fuentes".
```

**Prueba real**

- Uso esta semana (semana_3): Al ejecutar `ConsumoAgua` con el archivo `caso_3_consumo_mayor_70_porciento.csv` (ahora reenombrado a `caso_3_consumo_mayor_100_porciento.csv`), el programa marcó el consumo como +100 % sobre el promedio y se esperaba 70 %. Se llenó la plantilla con lo esperado, lo que pasó, el comando y el resultado.
- ¿Me sirvió?: Sí. La IA explicó primero la causa y aclaró que no era un error del programa: el consumo pasó de un promedio de 14 m³ a 28 m³, que es el doble (+100 %). El nombre del caso dice "mayor a 70 %", y 100 % sí es mayor. También mostró el cálculo paso a paso y qué lectura usar para probar un caso cerca del límite (24 m³ ≈ 71,4 %).
- Nota: aunque se usó este prompt, el caso no fue un error del código. El caso de depuración de código documentado está en `semana_3.md`, sección 6, Error 3.
- ¿Qué le cambiaría?: Agregaría un campo "Cómo calculé lo esperado", porque la confusión estaba en lo que se esperaba y no en el código. Calcular a mano el resultado antes de preguntar habría mostrado que 28 m³ frente a 14 m³ es 100 %.

---

## 3. Revisar código

**Cuándo usarlo:** cuando un programa ya funciona y quiero saber qué podría fallar.

```text
Revisa este programa. Hace lo siguiente: [qué hace y con qué reglas].

[pega aquí el código]

- No lo reescribas todo.
- Lista los problemas de más a menos grave. Para cada uno: línea, qué falla, un ejemplo de entrada que lo provoca y cómo corregirlo.
- Separa los errores de las simples mejoras de estilo.
- Si algo está bien, no lo cambies.
- Termina con "Supuestos y fuentes": qué asumiste y la documentación oficial (con links) de lo que dices.
```

**Prueba real**

- Uso esta semana (semana_3): Se aplicó la plantilla completa con la IA Gemini, pegando todo `Program.cs` de `ConsumoAgua`.
- ¿Me sirvió?: Sí, aunque no todo lo que dijo era correcto, por eso cada observación se comprobó ejecutando el programa:
  - Fechas con espacios de más en `periodo_facturado`: correcto. Se aplicó `.Trim()`.
  - `Split(',')` falla con comas dentro de comillas: correcto en general, pero los archivos actuales no tienen campos así.
  - Deducir los dígitos del medidor por el largo de la lectura: se decidió no agregar la columna `digitos`, porque ese dato no aparece en una factura real.
  - Historial bimestral y corte de 80 m³ incorrectos: falso. Gemini supuso que `mes_X_m3` eran meses sueltos, pero son periodos de facturación.
  - El `return` en `RevisarPromedio` impide imprimir el resultado: falso. Se comprobó ejecutando el programa (ver la nota en `semana_3.md`).
- ¿Qué le cambiaría?: Gemini citó documentación oficial de Microsoft Learn, pero sin links, así que se agregó explícitamente pedirlos. También describir mejor los datos en "[qué hace y con qué reglas]", por ejemplo que `mes_X_m3` son periodos de facturación, para que la IA no lo suponga. Los números de línea no coincidieron con el archivo, así que hay que verificarlos antes de cambiar algo.

---

## 4. Generar casos de prueba

**Cuándo usarlo:** antes de dar por terminado un programa.

```text
Necesito casos de prueba para este programa: [qué hace].
Reglas que debe cumplir: [ej. consumo = actual - anterior; vuelta del medidor de 4 o 5 dígitos; consumo cero; consumo muy por encima del promedio de 6 meses].
Formato de entrada: [ej. encabezado del CSV].

Dame casos normales, de borde (justo en el límite) e incorrectos.
Para cada uno: los datos, el resultado esperado calculado paso a paso y qué regla prueba.

- Usa solo datos inventados.
- No me des el programa corregido; solo los casos.
- Termina con "Supuestos y fuentes".
```

**Prueba real**

- Uso esta semana (semana_3): Se generaron casos de prueba con la IA Gemini, en archivos CSV con las columnas de una factura y datos inventados, guardados en `casos_lectura_csv`: consumo normal, consumo cero, consumo mayor al promedio (+100 % y +71,4 %) y vuelta de un medidor de 5 dígitos. Se ejecutaron con `ConsumoAgua`.
- ¿Me sirvió?: Sí. Los 5 casos dieron el resultado esperado.
- ¿Qué le cambiaría?: Pedir que el nombre de cada caso diga el resultado exacto y no solo un límite, porque `caso_3_consumo_mayor_70_porciento.csv` dio +100 % y generó confusión. Se renombró a `caso_3_consumo_mayor_100_porciento.csv` y se creó otro caso con +71,4 %, cerca del límite, que ahora es `caso_5_consumo_mayor_71_porciento.csv`. También pedir que, si se cambia una lectura, se actualicen las columnas que dependen de ella, como `consumo_m3`.

---

## 5. Investigar un tema con fuentes confiables

**Cuándo usarlo:** para aprender un tema nuevo o comprobar un dato. Requiere una IA con búsqueda web activada.

```text
Actúa como investigador. Tema(s): [tema o temas].
Para qué lo necesito: [contexto, ej. prácticas en una empresa de acueducto en Colombia].

1. Busca en la web y prioriza fuentes oficiales o primarias: [ej. leyes, entidades .gov.co, documentación oficial]. Usa noticias o blogs solo como apoyo y dilo.
2. Cita la fuente de cada afirmación, con enlace y fecha.
3. Entrega:
   - Resumen en lenguaje sencillo.
   - Puntos a tener en cuenta (excepciones, plazos, cifras).
   - Un esquema o diagrama, si el tema lo permite.
4. Señala si las fuentes se contradicen o si algo puede estar desactualizado.
5. Si no encuentras algo, dilo; no lo completes de memoria.
6. Termina con "Supuestos y fuentes".
```

**Prueba real**

- Uso esta semana (semana_3): Se pidió comprobar en páginas oficiales si la facturación del Acueducto de Bogotá es bimestral y si en 2026 hubo periodos más cortos, partiendo de una noticia de RCN Radio.
- ¿Me sirvió?: Sí. Las fuentes oficiales confirmaron que es bimestral (58 a 62 días), aunque también hay ciclos mensuales, y que en febrero de 2026 algunos usuarios de Suba, Chapinero y Usaquén tuvieron un periodo menor. La noticia mencionaba también marzo, pero la nota oficial solo febrero.
- ¿Qué le cambiaría?: Pedir explícitamente que compare la noticia con la fuente oficial y que indique la fecha de consulta, porque la información puede cambiar.
