
namespace PharmacyMSytem
{
    partial class Administrator
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Administrator));
            this.EXIT = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.usernamelabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dashboard = new Guna.UI.WinForms.GunaAdvenceButton();
            this.adduser = new Guna.UI.WinForms.GunaAdvenceButton();
            this.viewuser = new Guna.UI.WinForms.GunaAdvenceButton();
            this.profile = new Guna.UI.WinForms.GunaAdvenceButton();
            this.logout = new Guna.UI.WinForms.GunaAdvenceButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.ucProfile1 = new PharmacyMSytem.AdministratorUC.UCProfile();
            this.ucViewuser1 = new PharmacyMSytem.AdministratorUC.UCViewuser();
            this.ucAdduser1 = new PharmacyMSytem.AdministratorUC.UCAdduser();
            this.ucDashboard1 = new PharmacyMSytem.AdministratorUC.UCDashboard();
            this.gunaElipse1 = new Guna.UI.WinForms.GunaElipse(this.components);
            this.gunaElipse2 = new Guna.UI.WinForms.GunaElipse(this.components);
            this.gunaElipse3 = new Guna.UI.WinForms.GunaElipse(this.components);
            this.gunaElipse4 = new Guna.UI.WinForms.GunaElipse(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // EXIT
            // 
            this.EXIT.BackColor = System.Drawing.Color.Red;
            this.EXIT.Location = new System.Drawing.Point(1275, 12);
            this.EXIT.Name = "EXIT";
            this.EXIT.Size = new System.Drawing.Size(75, 23);
            this.EXIT.TabIndex = 0;
            this.EXIT.Text = "EXIT";
            this.EXIT.UseVisualStyleBackColor = false;
            this.EXIT.Click += new System.EventHandler(this.EXIT_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DimGray;
            this.panel1.Controls.Add(this.usernamelabel);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(275, 768);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // usernamelabel
            // 
            this.usernamelabel.AutoSize = true;
            this.usernamelabel.Font = new System.Drawing.Font("Calibri", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernamelabel.ForeColor = System.Drawing.Color.Yellow;
            this.usernamelabel.Location = new System.Drawing.Point(93, 658);
            this.usernamelabel.Name = "usernamelabel";
            this.usernamelabel.Size = new System.Drawing.Size(0, 29);
            this.usernamelabel.TabIndex = 2;
            this.usernamelabel.Click += new System.EventHandler(this.usernamelabel_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 194);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(255, 46);
            this.label1.TabIndex = 1;
            this.label1.Text = "Administrator";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(48, 18);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(183, 173);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // dashboard
            // 
            this.dashboard.AnimationHoverSpeed = 0.07F;
            this.dashboard.AnimationSpeed = 0.03F;
            this.dashboard.BaseColor = System.Drawing.SystemColors.ActiveCaption;
            this.dashboard.BorderColor = System.Drawing.Color.Black;
            this.dashboard.ButtonType = Guna.UI.WinForms.AdvenceButtonType.RadioButton;
            this.dashboard.CheckedBaseColor = System.Drawing.Color.White;
            this.dashboard.CheckedBorderColor = System.Drawing.Color.Black;
            this.dashboard.CheckedForeColor = System.Drawing.Color.Black;
            this.dashboard.CheckedImage = ((System.Drawing.Image)(resources.GetObject("dashboard.CheckedImage")));
            this.dashboard.CheckedLineColor = System.Drawing.Color.DimGray;
            this.dashboard.DialogResult = System.Windows.Forms.DialogResult.None;
            this.dashboard.FocusedColor = System.Drawing.Color.Empty;
            this.dashboard.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dashboard.ForeColor = System.Drawing.Color.White;
            this.dashboard.Image = ((System.Drawing.Image)(resources.GetObject("dashboard.Image")));
            this.dashboard.ImageSize = new System.Drawing.Size(20, 20);
            this.dashboard.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.dashboard.Location = new System.Drawing.Point(30, 283);
            this.dashboard.Name = "dashboard";
            this.dashboard.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.dashboard.OnHoverBorderColor = System.Drawing.Color.Black;
            this.dashboard.OnHoverForeColor = System.Drawing.Color.White;
            this.dashboard.OnHoverImage = null;
            this.dashboard.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.dashboard.OnPressedColor = System.Drawing.Color.Black;
            this.dashboard.Size = new System.Drawing.Size(245, 45);
            this.dashboard.TabIndex = 2;
            this.dashboard.Text = "Dash Board";
            this.dashboard.Click += new System.EventHandler(this.dashboard_Click);
            // 
            // adduser
            // 
            this.adduser.AnimationHoverSpeed = 0.07F;
            this.adduser.AnimationSpeed = 0.03F;
            this.adduser.BaseColor = System.Drawing.SystemColors.ActiveCaption;
            this.adduser.BorderColor = System.Drawing.Color.Black;
            this.adduser.ButtonType = Guna.UI.WinForms.AdvenceButtonType.RadioButton;
            this.adduser.CheckedBaseColor = System.Drawing.Color.White;
            this.adduser.CheckedBorderColor = System.Drawing.Color.Black;
            this.adduser.CheckedForeColor = System.Drawing.Color.Black;
            this.adduser.CheckedImage = ((System.Drawing.Image)(resources.GetObject("adduser.CheckedImage")));
            this.adduser.CheckedLineColor = System.Drawing.Color.DimGray;
            this.adduser.DialogResult = System.Windows.Forms.DialogResult.None;
            this.adduser.FocusedColor = System.Drawing.Color.Empty;
            this.adduser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adduser.ForeColor = System.Drawing.Color.White;
            this.adduser.Image = ((System.Drawing.Image)(resources.GetObject("adduser.Image")));
            this.adduser.ImageSize = new System.Drawing.Size(20, 20);
            this.adduser.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.adduser.Location = new System.Drawing.Point(30, 345);
            this.adduser.Name = "adduser";
            this.adduser.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.adduser.OnHoverBorderColor = System.Drawing.Color.Black;
            this.adduser.OnHoverForeColor = System.Drawing.Color.White;
            this.adduser.OnHoverImage = null;
            this.adduser.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.adduser.OnPressedColor = System.Drawing.Color.Black;
            this.adduser.Size = new System.Drawing.Size(245, 45);
            this.adduser.TabIndex = 3;
            this.adduser.Text = "Add User";
            this.adduser.Click += new System.EventHandler(this.adduser_Click);
            // 
            // viewuser
            // 
            this.viewuser.AnimationHoverSpeed = 0.07F;
            this.viewuser.AnimationSpeed = 0.03F;
            this.viewuser.BaseColor = System.Drawing.SystemColors.ActiveCaption;
            this.viewuser.BorderColor = System.Drawing.Color.Black;
            this.viewuser.ButtonType = Guna.UI.WinForms.AdvenceButtonType.RadioButton;
            this.viewuser.CheckedBaseColor = System.Drawing.Color.White;
            this.viewuser.CheckedBorderColor = System.Drawing.Color.Black;
            this.viewuser.CheckedForeColor = System.Drawing.Color.Black;
            this.viewuser.CheckedImage = ((System.Drawing.Image)(resources.GetObject("viewuser.CheckedImage")));
            this.viewuser.CheckedLineColor = System.Drawing.Color.DimGray;
            this.viewuser.DialogResult = System.Windows.Forms.DialogResult.None;
            this.viewuser.FocusedColor = System.Drawing.Color.Empty;
            this.viewuser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewuser.ForeColor = System.Drawing.Color.White;
            this.viewuser.Image = ((System.Drawing.Image)(resources.GetObject("viewuser.Image")));
            this.viewuser.ImageSize = new System.Drawing.Size(20, 20);
            this.viewuser.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.viewuser.Location = new System.Drawing.Point(30, 407);
            this.viewuser.Name = "viewuser";
            this.viewuser.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.viewuser.OnHoverBorderColor = System.Drawing.Color.Black;
            this.viewuser.OnHoverForeColor = System.Drawing.Color.White;
            this.viewuser.OnHoverImage = null;
            this.viewuser.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.viewuser.OnPressedColor = System.Drawing.Color.Black;
            this.viewuser.Size = new System.Drawing.Size(245, 45);
            this.viewuser.TabIndex = 4;
            this.viewuser.Text = "View User";
            this.viewuser.Click += new System.EventHandler(this.viewuser_Click);
            // 
            // profile
            // 
            this.profile.AnimationHoverSpeed = 0.07F;
            this.profile.AnimationSpeed = 0.03F;
            this.profile.BaseColor = System.Drawing.SystemColors.ActiveCaption;
            this.profile.BorderColor = System.Drawing.Color.Black;
            this.profile.ButtonType = Guna.UI.WinForms.AdvenceButtonType.RadioButton;
            this.profile.CheckedBaseColor = System.Drawing.Color.White;
            this.profile.CheckedBorderColor = System.Drawing.Color.Black;
            this.profile.CheckedForeColor = System.Drawing.Color.Black;
            this.profile.CheckedImage = ((System.Drawing.Image)(resources.GetObject("profile.CheckedImage")));
            this.profile.CheckedLineColor = System.Drawing.Color.DimGray;
            this.profile.DialogResult = System.Windows.Forms.DialogResult.None;
            this.profile.FocusedColor = System.Drawing.Color.Empty;
            this.profile.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profile.ForeColor = System.Drawing.Color.White;
            this.profile.Image = ((System.Drawing.Image)(resources.GetObject("profile.Image")));
            this.profile.ImageSize = new System.Drawing.Size(20, 20);
            this.profile.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.profile.Location = new System.Drawing.Point(30, 469);
            this.profile.Name = "profile";
            this.profile.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.profile.OnHoverBorderColor = System.Drawing.Color.Black;
            this.profile.OnHoverForeColor = System.Drawing.Color.White;
            this.profile.OnHoverImage = null;
            this.profile.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.profile.OnPressedColor = System.Drawing.Color.Black;
            this.profile.Size = new System.Drawing.Size(245, 45);
            this.profile.TabIndex = 5;
            this.profile.Text = "Profile";
            this.profile.Click += new System.EventHandler(this.profile_Click);
            // 
            // logout
            // 
            this.logout.AnimationHoverSpeed = 0.07F;
            this.logout.AnimationSpeed = 0.03F;
            this.logout.BaseColor = System.Drawing.SystemColors.ActiveCaption;
            this.logout.BorderColor = System.Drawing.Color.Black;
            this.logout.ButtonType = Guna.UI.WinForms.AdvenceButtonType.RadioButton;
            this.logout.CheckedBaseColor = System.Drawing.Color.White;
            this.logout.CheckedBorderColor = System.Drawing.Color.Black;
            this.logout.CheckedForeColor = System.Drawing.Color.Black;
            this.logout.CheckedImage = ((System.Drawing.Image)(resources.GetObject("logout.CheckedImage")));
            this.logout.CheckedLineColor = System.Drawing.Color.DimGray;
            this.logout.DialogResult = System.Windows.Forms.DialogResult.None;
            this.logout.FocusedColor = System.Drawing.Color.Empty;
            this.logout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logout.ForeColor = System.Drawing.Color.White;
            this.logout.Image = ((System.Drawing.Image)(resources.GetObject("logout.Image")));
            this.logout.ImageSize = new System.Drawing.Size(20, 20);
            this.logout.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.logout.Location = new System.Drawing.Point(30, 531);
            this.logout.Name = "logout";
            this.logout.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.logout.OnHoverBorderColor = System.Drawing.Color.Black;
            this.logout.OnHoverForeColor = System.Drawing.Color.White;
            this.logout.OnHoverImage = null;
            this.logout.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.logout.OnPressedColor = System.Drawing.Color.Black;
            this.logout.Size = new System.Drawing.Size(245, 45);
            this.logout.TabIndex = 6;
            this.logout.Text = "Log Out";
            this.logout.Click += new System.EventHandler(this.logout_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.ucProfile1);
            this.panel2.Controls.Add(this.ucViewuser1);
            this.panel2.Controls.Add(this.ucAdduser1);
            this.panel2.Controls.Add(this.ucDashboard1);
            this.panel2.Location = new System.Drawing.Point(274, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1105, 768);
            this.panel2.TabIndex = 7;
            // 
            // ucProfile1
            // 
            this.ucProfile1.BackColor = System.Drawing.Color.White;
            this.ucProfile1.Location = new System.Drawing.Point(1, 0);
            this.ucProfile1.Name = "ucProfile1";
            this.ucProfile1.Size = new System.Drawing.Size(1105, 768);
            this.ucProfile1.TabIndex = 3;
            // 
            // ucViewuser1
            // 
            this.ucViewuser1.BackColor = System.Drawing.Color.White;
            this.ucViewuser1.Location = new System.Drawing.Point(3, 0);
            this.ucViewuser1.Name = "ucViewuser1";
            this.ucViewuser1.Size = new System.Drawing.Size(1105, 768);
            this.ucViewuser1.TabIndex = 2;
            // 
            // ucAdduser1
            // 
            this.ucAdduser1.BackColor = System.Drawing.Color.White;
            this.ucAdduser1.Location = new System.Drawing.Point(0, 3);
            this.ucAdduser1.Name = "ucAdduser1";
            this.ucAdduser1.Size = new System.Drawing.Size(1105, 768);
            this.ucAdduser1.TabIndex = 1;
            // 
            // ucDashboard1
            // 
            this.ucDashboard1.BackColor = System.Drawing.Color.White;
            this.ucDashboard1.Location = new System.Drawing.Point(4, 0);
            this.ucDashboard1.Name = "ucDashboard1";
            this.ucDashboard1.Size = new System.Drawing.Size(1105, 768);
            this.ucDashboard1.TabIndex = 0;
            // 
            // gunaElipse1
            // 
            this.gunaElipse1.TargetControl = this.panel2;
            // 
            // gunaElipse2
            // 
            this.gunaElipse2.TargetControl = this.panel2;
            // 
            // gunaElipse3
            // 
            this.gunaElipse3.TargetControl = this.panel2;
            // 
            // gunaElipse4
            // 
            this.gunaElipse4.TargetControl = this.panel2;
            // 
            // Administrator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1380, 768);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.logout);
            this.Controls.Add(this.profile);
            this.Controls.Add(this.viewuser);
            this.Controls.Add(this.adduser);
            this.Controls.Add(this.dashboard);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.EXIT);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Administrator";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administrator";
            this.Load += new System.EventHandler(this.Administrator_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button EXIT;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private Guna.UI.WinForms.GunaAdvenceButton dashboard;
        private Guna.UI.WinForms.GunaAdvenceButton adduser;
        private Guna.UI.WinForms.GunaAdvenceButton viewuser;
        private Guna.UI.WinForms.GunaAdvenceButton profile;
        private Guna.UI.WinForms.GunaAdvenceButton logout;
        private System.Windows.Forms.Panel panel2;
        private Guna.UI.WinForms.GunaElipse gunaElipse1;
        private AdministratorUC.UCDashboard ucDashboard1;
        private Guna.UI.WinForms.GunaElipse gunaElipse2;
        private AdministratorUC.UCAdduser ucAdduser1;
        private Guna.UI.WinForms.GunaElipse gunaElipse3;
        private AdministratorUC.UCViewuser ucViewuser1;
        private Guna.UI.WinForms.GunaElipse gunaElipse4;
        private AdministratorUC.UCProfile ucProfile1;
        private System.Windows.Forms.Label usernamelabel;
    }
}