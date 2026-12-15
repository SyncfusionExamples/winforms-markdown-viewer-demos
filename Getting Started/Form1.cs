using Syncfusion.WinForms.MarkdownViewer;

namespace GettingStartedDemo
{
    public partial class Form1 : Form
    {
        SfMarkdownViewer markdownViewer;
        public Form1()
        {
            InitializeComponent();
            Text = "SfMarkdownViewer Feature Showcase";
            markdownViewer = new SfMarkdownViewer();
            markdownViewer.Dock = DockStyle.Fill;

            markdownViewer.Style.BackColor = Color.FromArgb(255, 255, 255);

            /// Paragraph style
            markdownViewer.Style.ParagraphStyle.Font = new System.Drawing.Font(new FontFamily("Segoe UI"), 11f, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.ParagraphStyle.ForeColor = Color.FromArgb(51, 65, 85);

            /// Mermaid style
            markdownViewer.Style.MermaidStyle.Font = new System.Drawing.Font(new FontFamily("Trebuchet MS"), 11f, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.MermaidStyle.BorderColor = Color.FromArgb(147, 197, 253);
            markdownViewer.Style.MermaidStyle.ForeColor = Color.FromArgb(30, 64, 175);
            markdownViewer.Style.MermaidStyle.BackColor = Color.FromArgb(239, 246, 255);

            /// Link style
            markdownViewer.Style.LinkStyle.Font = new System.Drawing.Font(new FontFamily("Segoe UI"), 11f, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.LinkStyle.ForeColor = Color.FromArgb(29, 78, 216);

            /// Inline code style
            markdownViewer.Style.InlineQuoteStyle.Font = new System.Drawing.Font(new FontFamily("Segoe UI"), 11f, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.InlineQuoteStyle.ForeColor = Color.FromArgb(157, 23, 77);
            markdownViewer.Style.InlineQuoteStyle.BackColor = Color.FromArgb(253, 242, 248);

            // Code block style
            markdownViewer.Style.CodeBlockStyle.Font = new System.Drawing.Font(new FontFamily("Consolas"), 10f, System.Drawing.FontStyle.Italic);
            markdownViewer.Style.CodeBlockStyle.ForeColor = Color.FromArgb(51, 65, 85); ;
            markdownViewer.Style.CodeBlockStyle.BackColor = Color.FromArgb(241, 245, 249);

            // Blockquote style
            markdownViewer.Style.BlockQuoteStyle.Font = new System.Drawing.Font(new FontFamily("Segoe UI"), 11f, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.BlockQuoteStyle.BorderColor = Color.FromArgb(56, 189, 248); ;
            markdownViewer.Style.BlockQuoteStyle.ForeColor = Color.FromArgb(75, 85, 99);

            // List style
            markdownViewer.Style.ListStyle.Font = new System.Drawing.Font(new FontFamily("Segoe UI"), 11f, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.ListStyle.ForeColor = Color.FromArgb(15, 118, 110);

            // Table style
            markdownViewer.Style.TableStyle.Font = new System.Drawing.Font(new FontFamily("Segoe UI"), 10f, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.TableStyle.BorderColor = Color.FromArgb(203, 213, 225);
            markdownViewer.Style.TableStyle.ForeColor = Color.FromArgb(51, 65, 85);
            markdownViewer.Style.TableStyle.BackColor = Color.FromArgb(248, 250, 252);
            markdownViewer.Style.TableStyle.HeaderStyle.ForeColor = Color.FromArgb(30, 64, 175);

            // H1 style
            markdownViewer.Style.H1Style.Font = new System.Drawing.Font(new FontFamily("Segoe UI"), 24f, System.Drawing.FontStyle.Bold);
            markdownViewer.Style.H1Style.ForeColor = Color.FromArgb(30, 64, 175);

            // H2 style
            markdownViewer.Style.H2Style.Font = new System.Drawing.Font(new FontFamily("Segoe UI"), 22f, System.Drawing.FontStyle.Bold);
            markdownViewer.Style.H2Style.ForeColor = Color.FromArgb(37, 99, 235);

            // H3 style
            markdownViewer.Style.H3Style.Font = new System.Drawing.Font(new FontFamily("Segoe UI"), 20f, System.Drawing.FontStyle.Bold);
            markdownViewer.Style.H3Style.ForeColor = Color.FromArgb(14, 116, 144);

            // H4 style
            markdownViewer.Style.H4Style.Font = new System.Drawing.Font(new FontFamily("Segoe UI"), 18f, System.Drawing.FontStyle.Bold);
            markdownViewer.Style.H4Style.ForeColor = Color.FromArgb(67, 56, 202);

            // H5 style
            markdownViewer.Style.H5Style.Font = new System.Drawing.Font(new FontFamily("Segoe UI"), 16f, System.Drawing.FontStyle.Bold);
            markdownViewer.Style.H5Style.ForeColor = Color.FromArgb(126, 34, 206);

            // H6 style
            markdownViewer.Style.H6Style.Font = new System.Drawing.Font(new FontFamily("Segoe UI"), 14f, System.Drawing.FontStyle.Bold);
            markdownViewer.Style.H6Style.ForeColor = Color.FromArgb(71, 85, 105);

            markdownViewer.Source = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MarkdownViewer-Feature-Showcase.md");
            this.Controls.Add(markdownViewer);
        }
    }
}
