using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculadoraJuros
{
    public partial class Form1 : Form
    {
        private readonly CalculadoraMulta _calculadora;

        public Form1()
        {
            InitializeComponent();
            _calculadora = new CalculadoraMulta();
            ConfigurarTela();
        }

        private void ConfigurarTela()
        {
            this.Text = "Calculadora de Multa Diária";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validação
                if (!decimal.TryParse(txtValor.Text, out decimal valorOriginal))
                {
                    MessageBox.Show("Valor inválido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime vencimento = dtpVencimento.Value;

                // 2. Cálculo
                var resultado = _calculadora.Processar(valorOriginal, vencimento);

                // 3. Exibir (Adaptado para os TextBoxes do seu layout)
                ExibirResultado(resultado);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void ExibirResultado(DetalheCalculo dados)
        {
            // Preenche os TextBoxes de resultado
            txtResultDias.Text = dados.DiasAtraso.ToString();
            txtResultOriginal.Text = dados.ValorOriginal.ToString("C2");
            txtResultJuros.Text = dados.ValorJuros.ToString("C2");
            txtResultTotal.Text = dados.ValorTotal.ToString("C2");

            // Muda a cor do Texto de Status e do Total
            if (dados.DiasAtraso > 0)
            {
                // Cálculo da porcentagem para exibição (Evita divisão por zero)
                decimal percentual = dados.ValorOriginal > 0 ? dados.ValorJuros / dados.ValorOriginal : 0;

                // Exibe a porcentagem formatada (P = Percentage) no Status
                lblStatus.Text = $"⚠️ Atraso! (+{percentual:P} de juros)";
                lblStatus.ForeColor = Color.Red;
                txtResultTotal.ForeColor = Color.Red;
            }
            else
            {
                lblStatus.Text = "✅ Pagamento em Dia (Sem Juros)";
                lblStatus.ForeColor = Color.Green;
                txtResultTotal.ForeColor = Color.Green;
            }
        }

        private void txtValor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnCalcular.PerformClick();
            }
        }
    }
}