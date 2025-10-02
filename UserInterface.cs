using HACS.Components;
using HACS.Core;
using HACS.WinForms;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Media;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utilities;

namespace ApplicationNamespace
{
    public partial class UserInterface : Form, IHacsUI
    {
        public static T Find<T>(string name) where T : INamedObject => NamedObject.Find<T>(name);

        #region fields

        static Properties.Settings Settings = Properties.Settings.Default;

        // sound
        SoundPlayer soundPlayer;

        #endregion fields

        public bool Initialized { get; set; }
        public bool UIClosing = false;
        TreeNode DeviceTree = new TreeNode("root");

        HacsBridge<DCELL> Bridge;
        public DCELL HacsImplementation;
        public ActuatorController AC1;
        public SwitchBank SB1;

        public UserInterface()
        {
            HacsBridge.Resources = Properties.Resources.ResourceManager;
            Bridge = new HacsBridge<DCELL>(!File.Exists("settings.json"));

            InitializeComponent();
            InitializeSound();

            // immediately register to receive UI-intended messages from HACS
            Notice.DefaultSender.OnNotice += NoticeHandler;

            // Start the bridge (& Hacs)
            Bridge.UserInterface = this;
            HacsImplementation = Bridge.HACSImplementation;
            Text = HacsImplementation.Name;

            #region implementation-specific
            HacsImplementation.VerifySampleInfo = VerifySampleInfo;
            HacsImplementation.VerifyRunSampleCheckList = VerifyRunSampleCheckList;
            HacsImplementation.ShowProcessSequenceEditor = ShowProcessSequenceEditor;
            #endregion implementation-specific
        }

        void UserInterface_Load(object sender, EventArgs e)
        {
            populateProcessComboBox();
            populateDevicePage();

            AC1 = Find<ActuatorController>("AC1");
            SB1 = Find<SwitchBank>("SB1");

            // link controls before initializing CEGS system components,
            // so devices can display their status as they are initialized
            LinkControls();

            Location = Settings.FormLocation;
            Size = Settings.FormSize;
            ClipPressure(Settings.ClipPressure);
            ClipTemperature(Settings.ClipTemperature);
            DevicePopupsCheckBox.Checked = Settings.DevicePopups;

            Bridge.UILoaded();  //	(OR have Bridge subscribe to some OnLoaded event?)
        }

        void UserInterface_Shown(object sender, EventArgs e)
        {
            InitializeControlContents();
            UpdateTimer.Start();
            Initialized = true;

            Bridge.UIShown();
        }

        void UserInterface_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (UIClosing) return;
            UIClosing = true;
            UpdateTimer.Stop();

            Bridge?.UIClosing();

            // These settings are not "bound" to a control
            Settings.ClipPressure = ClipPressureCheckBox.Checked;
            Settings.ClipTemperature = ClipTemperatureCheckBox.Checked;
            Settings.DevicePopups = DevicePopupsCheckBox.Checked;

            // remember these settings only on exit
            Settings.FormLocation = Location;
            Settings.FormSize = (WindowState == FormWindowState.Normal) ?
                Size : RestoreBounds.Size;

            Settings.Save();
        }

