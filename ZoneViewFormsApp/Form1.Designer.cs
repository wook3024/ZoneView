namespace ZoneViewFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.zoneGroupBox = new System.Windows.Forms.GroupBox();
            this.zoneListBox = new System.Windows.Forms.ListBox();
            this.actorCanvasPanel = new System.Windows.Forms.Panel();
            this.rightDockPanel = new System.Windows.Forms.Panel();
            this.actorDetailsGroupBox = new System.Windows.Forms.GroupBox();
            this.actorMovementGroupBox = new System.Windows.Forms.GroupBox();
            this.actorSpeedTextBox = new System.Windows.Forms.TextBox();
            this.actorSpeedLabel = new System.Windows.Forms.Label();
            this.actorDirectionLabel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.actorPositionLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.actorIdentityGroupBox = new System.Windows.Forms.GroupBox();
            this.actorNameLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.actorIdLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.followActorCheckBox = new System.Windows.Forms.CheckBox();
            this.actorListGroupBox = new System.Windows.Forms.GroupBox();
            this.actorListView = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.searchActorTextBox = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.zoneGroupBox.SuspendLayout();
            this.rightDockPanel.SuspendLayout();
            this.actorDetailsGroupBox.SuspendLayout();
            this.actorMovementGroupBox.SuspendLayout();
            this.actorIdentityGroupBox.SuspendLayout();
            this.actorListGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.tableLayoutPanel1.Controls.Add(this.zoneGroupBox, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.actorCanvasPanel, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.rightDockPanel, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(5);
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1382, 753);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // zoneGroupBox
            // 
            this.zoneGroupBox.Controls.Add(this.zoneListBox);
            this.zoneGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.zoneGroupBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.zoneGroupBox.Location = new System.Drawing.Point(8, 8);
            this.zoneGroupBox.Name = "zoneGroupBox";
            this.zoneGroupBox.Padding = new System.Windows.Forms.Padding(8);
            this.zoneGroupBox.Size = new System.Drawing.Size(234, 737);
            this.zoneGroupBox.TabIndex = 0;
            this.zoneGroupBox.TabStop = false;
            this.zoneGroupBox.Text = "Zones";
            // 
            // zoneListBox
            // 
            this.zoneListBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.zoneListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.zoneListBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.zoneListBox.FormattingEnabled = true;
            this.zoneListBox.ItemHeight = 20;
            this.zoneListBox.Location = new System.Drawing.Point(8, 28);
            this.zoneListBox.Name = "zoneListBox";
            this.zoneListBox.Size = new System.Drawing.Size(218, 701);
            this.zoneListBox.TabIndex = 0;
            this.zoneListBox.SelectedIndexChanged += new System.EventHandler(this.zoneListBox_SelectedIndexChanged);
            // 
            // actorCanvasPanel
            // 
            this.actorCanvasPanel.BackColor = System.Drawing.Color.White;
            this.actorCanvasPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.actorCanvasPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actorCanvasPanel.Location = new System.Drawing.Point(248, 8);
            this.actorCanvasPanel.Name = "actorCanvasPanel";
            this.actorCanvasPanel.Size = new System.Drawing.Size(826, 737);
            this.actorCanvasPanel.TabIndex = 1;
            this.actorCanvasPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.ActorCanvasPanel_Paint);
            this.actorCanvasPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.actorCanvasPanel_MouseDown);
            this.actorCanvasPanel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.actorCanvasPanel_MouseMove);
            this.actorCanvasPanel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.actorCanvasPanel_MouseUp);
            this.actorCanvasPanel.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.actorCanvasPanel_MouseWheel);
            // 
            // rightDockPanel
            // 
            this.rightDockPanel.Controls.Add(this.actorDetailsGroupBox);
            this.rightDockPanel.Controls.Add(this.actorListGroupBox);
            this.rightDockPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightDockPanel.Location = new System.Drawing.Point(1080, 8);
            this.rightDockPanel.Name = "rightDockPanel";
            this.rightDockPanel.Size = new System.Drawing.Size(294, 737);
            this.rightDockPanel.TabIndex = 2;
            // 
            // actorDetailsGroupBox
            // 
            this.actorDetailsGroupBox.Controls.Add(this.actorMovementGroupBox);
            this.actorDetailsGroupBox.Controls.Add(this.actorIdentityGroupBox);
            this.actorDetailsGroupBox.Controls.Add(this.followActorCheckBox);
            this.actorDetailsGroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.actorDetailsGroupBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.actorDetailsGroupBox.Location = new System.Drawing.Point(0, 350);
            this.actorDetailsGroupBox.Name = "actorDetailsGroupBox";
            this.actorDetailsGroupBox.Size = new System.Drawing.Size(294, 380);
            this.actorDetailsGroupBox.TabIndex = 1;
            this.actorDetailsGroupBox.TabStop = false;
            this.actorDetailsGroupBox.Text = "Actor Details";
            // 
            // actorMovementGroupBox
            // 
            this.actorMovementGroupBox.Controls.Add(this.actorSpeedTextBox);
            this.actorMovementGroupBox.Controls.Add(this.actorSpeedLabel);
            this.actorMovementGroupBox.Controls.Add(this.actorDirectionLabel);
            this.actorMovementGroupBox.Controls.Add(this.label4);
            this.actorMovementGroupBox.Controls.Add(this.actorPositionLabel);
            this.actorMovementGroupBox.Controls.Add(this.label3);
            this.actorMovementGroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.actorMovementGroupBox.Location = new System.Drawing.Point(3, 153);
            this.actorMovementGroupBox.Name = "actorMovementGroupBox";
            this.actorMovementGroupBox.Size = new System.Drawing.Size(288, 130);
            this.actorMovementGroupBox.TabIndex = 2;
            this.actorMovementGroupBox.TabStop = false;
            this.actorMovementGroupBox.Text = "Movement";
            // 
            // actorSpeedTextBox
            // 
            this.actorSpeedTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.actorSpeedTextBox.Location = new System.Drawing.Point(90, 90);
            this.actorSpeedTextBox.Name = "actorSpeedTextBox";
            this.actorSpeedTextBox.Size = new System.Drawing.Size(180, 27);
            this.actorSpeedTextBox.TabIndex = 5;
            this.actorSpeedTextBox.Leave += new System.EventHandler(this.actorSpeedTextBox_Leave);
            // 
            // actorSpeedLabel
            // 
            this.actorSpeedLabel.AutoSize = true;
            this.actorSpeedLabel.Location = new System.Drawing.Point(10, 93);
            this.actorSpeedLabel.Name = "actorSpeedLabel";
            this.actorSpeedLabel.Size = new System.Drawing.Size(56, 20);
            this.actorSpeedLabel.TabIndex = 4;
            this.actorSpeedLabel.Text = "Speed:";
            // 
            // actorDirectionLabel
            // 
            this.actorDirectionLabel.AutoSize = true;
            this.actorDirectionLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.actorDirectionLabel.ForeColor = System.Drawing.Color.Gray;
            this.actorDirectionLabel.Location = new System.Drawing.Point(90, 60);
            this.actorDirectionLabel.Name = "actorDirectionLabel";
            this.actorDirectionLabel.Size = new System.Drawing.Size(50, 20);
            this.actorDirectionLabel.TabIndex = 3;
            this.actorDirectionLabel.Text = "0.00°";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 60);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "Direction:";
            // 
            // actorPositionLabel
            // 
            this.actorPositionLabel.AutoSize = true;
            this.actorPositionLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.actorPositionLabel.ForeColor = System.Drawing.Color.Gray;
            this.actorPositionLabel.Location = new System.Drawing.Point(90, 30);
            this.actorPositionLabel.Name = "actorPositionLabel";
            this.actorPositionLabel.Size = new System.Drawing.Size(90, 20);
            this.actorPositionLabel.TabIndex = 1;
            this.actorPositionLabel.Text = "(0.00, 0.00)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Position:";
            // 
            // actorIdentityGroupBox
            // 
            this.actorIdentityGroupBox.Controls.Add(this.actorNameLabel);
            this.actorIdentityGroupBox.Controls.Add(this.label2);
            this.actorIdentityGroupBox.Controls.Add(this.actorIdLabel);
            this.actorIdentityGroupBox.Controls.Add(this.label1);
            this.actorIdentityGroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.actorIdentityGroupBox.Location = new System.Drawing.Point(3, 53);
            this.actorIdentityGroupBox.Name = "actorIdentityGroupBox";
            this.actorIdentityGroupBox.Size = new System.Drawing.Size(288, 100);
            this.actorIdentityGroupBox.TabIndex = 1;
            this.actorIdentityGroupBox.TabStop = false;
            this.actorIdentityGroupBox.Text = "Identity";
            // 
            // actorNameLabel
            // 
            this.actorNameLabel.AutoSize = true;
            this.actorNameLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.actorNameLabel.ForeColor = System.Drawing.Color.Gray;
            this.actorNameLabel.Location = new System.Drawing.Point(90, 60);
            this.actorNameLabel.Name = "actorNameLabel";
            this.actorNameLabel.Size = new System.Drawing.Size(49, 20);
            this.actorNameLabel.TabIndex = 3;
            this.actorNameLabel.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Name:";
            // 
            // actorIdLabel
            // 
            this.actorIdLabel.AutoSize = true;
            this.actorIdLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.actorIdLabel.ForeColor = System.Drawing.Color.Gray;
            this.actorIdLabel.Location = new System.Drawing.Point(90, 30);
            this.actorIdLabel.Name = "actorIdLabel";
            this.actorIdLabel.Size = new System.Drawing.Size(24, 20);
            this.actorIdLabel.TabIndex = 1;
            this.actorIdLabel.Text = "ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID:";
            // 
            // followActorCheckBox
            // 
            this.followActorCheckBox.AutoSize = true;
            this.followActorCheckBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.followActorCheckBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.followActorCheckBox.Location = new System.Drawing.Point(3, 23);
            this.followActorCheckBox.Name = "followActorCheckBox";
            this.followActorCheckBox.Padding = new System.Windows.Forms.Padding(5);
            this.followActorCheckBox.Size = new System.Drawing.Size(288, 30);
            this.followActorCheckBox.TabIndex = 0;
            this.followActorCheckBox.Text = "Follow Selected Actor";
            this.followActorCheckBox.UseVisualStyleBackColor = true;
            this.followActorCheckBox.CheckedChanged += new System.EventHandler(this.followActorCheckBox_CheckedChanged);
            // 
            // actorListGroupBox
            // 
            this.actorListGroupBox.Controls.Add(this.actorListView);
            this.actorListGroupBox.Controls.Add(this.searchActorTextBox);
            this.actorListGroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.actorListGroupBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.actorListGroupBox.Location = new System.Drawing.Point(0, 0);
            this.actorListGroupBox.Name = "actorListGroupBox";
            this.actorListGroupBox.Size = new System.Drawing.Size(294, 350);
            this.actorListGroupBox.TabIndex = 0;
            this.actorListGroupBox.TabStop = false;
            this.actorListGroupBox.Text = "Actor List";
            // 
            // actorListView
            // 
            this.actorListView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.actorListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.actorListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actorListView.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.actorListView.FullRowSelect = true;
            this.actorListView.HideSelection = false;
            this.actorListView.Location = new System.Drawing.Point(3, 55);
            this.actorListView.MultiSelect = false;
            this.actorListView.Name = "actorListView";
            this.actorListView.Size = new System.Drawing.Size(288, 292);
            this.actorListView.TabIndex = 1;
            this.actorListView.UseCompatibleStateImageBehavior = false;
            this.actorListView.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "ID";
            this.columnHeader1.Width = 60;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Name";
            this.columnHeader2.Width = 150;
            // 
            // searchActorTextBox
            // 
            this.searchActorTextBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.searchActorTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.searchActorTextBox.ForeColor = System.Drawing.Color.Gray;
            this.searchActorTextBox.Location = new System.Drawing.Point(3, 23);
            this.searchActorTextBox.Name = "searchActorTextBox";
            this.searchActorTextBox.Padding = new System.Windows.Forms.Padding(5);
            this.searchActorTextBox.Size = new System.Drawing.Size(288, 32);
            this.searchActorTextBox.TabIndex = 0;
            this.searchActorTextBox.Text = "Search...";
            this.searchActorTextBox.GotFocus += new System.EventHandler(this.searchActorTextBox_GotFocus);
            this.searchActorTextBox.LostFocus += new System.EventHandler(this.searchActorTextBox_LostFocus);
            this.searchActorTextBox.TextChanged += new System.EventHandler(this.searchActorTextBox_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1382, 753);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ZoneView - Interactive Simulation (WinForms)";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.zoneGroupBox.ResumeLayout(false);
            this.rightDockPanel.ResumeLayout(false);
            this.actorDetailsGroupBox.ResumeLayout(false);
            this.actorDetailsGroupBox.PerformLayout();
            this.actorMovementGroupBox.ResumeLayout(false);
            this.actorMovementGroupBox.PerformLayout();
            this.actorIdentityGroupBox.ResumeLayout(false);
            this.actorIdentityGroupBox.PerformLayout();
            this.actorListGroupBox.ResumeLayout(false);
            this.actorListGroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox zoneGroupBox;
        private System.Windows.Forms.ListBox zoneListBox;
        private System.Windows.Forms.Panel actorCanvasPanel;
        private System.Windows.Forms.Panel rightDockPanel;
        private System.Windows.Forms.GroupBox actorListGroupBox;
        private System.Windows.Forms.ListView actorListView;
        private System.Windows.Forms.TextBox searchActorTextBox;
        private System.Windows.Forms.GroupBox actorDetailsGroupBox;
        private System.Windows.Forms.GroupBox actorMovementGroupBox;
        private System.Windows.Forms.Label actorSpeedLabel;
        private System.Windows.Forms.Label actorDirectionLabel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label actorPositionLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox actorIdentityGroupBox;
        private System.Windows.Forms.Label actorNameLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label actorIdLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox followActorCheckBox;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.TextBox actorSpeedTextBox;
    }
}
