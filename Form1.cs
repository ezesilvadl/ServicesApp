using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ServiceProcess;

namespace ServicesApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string[] servicios = { "Spooler" };

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (string s in servicios)
            {
                try
                {
                    ServiceController sc = new ServiceController(s);

                    if (sc.Status != ServiceControllerStatus.Stopped)
                    {
                        lstLog.Items.Add($"Deteniendo {s}...");
                        sc.Stop();
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                    }

                    lstLog.Items.Add($"Iniciando {s}...");
                    sc.Start();
                    sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));

                    lstLog.Items.Add($"{s} reiniciado correctamente");
                }
                catch (Exception ex)
                {
                    lstLog.Items.Add($"Error con {s}: {ex.Message}");
                }
            }
        }

        

        private void btnDetener_Click(object sender, EventArgs e)
        {
            foreach (string s in servicios)
            {
                try
                {
                    ServiceController sc = new ServiceController(s);
                    if (sc.Status != ServiceControllerStatus.Stopped)
                    {
                        lstLog.Items.Add($"Deteniendo {s}...");
                        sc.Stop();
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                        lstLog.Items.Add($"{s} detenido");
                    }
                }
                catch (Exception ex)
                {
                    lstLog.Items.Add($"Error con {s}: {ex.Message}");
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