        #region implementation-specific
        void LinkControls()
        {
            #region Connect()ions

            IF1.Connect(Find<TubeFurnace>("IF1"));

            h_VTC1.Connect(Find<Heater>("h_VTC1"));
            h_VTC2.Connect(Find<Heater>("h_VTC2"));
            h_VTC3.Connect(Find<Heater>("h_VTC3"));

            h_L1.Connect(Find<Heater>("h_L1"));
            h_L2.Connect(Find<Heater>("h_L2"));
            h_L3.Connect(Find<Heater>("h_L3"));
            h_L4.Connect(Find<Heater>("h_L4"));
            h_L5.Connect(Find<Heater>("h_L5"));

            p_Ambient.Connect(Find<Meter>("p_Ambient"));
            p_KV.Connect(Find<Meter>("p_KV"));
            p_Spike.Connect(Find<Meter>("p_Spike"));
            p_VTT1.Connect(Find<Meter>("p_VTT1"));
            p_VTT2.Connect(Find<Meter>("p_VTT2"));
            p_VTT3.Connect(Find<Meter>("p_VTT3"));
            t_Ambient.Connect(Find<Meter>("t_Ambient"));
            t_KV.Connect(Find<Meter>("t_KV"));
            V_DC5V.Connect(Find<Meter>("V_DC5V"));
            V_MainsDetect.Connect(Find<Meter>("V_MainsDetect"));

            p_VM1.Connect(Find<VSPressure>("p_VM1"));
            p_VM2.Connect(Find<VSPressure>("p_VM2"));

            ts_KV_CF.Connect(Find<TempSensor>("ts_KV_CF"));
            ts_LnManifold.Connect(Find<TempSensor>("ts_LnManifold"));
            ts_LnOverflow.Connect(Find<TempSensor>("ts_LnOverflow"));
            ts_VTC1_CF.Connect(Find<TempSensor>("ts_VTC1_CF"));
            ts_VTC1_top.Connect(Find<TempSensor>("ts_VTC1_top"));
            ts_VTC1_wire.Connect(Find<TempSensor>("ts_VTC1_wire"));
            ts_VTC2_CF.Connect(Find<TempSensor>("ts_VTC2_CF"));
            ts_VTC2_top.Connect(Find<TempSensor>("ts_VTC2_top"));
            ts_VTC2_wire.Connect(Find<TempSensor>("ts_VTC2_wire"));
            ts_VTC3_CF.Connect(Find<TempSensor>("ts_VTC3_CF"));
            ts_VTC3_top.Connect(Find<TempSensor>("ts_VTC3_top"));
            ts_VTC3_wire.Connect(Find<TempSensor>("ts_VTC3_wire"));

            ugCinKV.Connect(Find<DynamicQuantity>("ugCinKV"));

            p_FL1.Connect(Find<DynamicQuantity>("p_FL1"));
            //p_FL2.Connect(Find<DynamicQuantity>("p_FL2"));

            v_LN_KV.Connect(Find<IValve>("v_LN_KV"));
            v_LN_VTC1.Connect(Find<IValve>("v_LN_VTC1"));
            v_LN_VTC2.Connect(Find<IValve>("v_LN_VTC2"));
            v_LN_VTC3.Connect(Find<IValve>("v_LN_VTC3"));

            v_B1.Connect(Find<IValve>("v_B1"));
            v_B2.Connect(Find<IValve>("v_B2"));
            v_GSM_GKV.Connect(Find<IValve>("v_GSM_GKV"));
            v_CO2_GSM.Connect(Find<IValve>("v_CO2_GSM"));
            v_CuAg_VTT3.Connect(Find<IValve>("v_CuAg_VTT3"));
            v_ST1.Connect(Find<IValve>("v_ST1"));
            v_GSM_S3.Connect(Find<IValve>("v_GSM_S3"));
            v_Ar.Connect(Find<IValve>("v_Ar"));
            v_HV1.Connect(Find<IValve>("v_HV1"));
            v_HV2.Connect(Find<IValve>("v_HV2"));
            v_KV_KVE.Connect(Find<IValve>("v_KV_KVE"));
            v_KVE_VM2.Connect(Find<IValve>("v_KVE_VM2"));
            v_LV1.Connect(Find<IValve>("v_LV1"));
            v_LV2.Connect(Find<IValve>("v_LV2"));
            v_CO2.Connect(Find<IValve>("v_CO2"));
            v_GKV_KV.Connect(Find<IValve>("v_GKV_KV"));
            v_NE_KV.Connect(Find<IValve>("v_NE_KV"));
            v_NE_VM2.Connect(Find<IValve>("v_NE_VM2"));
            v_O2.Connect(Find<IValve>("v_O2"));
            v_QB_VTT2.Connect(Find<IValve>("v_QB_VTT2"));
            v_S1_VM1.Connect(Find<IValve>("v_S1_VM1"));
            v_S1_VTT1.Connect(Find<IValve>("v_S1_VTT1"));
            v_S2_S1.Connect(Find<IValve>("v_S2_S1"));
            v_S3_S2.Connect(Find<IValve>("v_S3_S2"));
            v_Valco6.Connect(Find<IValve>("v_Valco6"));
            v_VTT1_QB.Connect(Find<IValve>("v_VTT1_QB"));
            v_VTT1_VTT2.Connect(Find<IValve>("v_VTT1_VTT2"));
            v_VTT2_CuAg.Connect(Find<IValve>("v_VTT2_CuAg"));
            v_VTT3_NE.Connect(Find<IValve>("v_VTT3_NE"));

            #endregion Connect()ions


            #region Tag links

            #region visibility links
            // Clicking on one of these controls alternately shows or hides
            // the control stored in the Tag.
            VTC1Box.Tag = VTC1Panel;
            VTC2Box.Tag = VTC2Panel;
            VTC3Box.Tag = VTC3Panel;
            #endregion visibility links

            #region focus links
            // Clicking on one of these controls shows and shifts the focus to
            // the control stored in the Tag.
            IF1.Tag = sp_S1;
            h_VTC1.Tag = sp_VTT1;
            h_VTC2.Tag = sp_VTT2;
            h_VTC3.Tag = sp_VTT3;

            h_L1.Tag = sp_L1;
            h_L2.Tag = sp_L2;
            h_L3.Tag = sp_L3;
            h_L4.Tag = sp_L4;
            h_L5.Tag = sp_L5;
            #endregion focus links

            #region Link Label-type device state indicators to their devices
            IP_ST1_StateLabel.Tag = Find<InletPort>("IP_ST1");
            #endregion Link Label-type device state indicators to their devices

            #region Link non-Gauge value displays to underlying meter
            #endregion Link non-Gauge value displays to underlying meter

            #region Link heater indicators to heaters
            h_CuAg.Tag = Find<Heater>("h_CuAg");
            h_QB.Tag = Find<Heater>("h_QB");
            #endregion Link heater indicators to heaters

            #region Link setpoint textbox controls to controlled devices
            sp_S1.Tag = IF1.Device;
            sp_VTT1.Tag = h_VTC1.Device;
            sp_VTT2.Tag = h_VTC2.Device;
            sp_VTT3.Tag = h_VTC3.Device;

            sp_L1.Tag = h_L1.Device;
            sp_L2.Tag = h_L2.Device;
            sp_L3.Tag = h_L3.Device;
            sp_L4.Tag = h_L4.Device;
            sp_L5.Tag = h_L5.Device;
            #endregion Link setpoint textbox controls to controlled devices

            #region Link VTC indicators to VTC
            VTC1Panel.Tag = Find<VTColdfinger>("VTC1");
            VTC2Panel.Tag = Find<VTColdfinger>("VTC2");
            VTC3Panel.Tag = Find<VTColdfinger>("VTC3");
            #endregion Link VTT controls to VTT

            #region Link FTC temperature displays to FTC
            KVBox2.Tag = ts_KV_CF.Tag = Find<FTColdfinger>("ftc_KV");
            ts_VTC1_CF.Tag = Find<VTColdfinger>("VTC1").Coldfinger;
            ts_VTC2_CF.Tag = Find<VTColdfinger>("VTC2").Coldfinger;
            ts_VTC3_CF.Tag = Find<VTColdfinger>("VTC3").Coldfinger;
            #endregion Link FTC temperature displays to FTC

            #region Link FTC controls to FTC
            #endregion Link FTC controls to FTC

            #region Link LnManifold controls to LnManifold
            d_LnManifold.Tag = Find<LnManifold>("LnManifold");
            ts_LnManifold.Tag = d_LnManifold.Tag;
            // and also the LnManifold level
            #endregion Link LnManifold controls to LnManifold

            #region Link Ports to PortIndicators
            IP_ST1Box.Tag = Find<InletPort>("IP_ST1");
            #endregion Link Ports to PortIndicators

            // Link each IG Valid indicator to the its ion gauge.
            d_IGV1.Tag = (p_VM1.Device as VSPressure).p_IG;
            d_IGV2.Tag = (p_VM2.Device as VSPressure).p_IG;

            // Link each VM pressure gauge to the proper vacuum system.
            p_VM1.Tag = NamedObject.FirstOrDefault<VacuumSystem>(x => x.Pressure == p_VM1.Device);
            p_VM2.Tag = NamedObject.FirstOrDefault<VacuumSystem>(x => x.Pressure == p_VM2.Device);

            #region Link PictureBox controls to their devices

            VM1Box.Tag = Find<VacuumSystem>("VS1");
            VM2Box.Tag = Find<VacuumSystem>("VS2");

            IG1Box.Tag = d_IGV1.Tag;
            IG2Box.Tag = d_IGV2.Tag;

            HP1Box.Tag = (p_VM1.Device as VSPressure).p_HP;
            HP2Box.Tag = (p_VM2.Device as VSPressure).p_HP;

            FL1Box.Tag = Find<VacuumSystem>("VS1");
            FL2Box.Tag = Find<VacuumSystem>("VS2");

            S1Fan1.Tag = Find<OnOffDevice>("S1Fan1");
            S1Fan2.Tag = Find<OnOffDevice>("S1Fan2");

            dIF1.Tag = Find<InductionFurnace>("IF1");

            PY1.Tag = Find<Pyrometer>("PY1");
            PY2.Tag = Find<Pyrometer>("PY2");
            PYCBox.Tag = Find<Pyrometer>("PYC");

            #endregion Link PictureBox controls to their devices

            #endregion Tag links
        }

        void InitializeControlContents()
        {
            sp_S1.Text = (sp_S1.Tag as ISetpoint).Setpoint.ToString("0");
            sp_VTT1.Text = (sp_VTT1.Tag as Heater).Target.Setpoint.ToString("0");
            sp_VTT2.Text = (sp_VTT2.Tag as Heater).Target.Setpoint.ToString("0");
            sp_VTT3.Text = (sp_VTT3.Tag as Heater).Target.Setpoint.ToString("0");

            sp_L1.Text = (sp_L1.Tag as Heater).Target.Setpoint.ToString("0");
            sp_L2.Text = (sp_L2.Tag as Heater).Target.Setpoint.ToString("0");
            sp_L3.Text = (sp_L3.Tag as Heater).Target.Setpoint.ToString("0");
            sp_L4.Text = (sp_L4.Tag as Heater).Target.Setpoint.ToString("0");
            sp_L5.Text = (sp_L5.Tag as Heater).Target.Setpoint.ToString("0");
            showSampleInfo(NamedObject.FirstOrDefault<InletPort>(ip => ip.State == LinePort.States.Loaded));

            AlertRecipientsTextBox.Text = "";
            foreach (string s in HacsImplementation.AlertManager.ContactInfo.AlertRecipients)
                AlertRecipientsTextBox.Text += s + System.Environment.NewLine;

            EnableWatchdogsCheckBox.Checked = HacsImplementation.EnableWatchdogs;
            EnableAutozeroCheckBox.Checked = HacsImplementation.EnableAutozero;
        }

        void showSampleInfo(InletPort ip)
        {
            if (ip == null) return;
            HacsImplementation.SelectedInletPort = ip;
            NullSampleLabel.Text = SampleGroupBox.Text = $"{ip.Name}: {ip.SampleInfo?.ID ?? "None"}";
            showSampleInfo(ip.SampleInfo);
        }

        void showSampleInfo(SampleInfo info)
        {
            if (info == null)
            {
                NullSampleLabel.Visible = true;
                SampleGroupBox.Visible = false;
                return;
            }
            else
            {
                NullSampleLabel.Visible = false;
                SampleGroupBox.Visible = true;
            }

            ProcessDisplay.Text = (info?.Process ?? "");
            MassDisplay.Text = info.grams.ToString("0.000000");
            AliquotDisplay.Text = info.nAliquots.ToString();
            //Take_d13C_CheckBox.Checked = info.Take_d13C;
            //SulfurSuspectedCheckBox.Checked = info.SulfurSuspected;
        }
        #endregion implementation-specific

