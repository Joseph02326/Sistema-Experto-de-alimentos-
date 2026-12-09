using System.Text;
using System.Text.Json;

namespace Sistema_Expertos_de_Alimentosss
{
    public partial class Form1 : Form
    {

        private record Regla(string Id, string Si, Func<HashSet<string>, bool> Cumple,
                             string? Hecho = null, string? Area = null, string? Tramite = null);

        private readonly ListBox lstProductos = new();
        private readonly List<Regla> reglas;
        private string ultimoDiagnostico = "";
        private string ultimaTraza = "";

        private record Consulta(string Fecha, string Negocio, string Texto);
        private static readonly string RutaHistorial = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SistemaExpertoPA_historial.json");


        private TabControl Pestanas => (TabControl)tabPage1.Parent!;

        public Form1()
        {
            InitializeComponent();
            reglas = CrearReglas();
            PrepararControles();
        }

        // Cnfigruacion inical
        private void PrepararControles()
        {
            Text = "Sistema Experto - Formalización de Negocios de Alimentos (Panamá)";
            StartPosition = FormStartPosition.CenterScreen;


            groupBox1.Text = groupBox2.Text = groupBox3.Text = groupBox4.Text = "";
            radioButton8.Text = "Pequeña Empresa (hasta $1,000,000)";
            radioButton7.Text = "Mediana Empresa (hasta $2,500,000)";
            radioButton3.Text = "Sociedad de Emprendimiento (S.E.R.L.)";
            radioButton2.Text = "Sociedad Anónima (S.A.)";
            tabPage4.Text = "Asistencia de IA";

            comboBox1.DropDownStyle = comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.AddRange(new object[] { "Restaurante", "Fonda", "Cafetería", "Panadería / Repostería",
                "Food Truck", "Venta de alimentos artesanales", "Minisúper / Abarrotería", "Distribuidora de alimentos" });
            comboBox2.Items.AddRange(new object[] { "Panamá", "San Miguelito", "Arraiján", "La Chorrera",
                "Colón", "Penonomé", "Aguadulce", "Antón", "Chitré", "Santiago", "David", "Otro distrito" });

            // ListBox 
            var lbl = new Label { Text = "1.4 Productos que venderá (selección múltiple)", AutoSize = true, Location = new Point(470, 190) };
            lstProductos.SelectionMode = SelectionMode.MultiSimple;
            lstProductos.SetBounds(470, 215, 368, 110);
            lstProductos.Items.AddRange(new object[] { "Comidas preparadas", "Carnes / pescados / mariscos",
                "Lácteos y derivados", "Panadería y dulces", "Bebidas naturales" });
            tabPage1.Controls.Add(lbl);
            tabPage1.Controls.Add(lstProductos);

            textBox2.ReadOnly = true;
            textBox2.ScrollBars = ScrollBars.Vertical;
            richTextBox1.ReadOnly = true;
            textBox3.PlaceholderText = "Escriba su pregunta (ej.: ¿qué necesito de Bomberos?)";

            // Eventos de los botones
            button1.Click += (s, e) => AsesorNormativo();
            button2.Click += (s, e) => GenerarDiagnostico();
            button3.Click += (s, e) => Limpiar();
            button4.Click += (s, e) => Copiar();
            button5.Click += (s, e) => Preguntar(textBox3.Text.Trim());
            button6.Click += (s, e) => EnviarContexto();
            button7.Click += (s, e) => VerHistorial();
            button8.Click += (s, e) => VerReglas();
            button9.Click += (s, e) => MostrarTraza();

            textBox4.ReadOnly = true;
            textBox4.ScrollBars = ScrollBars.Vertical;
            textBox4.PlaceholderText = "Traza de reglas activadas";
            textBox3.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; button5.PerformClick(); }
            };

            label10.Cursor = Cursors.Hand;
            label10.ForeColor = Color.Blue;
            label10.Click += (s, e) => MessageBox.Show(
                "Usa encadenamiento hacia adelante:\n1. Convierte sus selecciones en hechos.\n" +
                "2. Evalúa las reglas SI-ENTONCES.\n3. Cada regla cumplida puede crear nuevos hechos.\n" +
                "4. Repite hasta que ninguna regla nueva se dispare.", "Motor de inferencia");

