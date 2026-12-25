using System;
using System.Drawing.Text;
using System.IO.Ports;
using System.Management;
using System.Text;


namespace Test_Form
{
    public partial class Form1 : Form
    {
        Panel panel1, pnlState;
        Button b_select;
        PrivateFontCollection monoFont;
        Font fontPanel_1, fontPanel_2;
        int sep, H_El;
        ComboBox comboCOM;
        SerialPort port;
        short q;
        ComboBox Conf_Boards;
        List<string[]> rows = new();
        Label lblSum0, lblSum1, lblFors;
        RadioButton rbSum0, rbSum1;
        //CheckBox chkFors;
        bool chkFors = false;
        Label lblPwmWidth, lblPwmPause, lblCtrlDuration;
        Label valPwmWidth, valPwmPause, valCtrlDuration;
        Label lbl2Sum;
        Label lblPulseMode;
        Label lblStart, lblStop;
        RadioButton rbStart, rbStop;
        TextBox emp;
        bool sum0_is_used = true;
        bool sum1_is_used = false;
        enum BRIDGE { SUM, FORS, PWM, STATE }
        enum Boards { name, sum, fors, pwm }
        enum SUM { SUM0, SUM1, _2SUM }
        enum FORS { NO_FORS, WITH_FORS }
        enum M_PWM { _10_10_333, _10_70_3222, _25_25_333, _25_75_3222, _25_50_500_2, _25_75_0_3 }
        enum M_STATE { STOP, WORK }
        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            monoFont = new PrivateFontCollection();
            byte[] fontdata = Properties.Resources.consola;
            unsafe
            {
                fixed (byte* pFontData = fontdata)
                {
                    monoFont.AddMemoryFont((System.IntPtr)pFontData, fontdata.Length);
                }
            }

            this.BackColor = Color.WhiteSmoke;
            panel1 = new Panel
            {
                BackColor = Color.Gainsboro,
                Location = new Point(0, 0),
                Size = new Size(ClientSize.Width, 40)
            };
            Controls.Add(panel1);

            sep = (int)Math.Round(panel1.Height / 10f, MidpointRounding.AwayFromZero);
            H_El = (int)Math.Round(panel1.Height * 0.8f, MidpointRounding.AwayFromZero);
            fontPanel_1 = new Font(monoFont.Families[0], panel1.Height * 0.60f, GraphicsUnit.Pixel);
            fontPanel_2 = new Font(monoFont.Families[0], panel1.Height * 0.45f, GraphicsUnit.Pixel);

            b_select = new Button
            {
                Text = "CONNECT",
                Font = fontPanel_2,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Black,
                Location = new Point(sep,
                (int)Math.Round((panel1.Height - H_El) / 2f, MidpointRounding.AwayFromZero))
            };
            b_select.FlatAppearance.BorderSize = 1;
            b_select.FlatAppearance.BorderColor = Color.FromArgb(0x63, 0x63, 0x63);
            b_select.Size = new Size(TextRenderer.MeasureText(" " + b_select.Text + " ",
                fontPanel_2).Width, H_El);
            b_select.Click += b_select_Click;
            panel1.Controls.Add(b_select);

            emp = new TextBox();
            emp.Size = new Size(1, 1);
            emp.Location = new Point(panel1.Width - 1, 0);
            panel1.Controls.Add(emp);
            this.ActiveControl = null;
            emp.Focus();

            comboCOM = new ComboBox
            {
                Font = fontPanel_2,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = TextRenderer.MeasureText("123456789012345678901234567890", fontPanel_1).Width,
                Enabled = false,
                Visible = false
            };
            comboCOM.Location = new Point(0, panel1.Height - comboCOM.Height);
            comboCOM.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCOM.FlatStyle = FlatStyle.Flat;
            Controls.Add(comboCOM);
            comboCOM.SelectionChangeCommitted += comboCOM_SelectionChangeCommitted;

