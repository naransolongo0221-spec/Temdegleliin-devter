using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Temdegleliin_devter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            WireUpMenuItems();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            var tab = GetTabControl();
            if (tab != null)
            {
                tab.SelectedIndexChanged += (s, ev) => UpdateStatus();
                foreach (TabPage page in tab.TabPages)
                {
                    AttachEditorToTabPage(page);
                }
            }

            UpdateStatus();
        }

        // Дээд цэсний нэрнээс үл хамааран олоод click event-үүдийг автоматаар холбох
        private void WireUpMenuItems()
        {
            foreach (MenuStrip menu in this.Controls.OfType<MenuStrip>())
            {
                foreach (ToolStripMenuItem topItem in menu.Items.OfType<ToolStripMenuItem>())
                {
                    HookMenuRecursive(topItem);
                }
            }
        }

        private void HookMenuRecursive(ToolStripMenuItem item)
        {
            string text = (item.Text ?? "").Replace("&", "").Trim().ToLowerInvariant();

            if (text is "нээх" or "open")
                item.Click += (s, e) => OpenFile();
            else if (text is "хадгалах" or "save")
                item.Click += (s, e) => SaveFile(false);
            else if (text is "өөрөөр хадгалах" or "save as")
                item.Click += (s, e) => SaveFile(true);
            else if (text is "undo" or "буцаах")
                item.Click += (s, e) => GetCurrentRichTextBox()?.Undo();
            else if (text is "redo" or "дахин хийх")
                item.Click += (s, e) => GetCurrentRichTextBox()?.Redo();
            else if (text is "cut" or "хайчлах")
                item.Click += (s, e) => GetCurrentRichTextBox()?.Cut();
            else if (text is "copy" or "хуулах")
                item.Click += (s, e) => GetCurrentRichTextBox()?.Copy();
            else if (text is "paste" or "буулгах" or "наах")
                item.Click += (s, e) => GetCurrentRichTextBox()?.Paste();
            else if (text is "select all" or "бүгдийг сонгох")
                item.Click += (s, e) => GetCurrentRichTextBox()?.SelectAll();
            else if (text is "about" or "тухай" or "миний мэдээлэл")
                item.Click += (s, e) => ShowAboutDialog();

            foreach (ToolStripMenuItem subItem in item.DropDownItems.OfType<ToolStripMenuItem>())
            {
                HookMenuRecursive(subItem);
            }
        }

        private void ShowAboutDialog()
        {
            using AboutForm about = new AboutForm();
            about.ShowDialog(this);
        }

        private void toolStripStatusLabel1_Click(object? sender, EventArgs e)
        {
        }

        private void тусламжToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            ShowAboutDialog();
        }

        private void шинэToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            AddNewTab();
        }

        private void гарахToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private TabControl? GetTabControl()
        {
            return this.Controls.OfType<TabControl>().FirstOrDefault();
        }

        private RichTextBox? GetCurrentRichTextBox()
        {
            var tab = GetTabControl();
            if (tab?.SelectedTab == null) return null;
            return FindRichTextBox(tab.SelectedTab);
        }

        private RichTextBox? FindRichTextBox(Control container)
        {
            foreach (Control c in container.Controls)
            {
                if (c is RichTextBox rtb) return rtb;
                RichTextBox? nested = FindRichTextBox(c);
                if (nested != null) return nested;
            }
            return null;
        }

        // TabPage доторх RichTextBox + зүүн талын мөр дугаарлалтыг холбох
        private void AttachEditorToTabPage(TabPage page)
        {
            RichTextBox? existingRtb = FindRichTextBox(page);

            if (existingRtb == null)
            {
                existingRtb = new RichTextBox
                {
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 11),
                    BorderStyle = BorderStyle.None
                };
                page.Controls.Add(existingRtb);
            }

            if (!page.Controls.OfType<Panel>().Any(p => p.Tag?.ToString() == "LineNumberPanel"))
            {
                Panel linePanel = new Panel
                {
                    Dock = DockStyle.Left,
                    Width = 46,
                    BackColor = Color.FromArgb(236, 245, 236),
                    Tag = "LineNumberPanel"
                };

                RichTextBox targetRtb = existingRtb;
                linePanel.Paint += (s, e) => DrawLineNumbers(e.Graphics, linePanel, targetRtb);

                targetRtb.TextChanged += (s, e) => { linePanel.Invalidate(); UpdateStatus(); };
                targetRtb.SelectionChanged += (s, e) => { linePanel.Invalidate(); UpdateStatus(); };
                targetRtb.VScroll += (s, e) => linePanel.Invalidate();
                targetRtb.Resize += (s, e) => linePanel.Invalidate();

                page.Controls.Add(linePanel);
                existingRtb.BringToFront();
            }
            else
            {
                existingRtb.TextChanged += (s, e) => UpdateStatus();
                existingRtb.SelectionChanged += (s, e) => UpdateStatus();
            }
        }

        private void DrawLineNumbers(Graphics g, Panel panel, RichTextBox rtb)
        {
            g.Clear(panel.BackColor);

            if (rtb.ClientSize.Height <= 0) return;

            int firstCharIndex = rtb.GetCharIndexFromPosition(new Point(0, 0));
            int firstLine = Math.Max(0, rtb.GetLineFromCharIndex(firstCharIndex));

            int lastCharIndex = rtb.GetCharIndexFromPosition(new Point(0, rtb.ClientSize.Height));
            int lastLine = Math.Max(firstLine, rtb.GetLineFromCharIndex(lastCharIndex));
            int totalLines = Math.Max(rtb.Lines.Length, 1);

            using Font font = new Font(rtb.Font.FontFamily, rtb.Font.Size, FontStyle.Regular);
            using Brush textBrush = new SolidBrush(Color.FromArgb(80, 90, 80));

            int maxLineToDraw = Math.Min(lastLine + 1, totalLines);
            for (int i = firstLine; i < maxLineToDraw; i++)
            {
                int charIdx = rtb.GetFirstCharIndexFromLine(i);
                if (charIdx < 0) continue;

                Point pos = rtb.GetPositionFromCharIndex(charIdx);
                int y = pos.Y;

                if (y >= -rtb.Font.Height && y <= panel.Height)
                {
                    g.DrawString((i + 1).ToString(), font, textBrush, new PointF(6, y));
                }
            }
        }

        // Шинэ таб нэмэх функц
        private void AddNewTab(string title = "Тэмдэглэл*")
        {
            var tab = GetTabControl();
            if (tab == null) return;

            TabPage page = new TabPage(title);
            RichTextBox rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.None
            };

            page.Controls.Add(rtb);
            AttachEditorToTabPage(page);

            tab.TabPages.Add(page);
            tab.SelectedTab = page;
            rtb.Focus();
            UpdateStatus();
        }

        private void OpenFile()
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                RichTextBox? rtb = GetCurrentRichTextBox();
                var tab = GetTabControl();

                if (rtb == null)
                {
                    AddNewTab(Path.GetFileName(ofd.FileName));
                    rtb = GetCurrentRichTextBox();
                }

                if (rtb != null)
                {
                    rtb.Text = File.ReadAllText(ofd.FileName);
                    if (tab?.SelectedTab != null)
                    {
                        tab.SelectedTab.Text = Path.GetFileName(ofd.FileName);
                        tab.SelectedTab.Tag = ofd.FileName;
                    }
                    UpdateStatus();
                }
            }
        }

        private void SaveFile(bool saveAs)
        {
            RichTextBox? rtb = GetCurrentRichTextBox();
            var tab = GetTabControl();
            if (rtb == null || tab?.SelectedTab == null) return;

            string? path = saveAs ? null : tab.SelectedTab.Tag as string;

            if (string.IsNullOrEmpty(path))
            {
                using SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                    FileName = tab.SelectedTab.Text.TrimEnd('*') + ".txt"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    path = sfd.FileName;
                    tab.SelectedTab.Tag = path;
                    tab.SelectedTab.Text = Path.GetFileName(path);
                }
            }

            if (!string.IsNullOrEmpty(path))
            {
                File.WriteAllText(path, rtb.Text);
                MessageBox.Show("Хадгалагдлаа!", "Мэдээлэл", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Доод талын Мөр, Багана, Line тоог автоматаар шинэчлэх
        private void UpdateStatus()
        {
            RichTextBox? rtb = GetCurrentRichTextBox();
            int index = rtb?.SelectionStart ?? 0;
            int line = rtb != null ? rtb.GetLineFromCharIndex(index) + 1 : 1;
            int firstChar = rtb != null ? rtb.GetFirstCharIndexFromLine(line - 1) : 0;
            int col = rtb != null ? index - firstChar + 1 : 1;

            var status = this.Controls.OfType<StatusStrip>().FirstOrDefault();
            if (status == null) return;

            foreach (ToolStripItem item in status.Items)
            {
                if (item.Text != null)
                {
                    if (item.Text.StartsWith("Мөр"))
                        item.Text = $"Мөр: {line}";
                    else if (item.Text.StartsWith("Багана"))
                        item.Text = $"Багана: {col}";
                    else if (item.Text.StartsWith("Line"))
                        item.Text = $"Line : {line}";
                }
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAboutDialog();
        }

        private void toolStripStatusLabel2_Click(object? sender, EventArgs e)
        {
        }

        private void toolStrip1_ItemClicked(object? sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void toolStripLabel1_Click(object? sender, EventArgs e)
        {
            ShowAboutDialog();
        }
    }
}