            foreach (var rb in new[] { radioButton1, radioButton2, radioButton3, radioButton7, radioButton8, radioButton9 })
                rb.CheckedChanged += (s, e) => ActualizarResumen();
            ActualizarResumen();
        }

        private static string Marcado(params RadioButton[] opciones) =>
            opciones.FirstOrDefault(r => r.Checked)?.Text ?? "";

        private string Personeria => Marcado(radioButton1, radioButton2, radioButton3);
        private string Escala => Marcado(radioButton9, radioButton8, radioButton7);
        private string Personal => Marcado(radioButton6, radioButton5, radioButton4);
        private string Modalidad => Marcado(radioButton12, radioButton11, radioButton10, radioButton13);

        private void ActualizarResumen() => label3.Text =
            $"Panamá • {(Personeria == "" ? "Sin personería" : Personeria.Split('(')[0].Trim())} • " +
            $"{(Escala == "" ? "Sin escala" : Escala.Split('(')[0].Trim())}";

        //  Base de conocimiento
        private static List<Regla> CrearReglas()
        {
            const string S = "SANITARIO", C = "APERTURA", F = "FISCAL";
            return new List<Regla>
            {
                // Inferencias
                new("I1", "prepara alimentos o vende comidas/carnes/lácteos", h => h.Overlaps(new[] { "manipula", "preparados", "carnes", "lacteos" }), "riesgoSanitario"),
                new("I2", "usa gas o atiende público en sitio", h => h.Contains("gas") || h.Contains("sitio"), "riesgoIncendio"),
                new("I3", "tiene empleados", h => h.Contains("pocos") || h.Contains("muchos"), "empleador"),
                new("I4", "es S.A. o S.E.R.L.", h => h.Contains("sa") || h.Contains("serl"), "juridica"),

                // Sanitarias
                new("S1", "hay riesgo sanitario", h => h.Contains("riesgoSanitario"), Area: S, Tramite: "Carné de manipulador de alimentos y carné de salud (MINSA)."),
                new("S2", "hay riesgo sanitario y opera en local", h => h.Contains("riesgoSanitario") && (h.Contains("sitio") || h.Contains("llevar")), Area: S, Tramite: "Permiso sanitario del establecimiento (MINSA)."),
                new("S3", "es food truck", h => h.Contains("movil"), Area: S, Tramite: "Permiso sanitario de unidad móvil y permiso municipal de ubicación."),
                new("S4", "produce en cocina doméstica", h => h.Contains("domestica"), Area: S, Tramite: "Consultar en MINSA las condiciones para producción artesanal en casa."),
                new("S5", "vende carnes o lácteos", h => h.Contains("carnes") || h.Contains("lacteos"), Area: S, Tramite: "Cadena de frío y control de temperaturas; compre a proveedores autorizados."),
                new("S6", "vende empacados a comercios", h => h.Contains("empacados"), Area: S, Tramite: "Registro sanitario del producto y etiquetado reglamentario."),
                new("S7", "importa insumos o alimentos", h => h.Contains("importa"), Area: S, Tramite: "Requisitos de importación de alimentos ante la APA / autoridad competente."),

                // Apertura comercial
                new("C1", "es persona jurídica", h => h.Contains("juridica"), Area: C, Tramite: "Constituir e inscribir la sociedad en el Registro Público."),
                new("C2", "toda actividad comercial", h => true, Area: C, Tramite: "Aviso de Operación en PanamaEmprende (MICI)."),
                new("C3", "toda actividad comercial", h => true, Area: C, Tramite: "Verificar uso de suelo e inscribirse en el Municipio."),
                new("C4", "hay riesgo de incendio", h => h.Contains("riesgoIncendio"), Area: C, Tramite: "Inspección de Bomberos: extintores, señalización y salidas."),
                new("C5", "usa gas GLP", h => h.Contains("gas"), Area: C, Tramite: "Revisión de la instalación de gas por Bomberos."),
                new("C6", "expende alcohol", h => h.Contains("alcohol"), Area: C, Tramite: "Licencia municipal para expendio de bebidas alcohólicas."),
                new("C7", "instala rótulo", h => h.Contains("rotulo"), Area: C, Tramite: "Permiso y pago municipal del rótulo."),
                new("C8", "es micro o pequeña empresa", h => h.Contains("micro") || h.Contains("pequena"), Area: C, Tramite: "Inscripción en AMPYME y consulta de beneficios."),

                // Fiscales y laborales
                new("F1", "toda actividad comercial", h => true, Area: F, Tramite: "Inscripción en el RUC (DGI) y sistema de facturación autorizado."),
                new("F2", "es persona jurídica", h => h.Contains("juridica"), Area: F, Tramite: "Tasa única anual, agente residente y registros contables."),
                new("F3", "es empleador", h => h.Contains("empleador"), Area: F, Tramite: "Inscripción patronal en la CSS y contratos registrados en MITRADEL."),
            };
        }

        private HashSet<string> ObtenerHechos()
        {
            var h = new HashSet<string>();
            void Si(bool condicion, string hecho) { if (condicion) h.Add(hecho); }

            Si(radioButton2.Checked, "sa"); Si(radioButton3.Checked, "serl");
            Si(radioButton9.Checked, "micro"); Si(radioButton8.Checked, "pequena");
            Si(radioButton5.Checked, "pocos"); Si(radioButton4.Checked, "muchos");
            Si(radioButton12.Checked, "sitio"); Si(radioButton11.Checked, "llevar");
            Si(radioButton10.Checked, "domestica"); Si(radioButton13.Checked, "movil");
            Si(checkBox1.Checked, "manipula"); Si(checkBox2.Checked, "gas");
            Si(checkBox3.Checked, "empacados"); Si(checkBox4.Checked, "alcohol");
            Si(checkBox5.Checked, "rotulo"); Si(checkBox6.Checked, "importa");
            Si(lstProductos.SelectedIndices.Contains(0), "preparados");
            Si(lstProductos.SelectedIndices.Contains(1), "carnes");
            Si(lstProductos.SelectedIndices.Contains(2), "lacteos");
            return h;
        }

        // Motor de inferencia
        private void GenerarDiagnostico()
        {
            var faltan = new List<string>();
            if (comboBox1.SelectedIndex < 0) faltan.Add("Giro del negocio");
            if (string.IsNullOrWhiteSpace(textBox1.Text)) faltan.Add("Nombre comercial");
            if (comboBox2.SelectedIndex < 0) faltan.Add("Distrito");
            if (Personeria == "") faltan.Add("Personería");
            if (Escala == "") faltan.Add("Escala");
            if (Personal == "") faltan.Add("Personal");
            if (Modalidad == "") faltan.Add("Modalidad de venta");
            if (faltan.Count > 0)
            {
                MessageBox.Show("Complete:\n• " + string.Join("\n• ", faltan), "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var hechos = ObtenerHechos();
            var disparadas = new List<Regla>();
            var traza = new StringBuilder("TRAZA DEL MOTOR DE INFERENCIA\r\n");
            traza.AppendLine("Hechos iniciales: " + string.Join(", ", hechos));
            bool cambio;
            int ciclo = 0;
            do
            {
                cambio = false;
                var activas = reglas.Where(r => !disparadas.Contains(r) && r.Cumple(hechos)).ToList();
                if (activas.Count > 0) traza.AppendLine().AppendLine($"Ciclo {++ciclo}:");
                foreach (var r in activas)
                {
                    disparadas.Add(r);
                    if (r.Hecho != null) hechos.Add(r.Hecho);
                    traza.AppendLine($"{r.Id}: SI {r.Si} → {(r.Hecho != null ? "nuevo hecho: " + r.Hecho : "trámite " + r.Area)}");
                    cambio = true;
                }
            } while (cambio);
            traza.AppendLine().AppendLine($"Total de reglas activadas: {disparadas.Count}");
            ultimaTraza = traza.ToString();
            textBox4.Clear();

            var areas = new List<(string Clave, string Titulo, bool Elegida)>
            {
                ("SANITARIO", "TRÁMITES SANITARIOS", radioButton14.Checked),
                ("APERTURA", "APERTURA COMERCIAL", radioButton15.Checked),
                ("FISCAL", "OBLIGACIONES FISCALES Y LABORALES", radioButton16.Checked)
            };

            var sb = new StringBuilder();
            sb.AppendLine($"NEGOCIO: {textBox1.Text.Trim()} ({comboBox1.Text}) - Distrito de {comboBox2.Text}");
            sb.AppendLine($"{Personeria} | {Escala} | {Personal} | {Modalidad}");

            foreach (var a in areas.OrderByDescending(a => a.Elegida))
            {
                sb.AppendLine().AppendLine($"== {a.Titulo}{(a.Elegida ? " (SU ENFOQUE)" : "")} ==");
                var lista = disparadas.Where(r => r.Area == a.Clave).OrderBy(r => r.Id).ToList();
                if (lista.Count == 0) sb.AppendLine("Sin trámites específicos según sus respuestas.");
                for (int i = 0; i < lista.Count; i++) sb.AppendLine($"{i + 1}. {lista[i].Tramite}");
            }

            sb.AppendLine().AppendLine("Orientación académica: confirme requisitos y costos en cada institución.");

            ultimoDiagnostico = sb.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");
            textBox2.Text = ultimoDiagnostico;
            label12.Text = "Diagnóstico listo";
            label12.ForeColor = Color.Green;
            GuardarHistorial();
        }

        // Btones
        private void Limpiar()
        {
            comboBox1.SelectedIndex = comboBox2.SelectedIndex = -1;
            textBox1.Clear(); textBox2.Clear(); textBox3.Clear(); richTextBox1.Clear();
            lstProductos.ClearSelected();
            foreach (var r in new[] { radioButton1, radioButton2, radioButton3, radioButton4, radioButton5, radioButton6,
                radioButton7, radioButton8, radioButton9, radioButton10, radioButton11, radioButton12, radioButton13,
                radioButton14, radioButton15, radioButton16 }) r.Checked = false;
            foreach (var c in new[] { checkBox1, checkBox2, checkBox3, checkBox4, checkBox5, checkBox6 }) c.Checked = false;
            ultimoDiagnostico = ultimaTraza = "";
            textBox4.Clear();
            label12.Text = "Sin Diagnóstico";
            label12.ForeColor = SystemColors.ControlText;
            Pestanas.SelectedTab = tabPage1;
        }

        private void Copiar()
        {
            if (ultimoDiagnostico == "") { MessageBox.Show("Primero genere el diagnóstico."); return; }
            Clipboard.SetText(ultimoDiagnostico);
            MessageBox.Show("Resultado copiado al portapapeles.");
        }

        // Traza, reglas y historial
        private void MostrarTraza()
        {
            if (ultimaTraza == "") { MessageBox.Show("Primero genere el diagnóstico."); return; }
            textBox4.Text = ultimaTraza;
        }

        private static List<Consulta> LeerHistorial()
        {
            try
            {
                return File.Exists(RutaHistorial)
                    ? JsonSerializer.Deserialize<List<Consulta>>(File.ReadAllText(RutaHistorial)) ?? new()
                    : new();
            }
            catch (Exception ex) when (ex is IOException or JsonException) { return new(); }
        }

        private void GuardarHistorial()
        {
            var lista = LeerHistorial();
            lista.Insert(0, new Consulta(DateTime.Now.ToString("dd/MM/yyyy HH:mm"), textBox1.Text.Trim(), ultimoDiagnostico));
            try { File.WriteAllText(RutaHistorial, JsonSerializer.Serialize(lista.Take(50))); }
            catch (IOException ex) { MessageBox.Show("No se pudo guardar el historial: " + ex.Message); }
        }

        private static Form Ventana(string titulo) =>
            new() { Text = titulo, Size = new Size(1000, 550), StartPosition = FormStartPosition.CenterParent };

        private void VerHistorial()
        {
            var datos = LeerHistorial();
            if (datos.Count == 0) { MessageBox.Show("Aún no hay consultas guardadas."); return; }
            using var v = Ventana("Historial de consultas");
            var detalle = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill };
            var lista = new ListBox { Dock = DockStyle.Left, Width = 300 };
            foreach (var c in datos) lista.Items.Add($"{c.Fecha} - {c.Negocio}");
            lista.SelectedIndexChanged += (s, e) => { if (lista.SelectedIndex >= 0) detalle.Text = datos[lista.SelectedIndex].Texto; };
            v.Controls.Add(detalle);
            v.Controls.Add(lista);
            lista.SelectedIndex = 0;
            v.ShowDialog(this);
        }

        private void VerReglas()
        {
            using var v = Ventana($"Base de conocimiento ({reglas.Count} reglas)");
            var tabla = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            tabla.Columns.Add("id", "Regla");
            tabla.Columns.Add("si", "SI (condición)");
            tabla.Columns.Add("entonces", "ENTONCES (conclusión)");
            tabla.Columns[0].FillWeight = 12;
            tabla.Columns[1].FillWeight = 35;
            foreach (var r in reglas) tabla.Rows.Add(r.Id, r.Si, r.Tramite ?? "Hecho: " + r.Hecho);
            v.Controls.Add(tabla);
            v.ShowDialog(this);
        }

        // Asesor normativa apa 
        private void AsesorNormativo()
        {
            Pestanas.SelectedTab = tabPage4;
            Chat("Asesor Normativo PA", ultimoDiagnostico == ""
                ? "Bienvenido. Genere primero el diagnóstico para revisar su caso, o escriba una consulta sobre MINSA, Bomberos, Aviso de Operación, municipio, DGI, CSS o AMPYME."
                : "Este es el resumen de su caso:\n" + ultimoDiagnostico);

            // OPCIONAL: quite "//" para que Gemini redacte un plan de acción al pulsar el botón
            // if (ultimoDiagnostico != "") _ = PreguntarGemini("Redacta un plan de acción ordenado para mi caso.");
            textBox3.Focus();
        }

        private void EnviarContexto()
        {
            Chat("Contexto", $"Giro: {comboBox1.Text} | Distrito: {comboBox2.Text} | {Personeria} | {Modalidad}\n" +
                (ultimoDiagnostico == "" ? "Aún no hay diagnóstico." : ultimoDiagnostico));
        }

        private void Chat(string autor, string mensaje)
        {
            richTextBox1.AppendText($"{autor}: {mensaje}\n\n");
            richTextBox1.ScrollToCaret();
        }

        // Respuesta local sin usar internet 
        private string RespuestaLocal(string pregunta)
        {
            var claves = new[] { "minsa", "bombero", "aviso", "municip", "dgi", "ruc", "css", "ampyme",
                                 "carné", "alcohol", "rótulo", "import", "registro", "gas" };
            var halladas = claves.Where(k => pregunta.ToLower().Contains(k)).ToList();
            var textos = reglas.Where(r => r.Tramite != null && halladas.Any(k => r.Tramite.ToLower().Contains(k)))
                               .Select(r => "• " + r.Tramite).ToList();
            return textos.Count > 0 ? string.Join("\n", textos)
                : "No tengo una regla sobre eso. Pruebe con: MINSA, Bomberos, Aviso, municipio, DGI, CSS o AMPYME.";
        }

        private void Preguntar(string pregunta)
        {
            if (!button5.Enabled) return;
            if (pregunta == "") { MessageBox.Show("Escriba una pregunta."); return; }
            Chat("Usted", pregunta);
            textBox3.Clear();
            _ = PreguntarGemini(pregunta);
        }

        // Api de geminis
        private const string ClaveGemini = "AQ.Ab8RN6KrI5ySBzmiUDH6FDp0RKiGSZQYDvuRViPuTNJbaJJKOA";

        private static readonly HttpClient http = new();

        private async Task PreguntarGemini(string pregunta)
        {
            button5.Enabled = false;
            Chat("Sistema", "Consultando a Gemini...");
            try
            {
                var cuerpo = new
                {
                    contents = new[] { new { parts = new[] { new { text =
                    "Eres un asesor profesional en formalización de negocios de alimentos en Panamá. " +
                    "Responde en español formal, en texto plano sin asteriscos: respuesta directa, pasos numerados e institución responsable. " +
                    "Máximo 200 palabras. No inventes costos, plazos ni leyes; si no estás seguro, indica que se debe confirmar.\n" +
                    "Diagnóstico del usuario:\n" + ultimoDiagnostico + "\nPregunta: " + pregunta } } } }
                };

                using var req = new HttpRequestMessage(HttpMethod.Post,
                    "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.8-flash:generateContent");
                req.Headers.Add("x-goog-api-key", ClaveGemini);
                req.Content = new StringContent(JsonSerializer.Serialize(cuerpo), Encoding.UTF8, "application/json");

                using var res = await http.SendAsync(req);
                res.EnsureSuccessStatusCode();
                using var json = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
                var partes = json.RootElement.GetProperty("candidates")[0]
                                 .GetProperty("content").GetProperty("parts");
                var texto = string.Concat(partes.EnumerateArray()
                    .Select(p => p.TryGetProperty("text", out var t) ? t.GetString() : ""));
                Chat("Gemini", (texto ?? "").Replace("**", ""));
            }
            catch (Exception ex)
            {
                // Sin internet o con error de la API: la respondera la base de conocimiento local
                Chat("Sistema", "No se pudo consultar Gemini: " + ex.Message);
                Chat("Asesor", RespuestaLocal(pregunta));
            }
            finally { button5.Enabled = true; }
        }

        private void label12_Click(object? sender, EventArgs e) { }
        private void label9_Click(object? sender, EventArgs e) { }
        private void radioButton10_CheckedChanged(object? sender, EventArgs e) { }
        private void radioButton12_CheckedChanged(object? sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object? sender, EventArgs e) { }

        private void button5_Click(object sender, EventArgs e)
        {

        }
    }
}