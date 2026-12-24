namespace lab_03_mdi_NguyenChiCong
{
    partial class FormChinh
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            hệThốngToolStripMenuItem = new ToolStripMenuItem();
            quảnLíSInhViênToolStripMenuItem = new ToolStripMenuItem();
            quảnLíToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            thoátToolStripMenuItem = new ToolStripMenuItem();
            cửaSổToolStripMenuItem = new ToolStripMenuItem();
            sắpXếpTầngToolStripMenuItem = new ToolStripMenuItem();
            sắpXếpNgangToolStripMenuItem = new ToolStripMenuItem();
            mnuSapXepDoc = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            dToolStripMenuItem = new ToolStripMenuItem();
            menuStrip = new MenuStrip();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // hệThốngToolStripMenuItem
            // 
            hệThốngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { quảnLíSInhViênToolStripMenuItem, quảnLíToolStripMenuItem, toolStripSeparator1, thoátToolStripMenuItem });
            hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            hệThốngToolStripMenuItem.Size = new Size(72, 20);
            hệThốngToolStripMenuItem.Text = "Hệ Thống";
            // 
            // quảnLíSInhViênToolStripMenuItem
            // 
            quảnLíSInhViênToolStripMenuItem.Name = "quảnLíSInhViênToolStripMenuItem";
            quảnLíSInhViênToolStripMenuItem.Size = new Size(170, 22);
            quảnLíSInhViênToolStripMenuItem.Text = "Quản Lí SInh Viên";
            quảnLíSInhViênToolStripMenuItem.Click += quảnLíSInhViênToolStripMenuItem_Click;
            // 
            // quảnLíToolStripMenuItem
            // 
            quảnLíToolStripMenuItem.Name = "quảnLíToolStripMenuItem";
            quảnLíToolStripMenuItem.Size = new Size(170, 22);
            quảnLíToolStripMenuItem.Text = "Quản Lí khóa học ";
            quảnLíToolStripMenuItem.Click += quanlykhoahoc_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(167, 6);
            // 
            // thoátToolStripMenuItem
            // 
            thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            thoátToolStripMenuItem.Size = new Size(170, 22);
            thoátToolStripMenuItem.Text = "Thoát";
            thoátToolStripMenuItem.Click += thoátToolStripMenuItem_Click;
            // 
            // cửaSổToolStripMenuItem
            // 
            cửaSổToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sắpXếpTầngToolStripMenuItem, sắpXếpNgangToolStripMenuItem, mnuSapXepDoc, toolStripSeparator2, dToolStripMenuItem });
            cửaSổToolStripMenuItem.Name = "cửaSổToolStripMenuItem";
            cửaSổToolStripMenuItem.Size = new Size(55, 20);
            cửaSổToolStripMenuItem.Text = "Cửa sổ";
            // 
            // sắpXếpTầngToolStripMenuItem
            // 
            sắpXếpTầngToolStripMenuItem.Name = "sắpXếpTầngToolStripMenuItem";
            sắpXếpTầngToolStripMenuItem.Size = new Size(151, 22);
            sắpXếpTầngToolStripMenuItem.Text = "Sắp xếp tầng";
            sắpXếpTầngToolStripMenuItem.Click += sắpXếpTầngToolStripMenuItem_Click;
            // 
            // sắpXếpNgangToolStripMenuItem
            // 
            sắpXếpNgangToolStripMenuItem.Name = "sắpXếpNgangToolStripMenuItem";
            sắpXếpNgangToolStripMenuItem.Size = new Size(151, 22);
            sắpXếpNgangToolStripMenuItem.Text = "Sắp xếp ngang";
            sắpXếpNgangToolStripMenuItem.Click += sắpXếpNgangToolStripMenuItem_Click;
            // 
            // mnuSapXepDoc
            // 
            mnuSapXepDoc.Name = "mnuSapXepDoc";
            mnuSapXepDoc.Size = new Size(151, 22);
            mnuSapXepDoc.Text = "Sắp xếp dọc";
            mnuSapXepDoc.Click += mnuSapXepDoc_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(148, 6);
            // 
            // dToolStripMenuItem
            // 
            dToolStripMenuItem.Name = "dToolStripMenuItem";
            dToolStripMenuItem.Size = new Size(151, 22);
            dToolStripMenuItem.Text = "Đóng tất cả";
            dToolStripMenuItem.Click += dToolStripMenuItem_Click;
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { hệThốngToolStripMenuItem, cửaSổToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(800, 24);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý - HUTECH";
            WindowState = FormWindowState.Maximized;
            Load += FormChinh_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }



        private void quảnLíToolStripMenuItem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem quảnLíSInhViênToolStripMenuItem;
        private ToolStripMenuItem quảnLíToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem thoátToolStripMenuItem;
        private ToolStripMenuItem cửaSổToolStripMenuItem;
        private ToolStripMenuItem sắpXếpTầngToolStripMenuItem;
        private ToolStripMenuItem sắpXếpNgangToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem dToolStripMenuItem;
        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuSapXepDoc;
    }
}
