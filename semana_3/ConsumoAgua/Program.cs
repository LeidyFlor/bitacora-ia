// Calcula el consumo de cada suscriptor y marca anomalías.
// El CSV usa los nombres de columna de una factura; las columnas que no se usan se ignoran.
// Todos los datos de lecturas.csv son inventados.
//Herramienta para leer fechas
using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

string ejemplo = Path.Combine(AppContext.BaseDirectory, "lecturas.csv");
string ruta;

if (args.Length > 0)
{
    ruta = args[0];
}
else
{
    Console.Write("Ruta del archivo CSV (Enter para usar el de ejemplo): ");
    // Al arrastrar un archivo a la terminal, la ruta puede llegar entre comillas
    ruta = (Console.ReadLine() ?? "").Trim().Trim('"');

    if (ruta == "")
        ruta = ejemplo;
}

if (!File.Exists(ruta))
{
    Console.WriteLine($"No se encontró el archivo: {ruta}");
    return;
}

string[] lineas;

try
{
    lineas = File.ReadAllLines(ruta);
}
catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
{
    Console.WriteLine($"No se pudo leer el archivo: {error.Message}");
    return;
}

if (lineas.Length == 0)
{
    Console.WriteLine("El archivo está vacío.");
    return;
}

// La primera línea dice en qué posición está cada columna, cada línea está separada por las ,
string[] encabezado = lineas[0].Split(',');
var columnas = new Dictionary<string, int>();

for (int i = 0; i < encabezado.Length; i++)
    columnas[encabezado[i].Trim().ToLower()] = i;

string[] obligatorias =
{
    "cuenta_contrato", "periodo_facturado", "lectura_anterior", "ultima_lectura",
    "mes_1_m3", "mes_2_m3", "mes_3_m3", "mes_4_m3", "mes_5_m3", "mes_6_m3"
};

foreach (string nombre in obligatorias)
{
    if (!columnas.ContainsKey(nombre))
    {
        Console.WriteLine($"Falta la columna: {nombre} (las columnas se separan con comas)");
        return;
    }
}

// i empieza en 1 para saltar el encabezado
for (int i = 1; i < lineas.Length; i++)
{
    if (string.IsNullOrWhiteSpace(lineas[i]))
        continue;

    string[] campos = lineas[i].Split(',');
    //Si no se tiene la misma cantidad de datos al encabezado lanza throw
    try
    {
        if (campos.Length != encabezado.Length)
            throw new FormatException($"se esperaban {encabezado.Length} columnas");

        Procesar(campos, columnas);
    }
    catch (FormatException error)
    {
        // Una fila mala se informa y el programa sigue con las demás
        Console.WriteLine($"Fila {i + 1}: ERROR, {error.Message}");
    }
}

