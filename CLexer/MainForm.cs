using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLexer
{
    public class MainForm : Form
    {
        TextBox txtCode;
        Button btnTokenize;
        ListView lvTokens;

        public MainForm()
        {
            Text = "Mini C Lexer";
            Width = 1000;
            Height = 650;

            var top = new Panel { Dock = DockStyle.Top, Height = 40 };
            btnTokenize = new Button { Name = "btnTokenize", Text = "Tokenize", Dock = DockStyle.Right, Width = 120 };
            top.Controls.Add(btnTokenize);

            txtCode = new TextBox
            {
                Name = "txtCode",
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                Dock = DockStyle.Left,
                Width = 520,
                Font = new Font("Consolas", 10),
                AcceptsTab = true,
                WordWrap = false
            };

            lvTokens = new ListView
            {
                Name = "lvTokens",
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            lvTokens.Columns.Add("Kind", 120);
            lvTokens.Columns.Add("Lexeme", 420);
            lvTokens.Columns.Add("Line", 60);
            lvTokens.Columns.Add("Column", 70);

            Controls.Add(lvTokens);
            Controls.Add(txtCode);
            Controls.Add(top);

            btnTokenize.Click += BtnTokenize_Click;
        }

        void BtnTokenize_Click(object? sender, EventArgs e)
        {
            lvTokens.Items.Clear();
            var keywordsPath = Path.Combine(AppContext.BaseDirectory, "keywords.csv");
            var keywords = KeywordsLoader.Load(keywordsPath);

            var preprocessed = Preprocessor.Run(txtCode.Text);
            var lexer = new Lexer(preprocessed, keywords);
            var tokens = lexer.Tokenize();

            lvTokens.BeginUpdate();
            foreach (var t in tokens)
            {
                var item = new ListViewItem(t.Kind.ToString());
                item.SubItems.Add(t.Lexeme);
                item.SubItems.Add(t.Line.ToString());
                item.SubItems.Add(t.Column.ToString());
                lvTokens.Items.Add(item);
            }
            lvTokens.EndUpdate();
        }
    }
}
