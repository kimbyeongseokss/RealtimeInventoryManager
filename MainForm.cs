using System;
using System.Drawing;
using System.Windows.Forms;

namespace RealtimeInventoryManager
{
    public class MainForm : Form
    {
        private readonly InventoryService _service = new(); private readonly string _role;
        private DataGridView grid = new(); private TextBox txtCode = new(); private TextBox txtName = new(); private TextBox txtCategory = new(); private NumericUpDown numQty = new(); private NumericUpDown numThreshold = new(); private TextBox txtSearch = new(); private ComboBox cmbSort = new(); private Label lblSummary = new(); private Button btnAdd = new(); private Button btnUpdate = new(); private Button btnDelete = new();
        public MainForm(string userId, string role){ _role = role; Text = $"실시간 재고관리 프로그램 - {userId} ({role})"; Size = new Size(1100,720); StartPosition = FormStartPosition.CenterScreen; Font = new Font("맑은 고딕",10); BuildUI(); RefreshAll(); if(_role != "Admin"){ btnAdd.Enabled=false; btnUpdate.Enabled=false; btnDelete.Enabled=false; } }
        private void BuildUI(){
            lblSummary = new Label { Text="총 품목: 0 / 부족 품목: 0", Font = new Font("맑은 고딕",14,FontStyle.Bold), Location = new Point(20,15), Size = new Size(500,35)};
            var groupItem = new GroupBox { Text="품목 관리", Location = new Point(20,60), Size = new Size(330,260)};
            groupItem.Controls.Add(MakeLabel("품목코드",20,35)); txtCode.Location = new Point(110,32); txtCode.Size = new Size(180,25);
            groupItem.Controls.Add(MakeLabel("품목명",20,75)); txtName.Location = new Point(110,72); txtName.Size = new Size(180,25);
            groupItem.Controls.Add(MakeLabel("카테고리",20,115)); txtCategory.Location = new Point(110,112); txtCategory.Size = new Size(180,25);
            groupItem.Controls.Add(MakeLabel("현재수량",20,155)); numQty.Location = new Point(110,152); numQty.Size = new Size(180,25); numQty.Maximum = 100000;
            groupItem.Controls.Add(MakeLabel("임계수량",20,195)); numThreshold.Location = new Point(110,192); numThreshold.Size = new Size(180,25); numThreshold.Maximum = 100000;
            btnAdd = new Button{Text="등록", Location=new Point(20,225), Size=new Size(85,28)}; btnUpdate = new Button{Text="수정", Location=new Point(120,225), Size=new Size(85,28)}; btnDelete = new Button{Text="삭제", Location=new Point(220,225), Size=new Size(85,28)};
            btnAdd.Click += (_,_) => RunAction(AddItem); btnUpdate.Click += (_,_) => RunAction(UpdateItem); btnDelete.Click += (_,_) => RunAction(DeleteItem);
            groupItem.Controls.AddRange(new Control[]{txtCode,txtName,txtCategory,numQty,numThreshold,btnAdd,btnUpdate,btnDelete});
            var groupStock = new GroupBox { Text="입고 / 출고 처리", Location=new Point(20,335), Size=new Size(330,150)};
            var lblStockInfo = new Label { Text="품목코드와 수량 입력 후 처리", Location=new Point(20,35), Size=new Size(250,25)};
            var numStockQty = new NumericUpDown { Location=new Point(110,70), Size=new Size(180,25), Minimum=1, Maximum=100000, Value=1};
            groupStock.Controls.Add(MakeLabel("수량",20,72)); var btnIn = new Button{Text="입고",Location=new Point(50,110),Size=new Size(100,30)}; var btnOut = new Button{Text="출고",Location=new Point(180,110),Size=new Size(100,30)};
            btnIn.Click += (_,_) => RunAction(() => _service.InStock(txtCode.Text.Trim(), (int)numStockQty.Value)); btnOut.Click += (_,_) => RunAction(() => _service.OutStock(txtCode.Text.Trim(), (int)numStockQty.Value));
            groupStock.Controls.AddRange(new Control[]{lblStockInfo,numStockQty,btnIn,btnOut});
            var groupSearch = new GroupBox { Text="재고 조회 / 검색 / 정렬", Location=new Point(370,60), Size=new Size(690,575)};
            txtSearch.Location=new Point(20,35); txtSearch.Size=new Size(250,25); var btnSearch = new Button{Text="검색",Location=new Point(280,33),Size=new Size(80,28)}; btnSearch.Click += (_,_) => RefreshGrid();
            cmbSort.Location=new Point(380,35); cmbSort.Size=new Size(150,25); cmbSort.DropDownStyle=ComboBoxStyle.DropDownList; cmbSort.Items.AddRange(new string[]{"품목코드","품목명","카테고리","현재수량"}); cmbSort.SelectedIndex=0; var btnSort = new Button{Text="정렬",Location=new Point(540,33),Size=new Size(80,28)}; btnSort.Click += (_,_) => RefreshGrid();
            grid.Location=new Point(20,75); grid.Size=new Size(650,470); grid.ReadOnly=true; grid.AllowUserToAddRows=false; grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect; grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill; grid.CellClick += Grid_CellClick;
            groupSearch.Controls.AddRange(new Control[]{txtSearch,btnSearch,cmbSort,btnSort,grid});
            var btnLow = new Button{Text="부족 알림 확인",Location=new Point(20,505),Size=new Size(150,35)}; btnLow.Click += (_,_) => ShowLowStock(); var btnHistory = new Button{Text="입출고 이력",Location=new Point(190,505),Size=new Size(150,35)}; btnHistory.Click += (_,_) => ShowHistory();
            Controls.AddRange(new Control[]{lblSummary,groupItem,groupStock,groupSearch,btnLow,btnHistory});
        }
        private Label MakeLabel(string text,int x,int y) => new Label{Text=text,Location=new Point(x,y),Size=new Size(90,25)};
        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e){ if(e.RowIndex<0)return; var row=grid.Rows[e.RowIndex]; txtCode.Text=row.Cells["품목코드"].Value?.ToString(); txtName.Text=row.Cells["품목명"].Value?.ToString(); txtCategory.Text=row.Cells["카테고리"].Value?.ToString(); numQty.Value=Convert.ToDecimal(row.Cells["현재수량"].Value); numThreshold.Value=Convert.ToDecimal(row.Cells["임계수량"].Value); }
        private void AddItem(){ ValidateItemInput(); _service.AddItem(txtCode.Text.Trim(),txtName.Text.Trim(),txtCategory.Text.Trim(),(int)numQty.Value,(int)numThreshold.Value); }
        private void UpdateItem(){ ValidateItemInput(); _service.UpdateItem(txtCode.Text.Trim(),txtName.Text.Trim(),txtCategory.Text.Trim(),(int)numQty.Value,(int)numThreshold.Value); }
        private void DeleteItem(){ if(string.IsNullOrWhiteSpace(txtCode.Text)) throw new Exception("삭제할 품목코드를 입력하세요."); _service.DeleteItem(txtCode.Text.Trim()); }
        private void ValidateItemInput(){ if(string.IsNullOrWhiteSpace(txtCode.Text)) throw new Exception("품목코드를 입력하세요."); if(string.IsNullOrWhiteSpace(txtName.Text)) throw new Exception("품목명을 입력하세요."); if(string.IsNullOrWhiteSpace(txtCategory.Text)) throw new Exception("카테고리를 입력하세요."); }
        private void RunAction(Action action){ try{ action(); RefreshAll(); MessageBox.Show("처리되었습니다.","성공"); } catch(Exception ex){ MessageBox.Show(ex.Message,"오류"); } }
        private void RefreshAll(){ RefreshGrid(); lblSummary.Text = $"총 품목: {_service.CountItems()} / 부족 품목: {_service.CountLowStock()}"; }
        private void RefreshGrid(){ string sort = cmbSort.SelectedItem?.ToString() switch { "품목명"=>"ItemName", "현재수량"=>"Quantity", "카테고리"=>"Category", _=>"ItemCode"}; grid.DataSource = _service.GetItems(txtSearch.Text.Trim(), sort); }
        private void ShowLowStock(){ new TableViewForm("부족 알림 확인", _service.GetLowStockItems()).ShowDialog(); }
        private void ShowHistory(){ new TableViewForm("입출고 이력", _service.GetTransactions()).ShowDialog(); }
    }
}
