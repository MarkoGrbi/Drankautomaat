namespace Drankautomaat
{
    partial class Form1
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
            label1 = new Label();
            lstDrankautomaat = new ListBox();
            btnToevoegen = new Button();
            label2 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtToevoegenCola = new TextBox();
            txtToevoegenWater = new TextBox();
            btnToevoegenCola = new Button();
            btnToevoegenWater = new Button();
            btnKopenCola = new Button();
            btnKopenWater = new Button();
            lblAantalWater = new Label();
            lblAantalCola = new Label();
            txtNaam = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 31);
            label1.Name = "label1";
            label1.Size = new Size(165, 20);
            label1.TabIndex = 0;
            label1.Text = "Naam drankautomaat : ";
            // 
            // lstDrankautomaat
            // 
            lstDrankautomaat.FormattingEnabled = true;
            lstDrankautomaat.Location = new Point(27, 70);
            lstDrankautomaat.Name = "lstDrankautomaat";
            lstDrankautomaat.Size = new Size(421, 244);
            lstDrankautomaat.TabIndex = 1;
            lstDrankautomaat.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // btnToevoegen
            // 
            btnToevoegen.Location = new Point(329, 28);
            btnToevoegen.Name = "btnToevoegen";
            btnToevoegen.Size = new Size(119, 29);
            btnToevoegen.TabIndex = 2;
            btnToevoegen.Text = "Toevoegen";
            btnToevoegen.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(454, 70);
            label2.Name = "label2";
            label2.Size = new Size(225, 140);
            label2.TabIndex = 3;
            label2.Text = "AUTOMAAT:\r\n____________________________________\r\nTOTAAL\r\n\r\nCola : \r\n\r\nWater : \r\n";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(754, 226);
            label5.Name = "label5";
            label5.Size = new Size(55, 20);
            label5.TabIndex = 6;
            label5.Text = "KOPEN";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(454, 226);
            label6.Name = "label6";
            label6.Size = new Size(92, 20);
            label6.TabIndex = 7;
            label6.Text = "TOEVOEGEN";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(754, 289);
            label7.Name = "label7";
            label7.Size = new Size(55, 20);
            label7.TabIndex = 8;
            label7.Text = "Water :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(754, 256);
            label8.Name = "label8";
            label8.Size = new Size(46, 20);
            label8.TabIndex = 9;
            label8.Text = "Cola :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(454, 289);
            label9.Name = "label9";
            label9.Size = new Size(59, 20);
            label9.TabIndex = 10;
            label9.Text = "Water : ";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(454, 256);
            label10.Name = "label10";
            label10.Size = new Size(46, 20);
            label10.TabIndex = 11;
            label10.Text = "Cola :";
            // 
            // txtToevoegenCola
            // 
            txtToevoegenCola.Location = new Point(515, 253);
            txtToevoegenCola.Name = "txtToevoegenCola";
            txtToevoegenCola.Size = new Size(125, 27);
            txtToevoegenCola.TabIndex = 12;
            // 
            // txtToevoegenWater
            // 
            txtToevoegenWater.Location = new Point(515, 286);
            txtToevoegenWater.Name = "txtToevoegenWater";
            txtToevoegenWater.Size = new Size(125, 27);
            txtToevoegenWater.TabIndex = 13;
            // 
            // btnToevoegenCola
            // 
            btnToevoegenCola.Location = new Point(646, 252);
            btnToevoegenCola.Name = "btnToevoegenCola";
            btnToevoegenCola.Size = new Size(94, 29);
            btnToevoegenCola.TabIndex = 14;
            btnToevoegenCola.Text = "Bijvullen";
            btnToevoegenCola.UseVisualStyleBackColor = true;
            // 
            // btnToevoegenWater
            // 
            btnToevoegenWater.Location = new Point(646, 286);
            btnToevoegenWater.Name = "btnToevoegenWater";
            btnToevoegenWater.Size = new Size(94, 29);
            btnToevoegenWater.TabIndex = 15;
            btnToevoegenWater.Text = "Bijvullen";
            btnToevoegenWater.UseVisualStyleBackColor = true;
            // 
            // btnKopenCola
            // 
            btnKopenCola.Location = new Point(810, 253);
            btnKopenCola.Name = "btnKopenCola";
            btnKopenCola.Size = new Size(94, 29);
            btnKopenCola.TabIndex = 16;
            btnKopenCola.Text = "Kopen";
            btnKopenCola.UseVisualStyleBackColor = true;
            // 
            // btnKopenWater
            // 
            btnKopenWater.Location = new Point(810, 285);
            btnKopenWater.Name = "btnKopenWater";
            btnKopenWater.Size = new Size(94, 29);
            btnKopenWater.TabIndex = 17;
            btnKopenWater.Text = "Kopen";
            btnKopenWater.UseVisualStyleBackColor = true;
            // 
            // lblAantalWater
            // 
            lblAantalWater.AutoSize = true;
            lblAantalWater.Location = new Point(515, 190);
            lblAantalWater.Name = "lblAantalWater";
            lblAantalWater.Size = new Size(0, 20);
            lblAantalWater.TabIndex = 18;
            // 
            // lblAantalCola
            // 
            lblAantalCola.AutoSize = true;
            lblAantalCola.Location = new Point(515, 150);
            lblAantalCola.Name = "lblAantalCola";
            lblAantalCola.Size = new Size(0, 20);
            lblAantalCola.TabIndex = 19;
            // 
            // txtNaam
            // 
            txtNaam.Location = new Point(198, 28);
            txtNaam.Name = "txtNaam";
            txtNaam.Size = new Size(125, 27);
            txtNaam.TabIndex = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(948, 343);
            Controls.Add(txtNaam);
            Controls.Add(lblAantalCola);
            Controls.Add(lblAantalWater);
            Controls.Add(btnKopenWater);
            Controls.Add(btnKopenCola);
            Controls.Add(btnToevoegenWater);
            Controls.Add(btnToevoegenCola);
            Controls.Add(txtToevoegenWater);
            Controls.Add(txtToevoegenCola);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(btnToevoegen);
            Controls.Add(lstDrankautomaat);
            Controls.Add(label1);
            Controls.Add(label2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox lstDrankautomaat;
        private Button btnToevoegen;
        private Label label2;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox txtToevoegenCola;
        private TextBox txtToevoegenWater;
        private Button btnToevoegenCola;
        private Button btnToevoegenWater;
        private Button btnKopenCola;
        private Button btnKopenWater;
        private Label lblAantalWater;
        private Label lblAantalCola;
        private TextBox txtNaam;
    }
}
