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
        private System.Windows.Forms.TableLayoutPanel buttonLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblPromo;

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

        /// <summary>广告位每格：上面二维码，下面说明文字（可选第二行红字）</summary>
        private static System.Windows.Forms.Control MakeAdCell(System.Windows.Forms.PictureBox qr, string caption, string sub = null)
        {
            var cell = new System.Windows.Forms.TableLayoutPanel();
            cell.ColumnCount = 1;
            cell.RowCount = 2;
            cell.Dock = System.Windows.Forms.DockStyle.Fill;
            cell.Margin = new System.Windows.Forms.Padding(0);
            cell.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            cell.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            cell.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, sub == null ? 20F : 36F));

            qr.Dock = System.Windows.Forms.DockStyle.Fill;
            qr.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            cell.Controls.Add(qr, 0, 0);

            var lbl = new System.Windows.Forms.Label();
            lbl.Dock = System.Windows.Forms.DockStyle.Fill;
            lbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            lbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lbl.Font = new System.Drawing.Font("Microsoft YaHei UI", 8F);
            lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(110)))), ((int)(((byte)(100)))));
            lbl.Text = caption;
            cell.Controls.Add(lbl, 0, 1);

            if (sub != null)
            {
                lbl.Text = caption + "\n" + sub;
                lbl.Font = new System.Drawing.Font("Microsoft YaHei UI", 7F);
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
            this.buttonLayout = new System.Windows.Forms.TableLayoutPanel();
            this.btnDownloadModel = new System.Windows.Forms.Button();
            this.btnDeleteModel = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.chkAutoStart = new System.Windows.Forms.CheckBox();
            this.lblPromo = new System.Windows.Forms.Label();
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
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.Controls.Add(this.contentLayout, 0, 0);
            this.rootLayout.Controls.Add(this.btnToggleAd, 1, 0);
            this.rootLayout.Controls.Add(this.adPanel, 2, 0);

            // ===== 内容区：所有行共用同一条左边缘 =====
            this.contentLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentLayout.ColumnCount = 1;
            this.contentLayout.RowCount = 9;
            this.contentLayout.Padding = new System.Windows.Forms.Padding(22, 18, 22, 14);
            this.contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));   // 标题 + 引擎
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));    // 间距
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));   // 状态框
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));   // 间距
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));   // 按钮
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));    // 间距
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));   // 开机自启
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));  // 留白
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));   // 快捷键
            this.contentLayout.Name = "contentLayout";
            this.contentLayout.Controls.Add(this.headerLayout, 0, 0);
            this.contentLayout.Controls.Add(this.statusPanel, 0, 2);
            this.contentLayout.Controls.Add(this.buttonLayout, 0, 4);
            this.contentLayout.Controls.Add(this.chkAutoStart, 0, 6);
            this.contentLayout.Controls.Add(this.lblHint, 0, 8);

            // ===== 标题 + 引擎 =====
            this.headerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerLayout.ColumnCount = 1;
            this.headerLayout.RowCount = 2;
            this.headerLayout.Margin = new System.Windows.Forms.Padding(0);
            this.headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.headerLayout.Name = "headerLayout";
            this.headerLayout.Controls.Add(this.lblTitle, 0, 0);
            this.headerLayout.Controls.Add(this.lblEngine, 0, 1);

            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "语音输入";

            this.lblEngine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEngine.Margin = new System.Windows.Forms.Padding(0);
            this.lblEngine.Font = new System.Drawing.Font("Microsoft YaHei UI", 8F);
            this.lblEngine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.lblEngine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEngine.Name = "lblEngine";
            this.lblEngine.Text = "引擎：未加载";

            // ===== 状态框 =====
            this.statusPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusPanel.Margin = new System.Windows.Forms.Padding(0);
            this.statusPanel.BackColor = System.Drawing.Color.White;
            this.statusPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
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

            // ===== 按钮行 =====
            this.buttonLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonLayout.ColumnCount = 3;
            this.buttonLayout.RowCount = 1;
            this.buttonLayout.Margin = new System.Windows.Forms.Padding(0);
            this.buttonLayout.Padding = new System.Windows.Forms.Padding(0);
            this.buttonLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.buttonLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.buttonLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.buttonLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.buttonLayout.Name = "buttonLayout";
            this.buttonLayout.Controls.Add(this.btnDownloadModel, 0, 0);
            this.buttonLayout.Controls.Add(this.btnDeleteModel, 2, 0);

            this.btnDownloadModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDownloadModel.Margin = new System.Windows.Forms.Padding(0);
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

            this.btnDeleteModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDeleteModel.Margin = new System.Windows.Forms.Padding(0);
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

            // ===== 开机自动启动 =====
            this.chkAutoStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkAutoStart.Margin = new System.Windows.Forms.Padding(0);
            this.chkAutoStart.Text = "开机自动启动";
            this.chkAutoStart.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.chkAutoStart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(95)))), ((int)(((byte)(100)))));
            this.chkAutoStart.Name = "chkAutoStart";
            this.chkAutoStart.CheckedChanged += new System.EventHandler(this.ChkAutoStart_CheckedChanged);

            // ===== 底部快捷键提示 =====
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHint.Margin = new System.Windows.Forms.Padding(0);
            this.lblHint.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHint.Name = "lblHint";
            this.lblHint.Text = "快捷键：按住 Ctrl+Alt+D 说话，松开出字";

            // ===== 广告区底部促销行 =====
            this.lblPromo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPromo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 4);
            this.lblPromo.Font = new System.Drawing.Font("Microsoft YaHei UI", 7.5F);
            this.lblPromo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(70)))), ((int)(((byte)(40)))));
            this.lblPromo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPromo.Name = "lblPromo";
            this.lblPromo.Text = "捐助98元送小白T9\n无线键盘一台";

            // ===== 折叠条 =====
            this.btnToggleAd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnToggleAd.Margin = new System.Windows.Forms.Padding(0);
            this.btnToggleAd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(240)))));
            this.btnToggleAd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleAd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(214)))), ((int)(((byte)(196)))));
            this.btnToggleAd.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnToggleAd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(100)))), ((int)(((byte)(60)))));
            this.btnToggleAd.UseVisualStyleBackColor = false;
            this.btnToggleAd.Name = "btnToggleAd";
            this.btnToggleAd.Text = "<";
            this.btnToggleAd.Click += new System.EventHandler(this.btnToggleAd_Click);

            // ===== 广告区 =====
            this.adPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adPanel.Margin = new System.Windows.Forms.Padding(0);
            this.adPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(240)))));
            this.adPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.adPanel.Name = "adPanel";
            this.adPanel.Controls.Add(this.adLayout);

            this.adLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adLayout.ColumnCount = 2;
            this.adLayout.RowCount = 2;
            this.adLayout.Padding = new System.Windows.Forms.Padding(8, 10, 8, 6);
            this.adLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.adLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.adLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.adLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.adLayout.Name = "adLayout";
            this.adLayout.Controls.Add(MakeAdCell(this.qrWechat, "微信打赏"), 0, 0);
            this.adLayout.Controls.Add(MakeAdCell(this.qrAlipay, "支付宝打赏"), 1, 0);
            this.adLayout.Controls.Add(MakeAdCell(this.qrTaobao, "淘宝店铺"), 0, 1);
            this.adLayout.Controls.Add(this.lblPromo, 1, 1);

            this.qrWechat.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.qrWechat.Image = global::t9s2t.Properties.Resources.dc09882c_1165_40a0_b42b_913b121e6299;
            this.qrWechat.Name = "qrWechat";
            this.qrWechat.TabStop = false;

            this.qrAlipay.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.qrAlipay.Image = global::t9s2t.Properties.Resources._0beffad9_8150_4b9c_849a_7960866759b1;
            this.qrAlipay.Name = "qrAlipay";
            this.qrAlipay.TabStop = false;

            this.qrTaobao.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.qrTaobao.Image = global::t9s2t.Properties.Resources.taobao_qrcode;
            this.qrTaobao.Name = "qrTaobao";
            this.qrTaobao.TabStop = false;

            // ===== 窗体 =====
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(602, 292);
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
