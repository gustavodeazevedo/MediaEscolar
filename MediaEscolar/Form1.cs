namespace MediaEscolar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!TryObterNotas(out var n1, out var n2, out var n3))
            {
                MessageBox.Show("Informe notas válidas.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var media = CalcularMedia(n1, n2, n3);
            txtMedia.Text = media.ToString("0.00");
            txtSituacao.Text = VerificarSituacao(media);
            lblMaiorNotaValue.Text = MaiorNota(n1, n2, n3).ToString("0.00");
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private bool TryObterNotas(out double n1, out double n2, out double n3)
        {
            var validoN1 = double.TryParse(txtN1.Text, out n1);
            var validoN2 = double.TryParse(txtN2.Text, out n2);
            var validoN3 = double.TryParse(txtN3.Text, out n3);
            return validoN1 && validoN2 && validoN3;
        }

        private double CalcularMedia(double n1, double n2, double n3)
        {
            return (n1 + n2 + n3) / 3.0;
        }

        private string VerificarSituacao(double media)
        {
            if (media >= 7.0)
            {
                return "Aprovado";
            }

            if (media >= 5.0)
            {
                return "Recuperação";
            }

            return "Reprovado";
        }

        private double MaiorNota(double n1, double n2, double n3)
        {
            return Math.Max(n1, Math.Max(n2, n3));
        }

        private void LimparCampos()
        {
            txtN1.Clear();
            txtN2.Clear();
            txtN3.Clear();
            txtMedia.Clear();
            txtSituacao.Clear();
            lblMaiorNotaValue.Text = string.Empty;
            txtN1.Focus();
        }
    }
}