        void populateDevicePage()
        {
            DeviceSearchBox.SetWatermark("Search");
            CreateTree();
            PopulateDeviceNavPane("");
        }

        void populateProcessComboBox()
        {
            ProcessComboBox.DataSource = new BindingSource(HacsImplementation.ProcessDictionary, null);
            ProcessComboBox.DisplayMember = "Key";
            ProcessComboBox.ValueMember = "Value";
        }


        #region Indicator Highlighting

        void onValveChanged(object sender, EventArgs e)
        {
            if (!(sender is ValveIndicator vi && vi.Device is IValve v)) return;
            if (v is IXValve xv && v.ValveState == ValveStates.Unknown)
            {
                vi.BackColor = ClosedColor.BackColor.Blend(OpenedColor.BackColor,
                    (double)(xv.ClosedValue - xv.Position) / (xv.ClosedValue - xv.OpenedValue));
            }
            else
            {
                vi.BackColor = valveStateColor(vi.DisplayValue);
                vi.BackgroundImage = vi.DisplayImage(vi.DisplayValue);
                if (vi.BackgroundImage is null)
                    vi.BorderStyle = BorderStyle.FixedSingle;
                else
                    vi.BorderStyle = BorderStyle.None;
            }
        }

        Color valveStateColor(ValveStates state)
        {
            switch (state)
            {
                case ValveStates.Opened:
                    return OpenedColor.BackColor;
                case ValveStates.Closed:
                    return ClosedColor.BackColor;
                case ValveStates.Opening:
                    return OpeningColor.BackColor;
                case ValveStates.Closing:
                    return ClosingColor.BackColor;
                default:
                    return UnknownColor.BackColor;
            }
        }

        void onPressureChanged(object sender, EventArgs e)
        {
            if (!(sender is Gauge g)) return;
            if (g.Error != 0)
                g.BackColor = ErrorColor.BackColor;
            else
                g.BackColor = pressureColor(g.DisplayValue);
        }

        Color pressureColor(double p)
        {
            p = Math.Abs(p);
            if (p < 0.3) // Torr
                return HighVacuumColor.BackColor;
            else if (p >= p_Ambient.DisplayValue) // Torr
                return GaugePressureColor.BackColor;
            else
                return VacuumColor.BackColor;
        }

        void onLNLevelChanged(object sender, EventArgs e)
        {
            Gauge g = sender as Gauge; if (g == null) return;
            if (g.Error != 0)
                g.BackColor = ErrorColor.BackColor;
            else
                g.BackColor = LNLevelColor(g.DisplayValue);
            g.ForeColor = g.DeviceOn ? Color.DarkBlue : Color.Black;
        }

        Color LNLevelColor(double liters)
        {
            if (liters > 9)
                return NeutralColor.BackColor;
            else if (liters > 4)
                return WarmColor.BackColor;
            else if (liters > 0)
                return WarningColor.BackColor;
            else
                return ErrorColor.BackColor;
        }

        void onTemperatureChanged(object sender, EventArgs e)
        {
            if (sender is Gauge g)
            {
                if (g.Error != 0)
                    g.BackColor = ErrorColor.BackColor;
                else
                    g.BackColor = temperatureColor(g.DisplayValue);
                g.ForeColor = g.DeviceOn ? Color.DarkBlue : Color.Black;
            }
        }

        Color temperatureColor(double t)
        {
            if (t > 90)             // Do not touch!
                return HotColor.BackColor;
            else if (t > 40)        // Noticeably warm but not enough to cause a burn.
                return WarmColor.BackColor;
            else if (t == -999.9)
                return ErrorColor.BackColor;
            else if (t < -100)
                return ColdColor.BackColor;
            else if (t < 10)
                return CoolColor.BackColor;
            else    // between 10 and 40 C
                return NeutralColor.BackColor;
        }

        void onDynamicQuantityChanged(object sender, EventArgs e)
        {
            if (sender is Gauge g)
            {
                if (g.Error != 0)
                    g.BackColor = ErrorColor.BackColor;
                else if (g.Device is DynamicQuantity q && q.RoC != null)
                {
                    if (q.IsStable)
                        g.BackColor = HighVacuumColor.BackColor;
                    else
                        g.BackColor = GaugePressureColor.BackColor;
                }
            }
        }

        #endregion Indicator Highlighting

        // User Interface update timer service
        public static int msUITimer = 0;
        void UpdateTimer_Tick(object sender, EventArgs e)
        {
            // every 100 ms
            if (msUITimer % 100 == 0)
                updateDisplay();

            // every minute
            if (msUITimer % 60000 == 0)
                msUITimer = 0;

            msUITimer += UpdateTimer.Interval;
        }

        void decorateHeaterIndicator(Control c)
        {
            if (c is PictureBox pb && pb.Tag is IOnOff d)
                pb.BackColor = d.IsOn ? HotColor.BackColor : OffColor.BackColor;
        }