static void Procesar(string[] campos, Dictionary<string, int> columnas)
{
    // Función corta para pedir un dato por el nombre de su columna
    string Dato(string nombre) => campos[columnas[nombre]].Trim();

    string suscriptor = Dato("cuenta_contrato");
    string textoAnterior = Dato("lectura_anterior");
    string textoActual = Dato("ultima_lectura");

    int anterior = LeerEntero(textoAnterior, $"{suscriptor}, lectura anterior");
    int actual = LeerEntero(textoActual, $"{suscriptor}, última lectura");
    //decide cantidad de dígitos
    int digitos;
    if (columnas.ContainsKey("digitos"))
        digitos = LeerEntero(Dato("digitos"), $"{suscriptor}, dígitos");
    else if (textoAnterior.Length == textoActual.Length)
        digitos = textoActual.Length; // 00009 tiene 5 dígitos
    else
        throw new FormatException($"{suscriptor}: las lecturas tienen distinto número de cifras (¿se perdieron ceros?)");

    if (digitos != 4 && digitos != 5)
        throw new FormatException($"{suscriptor}: el medidor debe ser de 4 o 5 dígitos");

    int limite = (int)Math.Pow(10, digitos);
    if (anterior < 0 || actual < 0 || anterior >= limite || actual >= limite)
        throw new FormatException($"{suscriptor}: lectura fuera de rango");

    var alertas = new List<string>();
    int consumo;

    if (actual >= anterior)
    {
        consumo = actual - anterior;
    }
    else if (PareceVuelta(anterior, actual, limite))
    {
        consumo = limite - anterior + actual;
        alertas.Add("lectura menor a la anterior (posible vuelta del medidor)");
    }
    else
    {
        // No se puede saber el consumo: no se inventa un valor
        Console.WriteLine($"{suscriptor}: consumo SIN CALCULAR | REVISAR: lectura menor a la anterior");
        return;
    }

    if (consumo == 0)
        alertas.Add("consumo cero");

    int dias = DiasDelPeriodo(Dato("periodo_facturado"), suscriptor);
    bool esMensual = dias >= 28 && dias <= 32;
    bool esBimestral = dias >= 58 && dias <= 62;

    if (esMensual || esBimestral)
    {
        // mes_1_m3 a mes_6_m3 son periodos de facturación, no meses sueltos; mes_6 es el más reciente.
        // En mensual se usan las 6 facturaciones. En bimestral, 3 facturaciones (mes_4, mes_5 y mes_6) cubren 6 meses
        int primero = esMensual ? 1 : 4;
        var historial = new List<string>();

        for (int n = primero; n <= 6; n++)
            historial.Add(Dato($"mes_{n}_m3"));

        RevisarPromedio(consumo, esMensual, historial, suscriptor, alertas);
    }
    else
    {
        alertas.Add($"periodo de {dias} días, no se compara con el promedio");
    }

    string resultado = alertas.Count == 0 ? "normal" : "REVISAR: " + string.Join("; ", alertas);
    Console.WriteLine($"{suscriptor}: consumo {consumo} m³ | {resultado}");
}

static int LeerEntero(string texto, string nombre)
{
    if (!int.TryParse(texto, out int numero))
        throw new FormatException($"falta un número entero en: {nombre}");

    return numero;
}

// El texto llega así: 2026-10-01 al 2026-11-30
static int DiasDelPeriodo(string periodo, string suscriptor)
{
    string[] fechas = periodo.Split(" al ");

    // .Trim() agregado tras la revisión de Gemini: con espacios de más, como "2026-10-01  al  2026-11-30",
    // las fechas quedaban con espacios y el periodo se rechazaba
    for (int i = 0; i < fechas.Length; i++)
        fechas[i] = fechas[i].Trim();

    if (fechas.Length != 2
        || !DateTime.TryParseExact(fechas[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime inicio)
        || !DateTime.TryParseExact(fechas[1], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fin)
        || fin < inicio)
    {
        throw new FormatException($"{suscriptor}: periodo facturado no válido");
    }

    return (fin - inicio).Days + 1; // +1 porque se cuentan el primer y el último día
}

// Criterio propio (no es norma): la anterior estaba en el último 10 %
// del medidor y la actual en el primer 10 %
static bool PareceVuelta(int anterior, int actual, int limite)
{
    return anterior >= limite * 9 / 10 && actual < limite / 10;
}

static void RevisarPromedio(int consumo, bool esMensual, List<string> historial, string suscriptor, List<string> alertas)
{
    int corte = esMensual ? 40 : 80; // m³ por periodo
    int suma = 0;

    foreach (string valor in historial)
    {
        if (valor == "")
        {
            alertas.Add("historial incompleto");
            return;
        }

        int dato = LeerEntero(valor, $"{suscriptor}, historial");
        if (dato < 0)
            throw new FormatException($"{suscriptor}: el historial tiene un consumo negativo");

        suma += dato;
    }

    // decimal evita que la división corte los decimales
    decimal promedio = (decimal)suma / historial.Count;
    if (promedio == 0)
    {
        if (consumo > 0)
            alertas.Add("promedio cero y ahora hay consumo");
        return;
    }
    // calcula variación en porcentaje
    decimal variacion = (consumo - promedio) * 100 / promedio;
    int maximo = promedio >= corte ? 35 : 65;

    if (variacion > maximo)
        alertas.Add($"consumo muy alto (+{variacion:0.#} % sobre el promedio de {promedio:0.#} m³)");
}