            port = new SerialPort
            {
                BaudRate = 19200,
                Parity = Parity.None,
                DataBits = 8,
                StopBits = StopBits.One,
                Encoding = Encoding.GetEncoding("Windows-1251"),
                Handshake = Handshake.None,
                ReadTimeout = 3000
            };

            int x = sep * 2;
            int y = panel1.Bottom + sep;

            lblSum0 = new Label { Text = "SUM0", Font = fontPanel_2, AutoSize = true };
            lblSum0.Location = new Point(x, y);
            Controls.Add(lblSum0);

            rbSum0 = new RadioButton { Text = "", AutoSize = true, Checked = true };
            rbSum0.Location = new Point(lblSum0.Right + 4, y + (lblSum0.PreferredHeight - rbSum0.PreferredSize.Height) / 2);
            rbSum0.Click += (_, _) =>
            {
                if (!EnsurePortConnected()) return;
                f6((byte)BRIDGE.SUM, (ushort)SUM.SUM0);
            };
            rbSum0.CheckedChanged += (_, _) => UpdateSumColors();
            Controls.Add(rbSum0);

            x = rbSum0.Right + sep;

            lblSum1 = new Label { Text = "SUM1", Font = fontPanel_2, AutoSize = true };
            lblSum1.Location = new Point(x, y);
            Controls.Add(lblSum1);

            rbSum1 = new RadioButton { Text = "", AutoSize = true };
            rbSum1.Location = new Point(lblSum1.Right + 4, y + (lblSum1.PreferredHeight - rbSum1.PreferredSize.Height) / 2);
            rbSum1.Click += (_, _) =>
            {
                if (!EnsurePortConnected()) return;
                f6((byte)BRIDGE.SUM, (ushort)SUM.SUM1);
            };
            rbSum1.CheckedChanged += (_, _) => UpdateSumColors();
            Controls.Add(rbSum1);

            rbSum0.CheckedChanged += (_, _) => UpdateSumColors();
            rbSum1.CheckedChanged += (_, _) => UpdateSumColors();

            lbl2Sum = new Label
            {
                Text = "SUM0+SUM1",
                Font = new Font(fontPanel_2, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                AutoSize = true,
                Visible = false
            };
            lbl2Sum.Location = lblSum0.Location;
            Controls.Add(lbl2Sum);

            x = rbSum1.Right + (2 * sep);

            lblFors = new Label { Text = "No FORS", Font = fontPanel_2, AutoSize = true, ForeColor = Color.DimGray };
            lblFors.Location = new Point(x, y);
            Controls.Add(lblFors);

            //chkFors = new CheckBox { Text = "", AutoSize = true, Enabled = false };
            //chkFors.Location = new Point(lblFors.Right + 4, y + (lblFors.PreferredHeight - chkFors.PreferredSize.Height) / 2);
            //Controls.Add(chkFors);

            string[] pwmCaptions = { "PWM Puls width", "PWM Puls pause", "CP duration" };
            Label[] pwmLabels = new Label[pwmCaptions.Length];
            Label[] pwmValues = new Label[pwmCaptions.Length];

            int colX = lblSum0.Left;
            int rowY = lblSum0.Bottom + sep;
            int valX = colX + TextRenderer.MeasureText("PWM Puls width", fontPanel_2).Width + sep;
            Size valSize = TextRenderer.MeasureText("12345", fontPanel_2);

            System.Diagnostics.Debug.WriteLine($"[MY] valSize.Height = {valSize.Height}");
            System.Diagnostics.Debug.WriteLine($"[MY] sep = {sep}");

            for (int i = 0; i < pwmCaptions.Length; i++)
            {
                var val = new Label
                {
                    Font = fontPanel_2,
                    BorderStyle = BorderStyle.FixedSingle,
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoSize = false,
                    Size = new Size(valSize.Width, valSize.Height + 6)
                };
                val.Location = new Point(valX, rowY);
                Controls.Add(val);

                var lbl = new Label
                {
                    Text = pwmCaptions[i],
                    Font = fontPanel_2,
                    AutoSize = true
                };
                lbl.Location = new Point(colX, rowY + (val.Height - lbl.PreferredHeight) / 2);
                Controls.Add(lbl);

                pwmLabels[i] = lbl;
                pwmValues[i] = val;
                rowY = val.Bottom + sep;
            }

            lblPwmWidth = pwmLabels[0]; valPwmWidth = pwmValues[0];
            lblPwmPause = pwmLabels[1]; valPwmPause = pwmValues[1];
            lblCtrlDuration = pwmLabels[2]; valCtrlDuration = pwmValues[2];

            Conf_Boards = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = fontPanel_2,
                Width = TextRenderer.MeasureText("1234567890123456789", fontPanel_2).Width
            };
            Conf_Boards.Location = new Point(b_select.Location.X + b_select.Width + 3*sep,
                (panel1.Height - Conf_Boards.Height) / 2);

