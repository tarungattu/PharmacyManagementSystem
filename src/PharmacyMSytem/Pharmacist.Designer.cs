
namespace PharmacyMSytem
{
    partial class Pharmacist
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pharmacist));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnLogout = new Guna.UI.WinForms.GunaAdvenceButton();
            this.btnMedicineValidityCheck = new Guna.UI.WinForms.GunaAdvenceButton();
            this.btnViewmedicine = new Guna.UI.WinForms.GunaAdvenceButton();
            this.btnModifyMedicine = new Guna.UI.WinForms.GunaAdvenceButton();
            this.btnAddmedicine = new Guna.UI.WinForms.GunaAdvenceButton();
            this.btnDashboard = new Guna.UI.WinForms.GunaAdvenceButton();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.gunaElipse1 = new Guna.UI.WinForms.GunaElipse(this.components);
            this.gunaElipse2 = new Guna.UI.WinForms.GunaElipse(this.components);
            this.gunaElipse3 = new Guna.UI.WinForms.GunaElipse(this.components);
            this.gunaElipse4 = new Guna.UI.WinForms.GunaElipse(this.components);
            this.gunaElipse5 = new Guna.UI.WinForms.GunaElipse(this.components);
            this.gunaElipse6 = new Guna.UI.WinForms.GunaElipse(this.components);
            this.uC_P_ModifyMedicine1 = new PharmacyMSytem.PharmacistUC.UC_P_ModifyMedicine();
            this.uC_P_ViewMedicine1 = new PharmacyMSytem.PharmacistUC.UC_P_ViewMedicine();
            this.uc_P_AddMedicine1 = new PharmacyMSytem.PharmacistUC.uc_P_AddMedicine();
            this.uC_P_Dashboard1 = new PharmacyMSytem.PharmacistUC.UC_P_Dashboard();
            this.uC_P_MedicineValidityCheck1 = new PharmacyMSytem.PharmacistUC.UC_P_MedicineValidityCheck();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.btnMedicineValidityCheck);
            this.panel1.Controls.Add(this.btnViewmedicine);
            this.panel1.Controls.Add(this.btnModifyMedicine);
            this.panel1.Controls.Add(this.btnAddmedicine);
            this.panel1.Controls.Add(this.btnDashboard);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(-3, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(275, 768);
            this.panel1.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.AnimationHoverSpeed = 0.07F;
            this.btnLogout.AnimationSpeed = 0.03F;
            this.btnLogout.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnLogout.BorderColor = System.Drawing.Color.Black;
            this.btnLogout.ButtonType = Guna.UI.WinForms.AdvenceButtonType.RadioButton;
            this.btnLogout.CheckedBaseColor = System.Drawing.Color.Gray;
            this.btnLogout.CheckedBorderColor = System.Drawing.Color.Black;
            this.btnLogout.CheckedForeColor = System.Drawing.Color.White;
            this.btnLogout.CheckedImage = ((System.Drawing.Image)(resources.GetObject("btnLogout.CheckedImage")));
            this.btnLogout.CheckedLineColor = System.Drawing.Color.DimGray;
            this.btnLogout.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnLogout.FocusedColor = System.Drawing.Color.Empty;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.Black;
            this.btnLogout.Image = ((System.Drawing.Image)(resources.GetObject("btnLogout.Image")));
            this.btnLogout.ImageSize = new System.Drawing.Size(20, 20);
            this.btnLogout.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnLogout.Location = new System.Drawing.Point(10, 620);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnLogout.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnLogout.OnHoverForeColor = System.Drawing.Color.White;
            this.btnLogout.OnHoverImage = null;
            this.btnLogout.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnLogout.OnPressedColor = System.Drawing.Color.Black;
            this.btnLogout.Size = new System.Drawing.Size(263, 45);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "Log Out";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnMedicineValidityCheck
            // 
            this.btnMedicineValidityCheck.AnimationHoverSpeed = 0.07F;
            this.btnMedicineValidityCheck.AnimationSpeed = 0.03F;
            this.btnMedicineValidityCheck.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnMedicineValidityCheck.BorderColor = System.Drawing.Color.Black;
            this.btnMedicineValidityCheck.CheckedBaseColor = System.Drawing.Color.Gray;
            this.btnMedicineValidityCheck.CheckedBorderColor = System.Drawing.Color.Black;
            this.btnMedicineValidityCheck.CheckedForeColor = System.Drawing.Color.White;
            this.btnMedicineValidityCheck.CheckedImage = ((System.Drawing.Image)(resources.GetObject("btnMedicineValidityCheck.CheckedImage")));
            this.btnMedicineValidityCheck.CheckedLineColor = System.Drawing.Color.DimGray;
            this.btnMedicineValidityCheck.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnMedicineValidityCheck.FocusedColor = System.Drawing.Color.Empty;
            this.btnMedicineValidityCheck.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMedicineValidityCheck.ForeColor = System.Drawing.Color.Black;
            this.btnMedicineValidityCheck.Image = ((System.Drawing.Image)(resources.GetObject("btnMedicineValidityCheck.Image")));
            this.btnMedicineValidityCheck.ImageSize = new System.Drawing.Size(20, 20);
            this.btnMedicineValidityCheck.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnMedicineValidityCheck.Location = new System.Drawing.Point(10, 550);
            this.btnMedicineValidityCheck.Name = "btnMedicineValidityCheck";
            this.btnMedicineValidityCheck.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnMedicineValidityCheck.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnMedicineValidityCheck.OnHoverForeColor = System.Drawing.Color.White;
            this.btnMedicineValidityCheck.OnHoverImage = null;
            this.btnMedicineValidityCheck.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnMedicineValidityCheck.OnPressedColor = System.Drawing.Color.Black;
            this.btnMedicineValidityCheck.Size = new System.Drawing.Size(263, 45);
            this.btnMedicineValidityCheck.TabIndex = 8;
            this.btnMedicineValidityCheck.Text = "Medicine Validity Check";
            this.btnMedicineValidityCheck.Click += new System.EventHandler(this.btnMedicineValidityCheck_Click);
            // 
            // btnViewmedicine
            // 
            this.btnViewmedicine.AnimationHoverSpeed = 0.07F;
            this.btnViewmedicine.AnimationSpeed = 0.03F;
            this.btnViewmedicine.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnViewmedicine.BorderColor = System.Drawing.Color.Black;
            this.btnViewmedicine.ButtonType = Guna.UI.WinForms.AdvenceButtonType.RadioButton;
            this.btnViewmedicine.CheckedBaseColor = System.Drawing.Color.Gray;
            this.btnViewmedicine.CheckedBorderColor = System.Drawing.Color.Black;
            this.btnViewmedicine.CheckedForeColor = System.Drawing.Color.White;
            this.btnViewmedicine.CheckedImage = ((System.Drawing.Image)(resources.GetObject("btnViewmedicine.CheckedImage")));
            this.btnViewmedicine.CheckedLineColor = System.Drawing.Color.DimGray;
            this.btnViewmedicine.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnViewmedicine.FocusedColor = System.Drawing.Color.Empty;
            this.btnViewmedicine.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewmedicine.ForeColor = System.Drawing.Color.Black;
            this.btnViewmedicine.Image = ((System.Drawing.Image)(resources.GetObject("btnViewmedicine.Image")));
            this.btnViewmedicine.ImageSize = new System.Drawing.Size(20, 20);
            this.btnViewmedicine.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnViewmedicine.Location = new System.Drawing.Point(10, 410);
            this.btnViewmedicine.Name = "btnViewmedicine";
            this.btnViewmedicine.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnViewmedicine.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnViewmedicine.OnHoverForeColor = System.Drawing.Color.White;
            this.btnViewmedicine.OnHoverImage = null;
            this.btnViewmedicine.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnViewmedicine.OnPressedColor = System.Drawing.Color.Black;
            this.btnViewmedicine.Size = new System.Drawing.Size(263, 45);
            this.btnViewmedicine.TabIndex = 7;
            this.btnViewmedicine.Text = "View Medicine";
            this.btnViewmedicine.Click += new System.EventHandler(this.btnViewmedicine_Click);
            // 
            // btnModifyMedicine
            // 
            this.btnModifyMedicine.AnimationHoverSpeed = 0.07F;
            this.btnModifyMedicine.AnimationSpeed = 0.03F;
            this.btnModifyMedicine.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnModifyMedicine.BorderColor = System.Drawing.Color.Black;
            this.btnModifyMedicine.ButtonType = Guna.UI.WinForms.AdvenceButtonType.RadioButton;
            this.btnModifyMedicine.CheckedBaseColor = System.Drawing.Color.Gray;
            this.btnModifyMedicine.CheckedBorderColor = System.Drawing.Color.Black;
            this.btnModifyMedicine.CheckedForeColor = System.Drawing.Color.White;
            this.btnModifyMedicine.CheckedImage = ((System.Drawing.Image)(resources.GetObject("btnModifyMedicine.CheckedImage")));
            this.btnModifyMedicine.CheckedLineColor = System.Drawing.Color.DimGray;
            this.btnModifyMedicine.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnModifyMedicine.FocusedColor = System.Drawing.Color.Empty;
            this.btnModifyMedicine.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifyMedicine.ForeColor = System.Drawing.Color.Black;
            this.btnModifyMedicine.Image = ((System.Drawing.Image)(resources.GetObject("btnModifyMedicine.Image")));
            this.btnModifyMedicine.ImageSize = new System.Drawing.Size(20, 20);
            this.btnModifyMedicine.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnModifyMedicine.Location = new System.Drawing.Point(10, 480);
            this.btnModifyMedicine.Name = "btnModifyMedicine";
            this.btnModifyMedicine.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnModifyMedicine.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnModifyMedicine.OnHoverForeColor = System.Drawing.Color.White;
            this.btnModifyMedicine.OnHoverImage = null;
            this.btnModifyMedicine.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnModifyMedicine.OnPressedColor = System.Drawing.Color.Black;
            this.btnModifyMedicine.Size = new System.Drawing.Size(263, 45);
            this.btnModifyMedicine.TabIndex = 6;
            this.btnModifyMedicine.Text = "Modify Medicine";
            this.btnModifyMedicine.Click += new System.EventHandler(this.btnModifyMedicine_Click_1);
            // 
            // btnAddmedicine
            // 
            this.btnAddmedicine.AnimationHoverSpeed = 0.07F;
            this.btnAddmedicine.AnimationSpeed = 0.03F;
            this.btnAddmedicine.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnAddmedicine.BorderColor = System.Drawing.Color.Black;
            this.btnAddmedicine.ButtonType = Guna.UI.WinForms.AdvenceButtonType.RadioButton;
            this.btnAddmedicine.CheckedBaseColor = System.Drawing.Color.Gray;
            this.btnAddmedicine.CheckedBorderColor = System.Drawing.Color.Black;
            this.btnAddmedicine.CheckedForeColor = System.Drawing.Color.White;
            this.btnAddmedicine.CheckedImage = ((System.Drawing.Image)(resources.GetObject("btnAddmedicine.CheckedImage")));
            this.btnAddmedicine.CheckedLineColor = System.Drawing.Color.DimGray;
            this.btnAddmedicine.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnAddmedicine.FocusedColor = System.Drawing.Color.Empty;
            this.btnAddmedicine.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddmedicine.ForeColor = System.Drawing.Color.Black;
            this.btnAddmedicine.Image = ((System.Drawing.Image)(resources.GetObject("btnAddmedicine.Image")));
            this.btnAddmedicine.ImageSize = new System.Drawing.Size(20, 20);
            this.btnAddmedicine.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnAddmedicine.Location = new System.Drawing.Point(10, 340);
            this.btnAddmedicine.Name = "btnAddmedicine";
            this.btnAddmedicine.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnAddmedicine.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnAddmedicine.OnHoverForeColor = System.Drawing.Color.White;
            this.btnAddmedicine.OnHoverImage = null;
            this.btnAddmedicine.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnAddmedicine.OnPressedColor = System.Drawing.Color.Black;
            this.btnAddmedicine.Size = new System.Drawing.Size(263, 45);
            this.btnAddmedicine.TabIndex = 5;
            this.btnAddmedicine.Text = "Add Medicine";
            this.btnAddmedicine.Click += new System.EventHandler(this.btnAddmedicine_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.AnimationHoverSpeed = 0.07F;
            this.btnDashboard.AnimationSpeed = 0.03F;
            this.btnDashboard.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnDashboard.BorderColor = System.Drawing.Color.Black;
            this.btnDashboard.ButtonType = Guna.UI.WinForms.AdvenceButtonType.RadioButton;
            this.btnDashboard.CheckedBaseColor = System.Drawing.Color.Gray;
            this.btnDashboard.CheckedBorderColor = System.Drawing.Color.Black;
            this.btnDashboard.CheckedForeColor = System.Drawing.Color.White;
            this.btnDashboard.CheckedImage = ((System.Drawing.Image)(resources.GetObject("btnDashboard.CheckedImage")));
            this.btnDashboard.CheckedLineColor = System.Drawing.Color.DimGray;
            this.btnDashboard.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnDashboard.FocusedColor = System.Drawing.Color.Empty;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.Black;
            this.btnDashboard.Image = ((System.Drawing.Image)(resources.GetObject("btnDashboard.Image")));
            this.btnDashboard.ImageSize = new System.Drawing.Size(20, 20);
            this.btnDashboard.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnDashboard.Location = new System.Drawing.Point(10, 270);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnDashboard.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnDashboard.OnHoverForeColor = System.Drawing.Color.White;
            this.btnDashboard.OnHoverImage = null;
            this.btnDashboard.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnDashboard.OnPressedColor = System.Drawing.Color.Black;
            this.btnDashboard.Size = new System.Drawing.Size(263, 45);
            this.btnDashboard.TabIndex = 4;
            this.btnDashboard.Text = "Dash Board";
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 199);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(242, 46);
            this.label1.TabIndex = 3;
            this.label1.Text = "Pharmacist ";
            this.label1.UseMnemonic = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(44, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(197, 184);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(278, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1106, 768);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.uC_P_MedicineValidityCheck1);
            this.panel3.Controls.Add(this.uC_P_ModifyMedicine1);
            this.panel3.Controls.Add(this.uC_P_ViewMedicine1);
            this.panel3.Controls.Add(this.uc_P_AddMedicine1);
            this.panel3.Controls.Add(this.uC_P_Dashboard1);
            this.panel3.Location = new System.Drawing.Point(273, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1105, 768);
            this.panel3.TabIndex = 1;
            // 
            // gunaElipse1
            // 
            this.gunaElipse1.TargetControl = this.panel3;
            // 
            // gunaElipse2
            // 
            this.gunaElipse2.TargetControl = this.panel3;
            // 
            // gunaElipse3
            // 
            this.gunaElipse3.TargetControl = this.panel3;
            // 
            // gunaElipse4
            // 
            this.gunaElipse4.TargetControl = this.panel3;
            // 
            // gunaElipse5
            // 
            this.gunaElipse5.TargetControl = this.panel3;
            // 
            // gunaElipse6
            // 
            this.gunaElipse6.TargetControl = this.panel3;
            // 
            // uC_P_ModifyMedicine1
            // 
            this.uC_P_ModifyMedicine1.Location = new System.Drawing.Point(0, 0);
            this.uC_P_ModifyMedicine1.Name = "uC_P_ModifyMedicine1";
            this.uC_P_ModifyMedicine1.Size = new System.Drawing.Size(1105, 768);
            this.uC_P_ModifyMedicine1.TabIndex = 3;
            // 
            // uC_P_ViewMedicine1
            // 
            this.uC_P_ViewMedicine1.BackColor = System.Drawing.Color.White;
            this.uC_P_ViewMedicine1.Location = new System.Drawing.Point(-3, 0);
            this.uC_P_ViewMedicine1.Name = "uC_P_ViewMedicine1";
            this.uC_P_ViewMedicine1.Size = new System.Drawing.Size(1105, 768);
            this.uC_P_ViewMedicine1.TabIndex = 2;
            // 
            // uc_P_AddMedicine1
            // 
            this.uc_P_AddMedicine1.BackColor = System.Drawing.Color.White;
            this.uc_P_AddMedicine1.Location = new System.Drawing.Point(0, 2);
            this.uc_P_AddMedicine1.Name = "uc_P_AddMedicine1";
            this.uc_P_AddMedicine1.Size = new System.Drawing.Size(1105, 768);
            this.uc_P_AddMedicine1.TabIndex = 1;
            // 
            // uC_P_Dashboard1
            // 
            this.uC_P_Dashboard1.BackColor = System.Drawing.Color.White;
            this.uC_P_Dashboard1.Location = new System.Drawing.Point(2, 3);
            this.uC_P_Dashboard1.Name = "uC_P_Dashboard1";
            this.uC_P_Dashboard1.Size = new System.Drawing.Size(1105, 768);
            this.uC_P_Dashboard1.TabIndex = 0;
            // 
            // uC_P_MedicineValidityCheck1
            // 
            this.uC_P_MedicineValidityCheck1.Location = new System.Drawing.Point(0, 0);
            this.uC_P_MedicineValidityCheck1.Name = "uC_P_MedicineValidityCheck1";
            this.uC_P_MedicineValidityCheck1.Size = new System.Drawing.Size(1105, 768);
            this.uC_P_MedicineValidityCheck1.TabIndex = 4;
            // 
            // Pharmacist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1380, 768);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Pharmacist";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pharmacist";
            this.Load += new System.EventHandler(this.Pharmacist_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel3;
        private Guna.UI.WinForms.GunaAdvenceButton btnDashboard;
        private Guna.UI.WinForms.GunaAdvenceButton btnMedicineValidityCheck;
        private Guna.UI.WinForms.GunaAdvenceButton btnViewmedicine;
        private Guna.UI.WinForms.GunaAdvenceButton btnModifyMedicine;
        private Guna.UI.WinForms.GunaAdvenceButton btnAddmedicine;
        private Guna.UI.WinForms.GunaAdvenceButton btnLogout;
        private PharmacistUC.UC_P_Dashboard uC_P_Dashboard1;
        private Guna.UI.WinForms.GunaElipse gunaElipse1;
        private Guna.UI.WinForms.GunaElipse gunaElipse2;
        private PharmacistUC.uc_P_AddMedicine uc_P_AddMedicine1;
        private Guna.UI.WinForms.GunaElipse gunaElipse3;
        private PharmacistUC.UC_P_ViewMedicine uC_P_ViewMedicine1;
        private Guna.UI.WinForms.GunaElipse gunaElipse4;
        private PharmacistUC.UC_P_ModifyMedicine uC_P_ModifyMedicine1;
        private Guna.UI.WinForms.GunaElipse gunaElipse5;
        private Guna.UI.WinForms.GunaElipse gunaElipse6;
        private PharmacistUC.UC_P_MedicineValidityCheck uC_P_MedicineValidityCheck1;
    }
}