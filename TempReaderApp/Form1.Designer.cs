namespace TempReaderApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
        this.grpConnection = new System.Windows.Forms.GroupBox();
        this.btnRefresh = new System.Windows.Forms.Button();
        this.btnConnect = new System.Windows.Forms.Button();
        this.cmbPorts = new System.Windows.Forms.ComboBox();
        this.label1 = new System.Windows.Forms.Label();
        this.grpData = new System.Windows.Forms.GroupBox();
        this.lblHumidity = new System.Windows.Forms.Label();
        this.label4 = new System.Windows.Forms.Label();
        this.lblTemp = new System.Windows.Forms.Label();
        this.label2 = new System.Windows.Forms.Label();
        this.grpConnection.SuspendLayout();
        this.grpData.SuspendLayout();
        this.SuspendLayout();
        // 
        // serialPort1
        // 
        this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
        // 
        // grpConnection
        // 
        this.grpConnection.Controls.Add(this.btnRefresh);
        this.grpConnection.Controls.Add(this.btnConnect);
        this.grpConnection.Controls.Add(this.cmbPorts);
        this.grpConnection.Controls.Add(this.label1);
        this.grpConnection.Location = new System.Drawing.Point(12, 12);
        this.grpConnection.Name = "grpConnection";
        this.grpConnection.Size = new System.Drawing.Size(340, 80);
        this.grpConnection.TabIndex = 0;
        this.grpConnection.TabStop = false;
        this.grpConnection.Text = "Connection Settings";
        // 
        // btnRefresh
        // 
        this.btnRefresh.Location = new System.Drawing.Point(250, 23);
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new System.Drawing.Size(75, 23);
        this.btnRefresh.TabIndex = 3;
        this.btnRefresh.Text = "Refresh";
        this.btnRefresh.UseVisualStyleBackColor = true;
        this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
        // 
        // btnConnect
        // 
        this.btnConnect.Location = new System.Drawing.Point(169, 50);
        this.btnConnect.Name = "btnConnect";
        this.btnConnect.Size = new System.Drawing.Size(156, 23);
        this.btnConnect.TabIndex = 2;
        this.btnConnect.Text = "Connect";
        this.btnConnect.UseVisualStyleBackColor = true;
        this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
        // 
        // cmbPorts
        // 
        this.cmbPorts.FormattingEnabled = true;
        this.cmbPorts.Location = new System.Drawing.Point(85, 23);
        this.cmbPorts.Name = "cmbPorts";
        this.cmbPorts.Size = new System.Drawing.Size(159, 23);
        this.cmbPorts.TabIndex = 1;
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(15, 26);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(63, 15);
        this.label1.TabIndex = 0;
        this.label1.Text = "COM Port:";
        // 
        // grpData
        // 
        this.grpData.Controls.Add(this.lblHumidity);
        this.grpData.Controls.Add(this.label4);
        this.grpData.Controls.Add(this.lblTemp);
        this.grpData.Controls.Add(this.label2);
        this.grpData.Location = new System.Drawing.Point(12, 98);
        this.grpData.Name = "grpData";
        this.grpData.Size = new System.Drawing.Size(340, 150);
        this.grpData.TabIndex = 1;
        this.grpData.TabStop = false;
        this.grpData.Text = "Sensor Data";
        // 
        // lblHumidity
        // 
        this.lblHumidity.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblHumidity.ForeColor = System.Drawing.Color.DodgerBlue;
        this.lblHumidity.Location = new System.Drawing.Point(150, 85);
        this.lblHumidity.Name = "lblHumidity";
        this.lblHumidity.Size = new System.Drawing.Size(150, 37);
        this.lblHumidity.TabIndex = 3;
        this.lblHumidity.Text = "-- %";
        this.lblHumidity.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // label4
        // 
        this.label4.AutoSize = true;
        this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.label4.Location = new System.Drawing.Point(20, 95);
        this.label4.Name = "label4";
        this.label4.Size = new System.Drawing.Size(77, 21);
        this.label4.TabIndex = 2;
        this.label4.Text = "Humidity:";
        // 
        // lblTemp
        // 
        this.lblTemp.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTemp.ForeColor = System.Drawing.Color.OrangeRed;
        this.lblTemp.Location = new System.Drawing.Point(150, 35);
        this.lblTemp.Name = "lblTemp";
        this.lblTemp.Size = new System.Drawing.Size(150, 37);
        this.lblTemp.TabIndex = 1;
        this.lblTemp.Text = "-- °C";
        this.lblTemp.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // label2
        // 
        this.label2.AutoSize = true;
        this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.label2.Location = new System.Drawing.Point(20, 45);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(100, 21);
        this.label2.TabIndex = 0;
        this.label2.Text = "Temperature:";
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(364, 261);
        this.Controls.Add(this.grpData);
        this.Controls.Add(this.grpConnection);
        this.Name = "Form1";
        this.Text = "NodeMCU Temp Reader";
        this.Load += new System.EventHandler(this.Form1_Load);
        this.grpConnection.ResumeLayout(false);
        this.grpConnection.PerformLayout();
        this.grpData.ResumeLayout(false);
        this.grpData.PerformLayout();
        this.ResumeLayout(false);

    }

    #endregion

    private System.IO.Ports.SerialPort serialPort1;
    private System.Windows.Forms.GroupBox grpConnection;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.ComboBox cmbPorts;
    private System.Windows.Forms.GroupBox grpData;
    private System.Windows.Forms.Label lblTemp;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label lblHumidity;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Button btnRefresh;
}