            panel1.Controls.Add(Conf_Boards);

            var asm = typeof(Form1).Assembly;
            string resName = Array.Find(asm.GetManifestResourceNames(), n => n.EndsWith("Boards.txt"))
                ?? throw new FileNotFoundException("Ресурс Boards.txt не найден.");
            using var stream = asm.GetManifestResourceStream(resName)
                ?? throw new InvalidOperationException($"Не удалось открыть ресурс {resName}.");

            using var reader = new StreamReader(stream);

            string text = reader.ReadToEnd();

            string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int n = 0; n < lines.Length; n++)
            {
                string[] p = lines[n].Split(new[] { ',', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (p.Length == 0) continue;
                rows.Add(p);
                Conf_Boards.Items.Add(p[(int)Boards.name]);
            }
            Conf_Boards.SelectionChangeCommitted += Conf_Boards_SelectionChangeCommitted;

            PictureBox pb = new PictureBox
            {
                Image = Properties.Resources.g5,
                Location = new Point(valPwmWidth.Location.X + valPwmWidth.Width - 4, valPwmWidth.Location.Y + 8), 
                SizeMode = PictureBoxSizeMode.AutoSize 
            };
            this.Controls.Add(pb);


            lblPulseMode = new Label
            {
                Font = fontPanel_2,
                AutoSize = true
            };
            lblPulseMode.Location = new Point(lblCtrlDuration.Left, valCtrlDuration.Bottom + sep);
            Controls.Add(lblPulseMode);

            pnlState = new Panel
            {
                BackColor = Color.Gainsboro,
                Location = new Point(0, lblPulseMode.Bottom + (2 * sep)),
                Size = new Size(ClientSize.Width, 40)
            };
            Controls.Add(pnlState);
            lblStart = new Label { Text = "START", Font = fontPanel_2, AutoSize = true };
            lblStart.Location = new Point(
                sep, (pnlState.Height - lblStart.PreferredSize.Height) / 2);
            pnlState.Controls.Add(lblStart);

            rbStart = new RadioButton { Text = "", AutoSize = true };
            rbStart.Location = new Point(
                lblStart.Right + 4, (pnlState.Height - rbStart.PreferredSize.Height) / 2);

            pnlState.Controls.Add(rbStart);

            lblStop = new Label { Text = "STOP", Font = fontPanel_2, AutoSize = true };
            lblStop.Location = new Point(
                rbStart.Right + sep, (pnlState.Height - lblStop.PreferredSize.Height) / 2);
            pnlState.Controls.Add(lblStop);

            rbStop = new RadioButton { Text = "", AutoSize = true, Checked = true };
            rbStop.Location = new Point(
                lblStop.Right + 4, (pnlState.Height - rbStop.PreferredSize.Height) / 2);
            pnlState.Controls.Add(rbStop);

            rbStop.Click += (_, _) =>
            {
                if (!EnsurePortConnected()) return;
                f6((byte)BRIDGE.STATE, (ushort)M_STATE.STOP);
                b_select.Enabled = true;
                Conf_Boards.Enabled = true;
                rbSum0.Enabled = true;
                if (sum0_is_used) rbSum0.Enabled = true;
                if (sum1_is_used) rbSum1.Enabled = true;
            };
            rbStart.Click += (_, _) =>
            {
                if (!EnsurePortConnected()) { rbStop.Checked = true; return; }
                f6((byte)BRIDGE.STATE, (ushort)M_STATE.WORK);
                b_select.Enabled = false;
                Conf_Boards.Enabled = false;
                rbSum0.Enabled = false;
                rbSum1.Enabled = false;
            };

            rbStart.CheckedChanged += (_, _) => UpdateStateColors();
            rbStop.CheckedChanged += (_, _) => UpdateStateColors();
            UpdateStateColors();

            this.ClientSize = new Size(328, 236);
        }

        void UpdateStateColors()
        {
            lblStart.ForeColor = rbStart.Checked ? Color.DarkGreen : Color.Black;
            lblStart.Font = new Font(fontPanel_2, rbStart.Checked ? FontStyle.Bold : FontStyle.Regular);

            lblStop.ForeColor = rbStop.Checked ? Color.DarkRed : Color.Black;
            lblStop.Font = new Font(fontPanel_2, rbStop.Checked ? FontStyle.Bold : FontStyle.Regular);
        }

        void UpdateSumColors()
        {
            lblSum0.ForeColor = rbSum0.Checked ? Color.DarkGreen : Color.Black;
            lblSum0.Font = new Font(fontPanel_2, rbSum0.Checked ? FontStyle.Bold : FontStyle.Regular);

            lblSum1.ForeColor = rbSum1.Checked ? Color.DarkGreen : Color.Black;
            lblSum1.ForeColor = rbSum1.Enabled ? lblSum1.ForeColor : Color.DimGray;
            lblSum1.Font = new Font(fontPanel_2, rbSum1.Checked ? FontStyle.Bold : FontStyle.Regular);

            lblFors.ForeColor = chkFors ? Color.DarkGreen : Color.DimGray;
            lblFors.Font = new Font(fontPanel_2, chkFors ? FontStyle.Bold : FontStyle.Regular);
        }

        private void Conf_Boards_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            if (!EnsurePortConnected())
            {
                Conf_Boards.SelectedIndex = -1;
                Conf_Boards.Text = string.Empty;
                emp.Focus();
                return;
            }

            byte[] datp = new byte[6];

            int idx = Conf_Boards.SelectedIndex;
            if (idx < 0) return;

            string[] p = rows[idx];
            bool is2Sum = p[(int)Boards.sum] == "2SUM";

            lblSum0.Visible = !is2Sum;
            rbSum0.Visible = !is2Sum;
            lblSum1.Visible = !is2Sum;
            rbSum1.Visible = !is2Sum;
            lbl2Sum.Visible = is2Sum;

            switch (p[(int)Boards.sum])
            {
                case "ASK":
                    rbSum0.Enabled = true;
                    rbSum1.Enabled = true;
                    rbSum0.Checked = true;
                    datp[(int)(BRIDGE.SUM) + 1] = (byte)SUM.SUM0;
                    sum0_is_used = true;
                    sum1_is_used = true;
                    break;

                case "SUM0":
                    rbSum0.Enabled = true;
                    rbSum1.Enabled = false;
                    rbSum0.Checked = true;
                    datp[(int)(BRIDGE.SUM) + 1] = (byte)SUM.SUM0;
                    sum0_is_used = true;
                    sum1_is_used = false;
                    break;

                case "2SUM":
                    rbSum0.Enabled = false;
                    rbSum1.Enabled = false;
                    rbSum0.Checked = false;
                    rbSum1.Checked = false;
                    datp[(int)(BRIDGE.SUM) + 1] = (byte)SUM._2SUM;
                    sum0_is_used = false;
                    sum1_is_used = false;
                    break;
            }
            chkFors = p[(int)Boards.fors] == "WITH_FORS";
            datp[(int)BRIDGE.FORS + 2] = (byte)FORS.NO_FORS;
            lblFors.Text = "No FORS";
            if (chkFors)
            {
                datp[(int)BRIDGE.FORS + 2] = (byte)FORS.WITH_FORS;
                lblFors.Text = "SUM1->FORS 1-0-1";
            }
            UpdateSumColors();

            string[] pwm = p[(int)Boards.pwm].Split('_');
            valPwmWidth.Text = pwm[0];
            valPwmPause.Text = pwm[1];
            valCtrlDuration.Text = pwm[2];

            lblPulseMode.Text = pwm.Length >= 4
            ? pwm[3] switch
            {
                "3" => "U1, U2, U4 - continuous",
                "2" => "U1, U4 - in parallel",
                _ => "U1...U6 - standard"
            } : "U1...U6 - standard";

            switch (p[(int)(int)Boards.pwm])
            {
                case "10_10_333":
                    datp[(int)BRIDGE.PWM + 3] = (byte)M_PWM._10_10_333;
                    break;
                case "10_70_3222":
                    datp[(int)BRIDGE.PWM + 3] = (byte)M_PWM._10_70_3222;
                    break;
                case "25_25_333":
                    datp[(int)BRIDGE.PWM + 3] = (byte)M_PWM._25_25_333;
                    break;
                case "25_75_3222":
                    datp[(int)BRIDGE.PWM + 3] = (byte)M_PWM._25_75_3222;
                    break;
                case "25_50_500_2":
                    datp[(int)BRIDGE.PWM + 3] = (byte)M_PWM._25_50_500_2;
                    break;
                case "25_75_0_3":
                    datp[(int)BRIDGE.PWM + 3] = (byte)M_PWM._25_75_0_3;
                    break;
            }

            emp.Focus();

            datp[(int)BRIDGE.SUM + 0] = 0;
            datp[(int)BRIDGE.FORS + 1] = 0;
            datp[(int)BRIDGE.PWM + 2] = 0;
            f16(0, datp);

        }
        public void f6(byte start, ushort value)
        {
            byte[] tcs = new byte[8];

            tcs[0] = 0x01;
            tcs[1] = 0x06;
            tcs[2] = 0;
            tcs[3] = start;
            tcs[4] = (byte)(value >> 8);    // Hi
            tcs[5] = (byte)(value & 0xFF);  // Lo

            ushort csrc = CRC16(tcs, tcs.Length - 2);
            tcs[6] = (byte)csrc;            // CRC Lo
            tcs[7] = (byte)(csrc >> 8);     // CRC Hi

            port.Write(tcs, 0, tcs.Length);

        }
        public void f16(byte start, byte[] dat)
        {
            byte[] tcs = new byte[7 + dat.Length + 2];

            tcs[0] = 0x01; tcs[1] = 0x10;
            tcs[2] = 0; tcs[3] = start;
            tcs[4] = 0; tcs[5] = (byte)(dat.Length / 2);
            tcs[6] = (byte)dat.Length;
            for (short n = 0; n < dat.Length; n++) tcs[7 + n] = dat[n];
            ushort csrc = CRC16(tcs, tcs.Length - 2);
            tcs[tcs.Length - 2] = (byte)csrc;
            tcs[tcs.Length - 1] = (byte)(csrc >> 8);

            port.Write(tcs, 0, tcs.Length);
        }

