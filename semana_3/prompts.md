# Prompts reutilizables

**Semana 3**

Un prompt es la instrucción que se le da a la IA. Estas plantillas tienen espacios entre corchetes, como `[pega aquí el código]`, para llenarlos y reutilizarlas sin escribirlas desde cero.

Todas terminan pidiendo una sección de **Supuestos y fuentes**. Si la respuesta no la trae, la IA dejó de seguir la instrucción. Si la trae, muestra qué asumió y de dónde sacó cada dato, que es donde se detectan las alucinaciones.

No pegar contraseñas, datos reales de suscriptores ni información interna de la empresa.

---

## 1. Explicar código línea a línea

**Cuándo usarlo:** antes de usar código que no escribí yo, o que no entiendo del todo.

```text
Soy aprendiz de programación. Mi nivel: [ej. primer contacto con C#; en Java llegué hasta clases].

Explícame este código línea por línea, en lenguaje sencillo:
[pega aquí el código]

- Si algo se parece a [lenguaje que conozco], compáralo.
- No lo reescribas ni lo mejores; solo explícalo.
- Al final, hazme 2 preguntas para comprobar que lo entendí.
- Termina con "Supuestos y fuentes": qué asumiste y la documentación oficial de lo que explicas.
```

**Prueba real**

- Uso esta semana:
- ¿Me sirvió?:
- ¿Qué le cambiaría?:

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

- Uso esta semana:
- ¿Me sirvió?:
- ¿Qué le cambiaría?:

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
- Termina con "Supuestos y fuentes".
```

**Prueba real**

- Uso esta semana:
- ¿Me sirvió?:
- ¿Qué le cambiaría?:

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

- Uso esta semana:
- ¿Me sirvió?:
- ¿Qué le cambiaría?:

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

- Uso esta semana:
- ¿Me sirvió?:
- ¿Qué le cambiaría?:
