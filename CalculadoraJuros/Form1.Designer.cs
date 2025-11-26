namespace CalculadoraJuros
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblLabel1 = new Label();
            txtValor = new TextBox();
            dtpVencimento = new DateTimePicker();
            btnCalcular = new Button();
            grpResultado = new GroupBox();
            txtResultOriginal = new TextBox();
            lblStatus = new Label();
            labelTituloValor = new Label();
            txtResultTotal = new TextBox();
            txtResultJuros = new TextBox();
            txtResultDias = new TextBox();
            labelTituloTotal = new Label();
            labelTituloJuros = new Label();
            labelTituloDias = new Label();
            grpResultado.SuspendLayout();
            SuspendLayout();
            // 
            // lblLabel1
            // 
            lblLabel1.AutoSize = true;
            lblLabel1.Location = new Point(32, 40);
            lblLabel1.Name = "lblLabel1";
            lblLabel1.Size = new Size(46, 20);
            lblLabel1.TabIndex = 0;
            lblLabel1.Text = "Valor:";
            // 
            // txtValor
            // 
            txtValor.Location = new Point(84, 33);
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(173, 27);
            txtValor.TabIndex = 1;
            txtValor.KeyDown += txtValor_KeyDown;
            // 
            // dtpVencimento
            // 
            dtpVencimento.Location = new Point(499, 36);
            dtpVencimento.Name = "dtpVencimento";
            dtpVencimento.Size = new Size(277, 27);
            dtpVencimento.TabIndex = 2;
            // 
            // btnCalcular
            // 
            btnCalcular.Image = Properties.Resources.calculate_math_currency_business_finance_calculator_accounting_icon_232639;
            btnCalcular.ImageAlign = ContentAlignment.MiddleLeft;
            btnCalcular.Location = new Point(677, 279);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(100, 40);
            btnCalcular.TabIndex = 3;
            btnCalcular.Text = "Calcular";
            btnCalcular.TextAlign = ContentAlignment.MiddleRight;
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // grpResultado
            // 
            grpResultado.Controls.Add(txtResultOriginal);
            grpResultado.Controls.Add(lblStatus);
            grpResultado.Controls.Add(labelTituloValor);
            grpResultado.Controls.Add(txtResultTotal);
            grpResultado.Controls.Add(txtResultJuros);
            grpResultado.Controls.Add(txtResultDias);
            grpResultado.Controls.Add(labelTituloTotal);
            grpResultado.Controls.Add(labelTituloJuros);
            grpResultado.Controls.Add(labelTituloDias);
            grpResultado.Location = new Point(12, 103);
            grpResultado.Name = "grpResultado";
            grpResultado.Size = new Size(765, 130);
            grpResultado.TabIndex = 4;
            grpResultado.TabStop = false;
            grpResultado.Text = "Resultado da Simulação";
            // 
            // txtResultOriginal
            // 
            txtResultOriginal.Location = new Point(194, 60);
            txtResultOriginal.Name = "txtResultOriginal";
            txtResultOriginal.Size = new Size(152, 27);
            txtResultOriginal.TabIndex = 8;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.Location = new Point(20, 101);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(160, 20);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Aguardando cálculo...";
            // 
            // labelTituloValor
            // 
            labelTituloValor.AutoSize = true;
            labelTituloValor.Location = new Point(194, 37);
            labelTituloValor.Name = "labelTituloValor";
            labelTituloValor.Size = new Size(100, 20);
            labelTituloValor.TabIndex = 6;
            labelTituloValor.Text = "Valor Original";
            // 
            // txtResultTotal
            // 
            txtResultTotal.Location = new Point(630, 60);
            txtResultTotal.Name = "txtResultTotal";
            txtResultTotal.ReadOnly = true;
            txtResultTotal.Size = new Size(120, 27);
            txtResultTotal.TabIndex = 5;
            txtResultTotal.TextAlign = HorizontalAlignment.Center;
            // 
            // txtResultJuros
            // 
            txtResultJuros.Location = new Point(380, 60);
            txtResultJuros.Name = "txtResultJuros";
            txtResultJuros.ReadOnly = true;
            txtResultJuros.Size = new Size(134, 27);
            txtResultJuros.TabIndex = 4;
            txtResultJuros.TextAlign = HorizontalAlignment.Center;
            // 
            // txtResultDias
            // 
            txtResultDias.Location = new Point(52, 60);
            txtResultDias.Name = "txtResultDias";
            txtResultDias.ReadOnly = true;
            txtResultDias.Size = new Size(106, 27);
            txtResultDias.TabIndex = 3;
            txtResultDias.TextAlign = HorizontalAlignment.Center;
            // 
            // labelTituloTotal
            // 
            labelTituloTotal.AutoSize = true;
            labelTituloTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelTituloTotal.Location = new Point(630, 37);
            labelTituloTotal.Name = "labelTituloTotal";
            labelTituloTotal.Size = new Size(84, 20);
            labelTituloTotal.TabIndex = 2;
            labelTituloTotal.Text = "Valor Total";
            // 
            // labelTituloJuros
            // 
            labelTituloJuros.AutoSize = true;
            labelTituloJuros.Location = new Point(380, 37);
            labelTituloJuros.Name = "labelTituloJuros";
            labelTituloJuros.Size = new Size(118, 20);
            labelTituloJuros.TabIndex = 1;
            labelTituloJuros.Text = "Juros Calculados";
            // 
            // labelTituloDias
            // 
            labelTituloDias.AutoSize = true;
            labelTituloDias.Location = new Point(49, 37);
            labelTituloDias.Name = "labelTituloDias";
            labelTituloDias.Size = new Size(106, 20);
            labelTituloDias.TabIndex = 0;
            labelTituloDias.Text = "Dias de Atraso";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(797, 331);
            Controls.Add(grpResultado);
            Controls.Add(btnCalcular);
            Controls.Add(dtpVencimento);
            Controls.Add(txtValor);
            Controls.Add(lblLabel1);
            Name = "Form1";
            Text = "Calculadora de Multa Diária";
            grpResultado.ResumeLayout(false);
            grpResultado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblLabel1;
        private System.Windows.Forms.TextBox txtValor; // Agora é TextBox!
        private System.Windows.Forms.DateTimePicker dtpVencimento;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.GroupBox grpResultado;

        // Componentes de Resultado (Textboxes)
        private System.Windows.Forms.TextBox txtResultTotal;
        private System.Windows.Forms.TextBox txtResultJuros;
        private System.Windows.Forms.TextBox txtResultDias;
        private System.Windows.Forms.Label lblStatus;

        // Labels apenas de titulo
        private System.Windows.Forms.Label labelTituloTotal;
        private System.Windows.Forms.Label labelTituloJuros;
        private System.Windows.Forms.Label labelTituloDias;
        private System.Windows.Forms.Label labelTituloValor;
        private TextBox txtResultOriginal;
    }
}