using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EditorDeTexto
{
    public partial class TextEditor : Form
    {
        string currentFilePath = "";
        bool modifiedArchive = false;
        public TextEditor()
        {
            InitializeComponent();
        }
        private void SaveArchive() // Salvar Arquivo
        {
            if (currentFilePath == "")
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Arquivo de texto (*.txt)|*.txt|Todos os arquivos (*.*)|*.*";
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveDialog.FileName;

                }
                else
                {
                    return;
                } 
            }

            File.WriteAllText(currentFilePath, richTextBox1.Text);
            modifiedArchive = false;
            this.Text = Path.GetFileName(currentFilePath) + " - Editor";
        }

        private void Form1_Load(object sender, EventArgs e)// Janela do App
        {

        }

        private void button1_Click(object sender, EventArgs e) // Salvar
        {
            if (currentFilePath == "")
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Arquivo de texto (*.txt)|*.txt|Todos os arquivos (*.*)|*.*";
                saveDialog.Title = "Salvar arquivo";
                saveDialog.FileName = "NovoArquivo.txt";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveDialog.FileName;
                    File.WriteAllText(currentFilePath, richTextBox1.Text);
                    this.Text = Path.GetFileName(currentFilePath) + " - Editor";
                    
                }
            }
            

            
        } 

        private void button1_Click_1(object sender, EventArgs e) // Novo
        {
            DialogResult resultado = MessageBox.Show("Deseja salvar o arquivo atual?",
                "Novo Arquivo",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                SaveArchive();
            }
            else if (resultado == DialogResult.No)
            {
                return;
            }
            richTextBox1.Clear();
            currentFilePath = "";
            this.Text = "Novo arquivo - Editor";
        }

        private void abrirArquivo_Click(object sender, EventArgs e) // Abrir novo arquivo
        {
            if (!AskToSaveModified())
                return;
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Arquivo de texto (*.txt)|*.txt|Todos os arquivos (*.*)|*.*";
            openDialog.Title = "Abrir arquivo";
            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openDialog.FileName;
                string content = File.ReadAllText(currentFilePath);
                richTextBox1.Text = content;
                this.Text = Path.GetFileName(currentFilePath) + " - Editor";
            }
        }

        private void saveAs_Click(object sender, EventArgs e) // Salvar como
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Arquivo de texto (*.txt)|*.txt|Todos os arquivos (*.*)|*.*";
            saveDialog.FileName = "Salvar arquivo como";
            if ( currentFilePath != "")
            {
                saveDialog.FileName = Path.GetFileName(currentFilePath);
            }
            else
            {
                saveDialog.FileName = "NovoArquivo.txt";
            }
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = saveDialog.FileName;
                File.WriteAllText(currentFilePath, richTextBox1.Text);
                this.Text = Path.GetFileName(currentFilePath) + " - Editor";
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)// Verificar se houve alguma alteração no texto
        {
            modifiedArchive = true;
        } 

        private bool AskToSaveModified() // Verificação de alteração no arquivo
        {
            if (!modifiedArchive)
                return true;
            DialogResult resultado = MessageBox.Show(
                "Deseja salvar o arquivo atual?",
                "Editor",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                SaveArchive();
                return true;
            }
            else if (resultado == DialogResult.No)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void TextEditor_FormClosing(object sender, FormClosingEventArgs e) // Fechamento do aplicativo
        {
            if (!modifiedArchive)
                return;
            DialogResult resultado = MessageBox.Show(
                "Deseja salvar o arquivo antes de sair?",
                "Editor",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                SaveArchive();
            }
            else if (resultado == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
            
        }
    }
}