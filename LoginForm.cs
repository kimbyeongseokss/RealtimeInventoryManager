using System;
using System.Drawing;
using System.Windows.Forms;

namespace RealtimeInventoryManager
{
    public class LoginForm : Form
    {
        private readonly InventoryService _service = new();
        private TextBox txtId = new(); private TextBox txtPw = new();
        public LoginForm()
        {
            Text = "실시간 재고관리 프로그램 - 로그인"; Size = new Size(430, 300); StartPosition = FormStartPosition.CenterScreen; FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
            var title = new Label { Text = "실시간 재고관리 프로그램", Font = new Font("맑은 고딕", 18, FontStyle.Bold), AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(20, 25), Size = new Size(370, 40) };
            var info = new Label { Text = "관리자: admin / 1234    일반 사용자: user / 1234", Font = new Font("맑은 고딕", 9), AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(20, 70), Size = new Size(370, 25) };
            var lblId = new Label { Text = "ID", Location = new Point(70, 115), Size = new Size(80, 25) }; txtId.Location = new Point(160,110); txtId.Size = new Size(170,25);
            var lblPw = new Label { Text = "PW", Location = new Point(70, 155), Size = new Size(80, 25) }; txtPw.Location = new Point(160,150); txtPw.Size = new Size(170,25); txtPw.PasswordChar='*';
            var btn = new Button { Text = "로그인", Location = new Point(160,195), Size = new Size(170,35) }; btn.Click += BtnLogin_Click;
            Controls.AddRange(new Control[]{title, info, lblId, txtId, lblPw, txtPw, btn});
        }
        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if(_service.Login(txtId.Text.Trim(), txtPw.Text.Trim(), out string role)){ Hide(); var main = new MainForm(txtId.Text.Trim(), role); main.FormClosed += (_,_) => Close(); main.Show(); }
            else MessageBox.Show("아이디 또는 비밀번호가 올바르지 않습니다.", "로그인 실패");
        }
    }
}
