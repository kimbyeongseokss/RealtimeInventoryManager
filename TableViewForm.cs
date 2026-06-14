using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RealtimeInventoryManager
{
    public class TableViewForm : Form
    {
        public TableViewForm(string title, DataTable table)
        {
            Text = title; Size = new Size(800,450); StartPosition = FormStartPosition.CenterParent; Font = new Font("맑은 고딕",10);
            var grid = new DataGridView{ Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false, DataSource=table, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill };
            Controls.Add(grid);
        }
    }
}
