namespace EditorDeTexto
{
    partial class TextEditor
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Salvar = new System.Windows.Forms.Button();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.buttonNovo = new System.Windows.Forms.Button();
            this.abrirArquivo = new System.Windows.Forms.Button();
            this.saveAs = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Salvar
            // 
            this.Salvar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Salvar.Location = new System.Drawing.Point(165, 1);
            this.Salvar.Name = "Salvar";
            this.Salvar.Size = new System.Drawing.Size(79, 24);
            this.Salvar.TabIndex = 0;
            this.Salvar.Text = "Salvar";
            this.Salvar.UseVisualStyleBackColor = false;
            this.Salvar.Click += new System.EventHandler(this.button1_Click);
            // 
            // richTextBox1
            // 
            this.richTextBox1.AcceptsTab = true;
            this.richTextBox1.Location = new System.Drawing.Point(3, 36);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(800, 404);
            this.richTextBox1.TabIndex = 3;
            this.richTextBox1.Text = "";
            this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // buttonNovo
            // 
            this.buttonNovo.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.buttonNovo.Location = new System.Drawing.Point(3, 1);
            this.buttonNovo.Name = "buttonNovo";
            this.buttonNovo.Size = new System.Drawing.Size(75, 23);
            this.buttonNovo.TabIndex = 4;
            this.buttonNovo.Text = "Novo";
            this.buttonNovo.UseVisualStyleBackColor = false;
            this.buttonNovo.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // abrirArquivo
            // 
            this.abrirArquivo.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.abrirArquivo.Location = new System.Drawing.Point(84, 1);
            this.abrirArquivo.Name = "abrirArquivo";
            this.abrirArquivo.Size = new System.Drawing.Size(75, 23);
            this.abrirArquivo.TabIndex = 5;
            this.abrirArquivo.Text = "Abrir";
            this.abrirArquivo.UseVisualStyleBackColor = false;
            this.abrirArquivo.Click += new System.EventHandler(this.abrirArquivo_Click);
            // 
            // saveAs
            // 
            this.saveAs.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.saveAs.Location = new System.Drawing.Point(250, 1);
            this.saveAs.Name = "saveAs";
            this.saveAs.Size = new System.Drawing.Size(75, 23);
            this.saveAs.TabIndex = 6;
            this.saveAs.Text = "Salvar como";
            this.saveAs.UseVisualStyleBackColor = false;
            this.saveAs.Click += new System.EventHandler(this.saveAs_Click);
            // 
            // TextEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 452);
            this.Controls.Add(this.saveAs);
            this.Controls.Add(this.abrirArquivo);
            this.Controls.Add(this.buttonNovo);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.Salvar);
            this.Name = "TextEditor";
            this.Text = "Editor de Texto";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TextEditor_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Salvar;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button buttonNovo;
        private System.Windows.Forms.Button abrirArquivo;
        private System.Windows.Forms.Button saveAs;
    }
}