        void decorateOnOffIndicator(Control c)
        {
            if (c is PictureBox pb)
            {
                if (pb.Tag is InductionFurnace tf)
                    pb.BackColor = tf.Target.IsOn ? OnColor.BackColor : OffColor.BackColor;
                else if (pb.Tag is IOnOff d)
                    pb.BackColor = d.IsOn ? OnColor.BackColor : OffColor.BackColor;
            }
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool LockWindowUpdate(IntPtr hWndLock);
        void updateTextBox(TextBox tb, string newtext)
        {
            int newlen = newtext.Length;
            int fh = (int)tb.Font.GetHeight();
            int ch = tb.ClientSize.Height;
            int possibleLines = Math.Max(1, ch / fh);
            int extraHeight = ch - possibleLines * fh;
            Point point = new Point(fh, ch - extraHeight - fh + 1);
            int line = tb.GetLineFromCharIndex(tb.GetCharIndexFromPosition(point));
            int ss = tb.SelectionStart;
            int sl = tb.SelectionLength;

            try
            {
                LockWindowUpdate(tb.Handle);
                tb.Text = newtext;
                tb.SelectionStart = tb.GetFirstCharIndexFromLine(line);
                tb.ScrollToCaret();
                tb.SelectionStart = ss;
                tb.SelectionLength = sl;
            }
            finally { LockWindowUpdate(IntPtr.Zero); }
        }

        void updateDisplay()
        {
            debugMsg();
            errorMsg();

            #region implementation-specific

            #region ion gauge power indicator
            if (d_IGV1.Visible != (d_IGV1.Tag as IIonGauge).Valid)
                d_IGV1.Visible = (d_IGV1.Tag as IIonGauge).Valid;
            if (d_IGV2.Visible != (d_IGV2.Tag as IIonGauge).Valid)
                d_IGV2.Visible = (d_IGV2.Tag as IIonGauge).Valid;
            #endregion ion gauge power indicator

            #region Heater indicators
            // TODO these should be attached (subscribed to the (Tag'd) device StateChanged, no?
            // (would need to derive from some indicator class)
            decorateHeaterIndicator(h_QB);
            decorateHeaterIndicator(h_CuAg);
            #endregion Heater indicators

            #region Other device states

            if (tabControl1.SelectedTab == tabBackPanel)
            {
                if (HacsImplementation.SwitchBanks.Count > 0)
                    sbTextBox.Text = SB1.ToString();

                // Polling like this is (probably?) better for this one; StateChanged would happen more often
                StringBuilder sb = new StringBuilder();
                foreach (var d in HacsImplementation.Daqs.Values)
                    sb.Append(d.ToString());
                updateTextBox(ljTextBox, sb.ToString().TrimEnd());

                if (HacsImplementation.ActuatorControllers.Count > 0)
                    V_SPS.Text = AC1.Voltage.ToString("0.000");

            }

            displayLinePortState(IP_ST1_StateLabel);

            // hovered device state popup
            if (DeviceStatePopupLabel.Visible) showDeviceState();

            decorateOnOffIndicator(S1Fan1);
            decorateOnOffIndicator(S1Fan2);
            decorateOnOffIndicator(dIF1);

            PYLasers.Visible = (PY1.Tag as Pyrometer).IsOn || (PY2.Tag as Pyrometer).IsOn;

            #endregion Other device states

            #region Process data

            if (HacsImplementation.ProcessState == ProcessManager.ProcessStates.Ready)
            { if (startButton.Text != "Start") startButton.Text = "Start"; }
            else
            { if (startButton.Text != "Abort") startButton.Text = "Abort"; }
            ProcessStepLabel.Text = HacsImplementation.ProcessStep.Description;
            ProcessSubStepLabel.Text = HacsImplementation.ProcessSubStep.Description;

            ProcessTimeLabel.Text = swToString(HacsImplementation.ProcessTime);
            ProcessStepTimeLabel.Text = tsToString(HacsImplementation.ProcessStep.Elapsed);
            ProcessSubStepTimeLabel.Text = tsToString(HacsImplementation.ProcessSubStep.Elapsed);
            RunTimeLabel.Text = swToString(HacsImplementation.SystemRunTime);

            if (!pVM1Target.Focused)
                pVM1Target.Text = (VM1Box.Tag as VacuumSystem).pTarget.ToString("0.0e0");
            if (!pVM2Target.Focused)
                pVM2Target.Text = (VM2Box.Tag as VacuumSystem).pTarget.ToString("0.0e0");

            #endregion Process data

            #endregion implementation-specific
        }

        void displayLinePortState(Label linePortLabel)
        {
            Color highlight = WarningColor.BackColor;
            Color normal = ApplicationBackColor.BackColor;

            if (!(linePortLabel.Tag is LinePort linePort))
                return;

            linePortLabel.Text = linePort.State.ToString();
            if (linePort.State == LinePort.States.Complete)
                linePortLabel.BackColor = highlight;
            else
                linePortLabel.BackColor = normal;
        }

        string swToString(Stopwatch sw) =>
            tsToString(sw.Elapsed);
        string tsToString(TimeSpan ts) =>
            ts.ToString(ts.TotalDays < 1 ? @"h\:mm\:ss\.f" : @"d\ h\:mm\:ss");

        void debugMsg()
        {
            debugLabel1.Visible = !string.IsNullOrEmpty(debugLabel1.Text);
            debugLabel2.Visible = !string.IsNullOrEmpty(debugLabel2.Text);
            debugLabel3.Visible = !string.IsNullOrEmpty(debugLabel3.Text);
        }

        CachedList<Controller> controllers;
        void errorMsg()
        {

            string ErrorMsg = "";
            if (!HacsImplementation.Started) return;
            if (controllers == null) controllers = new CachedList<Controller>();
            foreach (var c in controllers)
                if (c.Disconnected)
                    ErrorMsg += $"{c.Name} ({c.SerialDevice.PortSettings.PortName}) is disconnected!\r\n";
            errorMessage.Text = ErrorMsg;

            if (string.IsNullOrWhiteSpace(HacsImplementation.LastAlertMessage) || ErrorMsg.Contains(HacsImplementation.LastAlertMessage))
                alertMessage.Text = "";
            else
                alertMessage.Text = (ErrorMsg != "" ? "   " : "") +
                    "Last Alert: " + HacsImplementation.LastAlertMessage;
        }

        #region MessageBoxes & Dialogs

        void processNotice(Notice notice)
        {
            if (notice.Text == "PlaySound")
            {
                //if (string.IsNullOrEmpty(notice.Caption))
                PlaySound();
                // else
                // play a specific sound (does nothing for now);

            }
            else   // The default behavior is to show the notice in a MessageBox
            {
                // If the notice Type is Request, the user can't access 
                // the UserInterface until this MessageBox is dismissed.
                // If it's type Tell, the user has access to the UserInterface 
                // while this MessageBox is present, but the MessageBox can 
                // become hidden behind the UserInterface or another window.
                MessageBox.Show(notice.Text, notice.Caption);
            }
        }

        // keep track of Tell notices, avoid duplicates
        List<(Thread, Notice)> Notices = new List<(Thread, Notice)>();
        public Notice NoticeHandler(Notice notice)
        {
            if (notice.NoticeType == Notice.Type.Tell)
            {
                Notices.RemoveAll(n => !n.Item1.IsAlive);       // collection maintenance
                if (Notices.Find(n => n.Item2.Text == notice.Text) != default)
                    return default;                             // already present; nothing to do

                // Spawn a thread to handle the Notice and 
                // immediately return control to the caller,
                // without waiting for the handler to finish.
                var thread = new Thread(
                    new ThreadStart(delegate { processNotice(notice); })
                ) { IsBackground = true };
                Notices.Add((thread, notice));
                thread.Start();

                return null;
            }
            else if (notice.NoticeType == Notice.Type.Request)
            {
                // NOTE: The caller is "on hold" until this method
                // returns.
                processNotice(notice);
                return null;
            }
            else if (notice.NoticeType == Notice.Type.OkCancel)
            {
                if (MessageBox.Show(notice.Text, notice.Caption,
                        MessageBoxButtons.OKCancel) == DialogResult.OK)
                    return new Notice("Ok");
                else
                    return new Notice("Cancel");
            }
            else if (notice.NoticeType == Notice.Type.Warn)
            {
                if (MessageBox.Show(notice.Text, notice.Caption,
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2) == DialogResult.OK)
                    return new Notice("Ok");
                else
                    return new Notice("Cancel");
            }
            else
            {
                return new Notice($"Unhandled NoticeType: {notice.NoticeType}");
            }
        }

        public void ShowProcessSequenceEditor(ProcessManager pm)
        {
            if (InvokeRequired)
            {
                // TODO is this ever invoked?
                Invoke(new Action(() => ShowProcessSequenceEditor(pm)));
                return;
            }
            ProcessSequenceEditor.Show(pm);
        }

        #region implementation-specific
        public bool VerifySampleInfo()
        {
            // TODO is this ever invoked?
            if (InvokeRequired)
                return (bool)Invoke(new Func<bool>(() => VerifySampleInfo()));

            bool ok = SampleInfoBox.Show(HacsImplementation) == DialogResult.OK;
            showSampleInfo(HacsImplementation.SelectedInletPort);
            return ok;
        }

        public bool VerifyRunSampleCheckList(List<string> sampleStrings, List<string> checklist)
        {
            // TODO is this ever invoked?
            if (InvokeRequired)
                return (bool)Invoke(new Func<bool>(() => VerifyRunSampleCheckList(sampleStrings, checklist)));

            return RunSampleCheckListBox.Show(sampleStrings, checklist) == DialogResult.OK;
        }
        #endregion implementation-specific

        #endregion MessageBoxes & Dialogs

        #region Sound
        void InitializeSound()
        {
            soundPlayer = new SoundPlayer(@"C:\Windows\Media\chord.wav");
            soundPlayer.Load();
        }

        public void PlaySound()
        {
            if (soundPlayer?.IsLoadCompleted ?? false)
                soundPlayer.Play();
        }

        #endregion Sound

        #region Find device linked to control

        /// <summary>
        /// Searches for a device of the specified type linked to the given control.
        /// </summary>
        /// <typeparam name="T">Typically a HacsComponent</typeparam>
        /// <param name="c">the linked control</param>
        /// <returns>the first such device, or null if none were found</returns>
        T FindDevice<T>(Control c)
        {
            if (c is IDeviceDisplay dd && dd.Device is T d) return d;
            if (c?.Tag is T d2) return d2;
            if (c?.Tag is Control c2) return FindDevice<T>(c2);
            return default;
        }

        #endregion Find device linked to control

        #region Mouse and Focus

        // Treat click in blank areas like a tab (shift focus to next control)
        void blankArea_MouseClick(object sender, MouseEventArgs e)
        { SendKeys.Send("{TAB}"); }

        void blankArea_MouseDoubleClick(object sender, MouseEventArgs e) { }

        void control_MouseHover(object sender, EventArgs e)
        {
            if (!(sender is Control c)) return;
            controlDescription.Text = c.AccessibleDescription;
            DeviceStatePopupLabel.Tag = c;
            showDeviceState();
        }

        void control_MouseLeave(object sender, EventArgs e)
        {
            hideDeviceState();
        }

        void showDeviceState()
        {
            if (!DevicePopupsCheckBox.Checked) return;
            if (!(DeviceStatePopupLabel.Tag is Control c))
                return;

            if (FindDevice<HacsComponent>(c) is NamedObject d)
                DeviceStatePopupLabel.Text = d.ToString();
            else
                DeviceStatePopupLabel.Text = c.AccessibleDescription;

            if (!string.IsNullOrEmpty(DeviceStatePopupLabel.Text))
            {
                int pointerWidth = 18;
                int pointerHeight = 24;
                int margin = 25;

                Point LabelPosition = PointToClient(MousePosition);
                LabelPosition.Offset(pointerWidth, pointerHeight);

                int dx = DeviceStatePopupLabel.Parent.ClientRectangle.Width - LabelPosition.X - DeviceStatePopupLabel.Width - margin;
                int dy = DeviceStatePopupLabel.Parent.ClientRectangle.Height - LabelPosition.Y - DeviceStatePopupLabel.Height - margin;

                if (dy > 0)
                    dy = 0;
                else if (dx < 0)
                    dy = -DeviceStatePopupLabel.Height - pointerHeight - 4;
                if (dx > 0)
                    dx = 0;

                LabelPosition.Offset(dx, dy);
                if (LabelPosition.X < 0) LabelPosition.X = 0; if (LabelPosition.Y < 0) LabelPosition.Y = 0;
                DeviceStatePopupLabel.Location = LabelPosition;
                DeviceStatePopupLabel.BringToFront();
                DeviceStatePopupLabel.Show();
            }
        }

        void hideDeviceState()
        {
            controlDescription.Text = "";
            DeviceStatePopupLabel.Tag = null;
            if (DeviceStatePopupLabel.Visible) DeviceStatePopupLabel.Hide();
        }

        void toggleLinkedControlVisibility(object sender, EventArgs e)
        {
            if (sender is Control c && c.Tag is Control lc)
                lc.Visible = !lc.Visible;
        }

        // Show and shift Focus to the control in sender.Tag.
        void jumpToLinkedControl(object sender, EventArgs e)
        {
            if (sender is Control c && c.Tag is Control lc)
            {
                lc.Show();
                Cursor.Position = lc.PointToScreen(new Point(lc.Width - 5, lc.Height / 2));
                lc.Focus();
                if (lc is TextBox) ((TextBox)lc).SelectAll();
            }
        }

        void exitKeyHandler(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter || e.KeyChar == (char)Keys.Escape)
            {
                if (e.KeyChar == (char)Keys.Escape && sender is TextBox tb && EnterTextBoxText != null)
                {
                    tb.Text = EnterTextBoxText;
                    EnterTextBoxText = null;
                }

                SendKeys.Send("{TAB}");
                e.Handled = true;
            }
        }

