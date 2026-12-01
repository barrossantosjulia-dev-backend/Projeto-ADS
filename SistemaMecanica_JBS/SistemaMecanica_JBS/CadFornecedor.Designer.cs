namespace SistemaMecanica_JBS
{
    partial class CadFornecedor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTituloFornecedor = new Label();
            lblCodigo = new Label();
            lblRazaoSocial = new Label();
            lblCNPJ = new Label();
            lblTelefone = new Label();
            lblEmail = new Label();
            lblCEP = new Label();
            lblRua = new Label();
            lblNumero = new Label();
            lblComplemento = new Label();
            lblBairro = new Label();
            lblCidade = new Label();
            lblEstado = new Label();
            lblPais = new Label();
            btnCancelar = new Button();
            btnCadastrar = new Button();
            btnLimpar = new Button();
            txtCodigo = new TextBox();
            txtRazaoSocial = new TextBox();
            txtCNPJ = new TextBox();
            txtTelefone = new TextBox();
            txtEmail = new TextBox();
            txtCEP = new TextBox();
            txtRua = new TextBox();
            txtN = new TextBox();
            txtComplemento = new TextBox();
            txtCidade = new TextBox();
            txtPais = new TextBox();
            textBox12 = new TextBox();
            cbEstado = new ComboBox();
            SuspendLayout();
            // 
            // lblTituloFornecedor
            // 
            lblTituloFornecedor.AutoSize = true;
            lblTituloFornecedor.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloFornecedor.Location = new Point(144, 26);
            lblTituloFornecedor.Name = "lblTituloFornecedor";
            lblTituloFornecedor.Size = new Size(333, 45);
            lblTituloFornecedor.TabIndex = 0;
            lblTituloFornecedor.Text = "Cadastro Fornecedor";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(51, 89);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(127, 15);
            lblCodigo.TabIndex = 1;
            lblCodigo.Text = "Código do fornecedor:";
            // 
            // lblRazaoSocial
            // 
            lblRazaoSocial.AutoSize = true;
            lblRazaoSocial.Location = new Point(51, 129);
            lblRazaoSocial.Name = "lblRazaoSocial";
            lblRazaoSocial.Size = new Size(74, 15);
            lblRazaoSocial.TabIndex = 2;
            lblRazaoSocial.Text = "Razão social:";
            lblRazaoSocial.Click += lblRazaoSocial_Click;
            // 
            // lblCNPJ
            // 
            lblCNPJ.AutoSize = true;
            lblCNPJ.Location = new Point(54, 160);
            lblCNPJ.Name = "lblCNPJ";
            lblCNPJ.Size = new Size(37, 15);
            lblCNPJ.TabIndex = 3;
            lblCNPJ.Text = "CNPJ:";
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Location = new Point(51, 190);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(55, 15);
            lblTelefone.TabIndex = 4;
            lblTelefone.Text = "Telefone:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(51, 220);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(44, 15);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "E-mail:";
            // 
            // lblCEP
            // 
            lblCEP.AutoSize = true;
            lblCEP.Location = new Point(57, 252);
            lblCEP.Name = "lblCEP";
            lblCEP.Size = new Size(31, 15);
            lblCEP.TabIndex = 6;
            lblCEP.Text = "CEP:";
            // 
            // lblRua
            // 
            lblRua.AutoSize = true;
            lblRua.Location = new Point(58, 285);
            lblRua.Name = "lblRua";
            lblRua.Size = new Size(30, 15);
            lblRua.TabIndex = 7;
            lblRua.Text = "Rua:";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(58, 319);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(24, 15);
            lblNumero.TabIndex = 8;
            lblNumero.Text = "N°:";
            lblNumero.Click += lblNumero_Click;
            // 
            // lblComplemento
            // 
            lblComplemento.AutoSize = true;
            lblComplemento.Location = new Point(332, 319);
            lblComplemento.Name = "lblComplemento";
            lblComplemento.Size = new Size(87, 15);
            lblComplemento.TabIndex = 9;
            lblComplemento.Text = "Complemento:";
            // 
            // lblBairro
            // 
            lblBairro.AutoSize = true;
            lblBairro.Location = new Point(58, 359);
            lblBairro.Name = "lblBairro";
            lblBairro.Size = new Size(41, 15);
            lblBairro.TabIndex = 10;
            lblBairro.Text = "Bairro:";
            // 
            // lblCidade
            // 
            lblCidade.AutoSize = true;
            lblCidade.Location = new Point(341, 347);
            lblCidade.Name = "lblCidade";
            lblCidade.Size = new Size(47, 15);
            lblCidade.TabIndex = 11;
            lblCidade.Text = "Cidade:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(54, 433);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(45, 15);
            lblEstado.TabIndex = 12;
            lblEstado.Text = "Estado:";
            // 
            // lblPais
            // 
            lblPais.AutoSize = true;
            lblPais.Location = new Point(357, 438);
            lblPais.Name = "lblPais";
            lblPais.Size = new Size(31, 15);
            lblPais.TabIndex = 13;
            lblPais.Text = "País:";
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(105, 496);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(155, 46);
            btnCancelar.TabIndex = 14;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.Gold;
            btnCadastrar.Location = new Point(299, 496);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(155, 46);
            btnCadastrar.TabIndex = 15;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(479, 496);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(155, 46);
            btnLimpar.TabIndex = 16;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(186, 90);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(291, 23);
            txtCodigo.TabIndex = 17;
            // 
            // txtRazaoSocial
            // 
            txtRazaoSocial.Location = new Point(141, 126);
            txtRazaoSocial.Name = "txtRazaoSocial";
            txtRazaoSocial.Size = new Size(336, 23);
            txtRazaoSocial.TabIndex = 18;
            txtRazaoSocial.TextChanged += txtRazaoSocial_TextChanged;
            // 
            // txtCNPJ
            // 
            txtCNPJ.Location = new Point(119, 157);
            txtCNPJ.Name = "txtCNPJ";
            txtCNPJ.Size = new Size(358, 23);
            txtCNPJ.TabIndex = 19;
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(119, 190);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(358, 23);
            txtTelefone.TabIndex = 20;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(105, 220);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(372, 23);
            txtEmail.TabIndex = 21;
            // 
            // txtCEP
            // 
            txtCEP.Location = new Point(105, 249);
            txtCEP.Name = "txtCEP";
            txtCEP.Size = new Size(372, 23);
            txtCEP.TabIndex = 22;
            // 
            // txtRua
            // 
            txtRua.Location = new Point(105, 282);
            txtRua.Name = "txtRua";
            txtRua.Size = new Size(408, 23);
            txtRua.TabIndex = 23;
            // 
            // txtN
            // 
            txtN.Location = new Point(88, 327);
            txtN.Name = "txtN";
            txtN.Size = new Size(162, 23);
            txtN.TabIndex = 24;
            // 
            // txtComplemento
            // 
            txtComplemento.Location = new Point(425, 315);
            txtComplemento.Name = "txtComplemento";
            txtComplemento.Size = new Size(162, 23);
            txtComplemento.TabIndex = 25;
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(425, 344);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(162, 23);
            txtCidade.TabIndex = 26;
            // 
            // txtPais
            // 
            txtPais.Location = new Point(401, 430);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(162, 23);
            txtPais.TabIndex = 27;
            // 
            // textBox12
            // 
            textBox12.Location = new Point(105, 356);
            textBox12.Name = "textBox12";
            textBox12.Size = new Size(162, 23);
            textBox12.TabIndex = 28;
            // 
            // cbEstado
            // 
            cbEstado.FormattingEnabled = true;
            cbEstado.Items.AddRange(new object[] { "Acre ", "Alagoas ", "Amapá", " Amazonas", " Bahia", "Ceará", " Distrito Federal", " Espírito Santo", " Goiás", " Maranhão", " Mato Grosso", " Mato Grosso do Sul", " Minas Gerais", " Pará", " Paraíba", " Paraná", " Pernambuco", " Piauí", " Rio de Janeiro", " Rio Grande do Norte", " Rio Grande do Sul", " Rondônia", " Roraima", " Santa Catarina", " São Paulo", " Sergipe", " Tocantins" });
            cbEstado.Location = new Point(144, 433);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(151, 23);
            cbEstado.TabIndex = 29;
            // 
            // CadFornecedor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 628);
            Controls.Add(cbEstado);
            Controls.Add(textBox12);
            Controls.Add(txtPais);
            Controls.Add(txtCidade);
            Controls.Add(txtComplemento);
            Controls.Add(txtN);
            Controls.Add(txtRua);
            Controls.Add(txtCEP);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefone);
            Controls.Add(txtCNPJ);
            Controls.Add(txtRazaoSocial);
            Controls.Add(txtCodigo);
            Controls.Add(btnLimpar);
            Controls.Add(btnCadastrar);
            Controls.Add(btnCancelar);
            Controls.Add(lblPais);
            Controls.Add(lblEstado);
            Controls.Add(lblCidade);
            Controls.Add(lblBairro);
            Controls.Add(lblComplemento);
            Controls.Add(lblNumero);
            Controls.Add(lblRua);
            Controls.Add(lblCEP);
            Controls.Add(lblEmail);
            Controls.Add(lblTelefone);
            Controls.Add(lblCNPJ);
            Controls.Add(lblRazaoSocial);
            Controls.Add(lblCodigo);
            Controls.Add(lblTituloFornecedor);
            Name = "CadFornecedor";
            Text = "CadFornecedor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloFornecedor;
        private Label lblCodigo;
        private Label lblRazaoSocial;
        private Label lblCNPJ;
        private Label lblTelefone;
        private Label lblEmail;
        private Label lblCEP;
        private Label lblRua;
        private Label lblNumero;
        private Label lblComplemento;
        private Label lblBairro;
        private Label lblCidade;
        private Label lblEstado;
        private Label lblPais;
        private Button btnCancelar;
        private Button btnCadastrar;
        private Button btnLimpar;
        private TextBox txtCodigo;
        private TextBox txtRazaoSocial;
        private TextBox txtCNPJ;
        private TextBox txtTelefone;
        private TextBox txtEmail;
        private TextBox txtCEP;
        private TextBox txtRua;
        private TextBox txtN;
        private TextBox txtComplemento;
        private TextBox txtCidade;
        private TextBox txtPais;
        private TextBox textBox12;
        private ComboBox cbEstado;
    }
}