        public void ShowMsg(string text)
        {
            using Form f = new Form
            {
                Size = new Size(200, 90),
                StartPosition = FormStartPosition.Manual,
                Location = new Point(this.Left + 2 * sep, this.Top + 2 * sep),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "COM Port",
                MinimizeBox = false,
                MaximizeBox = false
            };
            f.Controls.Add(new Label
            {
                Text = text,
                Font = fontPanel_1,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });
            f.ShowDialog(this);
        }

        private bool EnsurePortConnected()
        {
            if (port is { IsOpen: true }) return true;
            ShowMsg("No Connect!");
            return false;
        }

        public ushort CRC16(byte[] buf, int len)
        {
            ushort crc = 0xFFFF;
            for (int pos = 0; pos < len; pos++)
            {
                crc ^= buf[pos];
                for (int i = 8; i != 0; i--)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc >>= 1;
                        crc ^= 0xA001;
                    }
                    else
                        crc >>= 1;
                }
            }
            // Старший байты поменяны местами
            return crc;
        }
        private void comboCOM_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            if (port is null || comboCOM.SelectedItem is not string cp)
                return;

            int start = cp.IndexOf("(COM", StringComparison.OrdinalIgnoreCase);
            if (start < 0)
                return;

            int end = cp.IndexOf(')', start + 1);
            if (end < 0)
                return;

            cp = cp.Substring(start + 1, end - start - 1);

            if (port.IsOpen)
            {
                port.Close();
                Thread.Sleep(200);
            }

            port.PortName = cp;
            port.Open();

            comboCOM.Enabled = false;
            comboCOM.Visible = false;

            emp.Focus();
        }

        private void b_select_Click(object? sender, EventArgs e)
        {
            List<string> NamesCOM = new List<string>();
            try
            {
                // using освободит ресурсы WMI после поиска, а LIKE '%(COM%' ускорит поиск в разы
                using ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher("root\\CIMV2",
                    "SELECT Caption FROM Win32_PnPEntity WHERE Caption LIKE '%(COM%'");

                foreach (ManagementObject qs in searcher.Get())
                {
                    // Проверяем на null и сразу приводим к не-nullable строке caption
                    if (qs["Caption"]?.ToString() is string caption && caption.Contains("(COM"))
                    {
                        NamesCOM.Add(caption);
                    }
                }

                comboCOM.Items.Clear();                
                comboCOM.Items.AddRange(NamesCOM.ToArray());

                if (comboCOM.Items.Count > 0)
                {
                    comboCOM.Enabled = true;
                    comboCOM.Visible = true;
                    comboCOM.SelectedIndex = 0;
                    comboCOM.DroppedDown = true;
                    comboCOM.Focus();
                    comboCOM.Update();
                }
            }
            catch (ManagementException me)
            {
                MessageBox.Show(me.Message);
            }
        }

        /*private void b_select_Click(object? sender, EventArgs e)
        {
            List<String> NamesCOM = new List<String>();
            try
            {
                ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher("root\\CIMV2",
                    "SELECT * FROM Win32_PnPEntity");

                foreach (ManagementObject qs in searcher.Get())
                {
                    if (qs["Caption"] != null)
                    {
                        if (qs["Caption"].ToString().Contains("(COM"))
                        {
                            NamesCOM.Add(qs["Caption"].ToString());
                        }
                    }
                }
                comboCOM.Items.Clear();
                for (int n = 0; n < NamesCOM.Count; n++)
                {
                    comboCOM.Items.Add(NamesCOM[n]);
                }
                if (comboCOM.Items.Count > 0)
                {
                    comboCOM.Enabled = true;
                    comboCOM.Visible = true;
                    comboCOM.SelectedIndex = 0;
                    comboCOM.DroppedDown = true;
                    comboCOM.Focus();
                    comboCOM.Update();
                }
            }
            catch (ManagementException me) { MessageBox.Show(me.Message); }
        }*/
        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (port is { IsOpen: true })
            {
                try
                {
                    f6((byte)BRIDGE.STATE, (ushort)M_STATE.STOP);
                    // Даем время буферу драйвера физически отправить 8 байт                     
                    Thread.Sleep(50);
                    port.Close();
                }
                catch (Exception)
                {
                    // Игнорируем ошибки (например, если USB-UART переходник уже выдернули)
                }
                finally
                {
                    port.Dispose();
                }
            }
        }
    }
}