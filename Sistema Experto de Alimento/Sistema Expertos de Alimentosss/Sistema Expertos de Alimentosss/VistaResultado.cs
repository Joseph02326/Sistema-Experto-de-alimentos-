namespace Sistema_Expertos_de_Alimentosss
{
    // Solo cambia cómo se ve la respuesta: mismo lugar, mismo tamaño y mismos botones.
    public partial class Form1
    {
        private readonly RichTextBox vistaResultado = new()
        {
            ReadOnly = true,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            vistaResultado.Bounds = textBox2.Bounds;
            textBox2.Parent!.Controls.Add(vistaResultado);
            textBox2.Visible = false;
            textBox2.TextChanged += (s, args) => PintarResultado();
        }

        private void PintarResultado()
        {
            vistaResultado.Clear();
            foreach (var linea in textBox2.Lines)
            {
                var texto = linea;
                var color = Color.Black;
                var estilo = FontStyle.Regular;

                if (linea.StartsWith("NEGOCIO"))
                {
                    color = Color.FromArgb(30, 58, 138);
                    estilo = FontStyle.Bold;
                }
                else if (linea.StartsWith("=="))
                {
                    texto = "■ " + linea.Trim('=', ' ');
                    color = linea.Contains("SANITARIOS") ? Color.FromArgb(22, 128, 61)
                          : linea.Contains("APERTURA") ? Color.FromArgb(29, 78, 216)
                          : Color.FromArgb(109, 40, 217);
                    estilo = FontStyle.Bold;
                }
                else if (linea.Length > 0 && char.IsDigit(linea[0]))
                {
                    texto = "     ✔ " + linea.Substring(linea.IndexOf(' ') + 1);
                }
                else if (linea.StartsWith("Orientación"))
                {
                    color = Color.Gray;
                    estilo = FontStyle.Italic;
                }

                vistaResultado.SelectionColor = color;
                vistaResultado.SelectionFont = new Font(textBox2.Font, estilo);
                vistaResultado.AppendText(texto + "\n");
            }
            vistaResultado.SelectionStart = 0;
            vistaResultado.ScrollToCaret();
        }
    }
}