        void ProcessListEnterKeyHandler(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                tryToStartSelectedProcess();
                e.Handled = true;
            }
        }

        double GetNumber(string s)
        {
            try { return double.Parse(s); }
            catch { return 0; }
        }

        string EnterTextBoxText;
        void EnterTextBox(object sender, EventArgs e) =>
            EnterTextBoxText = (sender as TextBox)?.Text;

        void EnterSetpoint(object sender, EventArgs e)
        {
            if (sender is TextBox t)
            {
                EnterTextBox(sender, e);
                if (t.Tag is Heater h)
                    t.Text = h.Target.ManualMode ? $"{h.Target.Setpoint:0.00}" : $"{h.Target.Setpoint:0}";
                else if (t.Tag is MassFlowController m)
                    t.Text = $"{m.Setpoint:0.00}";
                else if (t.Tag is TubeFurnace tf)
                    t.Text = $"{tf.Setpoint:0}";
            }
        }

        void LeaveSetpoint(object sender, EventArgs e)
        {
            if (sender is TextBox tb && tb.Tag is ISetpoint sp)
            {
                double x = GetNumber(tb.Text);
                Task.Run(() => sp.SetSetpoint(x));
                if (sp is MassFlowController mfc || sp is Heater h && h.Target.ManualMode)
                    tb.Text = $"{x:0.00}";
                else
                    tb.Text = $"{x:0}";
                tb.Hide();
            }
        }

        void Leave_pVM_targetTextBox(object sender, EventArgs e)
        {
            if (sender == pVM1Target)
                (VM1Box.Tag as VacuumSystem).pTarget = double.Parse(pVM1Target.Text);
            else if (sender == pVM2Target)
                (VM2Box.Tag as VacuumSystem).pTarget = double.Parse(pVM2Target.Text);
        }

        void LeaveAlertRecipientsTextBox(object sender, EventArgs e)
        {
            HacsImplementation.AlertManager.ContactInfo.AlertRecipients.Clear();
            foreach (string line in AlertRecipientsTextBox.Lines)
                HacsImplementation.AlertManager.ContactInfo.AlertRecipients.Add(line);

        }

        #region implementation-specific
        #region Sample Info Text boxes

        int TextToInt(string s)
        {
            int i;
            try { i = int.Parse(s); }
            catch { i = 0; }
            return i;
        }

        void OneKeyTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox; if (tb == null) return;
            string valid_keys = "0123";

            if (e.KeyChar == (char)Keys.Enter || e.KeyChar == (char)Keys.Escape)
            {
                SendKeys.Send("{TAB}");
                e.Handled = true;
            }
            else if (valid_keys.Contains(e.KeyChar.ToString()))
            {
                tb.Text = e.KeyChar.ToString();
                tb.SelectAll();
                e.Handled = true;
            }
            else
                e.Handled = true;
        }

        #endregion Sample Info Text boxes
        #endregion implementation-specific

        #endregion Mouse and Focus

        #region Context Menus

        /// <summary>
        /// Save SourceControl so submenu items can find it
        /// </summary>
        /// <param name="sender"></param>
        void SaveSourceControl(object sender)
        {
            if (sender is ContextMenuStrip cms)
                cms.Tag = cms.SourceControl;
        }

        /// <summary>
        /// The Control that was used to activate a ContextMenu or MenuItem
        /// </summary>
        /// <param name="sender">the activated menu item</param>
        /// <returns>the control that activated it</returns>
        Control GetSourceControl(object sender)
        {
            if (sender is ContextMenuStrip m)
                return m.Tag as Control;      // stored there by SaveSourceControl()

            if (sender is ToolStripItem i)
            {
                if (i.OwnerItem == null)
                    return GetSourceControl(i.Owner);
                else
                    return GetSourceControl(i.OwnerItem);
            }
            return null;
        }

        #region Heater Context Menu

        void HeaterMenu_Opening(object sender, CancelEventArgs e)
        {
            e.Cancel = false;
            SaveSourceControl(sender);

            if (FindDevice<IOnOff>(GetSourceControl(sender)) is IOnOff d)
            {
                var isOn = (d is InductionFurnace tf) ? tf.Target.IsOn : d.IsOn; 
                if (isOn)
                {
                    HtrPowerMenuItem.ToolTipText = "Furnace is ON";
                    HtrPowerMenuItem.Text = "Turn Off"; ;
                }
                else
                {
                    HtrPowerMenuItem.ToolTipText = "Furnace is OFF";
                    HtrPowerMenuItem.Text = "Turn On"; ;
                }
            }
        }

        CachedList<VTColdfinger> vtcList;
        void HtrPowerMenuItem_Click(object sender, EventArgs e)
        {
            if (vtcList == null) vtcList = new CachedList<VTColdfinger>();
            if (FindDevice<IOnOff>(GetSourceControl(sender)) is IOnOff d)
            {
                // if the device is the heater of a vtc, control the vtc
                if (vtcList.Find(x => x.Heater == d) is VTColdfinger vtc)
                    d = vtc;
                Task.Run(() => d.TurnOnOff((sender as ToolStripMenuItem).Text == "Turn On"));
            }
        }

        #endregion Heater Context Menu

        #region Meter Gauge Context Menu

        void meterGaugeMenu_Opening(object sender, CancelEventArgs e)
        { SaveSourceControl(sender); }

        void ZeroNowMenuItem_Click(object sender, EventArgs e)
        {
            if (FindDevice<Meter>(GetSourceControl(sender)) is Meter m)
                Task.Run(() => m.ZeroNow());
        }

        #endregion Meter Gauge Context Menu

        #region AutoManual Context Menu

        void AutoManualMenu_Opening(object sender, CancelEventArgs e)
        {
            if (HacsImplementation.EnableWatchdogs)
                e.Cancel = true; // Menu disabled unless Watchdogs are off
            else
            {
                SaveSourceControl(sender);
                var c = GetSourceControl(sender);
                if (FindDevice<IIonGauge>(c) is IIonGauge ig)
                {
                    AutoMenuItem.Checked = ig.Auto;
                    ManualOnMenuItem.Enabled = !AutoMenuItem.Checked;
                    ManualOnMenuItem.Checked = ig.IsOn;
                }
            }
        }

        void AutoManualMenu_Closing(object sender, ToolStripDropDownClosingEventArgs e)
        {
            //if (!AutoMenuItem.Checked)
            //	e.Cancel = true;
        }

        private void AutoMenuItem_Click(object sender, EventArgs e)
        {
            if (FindDevice<IIonGauge>(GetSourceControl(sender)) is IIonGauge ig)
            {
                Task.Run(() => { ig.Auto = AutoMenuItem.Checked; });
                ManualOnMenuItem.Enabled = !AutoMenuItem.Checked;
            }
        }

        private void ManualOnMenuItem_Click(object sender, EventArgs e)
        {
            if (FindDevice<IIonGauge>(GetSourceControl(sender)) is IIonGauge ig)
            {
                Task.Run(() => { ig.TurnOnOff(ManualOnMenuItem.Checked); });
            }
        }


        #endregion AutoManual Context Menu

        #region Valve Context Menu

        void ValveMenu_Opening(object sender, CancelEventArgs e)
        {
            e.Cancel = false;
            SaveSourceControl(sender);
            if (FindDevice<IValve>(GetSourceControl(sender)) is IValve v)
            {
                valveMenu.Items.Clear();

                var mi = new ToolStripMenuItem(v.Name);
                mi.BackColor = SystemColors.ActiveCaption;
                valveMenu.Items.Add(mi);

                foreach (var opName in v.Operations)
                {
                    mi = new ToolStripMenuItem(opName);
                    mi.Click += valveMenuItem_Click;
                    valveMenu.Items.Add(mi);
                }
            }
        }

        void valveMenuItem_Click(object sender, EventArgs e)
        {
            if (FindDevice<IValve>(GetSourceControl(sender)) is IValve v)
                Task.Run(() => v.DoOperation((sender as ToolStripMenuItem).Text));
        }

        #endregion Valve Context Menu

        #region FTC Context Menu

        void FtcMenu_Opening(object sender, CancelEventArgs e)
        {
            e.Cancel = false;
            SaveSourceControl(sender);
            if (FindDevice<FTColdfinger>(GetSourceControl(sender)) is FTColdfinger ftc)
            {
                ftcMenu.Items.Clear();

                var mi = new ToolStripMenuItem(ftc.Name);
                mi.BackColor = SystemColors.ActiveCaption;
                ftcMenu.Items.Add(mi);

                foreach (var state in (FTColdfinger.TargetStates[])Enum.GetValues(typeof(FTColdfinger.TargetStates)))
                {
                    mi = new ToolStripMenuItem(state.ToString()) { Tag = state };
                    mi.CheckState = ftc.TargetState == state ? CheckState.Checked : CheckState.Unchecked;
                    mi.Click += FtcMenuItem_Click;
                    ftcMenu.Items.Add(mi);
                }
            }
        }

        void FtcMenuItem_Click(object sender, EventArgs e)
        {
            if (FindDevice<FTColdfinger>(GetSourceControl(sender)) is FTColdfinger ftc)
            {
                var state = (FTColdfinger.TargetStates)(sender as ToolStripMenuItem).Tag;
                Task.Run(() => ftc.EnsureState(state));
            }
        }

        #endregion FTC Context Menu

        #region LnManifold Context Menu

        void LnManifoldMenu_Opening(object sender, CancelEventArgs e)
        {
            SaveSourceControl(sender);
            if (FindDevice<LnManifold>(GetSourceControl(sender)) is LnManifold d)
                LnManifoldTurnOnOffMenuItem.Text = d.StayingActive ? "Turn Off" : "Turn On";
        }

        void LnManifoldTurnOnOffMenuItem_Click(object sender, EventArgs e)
        {
            if (FindDevice<LnManifold>(GetSourceControl(sender)) is LnManifold d)
                d.TurnOnOff(LnManifoldTurnOnOffMenuItem.Text == "Turn On");
        }

        void LnManifoldFillNowMenuItem_Click(object sender, EventArgs e)
        {
            if (FindDevice<LnManifold>(GetSourceControl(sender)) is LnManifold d)
            {
                Task.Run(() =>
                {
                    d.StayActive();
                    d.ForceFill();
                });
            }
        }

        #endregion LnManifold Context Menu

        #region VTC Context Menu

        void VtcMenu_Opening(object sender, CancelEventArgs e)
        {
            e.Cancel = false;
            SaveSourceControl(sender);
            if (FindDevice<VTColdfinger>(GetSourceControl(sender)) is VTColdfinger vtc)
            {
                vtcMenu.Items.Clear();

                var mi = new ToolStripMenuItem(vtc.Name);
                mi.BackColor = SystemColors.ActiveCaption;
                vtcMenu.Items.Add(mi);

                foreach (var state in (VTColdfinger.TargetStates[])Enum.GetValues(typeof(VTColdfinger.TargetStates)))
                {
                    mi = new ToolStripMenuItem(state.ToString()) { Tag = state };
                    mi.CheckState = vtc.TargetState == state ? CheckState.Checked : CheckState.Unchecked;
                    mi.Click += VtcMenuItem_Click;
                    vtcMenu.Items.Add(mi);
                }
            }
        }

        private void VtcMenuItem_Click(object sender, EventArgs e)
        {
            if (FindDevice<VTColdfinger>(GetSourceControl(sender)) is VTColdfinger ftc)
            {
                var state = (VTColdfinger.TargetStates)(sender as ToolStripMenuItem).Tag;
                Task.Run(() => ftc.EnsureState(state));
            }
        }

        #endregion VTC Context Menu

        #region OnOffDevice Context Menu
        void OnOffDeviceMenu_Opening(object sender, CancelEventArgs e)
        {
            SaveSourceControl(sender);
            if (FindDevice<IOnOff>(GetSourceControl(sender)) is IOnOff d)
                OnMenuItem.Checked = d.IsOn;
        }

        void OnMenuItem_CheckedChanged(object sender, EventArgs e)
        {
            if (FindDevice<IOnOff>(GetSourceControl(sender)) is IOnOff d)
                Task.Run(() => d.TurnOnOff(OnMenuItem.Checked));
        }



        #endregion OnOffDevice Context Menu

        #region VacuumSystem Menu

        void VacuumSystemMenu_Opening(object sender, CancelEventArgs e)
        {
            e.Cancel = false;
            SaveSourceControl(sender);
            if (FindDevice<VacuumSystem>(GetSourceControl(sender)) is VacuumSystem vs)
            {
                VacuumSystemMenu.Items.Clear();

                var mi = new ToolStripMenuItem(vs.Name);
                mi.BackColor = SystemColors.ActiveCaption;
                VacuumSystemMenu.Items.Add(mi);

                foreach (var state in (VacuumSystem.TargetStates[])Enum.GetValues(typeof(VacuumSystem.TargetStates)))
                {
                    mi = new ToolStripMenuItem(state.ToString()) { Tag = state };
                    mi.CheckState = vs.TargetState == state ? CheckState.Checked : CheckState.Unchecked;
                    mi.Click += VacuumSystemMenuItem_Click;
                    VacuumSystemMenu.Items.Add(mi);
                }
            }
        }

        void VacuumSystemMenuItem_Click(object sender, EventArgs e)
        {
            if (FindDevice<VacuumSystem>(GetSourceControl(sender)) is VacuumSystem vs)
                Task.Run(() => vs.SetTargetState((VacuumSystem.TargetStates)(sender as ToolStripMenuItem).Tag));
        }

        #endregion VacuumSystem Menu

        #region State Menus

        void LinePortStateMenu_Opening(object sender, CancelEventArgs e)
        {
            e.Cancel = false;
            SaveSourceControl(sender);
            if (FindDevice<LinePort>(GetSourceControl(sender)) is LinePort lp)
            {
                LinePortStateMenu.Items.Clear();

                var mi = new ToolStripMenuItem(lp.Name);
                mi.BackColor = SystemColors.ActiveCaption;
                LinePortStateMenu.Items.Add(mi);

                foreach (var state in (LinePort.States[])Enum.GetValues(typeof(LinePort.States)))
                {
                    mi = new ToolStripMenuItem(state.ToString()) { Tag = state };
                    mi.CheckState = lp.State == state ? CheckState.Checked : CheckState.Unchecked;
                    mi.Click += LinePortStateMenuItem_Click;
                    LinePortStateMenu.Items.Add(mi);
                }
                if (lp is InletPort ip)
                    showSampleInfo(ip);
            }
        }

        void LinePortStateMenuItem_Click(object sender, EventArgs e)
        {

        }

        #endregion State Menus

        #endregion Context Menus

        #region Other user inputs

        void closeButton_Click(object sender, EventArgs e)
        { Close(); }

        void startButton_Click(object sender, EventArgs e)
        {
            if (startButton.Text == "Start")
                tryToStartSelectedProcess();
            else
                HacsImplementation.AbortRunningProcess();
            ProcessComboBox.Focus();
        }

        void AlertTestButton_Click(object sender, EventArgs e)
        {
            HacsImplementation.Alert("Alert Test", "Alert Test");
        }

        void tryToStartSelectedProcess()
        {
            var processName = ((KeyValuePair<string, ThreadStart>)
                ProcessComboBox.SelectedItem).Key;
            Task.Run(() => { HacsImplementation.RunProcess(processName); });
        }

        void valveDoubleClick(object sender, EventArgs e)
        {
            var vi = sender as ValveIndicator; if (vi == null) return;
            var v = vi.Device as IValve; if (v == null) return;
            switch (v.ValveState)
            {
                case ValveStates.Closed:
                    Task.Run(() => v.Open());
                    break;
                case ValveStates.Opened:
                case ValveStates.Unknown:
                    Task.Run(() => v.Close());
                    break;
                case ValveStates.Closing:
                case ValveStates.Opening:
                    Task.Run(() => v.DoOperation("Stop"));  // does nothing if Stop Operation is not available
                    break;
                default:
                    break;
            }
        }

        void InletPort_Click(object sender, EventArgs e)
        {
            if (sender is PictureBox p && p.Tag is InletPort ip)
                showSampleInfo(ip);
        }

        private void InletPort_DoubleClick(object sender, EventArgs e)
        {
            if (sender is PictureBox p && p.Tag is InletPort ip)
            {
                showSampleInfo(ip);
                if (SampleInfoBox.Show(HacsImplementation) == DialogResult.OK)
                    showSampleInfo(ip);
            }
        }

        private void VacuumSystemPictureBox_DoubleClick(object sender, EventArgs e)
        {
            if (FindDevice<VacuumSystem>((Control)sender) is VacuumSystem vs)
                Task.Run(() =>
                {
                    if (vs.TargetState == VacuumSystem.TargetStates.Isolate)
                        vs.TargetState = VacuumSystem.TargetStates.Evacuate;
                    else
                        vs.TargetState = VacuumSystem.TargetStates.Isolate;
                });
        }

        #region implementation-specific

        private void PyrometerDoubleClick(object sender, EventArgs e)
        {
            if ((sender as Control).Tag is Pyrometer d)
                Task.Run(() => d.TurnOnOff(!d.IsOn));
        }

        void ClipPressure(bool YesNo)
        {
            if (YesNo)
            {
                p_Spike.Minimum = 0; p_Spike.ClipMinimum = true;
                p_VTT1.Minimum = 0; p_VTT1.ClipMinimum = true;
                p_VTT2.Minimum = 0; p_VTT2.ClipMinimum = true;
                p_VTT3.Minimum = 0; p_VTT3.ClipMinimum = true;
                p_KV.Minimum = 0; p_KV.ClipMinimum = true;
            }
            else
            {
                p_Spike.ClipMinimum = false;
                p_VTT1.ClipMinimum = false;
                p_VTT2.ClipMinimum = false;
                p_VTT3.ClipMinimum = false;
                p_KV.ClipMinimum = false;
            }
        }
        #endregion implementation-specific

        void ClipPressureCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            ClipPressure(ClipPressureCheckBox.Checked);
        }

        #region implementation-specific
        void ClipTemperature(bool clip)
        {
            if (clip)
            {
                double lnbp = -195.8;
                ts_LnManifold.Minimum = lnbp; ts_LnManifold.ClipMinimum = true;
                ts_LnOverflow.Minimum = lnbp; ts_LnOverflow.ClipMinimum = true;
                ts_VTC1_CF.Minimum = lnbp; ts_VTC1_CF.ClipMinimum = true;
                ts_VTC2_CF.Minimum = lnbp; ts_VTC2_CF.ClipMinimum = true;
                ts_VTC3_CF.Minimum = lnbp; ts_VTC3_CF.ClipMinimum = true;
                ts_KV_CF.Minimum = lnbp; ts_KV_CF.ClipMinimum = true;
            }
            else
            {
                ts_LnManifold.ClipMinimum = false;
                ts_LnOverflow.ClipMinimum = false;
                ts_VTC1_CF.ClipMinimum = false;
                ts_VTC2_CF.ClipMinimum = false;
                ts_VTC3_CF.ClipMinimum = false;
                ts_KV_CF.ClipMinimum = false;
            }
        }
        #endregion implementation-specific

        void ClipTemperatureCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            ClipTemperature(ClipTemperatureCheckBox.Checked);
        }

        void color_Click(object sender, EventArgs e)
        {
            Control c = sender as Control; if (c == null) return;
            colorDialog1.Color = c.BackColor;
            colorDialog1.AnyColor = true;
            colorDialog1.FullOpen = true;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                c.BackColor = colorDialog1.Color;
                if (c == ApplicationBackColor)
                {
                    this.BackColor = c.BackColor;
                    statusStrip1.BackColor = c.BackColor;
                    tabControlPanel.BackColor = c.BackColor;
                    mainPanel.BackColor = c.BackColor;
                    tabBackPanel.BackColor = c.BackColor;
                    tabSettings.BackColor = c.BackColor;
                    tabDeviceSettings.BackColor = c.BackColor;
                }
            }
        }

        void alertMessage_Click(object sender, EventArgs e)
        { HacsImplementation.AlertManager.clearLastAlertMessage(); }

        #region implementation-specific
        void EnableWatchdogsCheckBox_CheckedChanged(object sender, EventArgs e)
        { HacsImplementation.EnableWatchdogs = EnableWatchdogsCheckBox.Checked; }

        void EnableAutozeroCheckBox_CheckedChanged(object sender, EventArgs e)
        { HacsImplementation.EnableAutozero = EnableAutozeroCheckBox.Checked; }
        #endregion implementation-specific

        List<KeyValuePair<string, object>> DeviceList(string categoryName)
        {
            PropertyInfo categoryPropertyInfo = HacsImplementation.GetType().GetProperty(categoryName);
            Type systemComponentsPropertyType = categoryPropertyInfo.PropertyType;
            object systemComponentsProperty = categoryPropertyInfo.GetValue(HacsImplementation);

            var deviceList = new List<KeyValuePair<string, object>>();
            if (typeof(IDictionary).IsAssignableFrom(systemComponentsPropertyType))  // this systemComponentsField is a list
            {
                foreach (object device in (systemComponentsProperty as IDictionary).Values)
                {
                    try
                    {
                        string name = (string)device.GetType().GetProperty("Name").GetValue(device, null);
                        var kvp = new KeyValuePair<string, object>(name, device);
                        deviceList.Add(kvp);
                    }
                    catch { /* ignore it if it doesn't have a name */ }
                }
            }
            return deviceList;
        }

        void CreateTree()
        {
            List<string> SystemComponentsFilter = new List<string>
            {
                "ProcessSequences",
                "Samples"
            };

            PropertyInfo[] syscomps = (PropertyInfo[])(HacsImplementation.GetType().GetProperties().Clone());
            List<string> cats = new List<string>();
            foreach (PropertyInfo pi in syscomps)
            {
                if (!typeof(IDictionary).IsAssignableFrom(pi.PropertyType))
                    continue;
                if (SystemComponentsFilter.Contains(pi.Name))
                    continue;
                cats.Add(pi.Name);
            }

            foreach (string category in cats)
            {
                TreeNode c = new TreeNode(category);
                foreach (var device in DeviceList(category))
                {
                    TreeNode d = new TreeNode(device.Key)
                    {
                        Tag = device.Value
                    };
                    c.Nodes.Add(d);
                }
                if (c.Nodes.Count > 0)
                {
                    DeviceTree.Nodes.Add(c);
                }
            }
        }

        void PopulateDeviceNavPane(string search)
        {
            DeviceNavTree.ShowLines = false;
            DeviceNavTree.Nodes.Clear();

            int counter = 0;
            foreach (TreeNode c in DeviceTree.Nodes)
            {
                List<TreeNode> nodes = new List<TreeNode>();
                foreach (TreeNode d in c.Nodes)
                {
                    if (d.Text.ToLower().Contains(search.ToLower()))
                        nodes.Add(d);
                }
                if (nodes.Count > 0)
                {
                    DeviceNavTree.Nodes.Add(c.Text);
                    DeviceNavTree.Nodes[counter].Nodes.AddRange(nodes.ToArray());
                    counter++;
                }
            }
            if (search != "")
                DeviceNavTree.ExpandAll();
        }

        private void DeviceNavTree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            SettingsPanel.SuspendLayout();
            SettingsPanel.Controls.Clear();
            TreeNode n = (sender as TreeView).SelectedNode;
            if (n != null)
            {
                object o = n.Tag;
                if (o != null)
                {
                    DeviceLabel.Text = n.Text;
                    separator1.Visible = true;
                    PopulateControl(SettingsPanel, new SettingNode(o));
                    SettingsPanel.Visible = true;
                }
                else
                {
                    DeviceLabel.Text = "";
                    separator1.Visible = false;
                    SettingsPanel.Visible = false;
                }
            }
            SettingsPanel.ResumeLayout();
        }

        private void DeviceSearchBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                e.Handled = true;
                return;
            }

            PopulateDeviceNavPane((sender as TextBox).Text);
        }

        int calculateNextHeight(Control c)
        {
            int y = c is GroupBox ? 20 : 5;
            foreach (Control subc in c.Controls)
            {
                if (subc is Label)
                    y += subc.Height + 12;
                else if (subc is GroupBox)
                    y += calculateNextHeight(subc) + 18;
            }
            return y;
        }

        void PopulateControl(Control control, SettingNode node)
        {
            //int nameWidth = (int)(0.5 * control.Width);
            int gbPad = 9;
            int hPad = control is GroupBox ? 6 : 15;
            int vPad = control is GroupBox ? 20 : 5;
            ///int valueWidth = control.Width - nameWidth - 2 * hPad;
            int y = calculateNextHeight(control);

            Point location = new Point(hPad, y);

            Leaf leaf = node as Leaf;

            if (leaf == null)
            {
                GroupBox groupBox = null;
                if (node.IsNamed && node.HasSiblings)
                {
                    groupBox = new GroupBox
                    {
                        Text = node.Name,
                        Location = new Point(gbPad, location.Y),
                        Width = control.Width - 2 * gbPad,
                        Height = 20,
                        AutoSize = true
                    };
                    groupBox.SuspendLayout();
                    control.Controls.Add(groupBox);
                    control = groupBox;
                }

                foreach (SettingNode sn in node.Children)
                    PopulateControl(control, sn);

                groupBox?.ResumeLayout();
                return;
            }

            Label Name = new Label
            {
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = true,
                MinimumSize = new Size(80, 18),
                Text = node.Name,
                Location = location
            };
            control.Controls.Add(Name);

            Control valueControl;
            if (leaf.Type == typeof(bool) || leaf.Type.IsEnum)
            {
                location.Offset(Name.Width, -1);
                valueControl = new ComboBox();
                ComboBox comboBox = valueControl as ComboBox;
                comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBox.FormattingEnabled = true;
                if (leaf.Type == typeof(bool))
                {
                    comboBox.Items.Add("No");
                    comboBox.Items.Add("Yes");
                    comboBox.SelectedIndex = (bool)leaf.Value ? 1 : 0;
                }
                else if (leaf.Type.IsEnum)
                {
                    foreach (object o in Enum.GetValues(leaf.Type))
                        comboBox.Items.Add(o);
                    comboBox.SelectedItem = leaf.Value;
                }
            }
            else
            {
                location.Offset(Name.Width, 0);
                valueControl = new TextBox
                {
                    Text = leaf.Value.ToString()
                };
                valueControl.KeyPress += new KeyPressEventHandler(exitKeyHandler);
            }

            valueControl.Tag = node;
            valueControl.Location = location;
            valueControl.Width = control.Width - Name.Width - 2 * hPad;
            valueControl.Leave += new EventHandler(UpdateSetting);
            control.Controls.Add(valueControl);
        }

        void UpdateSetting(object sender, EventArgs e)
        {
            Leaf sn = (sender as Control).Tag as Leaf;
            if (sn == null)
                return;
            sn.SetValue((sender as Control).Text);
        }

        #endregion Other user inputs

        protected override void OnResizeBegin(EventArgs e)
        {
            //tabControl1.SuspendLayout();
            base.OnResizeBegin(e);
        }

        protected override void OnResizeEnd(EventArgs e)
        {
            //tabControl1.ResumeLayout();
            base.OnResizeEnd(e);
        }

        private void vacuumSystem_DoubleClick(object sender, EventArgs e)
        {
            var c = sender as Control; if (c == null) return;
            var vs = c.Tag as VacuumSystem; if (vs == null) return;
            if (vs.TargetState == VacuumSystem.TargetStates.Isolate)
                Task.Run(() => vs.Evacuate());
            else
                Task.Run(() => vs.Isolate());
        }

        private void OnOffDevice_DoubleClick(object sender, EventArgs e)
        {
            var c = sender as Control; if (c == null) return;
            if (c.Tag is InductionFurnace tf)
                Task.Run(() => tf.TurnOnOff(!tf.Target.IsOn));
            else if (c.Tag is OnOffDevice d)
                Task.Run(() => d.TurnOnOff(!d.IsOn));
        }
    }
}
