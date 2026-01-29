using System;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace TempReaderApp;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        RefreshPorts();
    }

    private void RefreshPorts()
    {
        cmbPorts.Items.Clear();
        string[] ports = SerialPort.GetPortNames();
        cmbPorts.Items.AddRange(ports);
        
        if (ports.Length > 0)
        {
            cmbPorts.SelectedIndex = 0;
            btnConnect.Enabled = true;
        }
        else
        {
            btnConnect.Enabled = false;
        }
    }

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        RefreshPorts();
    }

    private void btnConnect_Click(object sender, EventArgs e)
    {
        if (serialPort1.IsOpen)
        {
            try
            {
                serialPort1.Close();
                btnConnect.Text = "Connect";
                btnConnect.ForeColor = Color.Black;
                cmbPorts.Enabled = true;
                btnRefresh.Enabled = true;
                lblTemp.Text = "-- °C";
                lblHumidity.Text = "-- %";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error closing port: " + ex.Message);
            }
        }
        else
        {
            try
            {
                if (cmbPorts.SelectedItem == null)
                {
                    MessageBox.Show("Please select a COM port.");
                    return;
                }

                serialPort1.PortName = cmbPorts.SelectedItem.ToString();
                serialPort1.BaudRate = 9600; // Must match Arduino
                
                // Common settings
                serialPort1.Parity = Parity.None;
                serialPort1.StopBits = StopBits.One;
                serialPort1.DataBits = 8;
                serialPort1.Handshake = Handshake.None;

                serialPort1.Open();
                
                btnConnect.Text = "Disconnect";
                btnConnect.ForeColor = Color.Red;
                cmbPorts.Enabled = false;
                btnRefresh.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting: " + ex.Message);
            }
        }
    }

    private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        try
        {
            string rawData = serialPort1.ReadLine();
            // Expected format: T:25.50|H:60.20
            
            // Invoke to update UI
            this.Invoke(new Action(() => ProcessData(rawData)));
        }
        catch (TimeoutException) { }
        catch (Exception) 
        { 
            // Handle disconnection or read errors gracefully
        }
    }

    private void ProcessData(string data)
    {
        // Simple parsing logic
        // T:xx|H:xx
        try
        {
            data = data.Trim();
            string[] parts = data.Split('|');
            
            foreach (var part in parts)
            {
                if (part.StartsWith("T:"))
                {
                    string temp = part.Substring(2);
                    lblTemp.Text = $"{temp} °C";
                }
                else if (part.StartsWith("H:"))
                {
                    string pid = part.Substring(2);
                    lblHumidity.Text = $"{pid} %";
                }
            }
        }
        catch (Exception)
        {
            // Ignore parse errors (e.g. noise data)
        }
    }
}
