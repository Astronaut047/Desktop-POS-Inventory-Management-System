namespace CafePOS_Project.Forms
{
    partial class CheckoutForm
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
            cmbPaymentMethod = new MaterialSkin.Controls.MaterialComboBox();
            txtReceive = new MaterialSkin.Controls.MaterialTextBox2();
            lblChange = new MaterialSkin.Controls.MaterialLabel();
            btnConfirm = new MaterialSkin.Controls.MaterialButton();
            btnCancel = new MaterialSkin.Controls.MaterialButton();
            picQR = new PictureBox();
            lblTotalAmount = new MaterialSkin.Controls.MaterialLabel();
            lblMemberPoints = new MaterialSkin.Controls.MaterialLabel();
            txtUsePoints = new MaterialSkin.Controls.MaterialTextBox2();
            btnApplyPoints = new MaterialSkin.Controls.MaterialButton();
            lblDiscount = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)picQR).BeginInit();
            SuspendLayout();
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.AutoResize = false;
            cmbPaymentMethod.BackColor = Color.FromArgb(255, 255, 255);
            cmbPaymentMethod.Depth = 0;
            cmbPaymentMethod.DrawMode = DrawMode.OwnerDrawVariable;
            cmbPaymentMethod.DropDownHeight = 174;
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.DropDownWidth = 121;
            cmbPaymentMethod.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbPaymentMethod.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Hint = "เลือกช่องทางชำระเงิน";
            cmbPaymentMethod.IntegralHeight = false;
            cmbPaymentMethod.ItemHeight = 43;
            cmbPaymentMethod.Items.AddRange(new object[] { "เงินสด (Cash)", "สแกนจ่าย (QR Code)" });
            cmbPaymentMethod.Location = new Point(368, 157);
            cmbPaymentMethod.MaxDropDownItems = 4;
            cmbPaymentMethod.MouseState = MaterialSkin.MouseState.OUT;
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(267, 49);
            cmbPaymentMethod.StartIndex = 0;
            cmbPaymentMethod.TabIndex = 1;
            cmbPaymentMethod.SelectedIndexChanged += cmbPaymentMethod_SelectedIndexChanged;
            // 
            // txtReceive
            // 
            txtReceive.AnimateReadOnly = false;
            txtReceive.BackgroundImageLayout = ImageLayout.None;
            txtReceive.CharacterCasing = CharacterCasing.Normal;
            txtReceive.Depth = 0;
            txtReceive.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtReceive.HideSelection = true;
            txtReceive.Hint = "รับเงินมา (บาท)";
            txtReceive.LeadingIcon = null;
            txtReceive.Location = new Point(368, 225);
            txtReceive.MaxLength = 32767;
            txtReceive.MouseState = MaterialSkin.MouseState.OUT;
            txtReceive.Name = "txtReceive";
            txtReceive.PasswordChar = '\0';
            txtReceive.PrefixSuffixText = null;
            txtReceive.ReadOnly = false;
            txtReceive.RightToLeft = RightToLeft.No;
            txtReceive.SelectedText = "";
            txtReceive.SelectionLength = 0;
            txtReceive.SelectionStart = 0;
            txtReceive.ShortcutsEnabled = true;
            txtReceive.Size = new Size(267, 48);
            txtReceive.TabIndex = 2;
            txtReceive.TabStop = false;
            txtReceive.TextAlign = HorizontalAlignment.Left;
            txtReceive.TrailingIcon = null;
            txtReceive.UseSystemPasswordChar = false;
            txtReceive.TextChanged += txtReceive_TextChanged;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Depth = 0;
            lblChange.Font = new Font("Roboto", 24F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblChange.FontType = MaterialSkin.MaterialSkinManager.fontType.H5;
            lblChange.Location = new Point(333, 291);
            lblChange.MouseState = MaterialSkin.MouseState.HOVER;
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(135, 29);
            lblChange.TabIndex = 4;
            lblChange.Text = "เงินทอน: 0.00 บาท";
            // 
            // btnConfirm
            // 
            btnConfirm.AutoSize = false;
            btnConfirm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnConfirm.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnConfirm.Depth = 0;
            btnConfirm.HighEmphasis = true;
            btnConfirm.Icon = null;
            btnConfirm.Location = new Point(312, 569);
            btnConfirm.Margin = new Padding(4, 6, 4, 6);
            btnConfirm.MouseState = MaterialSkin.MouseState.HOVER;
            btnConfirm.Name = "btnConfirm";
            btnConfirm.NoAccentTextColor = Color.Empty;
            btnConfirm.Size = new Size(156, 36);
            btnConfirm.TabIndex = 5;
            btnConfirm.Text = "ยืนยันชำระเงิน";
            btnConfirm.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnConfirm.UseAccentColor = false;
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnCancel
            // 
            btnCancel.AutoSize = false;
            btnCancel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancel.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCancel.Depth = 0;
            btnCancel.HighEmphasis = true;
            btnCancel.Icon = null;
            btnCancel.Location = new Point(533, 569);
            btnCancel.Margin = new Padding(4, 6, 4, 6);
            btnCancel.MouseState = MaterialSkin.MouseState.HOVER;
            btnCancel.Name = "btnCancel";
            btnCancel.NoAccentTextColor = Color.Empty;
            btnCancel.Size = new Size(156, 36);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "ยกเลิก";
            btnCancel.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnCancel.UseAccentColor = true;
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // picQR
            // 
            picQR.Location = new Point(368, 336);
            picQR.Name = "picQR";
            picQR.Size = new Size(267, 208);
            picQR.SizeMode = PictureBoxSizeMode.Zoom;
            picQR.TabIndex = 7;
            picQR.TabStop = false;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Depth = 0;
            lblTotalAmount.Font = new Font("Roboto", 24F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblTotalAmount.FontType = MaterialSkin.MaterialSkinManager.fontType.H5;
            lblTotalAmount.Location = new Point(368, 111);
            lblTotalAmount.MouseState = MaterialSkin.MouseState.HOVER;
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(160, 29);
            lblTotalAmount.TabIndex = 0;
            lblTotalAmount.Text = "materialLabel1";
            // 
            // lblMemberPoints
            // 
            lblMemberPoints.AutoSize = true;
            lblMemberPoints.Depth = 0;
            lblMemberPoints.Font = new Font("Roboto Medium", 20F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblMemberPoints.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            lblMemberPoints.Location = new Point(665, 115);
            lblMemberPoints.MouseState = MaterialSkin.MouseState.HOVER;
            lblMemberPoints.Name = "lblMemberPoints";
            lblMemberPoints.Size = new Size(114, 24);
            lblMemberPoints.TabIndex = 8;
            lblMemberPoints.Text = "แต้มสะสมที่มี: 0 แต้ม";
            // 
            // txtUsePoints
            // 
            txtUsePoints.AnimateReadOnly = false;
            txtUsePoints.BackgroundImageLayout = ImageLayout.None;
            txtUsePoints.CharacterCasing = CharacterCasing.Normal;
            txtUsePoints.Depth = 0;
            txtUsePoints.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtUsePoints.HideSelection = true;
            txtUsePoints.Hint = "ระบุแต้มที่ต้องการใช้ (10 แต้ม = 1 บาท)";
            txtUsePoints.LeadingIcon = null;
            txtUsePoints.Location = new Point(665, 158);
            txtUsePoints.MaxLength = 32767;
            txtUsePoints.MouseState = MaterialSkin.MouseState.OUT;
            txtUsePoints.Name = "txtUsePoints";
            txtUsePoints.PasswordChar = '\0';
            txtUsePoints.PrefixSuffixText = null;
            txtUsePoints.ReadOnly = false;
            txtUsePoints.RightToLeft = RightToLeft.No;
            txtUsePoints.SelectedText = "";
            txtUsePoints.SelectionLength = 0;
            txtUsePoints.SelectionStart = 0;
            txtUsePoints.ShortcutsEnabled = true;
            txtUsePoints.Size = new Size(250, 48);
            txtUsePoints.TabIndex = 9;
            txtUsePoints.TabStop = false;
            txtUsePoints.TextAlign = HorizontalAlignment.Left;
            txtUsePoints.TrailingIcon = null;
            txtUsePoints.UseSystemPasswordChar = false;
            // 
            // btnApplyPoints
            // 
            btnApplyPoints.AutoSize = false;
            btnApplyPoints.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnApplyPoints.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnApplyPoints.Depth = 0;
            btnApplyPoints.HighEmphasis = true;
            btnApplyPoints.Icon = null;
            btnApplyPoints.Location = new Point(712, 237);
            btnApplyPoints.Margin = new Padding(4, 6, 4, 6);
            btnApplyPoints.MouseState = MaterialSkin.MouseState.HOVER;
            btnApplyPoints.Name = "btnApplyPoints";
            btnApplyPoints.NoAccentTextColor = Color.Empty;
            btnApplyPoints.Size = new Size(156, 36);
            btnApplyPoints.TabIndex = 10;
            btnApplyPoints.Text = "ใช้ส่วนลด";
            btnApplyPoints.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnApplyPoints.UseAccentColor = false;
            btnApplyPoints.UseVisualStyleBackColor = true;
            btnApplyPoints.Click += btnApplyPoints_Click;
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.Depth = 0;
            lblDiscount.Font = new Font("Roboto", 24F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblDiscount.FontType = MaterialSkin.MaterialSkinManager.fontType.H5;
            lblDiscount.Location = new Point(533, 291);
            lblDiscount.MouseState = MaterialSkin.MouseState.HOVER;
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(131, 29);
            lblDiscount.TabIndex = 11;
            lblDiscount.Text = "ส่วนลด: 0.00 บาท";
            // 
            // CheckoutForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 630);
            Controls.Add(lblDiscount);
            Controls.Add(btnApplyPoints);
            Controls.Add(txtUsePoints);
            Controls.Add(lblMemberPoints);
            Controls.Add(lblTotalAmount);
            Controls.Add(picQR);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            Controls.Add(lblChange);
            Controls.Add(txtReceive);
            Controls.Add(cmbPaymentMethod);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "CheckoutForm";
            Padding = new Padding(2, 45, 2, 2);
            Sizable = false;
            Text = "CheckoutForm";
            ((System.ComponentModel.ISupportInitialize)picQR).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MaterialSkin.Controls.MaterialComboBox cmbPaymentMethod;
        private MaterialSkin.Controls.MaterialTextBox2 txtReceive;
        private MaterialSkin.Controls.MaterialLabel lblChange;
        private MaterialSkin.Controls.MaterialButton btnConfirm;
        private MaterialSkin.Controls.MaterialButton btnCancel;
        private PictureBox picQR;
        private MaterialSkin.Controls.MaterialLabel lblTotalAmount;
        private MaterialSkin.Controls.MaterialLabel lblMemberPoints;
        private MaterialSkin.Controls.MaterialTextBox2 txtUsePoints;
        private MaterialSkin.Controls.MaterialButton btnApplyPoints;
        private MaterialSkin.Controls.MaterialLabel lblDiscount;
    }
}