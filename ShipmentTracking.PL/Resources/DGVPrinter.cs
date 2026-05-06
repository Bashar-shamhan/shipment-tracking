using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace ShipmentTracking.PL.Resources
{
    class DGVPrinter
    {
        // ... لمحة عن الكود — هذا مثال ملخّص:

        public string Title { get; set; }
        public string SubTitle { get; set; }
        public bool PageNumbers { get; set; } = true;
        public bool PorportionalColumns { get; set; } = true;
        public string Footer { get; set; }
        public int FooterSpacing { get; set; } = 15;

        public void PrintDataGridView(DataGridView dgv)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (sender, e) =>
            {
                int x = 10, y = 20;
                Font font = new Font("Arial", 10);
                e.Graphics.DrawString(Title, new Font("Arial", 14, FontStyle.Bold), Brushes.Black, x, y);
                y += 30;
                e.Graphics.DrawString(SubTitle, font, Brushes.Black, x, y);
                y += 40;

                // الرؤوس
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    e.Graphics.DrawString(dgv.Columns[i].HeaderText, font, Brushes.Black, x + (i * 100), y);
                }
                y += 25;

                // الصفوف
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        e.Graphics.DrawString(row.Cells[i].Value?.ToString(), font, Brushes.Black, x + (i * 100), y);
                    }
                    y += 20;
                    if (y > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                }

                // التذييل
                y = e.MarginBounds.Bottom + FooterSpacing;
                e.Graphics.DrawString(Footer, font, Brushes.Black, x, y);

                e.HasMorePages = false;
            };

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.ShowDialog();
        }
    }
}

    

