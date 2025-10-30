namespace BancoDeDadosLocal
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonCriarTabela = new Button();
            buttonDeletarTabela = new Button();
            buttonInserirItem = new Button();
            buttonApagarItem = new Button();
            buttonAtualizarItem = new Button();
            buttonPegarItens = new Button();
            buttonVariaveis = new Button();
            SuspendLayout();
            // 
            // buttonCriarTabela
            // 
            buttonCriarTabela.Location = new Point(288, 74);
            buttonCriarTabela.Name = "buttonCriarTabela";
            buttonCriarTabela.Size = new Size(116, 29);
            buttonCriarTabela.TabIndex = 0;
            buttonCriarTabela.Text = "CriarTabela";
            buttonCriarTabela.UseVisualStyleBackColor = true;
            buttonCriarTabela.Click += buttonCriarTabela_Click;
            // 
            // buttonDeletarTabela
            // 
            buttonDeletarTabela.Location = new Point(288, 109);
            buttonDeletarTabela.Name = "buttonDeletarTabela";
            buttonDeletarTabela.Size = new Size(116, 29);
            buttonDeletarTabela.TabIndex = 1;
            buttonDeletarTabela.Text = "DeletarTabela";
            buttonDeletarTabela.UseVisualStyleBackColor = true;
            buttonDeletarTabela.Click += buttonDeletarTabela_Click;
            // 
            // buttonInserirItem
            // 
            buttonInserirItem.Location = new Point(288, 144);
            buttonInserirItem.Name = "buttonInserirItem";
            buttonInserirItem.Size = new Size(116, 29);
            buttonInserirItem.TabIndex = 2;
            buttonInserirItem.Text = "InserirItem";
            buttonInserirItem.UseVisualStyleBackColor = true;
            buttonInserirItem.Click += buttonInserirItem_Click;
            // 
            // buttonApagarItem
            // 
            buttonApagarItem.Location = new Point(288, 179);
            buttonApagarItem.Name = "buttonApagarItem";
            buttonApagarItem.Size = new Size(116, 29);
            buttonApagarItem.TabIndex = 3;
            buttonApagarItem.Text = "ApagarItem";
            buttonApagarItem.UseVisualStyleBackColor = true;
            buttonApagarItem.Click += buttonApagarItem_Click;
            // 
            // buttonAtualizarItem
            // 
            buttonAtualizarItem.Location = new Point(288, 214);
            buttonAtualizarItem.Name = "buttonAtualizarItem";
            buttonAtualizarItem.Size = new Size(116, 29);
            buttonAtualizarItem.TabIndex = 4;
            buttonAtualizarItem.Text = "AtualizarItem";
            buttonAtualizarItem.UseVisualStyleBackColor = true;
            buttonAtualizarItem.Click += buttonAtualizarItem_Click;
            // 
            // buttonPegarItens
            // 
            buttonPegarItens.Location = new Point(288, 249);
            buttonPegarItens.Name = "buttonPegarItens";
            buttonPegarItens.Size = new Size(116, 29);
            buttonPegarItens.TabIndex = 5;
            buttonPegarItens.Text = "PegarItens";
            buttonPegarItens.UseVisualStyleBackColor = true;
            buttonPegarItens.Click += buttonPegarItens_Click;
            // 
            // buttonVariaveis
            // 
            buttonVariaveis.Location = new Point(288, 284);
            buttonVariaveis.Name = "buttonVariaveis";
            buttonVariaveis.Size = new Size(116, 29);
            buttonVariaveis.TabIndex = 6;
            buttonVariaveis.Text = "Variaveis";
            buttonVariaveis.UseVisualStyleBackColor = true;
            buttonVariaveis.Click += buttonVariaveis_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonVariaveis);
            Controls.Add(buttonPegarItens);
            Controls.Add(buttonAtualizarItem);
            Controls.Add(buttonApagarItem);
            Controls.Add(buttonInserirItem);
            Controls.Add(buttonDeletarTabela);
            Controls.Add(buttonCriarTabela);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonCriarTabela;
        private Button buttonDeletarTabela;
        private Button buttonInserirItem;
        private Button buttonApagarItem;
        private Button buttonAtualizarItem;
        private Button buttonPegarItens;
        private Button buttonVariaveis;
    }
}
