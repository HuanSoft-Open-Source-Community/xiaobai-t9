namespace t9s2t
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // UI controls
        private System.Windows.Forms.Button btnDownloadModel;
        private System.Windows.Forms.Button btnDeleteModel;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblEngine;
        private System.Windows.Forms.PictureBox appIcon;
        private System.Windows.Forms.Panel statusPanel;
        private System.Windows.Forms.Timer hoverTimer;

        // Layout
        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.TableLayoutPanel contentLayout;
        private System.Windows.Forms.TableLayoutPanel headerLayout;
        private System.Windows.Forms.FlowLayoutPanel buttonLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;

        // Ad panel controls
        private System.Windows.Forms.TableLayoutPanel adLayout;
        private System.Windows.Forms.Panel adPanel;
        private System.Windows.Forms.Button btnToggleAd;
        private System.Windows.Forms.PictureBox qrWechat;
        private System.Windows.Forms.PictureBox qrAlipay;
        private System.Windows.Forms.PictureBox qrTaobao;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>广告位每格：上面二维码，下面一行说明</summary>
        private static System.Windows.Forms.Control MakeAdCell(System.Windows.Forms.PictureBox qr, string caption, string sub = null)
        {
            var cell = new System.Windows.Forms.TableLayoutPanel();
            cell.ColumnCount = 1;
            cell.RowCount = 2;
            cell.Dock = System.Windows.Forms.DockStyle.Fill;
            cell.Margin = new System.Windows.Forms.Padding(0);
            cell.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            cell.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            cell.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, sub == null ? 18F : 40F));

            qr.Dock = System.Windows.Forms.DockStyle.Fill;
            qr.Margin = new System.Windows.Forms.Padding(0);
            cell.Controls.Add(qr, 0, 0);

            var lbl = new System.Windows.Forms.Label();
            lbl.Dock = System.Windows.Forms.DockStyle.Fill;
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lbl.Font = new System.Drawing.Font("Microsoft YaHei UI", 8F);
            lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(110)))), ((int)(((byte)(100)))));
            lbl.Text = caption;
            cell.Controls.Add(lbl, 0, 1);
            if (sub != null)
            {
                lbl.Text = caption + "\n" + sub;
                lbl.Font = new System.Drawing.Font("Microsoft YaHei UI", 7.5F);
                lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(70)))), ((int)(((byte)(40)))));
            }
            return cell;
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));

            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.contentLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.appIcon = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblEngine = new System.Windows.Forms.Label();
            this.statusPanel = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.buttonLayout = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDownloadModel = new System.Windows.Forms.Button();
            this.btnDeleteModel = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.chkAutoStart = new System.Windows.Forms.CheckBox();
            this.btnToggleAd = new System.Windows.Forms.Button();
            this.adPanel = new System.Windows.Forms.Panel();
            this.adLayout = new System.Windows.Forms.TableLayoutPanel();
            this.qrWechat = new System.Windows.Forms.PictureBox();
            this.qrAlipay = new System.Windows.Forms.PictureBox();
            this.qrTaobao = new System.Windows.Forms.PictureBox();
            this.hoverTimer = new System.Windows.Forms.Timer(this.components);

            this.rootLayout.SuspendLayout();
            this.contentLayout.SuspendLayout();
            this.headerLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.appIcon)).BeginInit();
            this.statusPanel.SuspendLayout();
            this.buttonLayout.SuspendLayout();
            this.adPanel.SuspendLayout();
            this.adLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.qrWechat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qrAlipay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qrTaobao)).BeginInit();
            this.SuspendLayout();

            // ===== 根布局：内容 / 折叠条 / 广告 =====
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.ColumnCount = 3;
            this.rootLayout.RowCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.Controls.Add(this.contentLayout, 0, 0);
            this.rootLayout.Controls.Add(this.btnToggleAd, 1, 0);
            this.rootLayout.Controls.Add(this.adPanel, 2, 0);

            // ===== 内容区 =====
            this.contentLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentLayout.ColumnCount = 1;
            this.contentLayout.RowCount = 6;
            this.contentLayout.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.contentLayout.Name = "contentLayout";
            this.contentLayout.Controls.Add(this.headerLayout, 0, 0);
            this.contentLayout.Controls.Add(this.statusPanel, 0, 1);
            this.contentLayout.Controls.Add(this.buttonLayout, 0, 2);
            this.contentLayout.Controls.Add(this.chkAutoStart, 0, 3);
            this.contentLayout.Controls.Add(this.lblHint, 0, 5);

            // ===== 顶部：图标 + 标题 + 引擎 =====
            this.headerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerLayout.ColumnCount = 2;
            this.headerLayout.RowCount = 2;
            this.headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.headerLayout.Margin = new System.Windows.Forms.Padding(0);
            this.headerLayout.Name = "headerLayout";
            this.headerLayout.Controls.Add(this.appIcon, 0, 0);
            this.headerLayout.SetRowSpan(this.appIcon, 2);
            this.headerLayout.Controls.Add(this.lblTitle, 1, 0);
            this.headerLayout.Controls.Add(this.lblEngine, 1, 1);

            this.appIcon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.appIcon.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.appIcon.Name = "appIcon";
            this.appIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.appIcon.TabStop = false;

            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "语音输入";

            this.lblEngine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEngine.Font = new System.Drawing.Font("Microsoft YaHei UI", 8F);
            this.lblEngine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.lblEngine.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblEngine.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblEngine.Name = "lblEngine";
            this.lblEngine.Text = "引擎：未加载";

            // ===== 状态条 =====
            this.statusPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusPanel.BackColor = System.Drawing.Color.White;
            this.statusPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.statusPanel.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.statusPanel.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Controls.Add(this.lblStatus);

            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.AutoSize = false;
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(53)))), ((int)(((byte)(147)))));
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "准备就绪 · 按 Ctrl+Alt+D 开始语音输入";

            // ===== 按钮 =====
            this.buttonLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonLayout.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.buttonLayout.WrapContents = false;
            this.buttonLayout.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.buttonLayout.Name = "buttonLayout";
            this.buttonLayout.Controls.Add(this.btnDownloadModel);
            this.buttonLayout.Controls.Add(this.btnDeleteModel);

            this.btnDownloadModel.Size = new System.Drawing.Size(172, 40);
            this.btnDownloadModel.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnDownloadModel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(116)))), ((int)(((byte)(181)))));
            this.btnDownloadModel.ForeColor = System.Drawing.Color.White;
            this.btnDownloadModel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownloadModel.FlatAppearance.BorderSize = 0;
            this.btnDownloadModel.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDownloadModel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDownloadModel.UseVisualStyleBackColor = false;
            this.btnDownloadModel.Name = "btnDownloadModel";
            this.btnDownloadModel.Text = "下载模型";
            this.btnDownloadModel.Click += new System.EventHandler(this.btnDownloadModel_Click);

            this.btnDeleteModel.Size = new System.Drawing.Size(110, 40);
            this.btnDeleteModel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.btnDeleteModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnDeleteModel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteModel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnDeleteModel.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.btnDeleteModel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteModel.UseVisualStyleBackColor = false;
            this.btnDeleteModel.Name = "btnDeleteModel";
            this.btnDeleteModel.Text = "删除模型";
            this.btnDeleteModel.Click += new System.EventHandler(this.btnDeleteModel_Click);

            // ===== 底部快捷键提示（独立一行，不会被挤掉）=====
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHint.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHint.Name = "lblHint";
            this.lblHint.Text = "快捷键：按住 Ctrl+Alt+D 说话，松开出字";

            // ===== 开机自动启动 =====
            this.chkAutoStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkAutoStart.Text = "开机自动启动";
            this.chkAutoStart.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.chkAutoStart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(95)))), ((int)(((byte)(100)))));
            this.chkAutoStart.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.chkAutoStart.Name = "chkAutoStart";
            this.chkAutoStart.CheckedChanged += new System.EventHandler(this.ChkAutoStart_CheckedChanged);

            // ===== 折叠条 =====
            this.btnToggleAd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnToggleAd.Margin = new System.Windows.Forms.Padding(0);
            this.btnToggleAd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(240)))));
            this.btnToggleAd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleAd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(210)))), ((int)(((byte)(190)))));
            this.btnToggleAd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnToggleAd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(100)))), ((int)(((byte)(60)))));
            this.btnToggleAd.UseVisualStyleBackColor = false;
            this.btnToggleAd.Name = "btnToggleAd";
            this.btnToggleAd.Text = "<";
            this.btnToggleAd.Click += new System.EventHandler(this.btnToggleAd_Click);

            // ===== 右侧广告：三张二维码竖排 =====
            this.adPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(240)))));
            this.adPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.adPanel.Margin = new System.Windows.Forms.Padding(0);
            this.adPanel.Name = "adPanel";
            this.adPanel.Controls.Add(this.adLayout);

            this.adLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adLayout.ColumnCount = 1;
            this.adLayout.RowCount = 3;
            this.adLayout.Padding = new System.Windows.Forms.Padding(10, 10, 10, 10);
            this.adLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            for (int i = 0; i < 3; i++)
                this.adLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3F));
            this.adLayout.Name = "adLayout";
            this.adLayout.Controls.Add(MakeAdCell(this.qrWechat, "微信打赏"), 0, 0);
            this.adLayout.Controls.Add(MakeAdCell(this.qrAlipay, "支付宝打赏"), 0, 1);
            this.adLayout.Controls.Add(MakeAdCell(this.qrTaobao, "淘宝店铺", "捐助98元送小白T9无线键盘一台"), 0, 2);

            this.qrWechat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.qrWechat.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.qrWechat.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.qrWechat.Image = global::t9s2t.Properties.Resources.dc09882c_1165_40a0_b42b_913b121e6299;
            this.qrWechat.Name = "qrWechat";
            this.qrWechat.TabStop = false;

            this.qrAlipay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.qrAlipay.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.qrAlipay.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.qrAlipay.Image = global::t9s2t.Properties.Resources._0beffad9_8150_4b9c_849a_7960866759b1;
            this.qrAlipay.Name = "qrAlipay";
            this.qrAlipay.TabStop = false;

            this.qrTaobao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.qrTaobao.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.qrTaobao.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.qrTaobao.Image = global::t9s2t.Properties.Resources.taobao_qrcode;
            this.qrTaobao.Name = "qrTaobao";
            this.qrTaobao.TabStop = false;

            // ===== 窗体 =====
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(612, 288);
            this.Controls.Add(this.rootLayout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "小白T9 · 语音输入";

            this.rootLayout.ResumeLayout(false);
            this.contentLayout.ResumeLayout(false);
            this.headerLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.appIcon)).EndInit();
            this.statusPanel.ResumeLayout(false);
            this.buttonLayout.ResumeLayout(false);
            this.adPanel.ResumeLayout(false);
            this.adLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.qrWechat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qrAlipay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qrTaobao)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
