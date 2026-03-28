namespace PetAdoptionTracker
{
    partial class frmPetAdoptionTracker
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
            txtName = new TextBox();
            lblName = new Label();
            lblType = new Label();
            lblBreed = new Label();
            lblAge = new Label();
            lblAdoptionFee = new Label();
            txtType = new TextBox();
            txtBreed = new TextBox();
            txtAge = new TextBox();
            txtAdoptionFee = new TextBox();
            btnAddPet = new Button();
            btnLoadSamplePets = new Button();
            btnClear = new Button();
            lstPets = new ListBox();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(220, 46);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 31);
            txtName.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(81, 50);
            lblName.Name = "lblName";
            lblName.Size = new Size(59, 25);
            lblName.TabIndex = 1;
            lblName.Text = "Name";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(87, 116);
            lblType.Name = "lblType";
            lblType.Size = new Size(49, 25);
            lblType.TabIndex = 2;
            lblType.Text = "Type";
            // 
            // lblBreed
            // 
            lblBreed.AutoSize = true;
            lblBreed.Location = new Point(89, 175);
            lblBreed.Name = "lblBreed";
            lblBreed.Size = new Size(57, 25);
            lblBreed.TabIndex = 3;
            lblBreed.Text = "Breed";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(92, 230);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(44, 25);
            lblAge.TabIndex = 4;
            lblAge.Text = "Age";
            // 
            // lblAdoptionFee
            // 
            lblAdoptionFee.AutoSize = true;
            lblAdoptionFee.Location = new Point(87, 288);
            lblAdoptionFee.Name = "lblAdoptionFee";
            lblAdoptionFee.Size = new Size(120, 25);
            lblAdoptionFee.TabIndex = 5;
            lblAdoptionFee.Text = "Adoption Fee";
            // 
            // txtType
            // 
            txtType.Location = new Point(222, 113);
            txtType.Name = "txtType";
            txtType.Size = new Size(150, 31);
            txtType.TabIndex = 6;
            // 
            // txtBreed
            // 
            txtBreed.Location = new Point(222, 172);
            txtBreed.Name = "txtBreed";
            txtBreed.Size = new Size(150, 31);
            txtBreed.TabIndex = 7;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(220, 230);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(150, 31);
            txtAge.TabIndex = 8;
            // 
            // txtAdoptionFee
            // 
            txtAdoptionFee.Location = new Point(220, 288);
            txtAdoptionFee.Name = "txtAdoptionFee";
            txtAdoptionFee.Size = new Size(150, 31);
            txtAdoptionFee.TabIndex = 9;
            // 
            // btnAddPet
            // 
            btnAddPet.Location = new Point(92, 353);
            btnAddPet.Name = "btnAddPet";
            btnAddPet.Size = new Size(112, 34);
            btnAddPet.TabIndex = 10;
            btnAddPet.Text = "Add Pet";
            btnAddPet.UseVisualStyleBackColor = true;
            btnAddPet.Click += btnAddPet_Click;
            // 
            // btnLoadSamplePets
            // 
            btnLoadSamplePets.Location = new Point(279, 353);
            btnLoadSamplePets.Name = "btnLoadSamplePets";
            btnLoadSamplePets.Size = new Size(167, 34);
            btnLoadSamplePets.TabIndex = 11;
            btnLoadSamplePets.Text = "Load Sample Pets";
            btnLoadSamplePets.UseVisualStyleBackColor = true;
            btnLoadSamplePets.Click += btnLoadSamplePets_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(509, 353);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lstPets
            // 
            lstPets.FormattingEnabled = true;
            lstPets.Location = new Point(428, 50);
            lstPets.Name = "lstPets";
            lstPets.Size = new Size(495, 129);
            lstPets.TabIndex = 13;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(428, 226);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 25);
            lblStatus.TabIndex = 14;
            lblStatus.Text = "Status";
            // 
            // frmPetAdoptionTracker
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(995, 450);
            Controls.Add(lblStatus);
            Controls.Add(lstPets);
            Controls.Add(btnClear);
            Controls.Add(btnLoadSamplePets);
            Controls.Add(btnAddPet);
            Controls.Add(txtAdoptionFee);
            Controls.Add(txtAge);
            Controls.Add(txtBreed);
            Controls.Add(txtType);
            Controls.Add(lblAdoptionFee);
            Controls.Add(lblAge);
            Controls.Add(lblBreed);
            Controls.Add(lblType);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Name = "frmPetAdoptionTracker";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private Label lblName;
        private Label lblType;
        private Label lblBreed;
        private Label lblAge;
        private Label lblAdoptionFee;
        private TextBox txtType;
        private TextBox txtBreed;
        private TextBox txtAge;
        private TextBox txtAdoptionFee;
        private Button btnAddPet;
        private Button btnLoadSamplePets;
        private Button btnClear;
        private ListBox lstPets;
        private Label lblStatus;
    }
}
