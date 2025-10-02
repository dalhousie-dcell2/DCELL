namespace ApplicationNamespace
{
	partial class UserInterface {
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing) {
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserInterface));
            ApplicationNamespace.Properties.Settings settings1 = new ApplicationNamespace.Properties.Settings();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.valveMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.sp_S1 = new System.Windows.Forms.TextBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.alertMessage = new System.Windows.Forms.ToolStripStatusLabel();
            this.errorMessage = new System.Windows.Forms.ToolStripStatusLabel();
            this.controlDescription = new System.Windows.Forms.ToolStripStatusLabel();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.SpikeBox = new System.Windows.Forms.PictureBox();
            this.HP1Box = new System.Windows.Forms.PictureBox();
            this.meterDisplayMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.meterZeroNowMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.d_IGV1 = new System.Windows.Forms.Label();
            this.p_VM1 = new HACS.WinForms.Gauge();
            this.IG1Box = new System.Windows.Forms.PictureBox();
            this.AutoManualMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.AutoMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ManualOnMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.v_CT_flow = new HACS.WinForms.ValveIndicator();
            this.sp_L5 = new System.Windows.Forms.TextBox();
            this.h_L5 = new HACS.WinForms.Gauge();
            this.sp_L4 = new System.Windows.Forms.TextBox();
            this.h_L4 = new HACS.WinForms.Gauge();
            this.sp_L3 = new System.Windows.Forms.TextBox();
            this.h_L3 = new HACS.WinForms.Gauge();
            this.sp_L2 = new System.Windows.Forms.TextBox();
            this.h_L2 = new HACS.WinForms.Gauge();
            this.sp_L1 = new System.Windows.Forms.TextBox();
            this.h_L1 = new HACS.WinForms.Gauge();
            this.p_Spike = new HACS.WinForms.Gauge();
            this.mvCO2 = new System.Windows.Forms.PictureBox();
            this.vCO2Shutoff = new System.Windows.Forms.PictureBox();
            this.VTT3Box = new System.Windows.Forms.PictureBox();
            this.VTT2Box = new System.Windows.Forms.PictureBox();
            this.VTT1Box = new System.Windows.Forms.PictureBox();
            this.KVBox2 = new System.Windows.Forms.PictureBox();
            this.ftcMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.HP2Box = new System.Windows.Forms.PictureBox();
            this.dIF1 = new System.Windows.Forms.PictureBox();
            this.OnOffMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.OnMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.IG2Box = new System.Windows.Forms.PictureBox();
            this.PY2 = new System.Windows.Forms.PictureBox();
            this.PYLasers = new System.Windows.Forms.PictureBox();
            this.IP_ST1_StateLabel = new System.Windows.Forms.Label();
            this.LinePortStateMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.LinePortStateMenuTitle = new System.Windows.Forms.ToolStripMenuItem();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.NullSampleLabel = new System.Windows.Forms.Label();
            this.SampleGroupBox = new HACS.WinForms.CustomGroupBox();
            this.label45 = new System.Windows.Forms.Label();
            this.AliquotDisplay = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.ProcessDisplay = new System.Windows.Forms.Label();
            this.MassDisplay = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.mvGasFlow = new System.Windows.Forms.PictureBox();
            this.ugCinKV = new HACS.WinForms.Gauge();
            this.p_VM2 = new HACS.WinForms.Gauge();
            this.PY1 = new System.Windows.Forms.PictureBox();
            this.S1Fan2 = new System.Windows.Forms.PictureBox();
            this.S1Fan1 = new System.Windows.Forms.PictureBox();
            this.h_QB = new System.Windows.Forms.PictureBox();
            this.heaterMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.HtrPowerMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.v_HV2 = new HACS.WinForms.ValveIndicator();
            this.v_LV2 = new HACS.WinForms.ValveIndicator();
            this.v_B2 = new HACS.WinForms.ValveIndicator();
            this.d_IGV2 = new System.Windows.Forms.Label();
            this.p_KV = new HACS.WinForms.Gauge();
            this.sp_VTT3 = new System.Windows.Forms.TextBox();
            this.sp_VTT2 = new System.Windows.Forms.TextBox();
            this.sp_VTT1 = new System.Windows.Forms.TextBox();
            this.h_VTC3 = new HACS.WinForms.Gauge();
            this.h_VTC2 = new HACS.WinForms.Gauge();
            this.h_VTC1 = new HACS.WinForms.Gauge();
            this.VTC3Panel = new System.Windows.Forms.Panel();
            this.ts_VTC3_wire = new HACS.WinForms.Gauge();
            this.ts_VTC3_top = new HACS.WinForms.Gauge();
            this.ts_VTC3_CF = new HACS.WinForms.Gauge();
            this.ts_KV_CF = new HACS.WinForms.Gauge();
            this.VTC2Panel = new System.Windows.Forms.Panel();
            this.ts_VTC2_wire = new HACS.WinForms.Gauge();
            this.ts_VTC2_top = new HACS.WinForms.Gauge();
            this.ts_VTC2_CF = new HACS.WinForms.Gauge();
            this.h_CuAg = new System.Windows.Forms.PictureBox();
            this.p_VTT3 = new HACS.WinForms.Gauge();
            this.VTC1Panel = new System.Windows.Forms.Panel();
            this.ts_VTC1_wire = new HACS.WinForms.Gauge();
            this.ts_VTC1_top = new HACS.WinForms.Gauge();
            this.ts_VTC1_CF = new HACS.WinForms.Gauge();
            this.p_VTT2 = new HACS.WinForms.Gauge();
            this.t_KV = new HACS.WinForms.Gauge();
            this.p_FL1 = new HACS.WinForms.Gauge();
            this.p_VTT1 = new HACS.WinForms.Gauge();
            this.IF1 = new HACS.WinForms.Gauge();
            this.v_Ar = new HACS.WinForms.ValveIndicator();
            this.v_GSM_GKV = new HACS.WinForms.ValveIndicator();
            this.v_Valco6 = new HACS.WinForms.ValveIndicator();
            this.v_CO2_GSM = new HACS.WinForms.ValveIndicator();
            this.v_CO2 = new HACS.WinForms.ValveIndicator();
            this.v_O2 = new HACS.WinForms.ValveIndicator();
            this.p_Ambient = new HACS.WinForms.Gauge();
            this.t_Ambient = new HACS.WinForms.Gauge();
            this.d_LnManifold = new System.Windows.Forms.Panel();
            this.tankMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.LnManifoldTurnOnOffMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tankFillNowMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label39 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.ts_LnManifold = new HACS.WinForms.Gauge();
            this.v_LN_VTC3 = new HACS.WinForms.ValveIndicator();
            this.v_LN_KV = new HACS.WinForms.ValveIndicator();
            this.v_LN_VTC1 = new HACS.WinForms.ValveIndicator();
            this.v_LN_VTC2 = new HACS.WinForms.ValveIndicator();
            this.debugLabel3 = new System.Windows.Forms.Label();
            this.debugLabel2 = new System.Windows.Forms.Label();
            this.debugLabel1 = new System.Windows.Forms.Label();
            this.ts_LnOverflow = new HACS.WinForms.Gauge();
            this.label7 = new System.Windows.Forms.Label();
            this.ProcessComboBox = new HACS.WinForms.CustomComboBox();
            this.RunTimeLabel = new System.Windows.Forms.Label();
            this.ProcessTimeLabel = new System.Windows.Forms.Label();
            this.ProcessStepTimeLabel = new System.Windows.Forms.Label();
            this.ProcessSubStepTimeLabel = new System.Windows.Forms.Label();
            this.ProcessSubStepLabel = new System.Windows.Forms.Label();
            this.ProcessStepLabel = new System.Windows.Forms.Label();
            this.startButton = new System.Windows.Forms.Button();
            this.v_KVE_VM2 = new HACS.WinForms.ValveIndicator();
            this.v_KV_KVE = new HACS.WinForms.ValveIndicator();
            this.v_GKV_KV = new HACS.WinForms.ValveIndicator();
            this.v_NE_KV = new HACS.WinForms.ValveIndicator();
            this.v_NE_VM2 = new HACS.WinForms.ValveIndicator();
            this.v_VTT3_NE = new HACS.WinForms.ValveIndicator();
            this.v_CuAg_VTT3 = new HACS.WinForms.ValveIndicator();
            this.v_VTT2_CuAg = new HACS.WinForms.ValveIndicator();
            this.v_QB_VTT2 = new HACS.WinForms.ValveIndicator();
            this.v_VTT1_VTT2 = new HACS.WinForms.ValveIndicator();
            this.v_VTT1_QB = new HACS.WinForms.ValveIndicator();
            this.v_S1_VTT1 = new HACS.WinForms.ValveIndicator();
            this.v_S1_VM1 = new HACS.WinForms.ValveIndicator();
            this.v_S2_S1 = new HACS.WinForms.ValveIndicator();
            this.v_S3_S2 = new HACS.WinForms.ValveIndicator();
            this.v_GSM_S3 = new HACS.WinForms.ValveIndicator();
            this.v_HV1 = new HACS.WinForms.ValveIndicator();
            this.v_B1 = new HACS.WinForms.ValveIndicator();
            this.v_LV1 = new HACS.WinForms.ValveIndicator();
            this.v_ST1 = new HACS.WinForms.ValveIndicator();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.ugCLabel = new System.Windows.Forms.Label();
            this.label66 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ArLabel1 = new System.Windows.Forms.Label();
            this.CO2Label1 = new System.Windows.Forms.Label();
            this.O2Label1 = new System.Windows.Forms.Label();
            this.S2Box = new System.Windows.Forms.PictureBox();
            this.S3Box = new System.Windows.Forms.PictureBox();
            this.d_RP1 = new System.Windows.Forms.PictureBox();
            this.VacuumSystemMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.VacuumSystemMenuTitle = new System.Windows.Forms.ToolStripMenuItem();
            this.d_TP2 = new System.Windows.Forms.PictureBox();
            this.d_TP1 = new System.Windows.Forms.PictureBox();
            this.KVEBox = new System.Windows.Forms.PictureBox();
            this.NEBox = new System.Windows.Forms.PictureBox();
            this.KVBox = new System.Windows.Forms.PictureBox();
            this.PA2Box = new System.Windows.Forms.PictureBox();
            this.PA1Box = new System.Windows.Forms.PictureBox();
            this.VTC3Box = new System.Windows.Forms.PictureBox();
            this.vtcMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.VTC2Box = new System.Windows.Forms.PictureBox();
            this.VTC1Box = new System.Windows.Forms.PictureBox();
            this.GSMBox = new System.Windows.Forms.PictureBox();
            this.PYCBox = new System.Windows.Forms.PictureBox();
            this.VM1Box = new System.Windows.Forms.PictureBox();
            this.VM2Box = new System.Windows.Forms.PictureBox();
            this.S1Box = new System.Windows.Forms.PictureBox();
            this.FL1Box = new System.Windows.Forms.PictureBox();
            this.FL2Box = new System.Windows.Forms.PictureBox();
            this.Valco6Box = new System.Windows.Forms.PictureBox();
            this.IP_ST1Box = new System.Windows.Forms.PictureBox();
            this.AlertTestButton = new System.Windows.Forms.Button();
            this.ClipPressureCheckBox = new System.Windows.Forms.CheckBox();
            this.ClipTemperatureCheckBox = new System.Windows.Forms.CheckBox();
            this.DevicePopupsCheckBox = new System.Windows.Forms.CheckBox();
            this.EnableAutozeroCheckBox = new System.Windows.Forms.CheckBox();
            this.EnableWatchdogsCheckBox = new System.Windows.Forms.CheckBox();
            this.ApplicationBackColor = new System.Windows.Forms.Label();
            this.ApplicationBackColorLabel = new System.Windows.Forms.Label();
            this.ClosedColor = new System.Windows.Forms.Label();
            this.ClosedColorLabel = new System.Windows.Forms.Label();
            this.ClosingColor = new System.Windows.Forms.Label();
            this.ClosingColorLabel = new System.Windows.Forms.Label();
            this.ColdColor = new System.Windows.Forms.Label();
            this.ColdColorLabel = new System.Windows.Forms.Label();
            this.CoolColor = new System.Windows.Forms.Label();
            this.CoolColorLabel = new System.Windows.Forms.Label();
            this.DeviceLabel = new System.Windows.Forms.Label();
            this.ErrorColor = new System.Windows.Forms.Label();
            this.ErrorColorLabel = new System.Windows.Forms.Label();
            this.GaugePressureColor = new System.Windows.Forms.Label();
            this.GaugePressureColorLabel = new System.Windows.Forms.Label();
            this.HighVacuumColor = new System.Windows.Forms.Label();
            this.HighVacuumColorLabel = new System.Windows.Forms.Label();
            this.HotColor = new System.Windows.Forms.Label();
            this.HotColorLabel = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pVM1TargetLabel = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.NeutralColor = new System.Windows.Forms.Label();
            this.NeutralColorLabel = new System.Windows.Forms.Label();
            this.OffColor = new System.Windows.Forms.Label();
            this.OffColorLabel = new System.Windows.Forms.Label();
            this.OnColor = new System.Windows.Forms.Label();
            this.OnColorLabel = new System.Windows.Forms.Label();
            this.OpenedColor = new System.Windows.Forms.Label();
            this.OpenedColorLabel = new System.Windows.Forms.Label();
            this.OpeningColor = new System.Windows.Forms.Label();
            this.OpeningColorLabel = new System.Windows.Forms.Label();
            this.separator1 = new System.Windows.Forms.Label();
            this.UnknownColor = new System.Windows.Forms.Label();
            this.UnknownColorLabel = new System.Windows.Forms.Label();
            this.V_SPS = new System.Windows.Forms.Label();
            this.VacuumColor = new System.Windows.Forms.Label();
            this.VacuumColorLabel = new System.Windows.Forms.Label();
            this.WarmColor = new System.Windows.Forms.Label();
            this.WarmColorLabel = new System.Windows.Forms.Label();
            this.WarningColor = new System.Windows.Forms.Label();
            this.WarningColorLabel = new System.Windows.Forms.Label();
            this.DevicesPanel = new System.Windows.Forms.Panel();
            this.DeviceSearchBox = new System.Windows.Forms.TextBox();
            this.DeviceNavTree = new System.Windows.Forms.TreeView();
            this.ScrollPanel = new System.Windows.Forms.Panel();
            this.SettingsPanel = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabControlPanel = new System.Windows.Forms.TabPage();
            this.tabBackPanel = new System.Windows.Forms.TabPage();
            this.sbTextBox = new System.Windows.Forms.TextBox();
            this.ljTextBox = new System.Windows.Forms.TextBox();
            this.pVM2TargetLabel = new System.Windows.Forms.Label();
            this.pVM2Target = new System.Windows.Forms.TextBox();
            this.pVM1Target = new System.Windows.Forms.TextBox();
            this.V_MainsDetect = new HACS.WinForms.Gauge();
            this.V_DC5V = new HACS.WinForms.Gauge();
            this.tabSettings = new System.Windows.Forms.TabPage();
            this.AlertRecipientsTextBox = new System.Windows.Forms.TextBox();
            this.tabDeviceSettings = new System.Windows.Forms.TabPage();
            this.UpdateTimer = new System.Windows.Forms.Timer(this.components);
            this.DeviceStatePopupLabel = new HACS.WinForms.MouseTransparentLabel();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.statusStrip1.SuspendLayout();
            this.mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SpikeBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HP1Box)).BeginInit();
            this.meterDisplayMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IG1Box)).BeginInit();
            this.AutoManualMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.v_CT_flow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mvCO2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vCO2Shutoff)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VTT3Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VTT2Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VTT1Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.KVBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HP2Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dIF1)).BeginInit();
            this.OnOffMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IG2Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PY2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PYLasers)).BeginInit();
            this.LinePortStateMenu.SuspendLayout();
            this.SampleGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mvGasFlow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PY1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.S1Fan2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.S1Fan1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.h_QB)).BeginInit();
            this.heaterMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.v_HV2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_LV2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_B2)).BeginInit();
            this.VTC3Panel.SuspendLayout();
            this.VTC2Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.h_CuAg)).BeginInit();
            this.VTC1Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.v_Ar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_GSM_GKV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_Valco6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_CO2_GSM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_CO2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_O2)).BeginInit();
            this.d_LnManifold.SuspendLayout();
            this.tankMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.v_LN_VTC3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_LN_KV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_LN_VTC1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_LN_VTC2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_KVE_VM2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_KV_KVE)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_GKV_KV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_NE_KV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_NE_VM2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_VTT3_NE)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_CuAg_VTT3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_VTT2_CuAg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_QB_VTT2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_VTT1_VTT2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_VTT1_QB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_S1_VTT1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_S1_VM1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_S2_S1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_S3_S2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_GSM_S3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_HV1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_B1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_LV1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_ST1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.S2Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.S3Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.d_RP1)).BeginInit();
            this.VacuumSystemMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.d_TP2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.d_TP1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.KVEBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NEBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.KVBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PA2Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PA1Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VTC3Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VTC2Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VTC1Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GSMBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PYCBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VM1Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VM2Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.S1Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FL1Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FL2Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Valco6Box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IP_ST1Box)).BeginInit();
            this.DevicesPanel.SuspendLayout();
            this.ScrollPanel.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabControlPanel.SuspendLayout();
            this.tabBackPanel.SuspendLayout();
            this.tabSettings.SuspendLayout();
            this.tabDeviceSettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.Filter = "JPEG Files (*.jpg)|*.jpg|PNG Files (*.png)|*.png|BMP Files (*.bmp)|*.bmp|All file" +
    "s (*.*)|*.*";
            this.openFileDialog1.Tag = "";
            this.openFileDialog1.Title = "Select a picture file";
            // 
            // colorDialog1
            // 
            this.colorDialog1.Tag = "";
            // 
            // valveMenu
            // 
            this.valveMenu.Name = "valveContextMenu";
            this.valveMenu.ShowImageMargin = false;
            this.valveMenu.Size = new System.Drawing.Size(36, 4);
            this.valveMenu.Tag = "";
            this.valveMenu.Opening += new System.ComponentModel.CancelEventHandler(this.ValveMenu_Opening);
            // 
            // sp_S1
            // 
            this.sp_S1.AccessibleDescription = "S1 furnace setpoint";
            this.sp_S1.AccessibleName = "";
            this.sp_S1.Location = new System.Drawing.Point(226, 373);
            this.sp_S1.Name = "sp_S1";
            this.sp_S1.Size = new System.Drawing.Size(46, 20);
            this.sp_S1.TabIndex = 65;
            this.sp_S1.TabStop = false;
            this.sp_S1.Tag = "";
            this.sp_S1.Text = "200";
            this.sp_S1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.sp_S1.Visible = false;
            this.sp_S1.Enter += new System.EventHandler(this.EnterSetpoint);
            this.sp_S1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.exitKeyHandler);
            this.sp_S1.Leave += new System.EventHandler(this.LeaveSetpoint);
            this.sp_S1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.Transparent;
            this.statusStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.statusStrip1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.alertMessage,
            this.errorMessage,
            this.controlDescription});
            this.statusStrip1.Location = new System.Drawing.Point(0, 727);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.statusStrip1.Size = new System.Drawing.Size(1370, 22);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 64;
            this.statusStrip1.Tag = "";
            this.statusStrip1.Text = "statusStrip1";
            // 
            // alertMessage
            // 
            this.alertMessage.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.alertMessage.Name = "alertMessage";
            this.alertMessage.Size = new System.Drawing.Size(0, 17);
            this.alertMessage.Click += new System.EventHandler(this.alertMessage_Click);
            // 
            // errorMessage
            // 
            this.errorMessage.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorMessage.Name = "errorMessage";
            this.errorMessage.Size = new System.Drawing.Size(0, 17);
            this.errorMessage.Tag = "";
            // 
            // controlDescription
            // 
            this.controlDescription.Name = "controlDescription";
            this.controlDescription.Size = new System.Drawing.Size(0, 17);
            this.controlDescription.Tag = "";
            // 
            // mainPanel
            // 
            this.mainPanel.AutoScrollMargin = new System.Drawing.Size(3, 3);
            this.mainPanel.AutoSize = true;
            this.mainPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.mainPanel.BackColor = System.Drawing.Color.Silver;
            this.mainPanel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("mainPanel.BackgroundImage")));
            this.mainPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.mainPanel.Controls.Add(this.label11);
            this.mainPanel.Controls.Add(this.label9);
            this.mainPanel.Controls.Add(this.label6);
            this.mainPanel.Controls.Add(this.p_Spike);
            this.mainPanel.Controls.Add(this.SpikeBox);
            this.mainPanel.Controls.Add(this.HP1Box);
            this.mainPanel.Controls.Add(this.d_IGV1);
            this.mainPanel.Controls.Add(this.p_VM1);
            this.mainPanel.Controls.Add(this.IG1Box);
            this.mainPanel.Controls.Add(this.v_CT_flow);
            this.mainPanel.Controls.Add(this.sp_L3);
            this.mainPanel.Controls.Add(this.h_L3);
            this.mainPanel.Controls.Add(this.sp_L2);
            this.mainPanel.Controls.Add(this.h_L2);
            this.mainPanel.Controls.Add(this.sp_L1);
            this.mainPanel.Controls.Add(this.h_L1);
            this.mainPanel.Controls.Add(this.mvCO2);
            this.mainPanel.Controls.Add(this.vCO2Shutoff);
            this.mainPanel.Controls.Add(this.VTT3Box);
            this.mainPanel.Controls.Add(this.VTT2Box);
            this.mainPanel.Controls.Add(this.VTT1Box);
            this.mainPanel.Controls.Add(this.KVBox2);
            this.mainPanel.Controls.Add(this.HP2Box);
            this.mainPanel.Controls.Add(this.dIF1);
            this.mainPanel.Controls.Add(this.IG2Box);
            this.mainPanel.Controls.Add(this.PY2);
            this.mainPanel.Controls.Add(this.PYLasers);
            this.mainPanel.Controls.Add(this.IP_ST1_StateLabel);
            this.mainPanel.Controls.Add(this.label8);
            this.mainPanel.Controls.Add(this.label5);
            this.mainPanel.Controls.Add(this.NullSampleLabel);
            this.mainPanel.Controls.Add(this.SampleGroupBox);
            this.mainPanel.Controls.Add(this.mvGasFlow);
            this.mainPanel.Controls.Add(this.ugCinKV);
            this.mainPanel.Controls.Add(this.p_VM2);
            this.mainPanel.Controls.Add(this.PY1);
            this.mainPanel.Controls.Add(this.S1Fan2);
            this.mainPanel.Controls.Add(this.S1Fan1);
            this.mainPanel.Controls.Add(this.h_QB);
            this.mainPanel.Controls.Add(this.v_HV2);
            this.mainPanel.Controls.Add(this.v_LV2);
            this.mainPanel.Controls.Add(this.v_B2);
            this.mainPanel.Controls.Add(this.d_IGV2);
            this.mainPanel.Controls.Add(this.p_KV);
            this.mainPanel.Controls.Add(this.sp_VTT3);
            this.mainPanel.Controls.Add(this.sp_VTT2);
            this.mainPanel.Controls.Add(this.sp_VTT1);
            this.mainPanel.Controls.Add(this.h_VTC3);
            this.mainPanel.Controls.Add(this.h_VTC2);
            this.mainPanel.Controls.Add(this.h_VTC1);
            this.mainPanel.Controls.Add(this.VTC3Panel);
            this.mainPanel.Controls.Add(this.ts_KV_CF);
            this.mainPanel.Controls.Add(this.VTC2Panel);
            this.mainPanel.Controls.Add(this.h_CuAg);
            this.mainPanel.Controls.Add(this.p_VTT3);
            this.mainPanel.Controls.Add(this.VTC1Panel);
            this.mainPanel.Controls.Add(this.p_VTT2);
            this.mainPanel.Controls.Add(this.t_KV);
            this.mainPanel.Controls.Add(this.p_FL1);
            this.mainPanel.Controls.Add(this.p_VTT1);
            this.mainPanel.Controls.Add(this.sp_S1);
            this.mainPanel.Controls.Add(this.IF1);
            this.mainPanel.Controls.Add(this.v_Ar);
            this.mainPanel.Controls.Add(this.v_GSM_GKV);
            this.mainPanel.Controls.Add(this.v_Valco6);
            this.mainPanel.Controls.Add(this.v_CO2_GSM);
            this.mainPanel.Controls.Add(this.v_CO2);
            this.mainPanel.Controls.Add(this.v_O2);
            this.mainPanel.Controls.Add(this.p_Ambient);
            this.mainPanel.Controls.Add(this.t_Ambient);
            this.mainPanel.Controls.Add(this.d_LnManifold);
            this.mainPanel.Controls.Add(this.debugLabel3);
            this.mainPanel.Controls.Add(this.debugLabel2);
            this.mainPanel.Controls.Add(this.debugLabel1);
            this.mainPanel.Controls.Add(this.ts_LnOverflow);
            this.mainPanel.Controls.Add(this.label7);
            this.mainPanel.Controls.Add(this.ProcessComboBox);
            this.mainPanel.Controls.Add(this.RunTimeLabel);
            this.mainPanel.Controls.Add(this.ProcessTimeLabel);
            this.mainPanel.Controls.Add(this.ProcessStepTimeLabel);
            this.mainPanel.Controls.Add(this.ProcessSubStepTimeLabel);
            this.mainPanel.Controls.Add(this.ProcessSubStepLabel);
            this.mainPanel.Controls.Add(this.ProcessStepLabel);
            this.mainPanel.Controls.Add(this.startButton);
            this.mainPanel.Controls.Add(this.v_KVE_VM2);
            this.mainPanel.Controls.Add(this.v_KV_KVE);
            this.mainPanel.Controls.Add(this.v_GKV_KV);
            this.mainPanel.Controls.Add(this.v_NE_KV);
            this.mainPanel.Controls.Add(this.v_NE_VM2);
            this.mainPanel.Controls.Add(this.v_VTT3_NE);
            this.mainPanel.Controls.Add(this.v_CuAg_VTT3);
            this.mainPanel.Controls.Add(this.v_VTT2_CuAg);
            this.mainPanel.Controls.Add(this.v_QB_VTT2);
            this.mainPanel.Controls.Add(this.v_VTT1_VTT2);
            this.mainPanel.Controls.Add(this.v_VTT1_QB);
            this.mainPanel.Controls.Add(this.v_S1_VTT1);
            this.mainPanel.Controls.Add(this.v_S1_VM1);
            this.mainPanel.Controls.Add(this.v_S2_S1);
            this.mainPanel.Controls.Add(this.v_S3_S2);
            this.mainPanel.Controls.Add(this.v_GSM_S3);
            this.mainPanel.Controls.Add(this.v_HV1);
            this.mainPanel.Controls.Add(this.v_B1);
            this.mainPanel.Controls.Add(this.v_LV1);
            this.mainPanel.Controls.Add(this.v_ST1);
            this.mainPanel.Controls.Add(this.label4);
            this.mainPanel.Controls.Add(this.label3);
            this.mainPanel.Controls.Add(this.ugCLabel);
            this.mainPanel.Controls.Add(this.label66);
            this.mainPanel.Controls.Add(this.label1);
            this.mainPanel.Controls.Add(this.ArLabel1);
            this.mainPanel.Controls.Add(this.CO2Label1);
            this.mainPanel.Controls.Add(this.O2Label1);
            this.mainPanel.Controls.Add(this.S2Box);
            this.mainPanel.Controls.Add(this.S3Box);
            this.mainPanel.Controls.Add(this.d_RP1);
            this.mainPanel.Controls.Add(this.d_TP2);
            this.mainPanel.Controls.Add(this.d_TP1);
            this.mainPanel.Controls.Add(this.KVEBox);
            this.mainPanel.Controls.Add(this.NEBox);
            this.mainPanel.Controls.Add(this.KVBox);
            this.mainPanel.Controls.Add(this.PA2Box);
            this.mainPanel.Controls.Add(this.PA1Box);
            this.mainPanel.Controls.Add(this.VTC3Box);
            this.mainPanel.Controls.Add(this.VTC2Box);
            this.mainPanel.Controls.Add(this.VTC1Box);
            this.mainPanel.Controls.Add(this.GSMBox);
            this.mainPanel.Controls.Add(this.PYCBox);
            this.mainPanel.Controls.Add(this.VM1Box);
            this.mainPanel.Controls.Add(this.VM2Box);
            this.mainPanel.Controls.Add(this.S1Box);
            this.mainPanel.Controls.Add(this.FL1Box);
            this.mainPanel.Controls.Add(this.FL2Box);
            this.mainPanel.Controls.Add(this.Valco6Box);
            this.mainPanel.Controls.Add(this.IP_ST1Box);
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Margin = new System.Windows.Forms.Padding(0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(839, 525);
            this.mainPanel.TabIndex = 65;
            this.mainPanel.Tag = "";
            this.mainPanel.MouseClick += new System.Windows.Forms.MouseEventHandler(this.blankArea_MouseClick);
            this.mainPanel.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.blankArea_MouseDoubleClick);
            // 
            // SpikeBox
            // 
            this.SpikeBox.AccessibleDescription = "Valco6 section";
            this.SpikeBox.BackColor = System.Drawing.Color.Transparent;
            this.SpikeBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.SpikeBox.ErrorImage = null;
            this.SpikeBox.InitialImage = null;
            this.SpikeBox.Location = new System.Drawing.Point(47, 293);
            this.SpikeBox.Name = "SpikeBox";
            this.SpikeBox.Size = new System.Drawing.Size(45, 33);
            this.SpikeBox.TabIndex = 564;
            this.SpikeBox.TabStop = false;
            // 
            // HP1Box
            // 
            this.HP1Box.AccessibleDescription = "HP gauge 1";
            this.HP1Box.BackColor = System.Drawing.Color.Transparent;
            this.HP1Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.HP1Box.ContextMenuStrip = this.meterDisplayMenu;
            this.HP1Box.ErrorImage = null;
            this.HP1Box.InitialImage = null;
            this.HP1Box.Location = new System.Drawing.Point(272, 221);
            this.HP1Box.Name = "HP1Box";
            this.HP1Box.Size = new System.Drawing.Size(19, 16);
            this.HP1Box.TabIndex = 592;
            this.HP1Box.TabStop = false;
            this.HP1Box.DoubleClick += new System.EventHandler(this.vacuumSystem_DoubleClick);
            this.HP1Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.HP1Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // meterDisplayMenu
            // 
            this.meterDisplayMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.meterZeroNowMenuItem});
            this.meterDisplayMenu.Name = "meterGaugeMenu";
            this.meterDisplayMenu.ShowImageMargin = false;
            this.meterDisplayMenu.Size = new System.Drawing.Size(102, 26);
            this.meterDisplayMenu.Opening += new System.ComponentModel.CancelEventHandler(this.meterGaugeMenu_Opening);
            // 
            // meterZeroNowMenuItem
            // 
            this.meterZeroNowMenuItem.Name = "meterZeroNowMenuItem";
            this.meterZeroNowMenuItem.Size = new System.Drawing.Size(101, 22);
            this.meterZeroNowMenuItem.Text = "Zero Now";
            this.meterZeroNowMenuItem.Click += new System.EventHandler(this.ZeroNowMenuItem_Click);
            // 
            // d_IGV1
            // 
            this.d_IGV1.AccessibleDescription = "Ion gauge 1 valid";
            this.d_IGV1.BackColor = System.Drawing.Color.Transparent;
            this.d_IGV1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.d_IGV1.Location = new System.Drawing.Point(256, 163);
            this.d_IGV1.Margin = new System.Windows.Forms.Padding(0);
            this.d_IGV1.Name = "d_IGV1";
            this.d_IGV1.Size = new System.Drawing.Size(21, 13);
            this.d_IGV1.TabIndex = 128;
            this.d_IGV1.Text = "ion";
            this.d_IGV1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.d_IGV1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.d_IGV1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // p_VM1
            // 
            this.p_VM1.AccessibleDescription = "Vacuum manifold 1 pressure";
            this.p_VM1.AccessibleName = "";
            this.p_VM1.BackColor = System.Drawing.Color.Silver;
            this.p_VM1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.p_VM1.ClipMaximum = false;
            this.p_VM1.ClipMinimum = false;
            this.p_VM1.Device = null;
            this.p_VM1.DeviceOn = false;
            this.p_VM1.DeviceState = null;
            this.p_VM1.DisplayFormat = "0.0e0";
            this.p_VM1.Error = 0;
            this.p_VM1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_VM1.LinkedControl = null;
            this.p_VM1.Location = new System.Drawing.Point(215, 176);
            this.p_VM1.Maximum = 10D;
            this.p_VM1.Minimum = 0D;
            this.p_VM1.Name = "p_VM1";
            this.p_VM1.OverRange = false;
            this.p_VM1.Prefix = null;
            this.p_VM1.SignificantDigits = 2;
            this.p_VM1.Size = new System.Drawing.Size(58, 24);
            this.p_VM1.Suffix = null;
            this.p_VM1.TabIndex = 577;
            this.p_VM1.Tag = "";
            this.p_VM1.Text = "0.0e0";
            this.p_VM1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.p_VM1.UnderRange = false;
            this.p_VM1.Decorate += new System.EventHandler(this.onPressureChanged);
            this.p_VM1.Click += new System.EventHandler(this.toggleLinkedControlVisibility);
            this.p_VM1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.p_VM1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // IG1Box
            // 
            this.IG1Box.AccessibleDescription = "Ion Gauge 1";
            this.IG1Box.BackColor = System.Drawing.Color.Transparent;
            this.IG1Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.IG1Box.ContextMenuStrip = this.AutoManualMenu;
            this.IG1Box.ErrorImage = null;
            this.IG1Box.InitialImage = null;
            this.IG1Box.Location = new System.Drawing.Point(272, 160);
            this.IG1Box.Name = "IG1Box";
            this.IG1Box.Size = new System.Drawing.Size(26, 36);
            this.IG1Box.TabIndex = 588;
            this.IG1Box.TabStop = false;
            this.IG1Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.IG1Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // AutoManualMenu
            // 
            this.AutoManualMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AutoMenuItem,
            this.ManualOnMenuItem});
            this.AutoManualMenu.Name = "valveContextMenu";
            this.AutoManualMenu.ShowCheckMargin = true;
            this.AutoManualMenu.ShowImageMargin = false;
            this.AutoManualMenu.Size = new System.Drawing.Size(101, 48);
            this.AutoManualMenu.Tag = "";
            this.AutoManualMenu.Closing += new System.Windows.Forms.ToolStripDropDownClosingEventHandler(this.AutoManualMenu_Closing);
            this.AutoManualMenu.Opening += new System.ComponentModel.CancelEventHandler(this.AutoManualMenu_Opening);
            // 
            // AutoMenuItem
            // 
            this.AutoMenuItem.Checked = true;
            this.AutoMenuItem.CheckOnClick = true;
            this.AutoMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.AutoMenuItem.Name = "AutoMenuItem";
            this.AutoMenuItem.Size = new System.Drawing.Size(100, 22);
            this.AutoMenuItem.Tag = "";
            this.AutoMenuItem.Text = "Auto";
            this.AutoMenuItem.ToolTipText = "Switch between automatic and manual mode";
            this.AutoMenuItem.Click += new System.EventHandler(this.AutoMenuItem_Click);
            // 
            // ManualOnMenuItem
            // 
            this.ManualOnMenuItem.Checked = true;
            this.ManualOnMenuItem.CheckOnClick = true;
            this.ManualOnMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ManualOnMenuItem.Name = "ManualOnMenuItem";
            this.ManualOnMenuItem.Size = new System.Drawing.Size(100, 22);
            this.ManualOnMenuItem.Text = "On";
            this.ManualOnMenuItem.ToolTipText = "Turn IG on or off";
            this.ManualOnMenuItem.Click += new System.EventHandler(this.ManualOnMenuItem_Click);
            // 
            // v_CT_flow
            // 
            this.v_CT_flow.AccessibleDescription = "CT flow valve";
            this.v_CT_flow.BackColor = System.Drawing.Color.DodgerBlue;
            this.v_CT_flow.BackgroundImage = global::ApplicationNamespace.Properties.Resources.FlowValveVertical;
            this.v_CT_flow.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.v_CT_flow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_CT_flow.ContextMenuStrip = this.valveMenu;
            this.v_CT_flow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_CT_flow.Device = null;
            this.v_CT_flow.ExtraResources = null;
            this.v_CT_flow.InitialImage = global::ApplicationNamespace.Properties.Resources.FlowValveVertical;
            this.v_CT_flow.Location = new System.Drawing.Point(428, 164);
            this.v_CT_flow.Name = "v_CT_flow";
            this.v_CT_flow.Size = new System.Drawing.Size(19, 19);
            this.v_CT_flow.TabIndex = 610;
            this.v_CT_flow.TabStop = false;
            this.v_CT_flow.Tag = "";
            // 
            // sp_L5
            // 
            this.sp_L5.AccessibleDescription = "Line Heater setpoint";
            this.sp_L5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sp_L5.Location = new System.Drawing.Point(428, 538);
            this.sp_L5.MaximumSize = new System.Drawing.Size(46, 20);
            this.sp_L5.MinimumSize = new System.Drawing.Size(46, 20);
            this.sp_L5.Multiline = true;
            this.sp_L5.Name = "sp_L5";
            this.sp_L5.Size = new System.Drawing.Size(46, 20);
            this.sp_L5.TabIndex = 609;
            this.sp_L5.TabStop = false;
            this.sp_L5.Tag = "";
            this.sp_L5.Text = "-110";
            this.sp_L5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.sp_L5.Visible = false;
            this.sp_L5.Enter += new System.EventHandler(this.EnterSetpoint);
            this.sp_L5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.exitKeyHandler);
            this.sp_L5.Leave += new System.EventHandler(this.LeaveSetpoint);
            this.sp_L5.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.sp_L5.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // h_L5
            // 
            this.h_L5.AccessibleDescription = "Line Heater temperature";
            this.h_L5.AccessibleName = "";
            this.h_L5.BackColor = System.Drawing.Color.Silver;
            this.h_L5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.h_L5.ClipMaximum = false;
            this.h_L5.ClipMinimum = false;
            this.h_L5.ContextMenuStrip = this.heaterMenu;
            this.h_L5.Device = null;
            this.h_L5.DeviceOn = false;
            this.h_L5.DeviceState = null;
            this.h_L5.DisplayFormat = "0.0";
            this.h_L5.Error = 0;
            this.h_L5.LinkedControl = null;
            this.h_L5.Location = new System.Drawing.Point(420, 535);
            this.h_L5.Maximum = 500D;
            this.h_L5.Minimum = -196D;
            this.h_L5.Name = "h_L5";
            this.h_L5.OverRange = false;
            this.h_L5.Prefix = null;
            this.h_L5.SignificantDigits = 3;
            this.h_L5.Size = new System.Drawing.Size(46, 20);
            this.h_L5.Suffix = null;
            this.h_L5.TabIndex = 608;
            this.h_L5.Tag = "";
            this.h_L5.Text = "0";
            this.h_L5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.h_L5.UnderRange = false;
            this.h_L5.Visible = false;
            this.h_L5.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.h_L5.Click += new System.EventHandler(this.jumpToLinkedControl);
            this.h_L5.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.h_L5.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // sp_L4
            // 
            this.sp_L4.AccessibleDescription = "Line Heater setpoint";
            this.sp_L4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sp_L4.Location = new System.Drawing.Point(319, 538);
            this.sp_L4.MaximumSize = new System.Drawing.Size(46, 20);
            this.sp_L4.MinimumSize = new System.Drawing.Size(46, 20);
            this.sp_L4.Multiline = true;
            this.sp_L4.Name = "sp_L4";
            this.sp_L4.Size = new System.Drawing.Size(46, 20);
            this.sp_L4.TabIndex = 607;
            this.sp_L4.TabStop = false;
            this.sp_L4.Tag = "";
            this.sp_L4.Text = "-110";
            this.sp_L4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.sp_L4.Visible = false;
            this.sp_L4.Enter += new System.EventHandler(this.EnterSetpoint);
            this.sp_L4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.exitKeyHandler);
            this.sp_L4.Leave += new System.EventHandler(this.LeaveSetpoint);
            this.sp_L4.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.sp_L4.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // h_L4
            // 
            this.h_L4.AccessibleDescription = "Line Heater temperature";
            this.h_L4.AccessibleName = "";
            this.h_L4.BackColor = System.Drawing.Color.Silver;
            this.h_L4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.h_L4.ClipMaximum = false;
            this.h_L4.ClipMinimum = false;
            this.h_L4.ContextMenuStrip = this.heaterMenu;
            this.h_L4.Device = null;
            this.h_L4.DeviceOn = false;
            this.h_L4.DeviceState = null;
            this.h_L4.DisplayFormat = "0.0";
            this.h_L4.Error = 0;
            this.h_L4.LinkedControl = null;
            this.h_L4.Location = new System.Drawing.Point(311, 534);
            this.h_L4.Maximum = 500D;
            this.h_L4.Minimum = -196D;
            this.h_L4.Name = "h_L4";
            this.h_L4.OverRange = false;
            this.h_L4.Prefix = null;
            this.h_L4.SignificantDigits = 3;
            this.h_L4.Size = new System.Drawing.Size(46, 20);
            this.h_L4.Suffix = null;
            this.h_L4.TabIndex = 606;
            this.h_L4.Tag = "";
            this.h_L4.Text = "0";
            this.h_L4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.h_L4.UnderRange = false;
            this.h_L4.Visible = false;
            this.h_L4.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.h_L4.Click += new System.EventHandler(this.jumpToLinkedControl);
            this.h_L4.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.h_L4.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // sp_L3
            // 
            this.sp_L3.AccessibleDescription = "Line Heater setpoint";
            this.sp_L3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sp_L3.Location = new System.Drawing.Point(402, 493);
            this.sp_L3.MaximumSize = new System.Drawing.Size(46, 20);
            this.sp_L3.MinimumSize = new System.Drawing.Size(46, 20);
            this.sp_L3.Multiline = true;
            this.sp_L3.Name = "sp_L3";
            this.sp_L3.Size = new System.Drawing.Size(46, 20);
            this.sp_L3.TabIndex = 605;
            this.sp_L3.TabStop = false;
            this.sp_L3.Tag = "";
            this.sp_L3.Text = "-110";
            this.sp_L3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.sp_L3.Visible = false;
            this.sp_L3.Enter += new System.EventHandler(this.EnterSetpoint);
            this.sp_L3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.exitKeyHandler);
            this.sp_L3.Leave += new System.EventHandler(this.LeaveSetpoint);
            this.sp_L3.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.sp_L3.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // h_L3
            // 
            this.h_L3.AccessibleDescription = "Line Heater temperature";
            this.h_L3.AccessibleName = "";
            this.h_L3.BackColor = System.Drawing.Color.Silver;
            this.h_L3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.h_L3.ClipMaximum = false;
            this.h_L3.ClipMinimum = false;
            this.h_L3.ContextMenuStrip = this.heaterMenu;
            this.h_L3.Device = null;
            this.h_L3.DeviceOn = false;
            this.h_L3.DeviceState = null;
            this.h_L3.DisplayFormat = "0.0";
            this.h_L3.Error = 0;
            this.h_L3.LinkedControl = null;
            this.h_L3.Location = new System.Drawing.Point(402, 493);
            this.h_L3.Maximum = 500D;
            this.h_L3.Minimum = -196D;
            this.h_L3.Name = "h_L3";
            this.h_L3.OverRange = false;
            this.h_L3.Prefix = null;
            this.h_L3.SignificantDigits = 3;
            this.h_L3.Size = new System.Drawing.Size(46, 20);
            this.h_L3.Suffix = null;
            this.h_L3.TabIndex = 604;
            this.h_L3.Tag = "";
            this.h_L3.Text = "0";
            this.h_L3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.h_L3.UnderRange = false;
            this.h_L3.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.h_L3.Click += new System.EventHandler(this.jumpToLinkedControl);
            this.h_L3.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.h_L3.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // sp_L2
            // 
            this.sp_L2.AccessibleDescription = "Line Heater setpoint";
            this.sp_L2.BackColor = System.Drawing.SystemColors.Window;
            this.sp_L2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sp_L2.Location = new System.Drawing.Point(402, 469);
            this.sp_L2.MaximumSize = new System.Drawing.Size(46, 20);
            this.sp_L2.MinimumSize = new System.Drawing.Size(46, 20);
            this.sp_L2.Multiline = true;
            this.sp_L2.Name = "sp_L2";
            this.sp_L2.Size = new System.Drawing.Size(46, 20);
            this.sp_L2.TabIndex = 603;
            this.sp_L2.TabStop = false;
            this.sp_L2.Tag = "";
            this.sp_L2.Text = "-110";
            this.sp_L2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.sp_L2.Visible = false;
            this.sp_L2.Enter += new System.EventHandler(this.EnterSetpoint);
            this.sp_L2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.exitKeyHandler);
            this.sp_L2.Leave += new System.EventHandler(this.LeaveSetpoint);
            this.sp_L2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.sp_L2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // h_L2
            // 
            this.h_L2.AccessibleDescription = "Line Heater temperature";
            this.h_L2.AccessibleName = "";
            this.h_L2.BackColor = System.Drawing.Color.Silver;
            this.h_L2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.h_L2.ClipMaximum = false;
            this.h_L2.ClipMinimum = false;
            this.h_L2.ContextMenuStrip = this.heaterMenu;
            this.h_L2.Device = null;
            this.h_L2.DeviceOn = false;
            this.h_L2.DeviceState = null;
            this.h_L2.DisplayFormat = "0.0";
            this.h_L2.Error = 0;
            this.h_L2.LinkedControl = null;
            this.h_L2.Location = new System.Drawing.Point(402, 469);
            this.h_L2.Maximum = 500D;
            this.h_L2.Minimum = -196D;
            this.h_L2.Name = "h_L2";
            this.h_L2.OverRange = false;
            this.h_L2.Prefix = null;
            this.h_L2.SignificantDigits = 3;
            this.h_L2.Size = new System.Drawing.Size(46, 20);
            this.h_L2.Suffix = null;
            this.h_L2.TabIndex = 602;
            this.h_L2.Tag = "";
            this.h_L2.Text = "0";
            this.h_L2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.h_L2.UnderRange = false;
            this.h_L2.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.h_L2.Click += new System.EventHandler(this.jumpToLinkedControl);
            this.h_L2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.h_L2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // sp_L1
            // 
            this.sp_L1.AccessibleDescription = "Line Heater setpoint";
            this.sp_L1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sp_L1.Location = new System.Drawing.Point(402, 446);
            this.sp_L1.MaximumSize = new System.Drawing.Size(46, 20);
            this.sp_L1.MinimumSize = new System.Drawing.Size(46, 20);
            this.sp_L1.Multiline = true;
            this.sp_L1.Name = "sp_L1";
            this.sp_L1.Size = new System.Drawing.Size(46, 20);
            this.sp_L1.TabIndex = 600;
            this.sp_L1.TabStop = false;
            this.sp_L1.Tag = "";
            this.sp_L1.Text = "-110";
            this.sp_L1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.sp_L1.Visible = false;
            this.sp_L1.Enter += new System.EventHandler(this.EnterSetpoint);
            this.sp_L1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.exitKeyHandler);
            this.sp_L1.Leave += new System.EventHandler(this.LeaveSetpoint);
            this.sp_L1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.sp_L1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // h_L1
            // 
            this.h_L1.AccessibleDescription = "Line Heater temperature";
            this.h_L1.AccessibleName = "";
            this.h_L1.BackColor = System.Drawing.Color.Silver;
            this.h_L1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.h_L1.ClipMaximum = false;
            this.h_L1.ClipMinimum = false;
            this.h_L1.ContextMenuStrip = this.heaterMenu;
            this.h_L1.Device = null;
            this.h_L1.DeviceOn = false;
            this.h_L1.DeviceState = null;
            this.h_L1.DisplayFormat = "0.0";
            this.h_L1.Error = 0;
            this.h_L1.LinkedControl = null;
            this.h_L1.Location = new System.Drawing.Point(402, 446);
            this.h_L1.Maximum = 500D;
            this.h_L1.Minimum = -196D;
            this.h_L1.Name = "h_L1";
            this.h_L1.OverRange = false;
            this.h_L1.Prefix = null;
            this.h_L1.SignificantDigits = 3;
            this.h_L1.Size = new System.Drawing.Size(46, 20);
            this.h_L1.Suffix = null;
            this.h_L1.TabIndex = 601;
            this.h_L1.Tag = "";
            this.h_L1.Text = "0";
            this.h_L1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.h_L1.UnderRange = false;
            this.h_L1.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.h_L1.Click += new System.EventHandler(this.jumpToLinkedControl);
            this.h_L1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.h_L1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // p_Spike
            // 
            this.p_Spike.AccessibleDescription = "Spike pressure";
            this.p_Spike.BackColor = System.Drawing.Color.Silver;
            this.p_Spike.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.p_Spike.ClipMaximum = false;
            this.p_Spike.ClipMinimum = false;
            this.p_Spike.ContextMenuStrip = this.meterDisplayMenu;
            this.p_Spike.Device = null;
            this.p_Spike.DeviceOn = false;
            this.p_Spike.DeviceState = null;
            this.p_Spike.DisplayFormat = "0";
            this.p_Spike.Error = 0;
            this.p_Spike.LinkedControl = null;
            this.p_Spike.Location = new System.Drawing.Point(78, 327);
            this.p_Spike.Maximum = 10D;
            this.p_Spike.Minimum = 0D;
            this.p_Spike.Name = "p_Spike";
            this.p_Spike.OverRange = false;
            this.p_Spike.Prefix = null;
            this.p_Spike.SignificantDigits = 0;
            this.p_Spike.Size = new System.Drawing.Size(51, 18);
            this.p_Spike.Suffix = null;
            this.p_Spike.TabIndex = 599;
            this.p_Spike.Tag = "";
            this.p_Spike.Text = ">1000";
            this.p_Spike.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.p_Spike.UnderRange = false;
            this.p_Spike.Decorate += new System.EventHandler(this.onPressureChanged);
            this.p_Spike.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.p_Spike.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // mvCO2
            // 
            this.mvCO2.AccessibleDescription = "Manual metering valve";
            this.mvCO2.BackColor = System.Drawing.Color.DodgerBlue;
            this.mvCO2.BackgroundImage = global::ApplicationNamespace.Properties.Resources.FlowValveVertical;
            this.mvCO2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.mvCO2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mvCO2.InitialImage = global::ApplicationNamespace.Properties.Resources.FlowValveVertical;
            this.mvCO2.Location = new System.Drawing.Point(46, 350);
            this.mvCO2.Name = "mvCO2";
            this.mvCO2.Size = new System.Drawing.Size(19, 19);
            this.mvCO2.TabIndex = 598;
            this.mvCO2.TabStop = false;
            // 
            // vCO2Shutoff
            // 
            this.vCO2Shutoff.AccessibleDescription = "Manual CO2 shutoff valve";
            this.vCO2Shutoff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(114)))), ((int)(((byte)(196)))));
            this.vCO2Shutoff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.vCO2Shutoff.Location = new System.Drawing.Point(46, 325);
            this.vCO2Shutoff.Name = "vCO2Shutoff";
            this.vCO2Shutoff.Size = new System.Drawing.Size(19, 19);
            this.vCO2Shutoff.TabIndex = 597;
            this.vCO2Shutoff.TabStop = false;
            // 
            // VTT3Box
            // 
            this.VTT3Box.AccessibleDescription = "Variable temperature trap 3";
            this.VTT3Box.BackColor = System.Drawing.Color.Transparent;
            this.VTT3Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.VTT3Box.ErrorImage = null;
            this.VTT3Box.InitialImage = null;
            this.VTT3Box.Location = new System.Drawing.Point(576, 270);
            this.VTT3Box.Name = "VTT3Box";
            this.VTT3Box.Size = new System.Drawing.Size(35, 29);
            this.VTT3Box.TabIndex = 596;
            this.VTT3Box.TabStop = false;
            this.VTT3Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.VTT3Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // VTT2Box
            // 
            this.VTT2Box.AccessibleDescription = "Variable temperature trap 2";
            this.VTT2Box.BackColor = System.Drawing.Color.Transparent;
            this.VTT2Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.VTT2Box.ErrorImage = null;
            this.VTT2Box.InitialImage = null;
            this.VTT2Box.Location = new System.Drawing.Point(420, 269);
            this.VTT2Box.Name = "VTT2Box";
            this.VTT2Box.Size = new System.Drawing.Size(61, 31);
            this.VTT2Box.TabIndex = 595;
            this.VTT2Box.TabStop = false;
            this.VTT2Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.VTT2Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // VTT1Box
            // 
            this.VTT1Box.AccessibleDescription = "Variable temperature trap 1";
            this.VTT1Box.BackColor = System.Drawing.Color.Transparent;
            this.VTT1Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.VTT1Box.ErrorImage = null;
            this.VTT1Box.InitialImage = null;
            this.VTT1Box.Location = new System.Drawing.Point(342, 269);
            this.VTT1Box.Name = "VTT1Box";
            this.VTT1Box.Size = new System.Drawing.Size(61, 31);
            this.VTT1Box.TabIndex = 594;
            this.VTT1Box.TabStop = false;
            this.VTT1Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.VTT1Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // KVBox2
            // 
            this.KVBox2.AccessibleDescription = "Known volume";
            this.KVBox2.BackColor = System.Drawing.Color.Transparent;
            this.KVBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.KVBox2.ContextMenuStrip = this.ftcMenu;
            this.KVBox2.ErrorImage = null;
            this.KVBox2.InitialImage = null;
            this.KVBox2.Location = new System.Drawing.Point(706, 298);
            this.KVBox2.Name = "KVBox2";
            this.KVBox2.Size = new System.Drawing.Size(35, 28);
            this.KVBox2.TabIndex = 562;
            this.KVBox2.TabStop = false;
            this.KVBox2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.KVBox2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ftcMenu
            // 
            this.ftcMenu.Name = "valveContextMenu";
            this.ftcMenu.ShowCheckMargin = true;
            this.ftcMenu.ShowImageMargin = false;
            this.ftcMenu.Size = new System.Drawing.Size(61, 4);
            this.ftcMenu.Tag = "";
            this.ftcMenu.Opening += new System.ComponentModel.CancelEventHandler(this.FtcMenu_Opening);
            // 
            // HP2Box
            // 
            this.HP2Box.AccessibleDescription = "HP gauge 2";
            this.HP2Box.BackColor = System.Drawing.Color.Transparent;
            this.HP2Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.HP2Box.ContextMenuStrip = this.meterDisplayMenu;
            this.HP2Box.ErrorImage = null;
            this.HP2Box.InitialImage = null;
            this.HP2Box.Location = new System.Drawing.Point(740, 221);
            this.HP2Box.Name = "HP2Box";
            this.HP2Box.Size = new System.Drawing.Size(19, 16);
            this.HP2Box.TabIndex = 593;
            this.HP2Box.TabStop = false;
            this.HP2Box.DoubleClick += new System.EventHandler(this.vacuumSystem_DoubleClick);
            this.HP2Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.HP2Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // dIF1
            // 
            this.dIF1.AccessibleDescription = "IF1 On/Off";
            this.dIF1.AccessibleName = "";
            this.dIF1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.dIF1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dIF1.ContextMenuStrip = this.OnOffMenu;
            this.dIF1.ErrorImage = null;
            this.dIF1.InitialImage = null;
            this.dIF1.Location = new System.Drawing.Point(215, 377);
            this.dIF1.Name = "dIF1";
            this.dIF1.Size = new System.Drawing.Size(12, 13);
            this.dIF1.TabIndex = 591;
            this.dIF1.TabStop = false;
            this.dIF1.Tag = "";
            this.dIF1.DoubleClick += new System.EventHandler(this.OnOffDevice_DoubleClick);
            this.dIF1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.dIF1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // OnOffMenu
            // 
            this.OnOffMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.OnMenuItem});
            this.OnOffMenu.Name = "valveContextMenu";
            this.OnOffMenu.ShowCheckMargin = true;
            this.OnOffMenu.ShowImageMargin = false;
            this.OnOffMenu.Size = new System.Drawing.Size(91, 26);
            this.OnOffMenu.Tag = "";
            this.OnOffMenu.Opening += new System.ComponentModel.CancelEventHandler(this.OnOffDeviceMenu_Opening);
            // 
            // OnMenuItem
            // 
            this.OnMenuItem.CheckOnClick = true;
            this.OnMenuItem.Name = "OnMenuItem";
            this.OnMenuItem.Size = new System.Drawing.Size(90, 22);
            this.OnMenuItem.Tag = "";
            this.OnMenuItem.Text = "On";
            this.OnMenuItem.ToolTipText = "Controls power to the device";
            this.OnMenuItem.CheckedChanged += new System.EventHandler(this.OnMenuItem_CheckedChanged);
            // 
            // IG2Box
            // 
            this.IG2Box.AccessibleDescription = "Ion Gauge 2";
            this.IG2Box.BackColor = System.Drawing.Color.Transparent;
            this.IG2Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.IG2Box.ContextMenuStrip = this.AutoManualMenu;
            this.IG2Box.ErrorImage = null;
            this.IG2Box.InitialImage = null;
            this.IG2Box.Location = new System.Drawing.Point(740, 160);
            this.IG2Box.Name = "IG2Box";
            this.IG2Box.Size = new System.Drawing.Size(26, 36);
            this.IG2Box.TabIndex = 589;
            this.IG2Box.TabStop = false;
            this.IG2Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.IG2Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // PY2
            // 
            this.PY2.AccessibleDescription = "Pyrometer2 (LowT, Right)";
            this.PY2.AccessibleName = "";
            this.PY2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.PY2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PY2.ContextMenuStrip = this.OnOffMenu;
            this.PY2.ErrorImage = null;
            this.PY2.InitialImage = null;
            this.PY2.Location = new System.Drawing.Point(235, 351);
            this.PY2.Name = "PY2";
            this.PY2.Size = new System.Drawing.Size(28, 15);
            this.PY2.TabIndex = 587;
            this.PY2.TabStop = false;
            this.PY2.Tag = "";
            this.PY2.DoubleClick += new System.EventHandler(this.PyrometerDoubleClick);
            this.PY2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.PY2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // PYLasers
            // 
            this.PYLasers.AccessibleDescription = "Pyrometer aiming lasers";
            this.PYLasers.BackColor = System.Drawing.Color.Red;
            this.PYLasers.Location = new System.Drawing.Point(263, 350);
            this.PYLasers.Name = "PYLasers";
            this.PYLasers.Size = new System.Drawing.Size(35, 2);
            this.PYLasers.TabIndex = 586;
            this.PYLasers.TabStop = false;
            this.PYLasers.Visible = false;
            // 
            // IP_ST1_StateLabel
            // 
            this.IP_ST1_StateLabel.AccessibleDescription = "ST1 inlet port state";
            this.IP_ST1_StateLabel.AccessibleName = "";
            this.IP_ST1_StateLabel.BackColor = System.Drawing.Color.Transparent;
            this.IP_ST1_StateLabel.ContextMenuStrip = this.LinePortStateMenu;
            this.IP_ST1_StateLabel.Location = new System.Drawing.Point(220, 396);
            this.IP_ST1_StateLabel.Margin = new System.Windows.Forms.Padding(0);
            this.IP_ST1_StateLabel.Name = "IP_ST1_StateLabel";
            this.IP_ST1_StateLabel.Size = new System.Drawing.Size(60, 13);
            this.IP_ST1_StateLabel.TabIndex = 342;
            this.IP_ST1_StateLabel.Text = "Loaded";
            this.IP_ST1_StateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.IP_ST1_StateLabel.Click += new System.EventHandler(this.InletPort_Click);
            this.IP_ST1_StateLabel.DoubleClick += new System.EventHandler(this.InletPort_DoubleClick);
            this.IP_ST1_StateLabel.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.IP_ST1_StateLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // LinePortStateMenu
            // 
            this.LinePortStateMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.LinePortStateMenuTitle});
            this.LinePortStateMenu.Name = "valveContextMenu";
            this.LinePortStateMenu.ShowCheckMargin = true;
            this.LinePortStateMenu.ShowImageMargin = false;
            this.LinePortStateMenu.Size = new System.Drawing.Size(97, 26);
            this.LinePortStateMenu.Tag = "";
            this.LinePortStateMenu.Opening += new System.ComponentModel.CancelEventHandler(this.LinePortStateMenu_Opening);
            // 
            // LinePortStateMenuTitle
            // 
            this.LinePortStateMenuTitle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.LinePortStateMenuTitle.Name = "LinePortStateMenuTitle";
            this.LinePortStateMenuTitle.Size = new System.Drawing.Size(96, 22);
            this.LinePortStateMenuTitle.Tag = "";
            this.LinePortStateMenuTitle.Text = "Title";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Location = new System.Drawing.Point(672, 353);
            this.label8.Margin = new System.Windows.Forms.Padding(0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(57, 13);
            this.label8.TabIndex = 585;
            this.label8.Text = "From GSM";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(90, 294);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 13);
            this.label5.TabIndex = 584;
            this.label5.Text = "To KV";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label5.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.label5.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // NullSampleLabel
            // 
            this.NullSampleLabel.AutoSize = true;
            this.NullSampleLabel.Location = new System.Drawing.Point(23, 421);
            this.NullSampleLabel.Name = "NullSampleLabel";
            this.NullSampleLabel.Size = new System.Drawing.Size(68, 13);
            this.NullSampleLabel.TabIndex = 574;
            this.NullSampleLabel.Text = "IP_S1: None";
            this.NullSampleLabel.Visible = false;
            // 
            // SampleGroupBox
            // 
            this.SampleGroupBox.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.SampleGroupBox.Controls.Add(this.label45);
            this.SampleGroupBox.Controls.Add(this.AliquotDisplay);
            this.SampleGroupBox.Controls.Add(this.label43);
            this.SampleGroupBox.Controls.Add(this.ProcessDisplay);
            this.SampleGroupBox.Controls.Add(this.MassDisplay);
            this.SampleGroupBox.Controls.Add(this.label31);
            this.SampleGroupBox.Controls.Add(this.label22);
            this.SampleGroupBox.Location = new System.Drawing.Point(14, 421);
            this.SampleGroupBox.Name = "SampleGroupBox";
            this.SampleGroupBox.Size = new System.Drawing.Size(232, 90);
            this.SampleGroupBox.TabIndex = 583;
            this.SampleGroupBox.TabStop = false;
            this.SampleGroupBox.Text = "Previous Sample";
            this.SampleGroupBox.TextAlign = HACS.WinForms.CustomGroupBox.TextAlignValue.Left;
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.BackColor = System.Drawing.Color.Transparent;
            this.label45.Location = new System.Drawing.Point(152, 21);
            this.label45.Margin = new System.Windows.Forms.Padding(0);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(13, 13);
            this.label45.TabIndex = 564;
            this.label45.Text = "g";
            // 
            // AliquotDisplay
            // 
            this.AliquotDisplay.BackColor = System.Drawing.Color.Silver;
            this.AliquotDisplay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.AliquotDisplay.Enabled = false;
            this.AliquotDisplay.Location = new System.Drawing.Point(58, 60);
            this.AliquotDisplay.Name = "AliquotDisplay";
            this.AliquotDisplay.Size = new System.Drawing.Size(20, 20);
            this.AliquotDisplay.TabIndex = 563;
            this.AliquotDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.BackColor = System.Drawing.Color.Transparent;
            this.label43.Location = new System.Drawing.Point(8, 64);
            this.label43.Margin = new System.Windows.Forms.Padding(0);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(47, 13);
            this.label43.TabIndex = 562;
            this.label43.Text = "Aliquots:";
            this.label43.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ProcessDisplay
            // 
            this.ProcessDisplay.BackColor = System.Drawing.Color.Silver;
            this.ProcessDisplay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ProcessDisplay.Enabled = false;
            this.ProcessDisplay.Location = new System.Drawing.Point(58, 40);
            this.ProcessDisplay.Name = "ProcessDisplay";
            this.ProcessDisplay.Size = new System.Drawing.Size(168, 20);
            this.ProcessDisplay.TabIndex = 561;
            this.ProcessDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MassDisplay
            // 
            this.MassDisplay.BackColor = System.Drawing.Color.Silver;
            this.MassDisplay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.MassDisplay.Enabled = false;
            this.MassDisplay.Location = new System.Drawing.Point(58, 17);
            this.MassDisplay.Name = "MassDisplay";
            this.MassDisplay.Size = new System.Drawing.Size(91, 20);
            this.MassDisplay.TabIndex = 560;
            this.MassDisplay.Text = "10000.000000";
            this.MassDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.BackColor = System.Drawing.Color.Transparent;
            this.label31.Location = new System.Drawing.Point(20, 21);
            this.label31.Margin = new System.Windows.Forms.Padding(0);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(35, 13);
            this.label31.TabIndex = 559;
            this.label31.Text = "Mass:";
            this.label31.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(7, 44);
            this.label22.Margin = new System.Windows.Forms.Padding(0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(48, 13);
            this.label22.TabIndex = 558;
            this.label22.Text = "Process:";
            // 
            // mvGasFlow
            // 
            this.mvGasFlow.AccessibleDescription = "Manual metering valve";
            this.mvGasFlow.BackColor = System.Drawing.Color.DodgerBlue;
            this.mvGasFlow.BackgroundImage = global::ApplicationNamespace.Properties.Resources.FlowValveVertical;
            this.mvGasFlow.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.mvGasFlow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mvGasFlow.InitialImage = global::ApplicationNamespace.Properties.Resources.FlowValveVertical;
            this.mvGasFlow.Location = new System.Drawing.Point(75, 186);
            this.mvGasFlow.Name = "mvGasFlow";
            this.mvGasFlow.Size = new System.Drawing.Size(19, 19);
            this.mvGasFlow.TabIndex = 581;
            this.mvGasFlow.TabStop = false;
            this.mvGasFlow.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.mvGasFlow.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ugCinKV
            // 
            this.ugCinKV.AccessibleDescription = "Micrograms of carbon in the known volume";
            this.ugCinKV.BackColor = System.Drawing.Color.Silver;
            this.ugCinKV.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ugCinKV.ClipMaximum = false;
            this.ugCinKV.ClipMinimum = false;
            this.ugCinKV.Device = null;
            this.ugCinKV.DeviceOn = false;
            this.ugCinKV.DeviceState = null;
            this.ugCinKV.DisplayFormat = "0.0";
            this.ugCinKV.Error = 0;
            this.ugCinKV.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ugCinKV.LinkedControl = null;
            this.ugCinKV.Location = new System.Drawing.Point(703, 383);
            this.ugCinKV.Maximum = 2000D;
            this.ugCinKV.Minimum = 0D;
            this.ugCinKV.Name = "ugCinKV";
            this.ugCinKV.OverRange = false;
            this.ugCinKV.Prefix = null;
            this.ugCinKV.SignificantDigits = 3;
            this.ugCinKV.Size = new System.Drawing.Size(55, 19);
            this.ugCinKV.Suffix = null;
            this.ugCinKV.TabIndex = 578;
            this.ugCinKV.Tag = "";
            this.ugCinKV.Text = "0.0";
            this.ugCinKV.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ugCinKV.UnderRange = false;
            this.ugCinKV.Decorate += new System.EventHandler(this.onDynamicQuantityChanged);
            this.ugCinKV.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ugCinKV.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // p_VM2
            // 
            this.p_VM2.AccessibleDescription = "Vacuum manifold 2 pressure";
            this.p_VM2.AccessibleName = "";
            this.p_VM2.BackColor = System.Drawing.Color.Silver;
            this.p_VM2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.p_VM2.ClipMaximum = false;
            this.p_VM2.ClipMinimum = false;
            this.p_VM2.Device = null;
            this.p_VM2.DeviceOn = false;
            this.p_VM2.DeviceState = null;
            this.p_VM2.DisplayFormat = "0.0e0";
            this.p_VM2.Error = 0;
            this.p_VM2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_VM2.LinkedControl = null;
            this.p_VM2.Location = new System.Drawing.Point(657, 176);
            this.p_VM2.Maximum = 10D;
            this.p_VM2.Minimum = 0D;
            this.p_VM2.Name = "p_VM2";
            this.p_VM2.OverRange = false;
            this.p_VM2.Prefix = null;
            this.p_VM2.SignificantDigits = 2;
            this.p_VM2.Size = new System.Drawing.Size(58, 24);
            this.p_VM2.Suffix = null;
            this.p_VM2.TabIndex = 577;
            this.p_VM2.Tag = "";
            this.p_VM2.Text = "0.0e0";
            this.p_VM2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.p_VM2.UnderRange = false;
            this.p_VM2.Decorate += new System.EventHandler(this.onPressureChanged);
            this.p_VM2.Click += new System.EventHandler(this.toggleLinkedControlVisibility);
            this.p_VM2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.p_VM2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // PY1
            // 
            this.PY1.AccessibleDescription = "Pyrometer1 (HighT, Left)";
            this.PY1.AccessibleName = "";
            this.PY1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.PY1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PY1.ContextMenuStrip = this.OnOffMenu;
            this.PY1.ErrorImage = null;
            this.PY1.InitialImage = null;
            this.PY1.Location = new System.Drawing.Point(235, 336);
            this.PY1.Name = "PY1";
            this.PY1.Size = new System.Drawing.Size(28, 15);
            this.PY1.TabIndex = 146;
            this.PY1.TabStop = false;
            this.PY1.Tag = "";
            this.PY1.DoubleClick += new System.EventHandler(this.PyrometerDoubleClick);
            this.PY1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.PY1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // S1Fan2
            // 
            this.S1Fan2.AccessibleDescription = "sapphire tube 1 fan 2";
            this.S1Fan2.AccessibleName = "";
            settings1.AppBackColor = System.Drawing.Color.Silver;
            settings1.ClipPressure = false;
            settings1.ClipTemperature = false;
            settings1.ClosedColor = System.Drawing.Color.IndianRed;
            settings1.ClosingColor = System.Drawing.Color.LightSalmon;
            settings1.ColdColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(200)))), ((int)(((byte)(254)))));
            settings1.CoolColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            settings1.DevicePopups = false;
            settings1.ErrorColor = System.Drawing.Color.Yellow;
            settings1.FormLocation = new System.Drawing.Point(0, 0);
            settings1.FormSize = new System.Drawing.Size(814, 680);
            settings1.GaugePressureColor = System.Drawing.Color.Silver;
            settings1.HighVacuumColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(226)))), ((int)(((byte)(209)))));
            settings1.HotColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(217)))), ((int)(((byte)(159)))));
            settings1.NeutralColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(221)))), ((int)(((byte)(221)))));
            settings1.OffColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            settings1.OnColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(209)))), ((int)(((byte)(159)))));
            settings1.OpenedColor = System.Drawing.Color.DarkSeaGreen;
            settings1.OpeningColor = System.Drawing.Color.PaleGreen;
            settings1.SettingsKey = "";
            settings1.UnknownColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(179)))), ((int)(((byte)(179)))));
            settings1.VacuumColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(185)))));
            settings1.WarmColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(213)))), ((int)(((byte)(182)))));
            settings1.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(160)))));
            this.S1Fan2.BackColor = settings1.OffColor;
            this.S1Fan2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.S1Fan2.ContextMenuStrip = this.OnOffMenu;
            this.S1Fan2.ErrorImage = null;
            this.S1Fan2.InitialImage = null;
            this.S1Fan2.Location = new System.Drawing.Point(326, 406);
            this.S1Fan2.Name = "S1Fan2";
            this.S1Fan2.Size = new System.Drawing.Size(12, 20);
            this.S1Fan2.TabIndex = 146;
            this.S1Fan2.TabStop = false;
            this.S1Fan2.Tag = "";
            this.S1Fan2.DoubleClick += new System.EventHandler(this.OnOffDevice_DoubleClick);
            this.S1Fan2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.S1Fan2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // S1Fan1
            // 
            this.S1Fan1.AccessibleDescription = "sapphire tube 1 fan 1";
            this.S1Fan1.AccessibleName = "";
            this.S1Fan1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.S1Fan1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.S1Fan1.ContextMenuStrip = this.OnOffMenu;
            this.S1Fan1.ErrorImage = null;
            this.S1Fan1.InitialImage = null;
            this.S1Fan1.Location = new System.Drawing.Point(326, 333);
            this.S1Fan1.Name = "S1Fan1";
            this.S1Fan1.Size = new System.Drawing.Size(12, 20);
            this.S1Fan1.TabIndex = 146;
            this.S1Fan1.TabStop = false;
            this.S1Fan1.Tag = "";
            this.S1Fan1.DoubleClick += new System.EventHandler(this.OnOffDevice_DoubleClick);
            this.S1Fan1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.S1Fan1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // h_QB
            // 
            this.h_QB.AccessibleDescription = "Quartz beads furnace";
            this.h_QB.AccessibleName = "";
            this.h_QB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.h_QB.BackgroundImage = global::ApplicationNamespace.Properties.Resources.quartz;
            this.h_QB.ContextMenuStrip = this.heaterMenu;
            this.h_QB.ErrorImage = null;
            this.h_QB.InitialImage = null;
            this.h_QB.Location = new System.Drawing.Point(383, 162);
            this.h_QB.Margin = new System.Windows.Forms.Padding(0);
            this.h_QB.Name = "h_QB";
            this.h_QB.Size = new System.Drawing.Size(31, 46);
            this.h_QB.TabIndex = 146;
            this.h_QB.TabStop = false;
            this.h_QB.Tag = "";
            this.h_QB.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.h_QB.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // heaterMenu
            // 
            this.heaterMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.HtrPowerMenuItem});
            this.heaterMenu.Name = "valveContextMenu";
            this.heaterMenu.ShowImageMargin = false;
            this.heaterMenu.Size = new System.Drawing.Size(93, 26);
            this.heaterMenu.Tag = "";
            this.heaterMenu.Opening += new System.ComponentModel.CancelEventHandler(this.HeaterMenu_Opening);
            // 
            // HtrPowerMenuItem
            // 
            this.HtrPowerMenuItem.Name = "HtrPowerMenuItem";
            this.HtrPowerMenuItem.Size = new System.Drawing.Size(92, 22);
            this.HtrPowerMenuItem.Tag = "";
            this.HtrPowerMenuItem.Text = "Turn On";
            this.HtrPowerMenuItem.ToolTipText = "Controls power to the heater";
            this.HtrPowerMenuItem.Click += new System.EventHandler(this.HtrPowerMenuItem_Click);
            // 
            // v_HV2
            // 
            this.v_HV2.AccessibleDescription = "High vacuum valve 2";
            this.v_HV2.BackColor = System.Drawing.Color.Blue;
            this.v_HV2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_HV2.ContextMenuStrip = this.valveMenu;
            this.v_HV2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_HV2.Device = null;
            this.v_HV2.ExtraResources = null;
            this.v_HV2.Location = new System.Drawing.Point(766, 173);
            this.v_HV2.Name = "v_HV2";
            this.v_HV2.Size = new System.Drawing.Size(19, 19);
            this.v_HV2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_HV2.TabIndex = 206;
            this.v_HV2.TabStop = false;
            this.v_HV2.Tag = "";
            this.v_HV2.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_HV2.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_HV2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_HV2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_LV2
            // 
            this.v_LV2.AccessibleDescription = "Low vacuum valve 2";
            this.v_LV2.BackColor = System.Drawing.Color.Blue;
            this.v_LV2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_LV2.ContextMenuStrip = this.valveMenu;
            this.v_LV2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_LV2.Device = null;
            this.v_LV2.ExtraResources = null;
            this.v_LV2.Location = new System.Drawing.Point(636, 173);
            this.v_LV2.Name = "v_LV2";
            this.v_LV2.Size = new System.Drawing.Size(19, 19);
            this.v_LV2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_LV2.TabIndex = 207;
            this.v_LV2.TabStop = false;
            this.v_LV2.Tag = "";
            this.v_LV2.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_LV2.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_LV2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_LV2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_B2
            // 
            this.v_B2.AccessibleDescription = "Turbo pump 2 backing valve";
            this.v_B2.BackColor = System.Drawing.Color.Blue;
            this.v_B2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_B2.ContextMenuStrip = this.valveMenu;
            this.v_B2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_B2.Device = null;
            this.v_B2.ExtraResources = null;
            this.v_B2.Location = new System.Drawing.Point(740, 111);
            this.v_B2.Name = "v_B2";
            this.v_B2.Size = new System.Drawing.Size(19, 19);
            this.v_B2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_B2.TabIndex = 208;
            this.v_B2.TabStop = false;
            this.v_B2.Tag = "";
            this.v_B2.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_B2.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_B2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_B2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // d_IGV2
            // 
            this.d_IGV2.AccessibleDescription = "Ion gauge 2 valid";
            this.d_IGV2.BackColor = System.Drawing.Color.Transparent;
            this.d_IGV2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.d_IGV2.Location = new System.Drawing.Point(698, 163);
            this.d_IGV2.Margin = new System.Windows.Forms.Padding(0);
            this.d_IGV2.Name = "d_IGV2";
            this.d_IGV2.Size = new System.Drawing.Size(21, 13);
            this.d_IGV2.TabIndex = 128;
            this.d_IGV2.Text = "ion";
            this.d_IGV2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.d_IGV2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.d_IGV2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // p_KV
            // 
            this.p_KV.AccessibleDescription = "KV pressure";
            this.p_KV.BackColor = System.Drawing.Color.Silver;
            this.p_KV.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.p_KV.ClipMaximum = false;
            this.p_KV.ClipMinimum = false;
            this.p_KV.ContextMenuStrip = this.meterDisplayMenu;
            this.p_KV.Device = null;
            this.p_KV.DeviceOn = false;
            this.p_KV.DeviceState = null;
            this.p_KV.DisplayFormat = "0.000";
            this.p_KV.Error = 0;
            this.p_KV.LinkedControl = null;
            this.p_KV.Location = new System.Drawing.Point(664, 251);
            this.p_KV.Margin = new System.Windows.Forms.Padding(0);
            this.p_KV.Maximum = 100D;
            this.p_KV.Minimum = 0D;
            this.p_KV.Name = "p_KV";
            this.p_KV.OverRange = false;
            this.p_KV.Prefix = null;
            this.p_KV.SignificantDigits = 4;
            this.p_KV.Size = new System.Drawing.Size(45, 18);
            this.p_KV.Suffix = null;
            this.p_KV.TabIndex = 7;
            this.p_KV.Tag = "";
            this.p_KV.Text = "10.000";
            this.p_KV.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.p_KV.UnderRange = false;
            this.p_KV.Decorate += new System.EventHandler(this.onPressureChanged);
            this.p_KV.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.p_KV.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // sp_VTT3
            // 
            this.sp_VTT3.AccessibleDescription = "VTT3 setpoint";
            this.sp_VTT3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sp_VTT3.Location = new System.Drawing.Point(571, 326);
            this.sp_VTT3.MaximumSize = new System.Drawing.Size(46, 20);
            this.sp_VTT3.MinimumSize = new System.Drawing.Size(46, 20);
            this.sp_VTT3.Multiline = true;
            this.sp_VTT3.Name = "sp_VTT3";
            this.sp_VTT3.Size = new System.Drawing.Size(46, 20);
            this.sp_VTT3.TabIndex = 542;
            this.sp_VTT3.TabStop = false;
            this.sp_VTT3.Tag = "";
            this.sp_VTT3.Text = "-110";
            this.sp_VTT3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.sp_VTT3.Visible = false;
            this.sp_VTT3.Enter += new System.EventHandler(this.EnterSetpoint);
            this.sp_VTT3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.exitKeyHandler);
            this.sp_VTT3.Leave += new System.EventHandler(this.LeaveSetpoint);
            this.sp_VTT3.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.sp_VTT3.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // sp_VTT2
            // 
            this.sp_VTT2.AccessibleDescription = "VTT2 setpoint";
            this.sp_VTT2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sp_VTT2.Location = new System.Drawing.Point(414, 326);
            this.sp_VTT2.MaximumSize = new System.Drawing.Size(46, 20);
            this.sp_VTT2.MinimumSize = new System.Drawing.Size(46, 20);
            this.sp_VTT2.Multiline = true;
            this.sp_VTT2.Name = "sp_VTT2";
            this.sp_VTT2.Size = new System.Drawing.Size(46, 20);
            this.sp_VTT2.TabIndex = 542;
            this.sp_VTT2.TabStop = false;
            this.sp_VTT2.Tag = "";
            this.sp_VTT2.Text = "-110";
            this.sp_VTT2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.sp_VTT2.Visible = false;
            this.sp_VTT2.Enter += new System.EventHandler(this.EnterSetpoint);
            this.sp_VTT2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.exitKeyHandler);
            this.sp_VTT2.Leave += new System.EventHandler(this.LeaveSetpoint);
            this.sp_VTT2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.sp_VTT2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // sp_VTT1
            // 
            this.sp_VTT1.AccessibleDescription = "VTT1 setpoint";
            this.sp_VTT1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sp_VTT1.Location = new System.Drawing.Point(338, 326);
            this.sp_VTT1.MaximumSize = new System.Drawing.Size(46, 20);
            this.sp_VTT1.MinimumSize = new System.Drawing.Size(46, 20);
            this.sp_VTT1.Multiline = true;
            this.sp_VTT1.Name = "sp_VTT1";
            this.sp_VTT1.Size = new System.Drawing.Size(46, 20);
            this.sp_VTT1.TabIndex = 542;
            this.sp_VTT1.TabStop = false;
            this.sp_VTT1.Tag = "";
            this.sp_VTT1.Text = "-110";
            this.sp_VTT1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.sp_VTT1.Visible = false;
            this.sp_VTT1.Enter += new System.EventHandler(this.EnterSetpoint);
            this.sp_VTT1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.exitKeyHandler);
            this.sp_VTT1.Leave += new System.EventHandler(this.LeaveSetpoint);
            this.sp_VTT1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.sp_VTT1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // h_VTC3
            // 
            this.h_VTC3.AccessibleDescription = "VTT3 temperature";
            this.h_VTC3.AccessibleName = "";
            this.h_VTC3.BackColor = System.Drawing.Color.Silver;
            this.h_VTC3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.h_VTC3.ClipMaximum = false;
            this.h_VTC3.ClipMinimum = false;
            this.h_VTC3.Device = null;
            this.h_VTC3.DeviceOn = false;
            this.h_VTC3.DeviceState = null;
            this.h_VTC3.DisplayFormat = "0.0";
            this.h_VTC3.Error = 0;
            this.h_VTC3.LinkedControl = null;
            this.h_VTC3.Location = new System.Drawing.Point(571, 326);
            this.h_VTC3.Maximum = 500D;
            this.h_VTC3.Minimum = -196D;
            this.h_VTC3.Name = "h_VTC3";
            this.h_VTC3.OverRange = false;
            this.h_VTC3.Prefix = null;
            this.h_VTC3.SignificantDigits = 3;
            this.h_VTC3.Size = new System.Drawing.Size(46, 20);
            this.h_VTC3.Suffix = null;
            this.h_VTC3.TabIndex = 543;
            this.h_VTC3.Tag = "";
            this.h_VTC3.Text = "0";
            this.h_VTC3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.h_VTC3.UnderRange = false;
            this.h_VTC3.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.h_VTC3.Click += new System.EventHandler(this.jumpToLinkedControl);
            this.h_VTC3.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.h_VTC3.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // h_VTC2
            // 
            this.h_VTC2.AccessibleDescription = "VTT2 temperature";
            this.h_VTC2.AccessibleName = "";
            this.h_VTC2.BackColor = System.Drawing.Color.Silver;
            this.h_VTC2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.h_VTC2.ClipMaximum = false;
            this.h_VTC2.ClipMinimum = false;
            this.h_VTC2.Device = null;
            this.h_VTC2.DeviceOn = false;
            this.h_VTC2.DeviceState = null;
            this.h_VTC2.DisplayFormat = "0.0";
            this.h_VTC2.Error = 0;
            this.h_VTC2.LinkedControl = null;
            this.h_VTC2.Location = new System.Drawing.Point(414, 326);
            this.h_VTC2.Maximum = 500D;
            this.h_VTC2.Minimum = -196D;
            this.h_VTC2.Name = "h_VTC2";
            this.h_VTC2.OverRange = false;
            this.h_VTC2.Prefix = null;
            this.h_VTC2.SignificantDigits = 3;
            this.h_VTC2.Size = new System.Drawing.Size(46, 20);
            this.h_VTC2.Suffix = null;
            this.h_VTC2.TabIndex = 543;
            this.h_VTC2.Tag = "";
            this.h_VTC2.Text = "0";
            this.h_VTC2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.h_VTC2.UnderRange = false;
            this.h_VTC2.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.h_VTC2.Click += new System.EventHandler(this.jumpToLinkedControl);
            this.h_VTC2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.h_VTC2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // h_VTC1
            // 
            this.h_VTC1.AccessibleDescription = "VTT1 temperature";
            this.h_VTC1.AccessibleName = "";
            this.h_VTC1.BackColor = System.Drawing.Color.Silver;
            this.h_VTC1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.h_VTC1.ClipMaximum = false;
            this.h_VTC1.ClipMinimum = false;
            this.h_VTC1.ContextMenuStrip = this.heaterMenu;
            this.h_VTC1.Device = null;
            this.h_VTC1.DeviceOn = false;
            this.h_VTC1.DeviceState = null;
            this.h_VTC1.DisplayFormat = "0.0";
            this.h_VTC1.Error = 0;
            this.h_VTC1.LinkedControl = this.sp_VTT1;
            this.h_VTC1.Location = new System.Drawing.Point(338, 326);
            this.h_VTC1.Maximum = 500D;
            this.h_VTC1.Minimum = -196D;
            this.h_VTC1.Name = "h_VTC1";
            this.h_VTC1.OverRange = false;
            this.h_VTC1.Prefix = null;
            this.h_VTC1.SignificantDigits = 3;
            this.h_VTC1.Size = new System.Drawing.Size(46, 20);
            this.h_VTC1.Suffix = null;
            this.h_VTC1.TabIndex = 543;
            this.h_VTC1.Tag = "";
            this.h_VTC1.Text = "0";
            this.h_VTC1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.h_VTC1.UnderRange = false;
            this.h_VTC1.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.h_VTC1.Click += new System.EventHandler(this.jumpToLinkedControl);
            this.h_VTC1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.h_VTC1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // VTC3Panel
            // 
            this.VTC3Panel.AutoSize = true;
            this.VTC3Panel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.VTC3Panel.Controls.Add(this.ts_VTC3_wire);
            this.VTC3Panel.Controls.Add(this.ts_VTC3_top);
            this.VTC3Panel.Controls.Add(this.ts_VTC3_CF);
            this.VTC3Panel.Location = new System.Drawing.Point(569, 352);
            this.VTC3Panel.Margin = new System.Windows.Forms.Padding(0);
            this.VTC3Panel.Name = "VTC3Panel";
            this.VTC3Panel.Size = new System.Drawing.Size(63, 36);
            this.VTC3Panel.TabIndex = 82;
            this.VTC3Panel.Tag = "";
            this.VTC3Panel.Visible = false;
            this.VTC3Panel.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.VTC3Panel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ts_VTC3_wire
            // 
            this.ts_VTC3_wire.AccessibleDescription = "VTT3 wire temperature";
            this.ts_VTC3_wire.AccessibleName = "";
            this.ts_VTC3_wire.BackColor = System.Drawing.Color.Silver;
            this.ts_VTC3_wire.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ts_VTC3_wire.ClipMaximum = false;
            this.ts_VTC3_wire.ClipMinimum = false;
            this.ts_VTC3_wire.Device = null;
            this.ts_VTC3_wire.DeviceOn = false;
            this.ts_VTC3_wire.DeviceState = null;
            this.ts_VTC3_wire.DisplayFormat = "0";
            this.ts_VTC3_wire.Error = 0;
            this.ts_VTC3_wire.LinkedControl = null;
            this.ts_VTC3_wire.Location = new System.Drawing.Point(33, 0);
            this.ts_VTC3_wire.Margin = new System.Windows.Forms.Padding(0);
            this.ts_VTC3_wire.Maximum = 500D;
            this.ts_VTC3_wire.Minimum = -196D;
            this.ts_VTC3_wire.Name = "ts_VTC3_wire";
            this.ts_VTC3_wire.OverRange = false;
            this.ts_VTC3_wire.Prefix = null;
            this.ts_VTC3_wire.SignificantDigits = 3;
            this.ts_VTC3_wire.Size = new System.Drawing.Size(30, 18);
            this.ts_VTC3_wire.Suffix = null;
            this.ts_VTC3_wire.TabIndex = 545;
            this.ts_VTC3_wire.Tag = "";
            this.ts_VTC3_wire.Text = "-196";
            this.ts_VTC3_wire.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ts_VTC3_wire.UnderRange = false;
            this.ts_VTC3_wire.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.ts_VTC3_wire.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ts_VTC3_wire.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ts_VTC3_top
            // 
            this.ts_VTC3_top.AccessibleDescription = "Temperature at top of VTT3 coldfinger";
            this.ts_VTC3_top.AccessibleName = "";
            this.ts_VTC3_top.BackColor = System.Drawing.Color.Silver;
            this.ts_VTC3_top.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ts_VTC3_top.ClipMaximum = false;
            this.ts_VTC3_top.ClipMinimum = false;
            this.ts_VTC3_top.Device = null;
            this.ts_VTC3_top.DeviceOn = false;
            this.ts_VTC3_top.DeviceState = null;
            this.ts_VTC3_top.DisplayFormat = "0";
            this.ts_VTC3_top.Error = 0;
            this.ts_VTC3_top.LinkedControl = null;
            this.ts_VTC3_top.Location = new System.Drawing.Point(3, 0);
            this.ts_VTC3_top.Margin = new System.Windows.Forms.Padding(0);
            this.ts_VTC3_top.Maximum = 500D;
            this.ts_VTC3_top.Minimum = -196D;
            this.ts_VTC3_top.Name = "ts_VTC3_top";
            this.ts_VTC3_top.OverRange = false;
            this.ts_VTC3_top.Prefix = null;
            this.ts_VTC3_top.SignificantDigits = 3;
            this.ts_VTC3_top.Size = new System.Drawing.Size(30, 18);
            this.ts_VTC3_top.Suffix = null;
            this.ts_VTC3_top.TabIndex = 549;
            this.ts_VTC3_top.Tag = "";
            this.ts_VTC3_top.Text = "-196";
            this.ts_VTC3_top.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ts_VTC3_top.UnderRange = false;
            this.ts_VTC3_top.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.ts_VTC3_top.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ts_VTC3_top.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ts_VTC3_CF
            // 
            this.ts_VTC3_CF.AccessibleDescription = "VTT3 coldfinger temperature";
            this.ts_VTC3_CF.AccessibleName = "";
            this.ts_VTC3_CF.BackColor = System.Drawing.Color.Silver;
            this.ts_VTC3_CF.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ts_VTC3_CF.ClipMaximum = false;
            this.ts_VTC3_CF.ClipMinimum = false;
            this.ts_VTC3_CF.Device = null;
            this.ts_VTC3_CF.DeviceOn = false;
            this.ts_VTC3_CF.DeviceState = null;
            this.ts_VTC3_CF.DisplayFormat = "0";
            this.ts_VTC3_CF.Error = 0;
            this.ts_VTC3_CF.LinkedControl = null;
            this.ts_VTC3_CF.Location = new System.Drawing.Point(3, 18);
            this.ts_VTC3_CF.Maximum = 500D;
            this.ts_VTC3_CF.MaximumSize = new System.Drawing.Size(30, 18);
            this.ts_VTC3_CF.Minimum = -196D;
            this.ts_VTC3_CF.MinimumSize = new System.Drawing.Size(30, 18);
            this.ts_VTC3_CF.Name = "ts_VTC3_CF";
            this.ts_VTC3_CF.OverRange = false;
            this.ts_VTC3_CF.Prefix = null;
            this.ts_VTC3_CF.SignificantDigits = 3;
            this.ts_VTC3_CF.Size = new System.Drawing.Size(30, 18);
            this.ts_VTC3_CF.Suffix = null;
            this.ts_VTC3_CF.TabIndex = 544;
            this.ts_VTC3_CF.Tag = "";
            this.ts_VTC3_CF.Text = "-196";
            this.ts_VTC3_CF.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ts_VTC3_CF.UnderRange = false;
            this.ts_VTC3_CF.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.ts_VTC3_CF.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ts_VTC3_CF.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ts_KV_CF
            // 
            this.ts_KV_CF.AccessibleDescription = "KV coldfinger temperature";
            this.ts_KV_CF.AccessibleName = "";
            this.ts_KV_CF.BackColor = System.Drawing.Color.Silver;
            this.ts_KV_CF.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ts_KV_CF.ClipMaximum = false;
            this.ts_KV_CF.ClipMinimum = false;
            this.ts_KV_CF.ContextMenuStrip = this.ftcMenu;
            this.ts_KV_CF.Device = null;
            this.ts_KV_CF.DeviceOn = false;
            this.ts_KV_CF.DeviceState = null;
            this.ts_KV_CF.DisplayFormat = "0";
            this.ts_KV_CF.Error = 0;
            this.ts_KV_CF.LinkedControl = null;
            this.ts_KV_CF.Location = new System.Drawing.Point(710, 326);
            this.ts_KV_CF.Maximum = 500D;
            this.ts_KV_CF.Minimum = -196D;
            this.ts_KV_CF.Name = "ts_KV_CF";
            this.ts_KV_CF.OverRange = false;
            this.ts_KV_CF.Prefix = null;
            this.ts_KV_CF.SignificantDigits = 3;
            this.ts_KV_CF.Size = new System.Drawing.Size(40, 18);
            this.ts_KV_CF.Suffix = null;
            this.ts_KV_CF.TabIndex = 20;
            this.ts_KV_CF.Tag = "";
            this.ts_KV_CF.Text = "-196";
            this.ts_KV_CF.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ts_KV_CF.UnderRange = false;
            this.ts_KV_CF.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.ts_KV_CF.Click += new System.EventHandler(this.jumpToLinkedControl);
            this.ts_KV_CF.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ts_KV_CF.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // VTC2Panel
            // 
            this.VTC2Panel.AutoSize = true;
            this.VTC2Panel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.VTC2Panel.Controls.Add(this.ts_VTC2_wire);
            this.VTC2Panel.Controls.Add(this.ts_VTC2_top);
            this.VTC2Panel.Controls.Add(this.ts_VTC2_CF);
            this.VTC2Panel.Location = new System.Drawing.Point(412, 352);
            this.VTC2Panel.Margin = new System.Windows.Forms.Padding(0);
            this.VTC2Panel.Name = "VTC2Panel";
            this.VTC2Panel.Size = new System.Drawing.Size(63, 36);
            this.VTC2Panel.TabIndex = 82;
            this.VTC2Panel.Tag = "";
            this.VTC2Panel.Visible = false;
            this.VTC2Panel.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.VTC2Panel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ts_VTC2_wire
            // 
            this.ts_VTC2_wire.AccessibleDescription = "VTT2 wire temperature";
            this.ts_VTC2_wire.AccessibleName = "";
            this.ts_VTC2_wire.BackColor = System.Drawing.Color.Silver;
            this.ts_VTC2_wire.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ts_VTC2_wire.ClipMaximum = false;
            this.ts_VTC2_wire.ClipMinimum = false;
            this.ts_VTC2_wire.Device = null;
            this.ts_VTC2_wire.DeviceOn = false;
            this.ts_VTC2_wire.DeviceState = null;
            this.ts_VTC2_wire.DisplayFormat = "0";
            this.ts_VTC2_wire.Error = 0;
            this.ts_VTC2_wire.LinkedControl = null;
            this.ts_VTC2_wire.Location = new System.Drawing.Point(33, 0);
            this.ts_VTC2_wire.Margin = new System.Windows.Forms.Padding(0);
            this.ts_VTC2_wire.Maximum = 500D;
            this.ts_VTC2_wire.Minimum = -196D;
            this.ts_VTC2_wire.Name = "ts_VTC2_wire";
            this.ts_VTC2_wire.OverRange = false;
            this.ts_VTC2_wire.Prefix = null;
            this.ts_VTC2_wire.SignificantDigits = 3;
            this.ts_VTC2_wire.Size = new System.Drawing.Size(30, 18);
            this.ts_VTC2_wire.Suffix = null;
            this.ts_VTC2_wire.TabIndex = 545;
            this.ts_VTC2_wire.Tag = "";
            this.ts_VTC2_wire.Text = "-196";
            this.ts_VTC2_wire.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ts_VTC2_wire.UnderRange = false;
            this.ts_VTC2_wire.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.ts_VTC2_wire.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ts_VTC2_wire.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ts_VTC2_top
            // 
            this.ts_VTC2_top.AccessibleDescription = "Temperature at top of VTT2 coldfinger";
            this.ts_VTC2_top.AccessibleName = "";
            this.ts_VTC2_top.BackColor = System.Drawing.Color.Silver;
            this.ts_VTC2_top.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ts_VTC2_top.ClipMaximum = false;
            this.ts_VTC2_top.ClipMinimum = false;
            this.ts_VTC2_top.Device = null;
            this.ts_VTC2_top.DeviceOn = false;
            this.ts_VTC2_top.DeviceState = null;
            this.ts_VTC2_top.DisplayFormat = "0";
            this.ts_VTC2_top.Error = 0;
            this.ts_VTC2_top.LinkedControl = null;
            this.ts_VTC2_top.Location = new System.Drawing.Point(3, 0);
            this.ts_VTC2_top.Margin = new System.Windows.Forms.Padding(0);
            this.ts_VTC2_top.Maximum = 500D;
            this.ts_VTC2_top.Minimum = -196D;
            this.ts_VTC2_top.Name = "ts_VTC2_top";
            this.ts_VTC2_top.OverRange = false;
            this.ts_VTC2_top.Prefix = null;
            this.ts_VTC2_top.SignificantDigits = 3;
            this.ts_VTC2_top.Size = new System.Drawing.Size(30, 18);
            this.ts_VTC2_top.Suffix = null;
            this.ts_VTC2_top.TabIndex = 549;
            this.ts_VTC2_top.Tag = "";
            this.ts_VTC2_top.Text = "-196";
            this.ts_VTC2_top.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ts_VTC2_top.UnderRange = false;
            this.ts_VTC2_top.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.ts_VTC2_top.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ts_VTC2_top.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ts_VTC2_CF
            // 
            this.ts_VTC2_CF.AccessibleDescription = "VTT2 coldfinger temperature";
            this.ts_VTC2_CF.AccessibleName = "";
            this.ts_VTC2_CF.BackColor = System.Drawing.Color.Silver;
            this.ts_VTC2_CF.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ts_VTC2_CF.ClipMaximum = false;
            this.ts_VTC2_CF.ClipMinimum = false;
            this.ts_VTC2_CF.Device = null;
            this.ts_VTC2_CF.DeviceOn = false;
            this.ts_VTC2_CF.DeviceState = null;
            this.ts_VTC2_CF.DisplayFormat = "0";
            this.ts_VTC2_CF.Error = 0;
            this.ts_VTC2_CF.LinkedControl = null;
            this.ts_VTC2_CF.Location = new System.Drawing.Point(3, 18);
            this.ts_VTC2_CF.Maximum = 500D;
            this.ts_VTC2_CF.MaximumSize = new System.Drawing.Size(30, 18);
            this.ts_VTC2_CF.Minimum = -196D;
            this.ts_VTC2_CF.MinimumSize = new System.Drawing.Size(30, 18);
            this.ts_VTC2_CF.Name = "ts_VTC2_CF";
            this.ts_VTC2_CF.OverRange = false;
            this.ts_VTC2_CF.Prefix = null;
            this.ts_VTC2_CF.SignificantDigits = 3;
            this.ts_VTC2_CF.Size = new System.Drawing.Size(30, 18);
            this.ts_VTC2_CF.Suffix = null;
            this.ts_VTC2_CF.TabIndex = 544;
            this.ts_VTC2_CF.Tag = "";
            this.ts_VTC2_CF.Text = "-196";
            this.ts_VTC2_CF.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ts_VTC2_CF.UnderRange = false;
            this.ts_VTC2_CF.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.ts_VTC2_CF.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ts_VTC2_CF.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // h_CuAg
            // 
            this.h_CuAg.AccessibleDescription = "Chemical trap furnace";
            this.h_CuAg.AccessibleName = "";
            this.h_CuAg.BackColor = settings1.OffColor;
            this.h_CuAg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.h_CuAg.ContextMenuStrip = this.heaterMenu;
            this.h_CuAg.ErrorImage = null;
            this.h_CuAg.InitialImage = null;
            this.h_CuAg.Location = new System.Drawing.Point(518, 275);
            this.h_CuAg.Name = "h_CuAg";
            this.h_CuAg.Size = new System.Drawing.Size(36, 23);
            this.h_CuAg.TabIndex = 93;
            this.h_CuAg.TabStop = false;
            this.h_CuAg.Tag = "";
            this.h_CuAg.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.h_CuAg.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // p_VTT3
            // 
            this.p_VTT3.AccessibleDescription = "VTT3 pressure";
            this.p_VTT3.BackColor = System.Drawing.Color.Silver;
            this.p_VTT3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.p_VTT3.ClipMaximum = false;
            this.p_VTT3.ClipMinimum = false;
            this.p_VTT3.ContextMenuStrip = this.meterDisplayMenu;
            this.p_VTT3.Device = null;
            this.p_VTT3.DeviceOn = false;
            this.p_VTT3.DeviceState = null;
            this.p_VTT3.DisplayFormat = "0.000";
            this.p_VTT3.Error = 0;
            this.p_VTT3.LinkedControl = null;
            this.p_VTT3.Location = new System.Drawing.Point(568, 225);
            this.p_VTT3.Maximum = 10D;
            this.p_VTT3.Minimum = 0D;
            this.p_VTT3.Name = "p_VTT3";
            this.p_VTT3.OverRange = false;
            this.p_VTT3.Prefix = null;
            this.p_VTT3.SignificantDigits = 3;
            this.p_VTT3.Size = new System.Drawing.Size(51, 18);
            this.p_VTT3.Suffix = null;
            this.p_VTT3.TabIndex = 12;
            this.p_VTT3.Tag = "";
            this.p_VTT3.Text = ">1.000";
            this.p_VTT3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.p_VTT3.UnderRange = false;
            this.p_VTT3.Decorate += new System.EventHandler(this.onPressureChanged);
            this.p_VTT3.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.p_VTT3.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // VTC1Panel
            // 
            this.VTC1Panel.AutoSize = true;
            this.VTC1Panel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.VTC1Panel.Controls.Add(this.ts_VTC1_wire);
            this.VTC1Panel.Controls.Add(this.ts_VTC1_top);
            this.VTC1Panel.Controls.Add(this.ts_VTC1_CF);
            this.VTC1Panel.Location = new System.Drawing.Point(336, 352);
            this.VTC1Panel.Margin = new System.Windows.Forms.Padding(0);
            this.VTC1Panel.Name = "VTC1Panel";
            this.VTC1Panel.Size = new System.Drawing.Size(63, 36);
            this.VTC1Panel.TabIndex = 82;
            this.VTC1Panel.Tag = "";
            this.VTC1Panel.Visible = false;
            this.VTC1Panel.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.VTC1Panel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ts_VTC1_wire
            // 
            this.ts_VTC1_wire.AccessibleDescription = "VTT1 wire temperature";
            this.ts_VTC1_wire.AccessibleName = "";
            this.ts_VTC1_wire.BackColor = System.Drawing.Color.Silver;
            this.ts_VTC1_wire.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ts_VTC1_wire.ClipMaximum = false;
            this.ts_VTC1_wire.ClipMinimum = false;
            this.ts_VTC1_wire.Device = null;
            this.ts_VTC1_wire.DeviceOn = false;
            this.ts_VTC1_wire.DeviceState = null;
            this.ts_VTC1_wire.DisplayFormat = "0";
            this.ts_VTC1_wire.Error = 0;
            this.ts_VTC1_wire.LinkedControl = null;
            this.ts_VTC1_wire.Location = new System.Drawing.Point(33, 0);
            this.ts_VTC1_wire.Margin = new System.Windows.Forms.Padding(0);
            this.ts_VTC1_wire.Maximum = 500D;
            this.ts_VTC1_wire.Minimum = -196D;
            this.ts_VTC1_wire.Name = "ts_VTC1_wire";
            this.ts_VTC1_wire.OverRange = false;
            this.ts_VTC1_wire.Prefix = null;
            this.ts_VTC1_wire.SignificantDigits = 3;
            this.ts_VTC1_wire.Size = new System.Drawing.Size(30, 18);
            this.ts_VTC1_wire.Suffix = null;
            this.ts_VTC1_wire.TabIndex = 545;
            this.ts_VTC1_wire.Tag = "";
            this.ts_VTC1_wire.Text = "-196";
            this.ts_VTC1_wire.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ts_VTC1_wire.UnderRange = false;
            this.ts_VTC1_wire.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.ts_VTC1_wire.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ts_VTC1_wire.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ts_VTC1_top
            // 
            this.ts_VTC1_top.AccessibleDescription = "Temperature at top of VTT1 coldfinger";
            this.ts_VTC1_top.AccessibleName = "";
            this.ts_VTC1_top.BackColor = System.Drawing.Color.Silver;
            this.ts_VTC1_top.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ts_VTC1_top.ClipMaximum = false;
            this.ts_VTC1_top.ClipMinimum = false;
            this.ts_VTC1_top.Device = null;
            this.ts_VTC1_top.DeviceOn = false;
            this.ts_VTC1_top.DeviceState = null;
            this.ts_VTC1_top.DisplayFormat = "0";
            this.ts_VTC1_top.Error = 0;
            this.ts_VTC1_top.LinkedControl = null;
            this.ts_VTC1_top.Location = new System.Drawing.Point(3, 0);
            this.ts_VTC1_top.Margin = new System.Windows.Forms.Padding(0);
            this.ts_VTC1_top.Maximum = 500D;
            this.ts_VTC1_top.Minimum = -196D;
            this.ts_VTC1_top.Name = "ts_VTC1_top";
            this.ts_VTC1_top.OverRange = false;
            this.ts_VTC1_top.Prefix = null;
            this.ts_VTC1_top.SignificantDigits = 3;
            this.ts_VTC1_top.Size = new System.Drawing.Size(30, 18);
            this.ts_VTC1_top.Suffix = null;
            this.ts_VTC1_top.TabIndex = 549;
            this.ts_VTC1_top.Tag = "";
            this.ts_VTC1_top.Text = "-196";
            this.ts_VTC1_top.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ts_VTC1_top.UnderRange = false;
            this.ts_VTC1_top.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.ts_VTC1_top.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ts_VTC1_top.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ts_VTC1_CF
            // 
            this.ts_VTC1_CF.AccessibleDescription = "VTT1 coldfinger temperature";
            this.ts_VTC1_CF.AccessibleName = "";
            this.ts_VTC1_CF.BackColor = System.Drawing.Color.Silver;
            this.ts_VTC1_CF.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ts_VTC1_CF.ClipMaximum = false;
            this.ts_VTC1_CF.ClipMinimum = false;
            this.ts_VTC1_CF.ContextMenuStrip = this.ftcMenu;
            this.ts_VTC1_CF.Device = null;
            this.ts_VTC1_CF.DeviceOn = false;
            this.ts_VTC1_CF.DeviceState = null;
            this.ts_VTC1_CF.DisplayFormat = "0";
            this.ts_VTC1_CF.Error = 0;
            this.ts_VTC1_CF.LinkedControl = null;
            this.ts_VTC1_CF.Location = new System.Drawing.Point(3, 18);
            this.ts_VTC1_CF.Maximum = 500D;
            this.ts_VTC1_CF.MaximumSize = new System.Drawing.Size(30, 18);
            this.ts_VTC1_CF.Minimum = -196D;
            this.ts_VTC1_CF.MinimumSize = new System.Drawing.Size(30, 18);
            this.ts_VTC1_CF.Name = "ts_VTC1_CF";
            this.ts_VTC1_CF.OverRange = false;
            this.ts_VTC1_CF.Prefix = null;
            this.ts_VTC1_CF.SignificantDigits = 3;
            this.ts_VTC1_CF.Size = new System.Drawing.Size(30, 18);
            this.ts_VTC1_CF.Suffix = null;
            this.ts_VTC1_CF.TabIndex = 544;
            this.ts_VTC1_CF.Tag = "";
            this.ts_VTC1_CF.Text = "-196";
            this.ts_VTC1_CF.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ts_VTC1_CF.UnderRange = false;
            this.ts_VTC1_CF.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.ts_VTC1_CF.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ts_VTC1_CF.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // p_VTT2
            // 
            this.p_VTT2.AccessibleDescription = "VTT2 pressure";
            this.p_VTT2.BackColor = System.Drawing.Color.Silver;
            this.p_VTT2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.p_VTT2.ClipMaximum = false;
            this.p_VTT2.ClipMinimum = false;
            this.p_VTT2.ContextMenuStrip = this.meterDisplayMenu;
            this.p_VTT2.Device = null;
            this.p_VTT2.DeviceOn = false;
            this.p_VTT2.DeviceState = null;
            this.p_VTT2.DisplayFormat = "0.000";
            this.p_VTT2.Error = 0;
            this.p_VTT2.LinkedControl = null;
            this.p_VTT2.Location = new System.Drawing.Point(449, 225);
            this.p_VTT2.Maximum = 10D;
            this.p_VTT2.Minimum = 0D;
            this.p_VTT2.Name = "p_VTT2";
            this.p_VTT2.OverRange = false;
            this.p_VTT2.Prefix = null;
            this.p_VTT2.SignificantDigits = 3;
            this.p_VTT2.Size = new System.Drawing.Size(51, 18);
            this.p_VTT2.Suffix = null;
            this.p_VTT2.TabIndex = 12;
            this.p_VTT2.Tag = "";
            this.p_VTT2.Text = ">1.000";
            this.p_VTT2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.p_VTT2.UnderRange = false;
            this.p_VTT2.Decorate += new System.EventHandler(this.onPressureChanged);
            this.p_VTT2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.p_VTT2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // t_KV
            // 
            this.t_KV.AccessibleDescription = "KV temperature";
            this.t_KV.BackColor = System.Drawing.Color.Silver;
            this.t_KV.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.t_KV.ClipMaximum = false;
            this.t_KV.ClipMinimum = false;
            this.t_KV.Device = null;
            this.t_KV.DeviceOn = false;
            this.t_KV.DeviceState = null;
            this.t_KV.DisplayFormat = "0.00";
            this.t_KV.Error = 0;
            this.t_KV.LinkedControl = null;
            this.t_KV.Location = new System.Drawing.Point(664, 233);
            this.t_KV.Maximum = 500D;
            this.t_KV.Minimum = -196D;
            this.t_KV.Name = "t_KV";
            this.t_KV.OverRange = false;
            this.t_KV.Prefix = null;
            this.t_KV.SignificantDigits = 3;
            this.t_KV.Size = new System.Drawing.Size(45, 18);
            this.t_KV.Suffix = "";
            this.t_KV.TabIndex = 148;
            this.t_KV.Tag = "";
            this.t_KV.Text = "25.00";
            this.t_KV.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.t_KV.UnderRange = false;
            this.t_KV.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.t_KV.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.t_KV.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // p_FL1
            // 
            this.p_FL1.AccessibleDescription = "Foreline 1 pressure";
            this.p_FL1.BackColor = System.Drawing.Color.Silver;
            this.p_FL1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.p_FL1.ClipMaximum = false;
            this.p_FL1.ClipMinimum = false;
            this.p_FL1.Device = null;
            this.p_FL1.DeviceOn = false;
            this.p_FL1.DeviceState = null;
            this.p_FL1.DisplayFormat = "0.00";
            this.p_FL1.Error = 0;
            this.p_FL1.LinkedControl = null;
            this.p_FL1.Location = new System.Drawing.Point(247, 81);
            this.p_FL1.Maximum = 10D;
            this.p_FL1.Minimum = 0D;
            this.p_FL1.Name = "p_FL1";
            this.p_FL1.OverRange = false;
            this.p_FL1.Prefix = null;
            this.p_FL1.SignificantDigits = 3;
            this.p_FL1.Size = new System.Drawing.Size(51, 18);
            this.p_FL1.Suffix = null;
            this.p_FL1.TabIndex = 12;
            this.p_FL1.Tag = "";
            this.p_FL1.Text = ">10.00";
            this.p_FL1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.p_FL1.UnderRange = false;
            this.p_FL1.Decorate += new System.EventHandler(this.onPressureChanged);
            this.p_FL1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.p_FL1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // p_VTT1
            // 
            this.p_VTT1.AccessibleDescription = "VTT1 pressure";
            this.p_VTT1.BackColor = System.Drawing.Color.Silver;
            this.p_VTT1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.p_VTT1.ClipMaximum = false;
            this.p_VTT1.ClipMinimum = false;
            this.p_VTT1.ContextMenuStrip = this.meterDisplayMenu;
            this.p_VTT1.Device = null;
            this.p_VTT1.DeviceOn = false;
            this.p_VTT1.DeviceState = null;
            this.p_VTT1.DisplayFormat = "0.0";
            this.p_VTT1.Error = 0;
            this.p_VTT1.LinkedControl = null;
            this.p_VTT1.Location = new System.Drawing.Point(373, 225);
            this.p_VTT1.Maximum = 10D;
            this.p_VTT1.Minimum = 0D;
            this.p_VTT1.Name = "p_VTT1";
            this.p_VTT1.OverRange = false;
            this.p_VTT1.Prefix = null;
            this.p_VTT1.SignificantDigits = 3;
            this.p_VTT1.Size = new System.Drawing.Size(51, 18);
            this.p_VTT1.Suffix = null;
            this.p_VTT1.TabIndex = 12;
            this.p_VTT1.Tag = "";
            this.p_VTT1.Text = ">1000.1";
            this.p_VTT1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.p_VTT1.UnderRange = false;
            this.p_VTT1.Decorate += new System.EventHandler(this.onPressureChanged);
            this.p_VTT1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.p_VTT1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // IF1
            // 
            this.IF1.AccessibleDescription = "Sapphire tube 1 temperature";
            this.IF1.AccessibleName = "";
            this.IF1.BackColor = System.Drawing.Color.Silver;
            this.IF1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.IF1.ClipMaximum = false;
            this.IF1.ClipMinimum = false;
            this.IF1.ContextMenuStrip = this.heaterMenu;
            this.IF1.Device = null;
            this.IF1.DeviceOn = false;
            this.IF1.DeviceState = null;
            this.IF1.DisplayFormat = "0.0";
            this.IF1.Error = 0;
            this.IF1.LinkedControl = this.sp_S1;
            this.IF1.Location = new System.Drawing.Point(226, 373);
            this.IF1.Maximum = 1500D;
            this.IF1.MaximumSize = new System.Drawing.Size(46, 20);
            this.IF1.Minimum = -196D;
            this.IF1.MinimumSize = new System.Drawing.Size(46, 20);
            this.IF1.Name = "IF1";
            this.IF1.OverRange = false;
            this.IF1.Prefix = null;
            this.IF1.SignificantDigits = 3;
            this.IF1.Size = new System.Drawing.Size(46, 20);
            this.IF1.Suffix = null;
            this.IF1.TabIndex = 15;
            this.IF1.Tag = "";
            this.IF1.Text = "0";
            this.IF1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.IF1.UnderRange = false;
            this.IF1.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.IF1.Click += new System.EventHandler(this.jumpToLinkedControl);
            this.IF1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.IF1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_Ar
            // 
            this.v_Ar.AccessibleDescription = "He gas valve";
            this.v_Ar.BackColor = System.Drawing.Color.Blue;
            this.v_Ar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_Ar.ContextMenuStrip = this.valveMenu;
            this.v_Ar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_Ar.Device = null;
            this.v_Ar.ExtraResources = null;
            this.v_Ar.Location = new System.Drawing.Point(142, 212);
            this.v_Ar.Name = "v_Ar";
            this.v_Ar.Size = new System.Drawing.Size(19, 19);
            this.v_Ar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_Ar.TabIndex = 176;
            this.v_Ar.TabStop = false;
            this.v_Ar.Tag = "";
            this.v_Ar.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_Ar.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_Ar.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_Ar.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_GSM_GKV
            // 
            this.v_GSM_GKV.AccessibleDescription = "GSM-GKV valve";
            this.v_GSM_GKV.BackColor = System.Drawing.Color.Blue;
            this.v_GSM_GKV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_GSM_GKV.ContextMenuStrip = this.valveMenu;
            this.v_GSM_GKV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_GSM_GKV.Device = null;
            this.v_GSM_GKV.ExtraResources = null;
            this.v_GSM_GKV.Location = new System.Drawing.Point(98, 252);
            this.v_GSM_GKV.Name = "v_GSM_GKV";
            this.v_GSM_GKV.Size = new System.Drawing.Size(19, 19);
            this.v_GSM_GKV.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_GSM_GKV.TabIndex = 6;
            this.v_GSM_GKV.TabStop = false;
            this.v_GSM_GKV.Tag = "";
            this.v_GSM_GKV.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_GSM_GKV.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_GSM_GKV.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_GSM_GKV.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_Valco6
            // 
            this.v_Valco6.AccessibleDescription = "6-port Valco valve";
            this.v_Valco6.AccessibleName = "";
            this.v_Valco6.BackColor = System.Drawing.Color.Blue;
            this.v_Valco6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_Valco6.ContextMenuStrip = this.valveMenu;
            this.v_Valco6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_Valco6.Device = null;
            this.v_Valco6.ExtraResources = "Valco6";
            this.v_Valco6.Location = new System.Drawing.Point(70, 238);
            this.v_Valco6.Name = "v_Valco6";
            this.v_Valco6.Size = new System.Drawing.Size(19, 19);
            this.v_Valco6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_Valco6.TabIndex = 6;
            this.v_Valco6.TabStop = false;
            this.v_Valco6.Tag = "";
            this.v_Valco6.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_Valco6.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_Valco6.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_Valco6.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_CO2_GSM
            // 
            this.v_CO2_GSM.AccessibleDescription = "CO2-GSM valve";
            this.v_CO2_GSM.BackColor = System.Drawing.Color.Blue;
            this.v_CO2_GSM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_CO2_GSM.ContextMenuStrip = this.valveMenu;
            this.v_CO2_GSM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_CO2_GSM.Device = null;
            this.v_CO2_GSM.ExtraResources = null;
            this.v_CO2_GSM.Location = new System.Drawing.Point(121, 238);
            this.v_CO2_GSM.Name = "v_CO2_GSM";
            this.v_CO2_GSM.Size = new System.Drawing.Size(19, 19);
            this.v_CO2_GSM.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_CO2_GSM.TabIndex = 6;
            this.v_CO2_GSM.TabStop = false;
            this.v_CO2_GSM.Tag = "";
            this.v_CO2_GSM.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_CO2_GSM.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_CO2_GSM.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_CO2_GSM.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_CO2
            // 
            this.v_CO2.AccessibleDescription = "CO2 gas valve";
            this.v_CO2.BackColor = System.Drawing.Color.Blue;
            this.v_CO2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_CO2.ContextMenuStrip = this.valveMenu;
            this.v_CO2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_CO2.Device = null;
            this.v_CO2.ExtraResources = null;
            this.v_CO2.Location = new System.Drawing.Point(46, 275);
            this.v_CO2.Name = "v_CO2";
            this.v_CO2.Size = new System.Drawing.Size(19, 19);
            this.v_CO2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_CO2.TabIndex = 6;
            this.v_CO2.TabStop = false;
            this.v_CO2.Tag = "";
            this.v_CO2.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_CO2.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_CO2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_CO2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_O2
            // 
            this.v_O2.AccessibleDescription = "O2 gas valve";
            this.v_O2.BackColor = System.Drawing.Color.Blue;
            this.v_O2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_O2.ContextMenuStrip = this.valveMenu;
            this.v_O2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_O2.Device = null;
            this.v_O2.ExtraResources = null;
            this.v_O2.Location = new System.Drawing.Point(75, 212);
            this.v_O2.Name = "v_O2";
            this.v_O2.Size = new System.Drawing.Size(19, 19);
            this.v_O2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_O2.TabIndex = 6;
            this.v_O2.TabStop = false;
            this.v_O2.Tag = "";
            this.v_O2.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_O2.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_O2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_O2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // p_Ambient
            // 
            this.p_Ambient.AccessibleDescription = "Ambient pressure";
            this.p_Ambient.BackColor = settings1.GaugePressureColor;
            this.p_Ambient.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.p_Ambient.ClipMaximum = false;
            this.p_Ambient.ClipMinimum = false;
            this.p_Ambient.Device = null;
            this.p_Ambient.DeviceOn = false;
            this.p_Ambient.DeviceState = null;
            this.p_Ambient.DisplayFormat = "0.0";
            this.p_Ambient.Error = 0;
            this.p_Ambient.LinkedControl = null;
            this.p_Ambient.Location = new System.Drawing.Point(93, 69);
            this.p_Ambient.Maximum = 1690D;
            this.p_Ambient.Minimum = 0D;
            this.p_Ambient.Name = "p_Ambient";
            this.p_Ambient.OverRange = false;
            this.p_Ambient.Prefix = null;
            this.p_Ambient.SignificantDigits = 3;
            this.p_Ambient.Size = new System.Drawing.Size(42, 18);
            this.p_Ambient.Suffix = null;
            this.p_Ambient.TabIndex = 119;
            this.p_Ambient.Tag = "";
            this.p_Ambient.Text = "0.0";
            this.p_Ambient.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.p_Ambient.UnderRange = false;
            this.p_Ambient.Decorate += new System.EventHandler(this.onPressureChanged);
            this.p_Ambient.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.p_Ambient.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // t_Ambient
            // 
            this.t_Ambient.AccessibleDescription = "Ambient temperature";
            this.t_Ambient.BackColor = System.Drawing.Color.Silver;
            this.t_Ambient.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.t_Ambient.ClipMaximum = false;
            this.t_Ambient.ClipMinimum = false;
            this.t_Ambient.Device = null;
            this.t_Ambient.DeviceOn = false;
            this.t_Ambient.DeviceState = null;
            this.t_Ambient.DisplayFormat = "0.00";
            this.t_Ambient.Error = 0;
            this.t_Ambient.LinkedControl = null;
            this.t_Ambient.Location = new System.Drawing.Point(93, 87);
            this.t_Ambient.Maximum = 125D;
            this.t_Ambient.Minimum = 0D;
            this.t_Ambient.Name = "t_Ambient";
            this.t_Ambient.OverRange = false;
            this.t_Ambient.Prefix = null;
            this.t_Ambient.SignificantDigits = 3;
            this.t_Ambient.Size = new System.Drawing.Size(42, 18);
            this.t_Ambient.Suffix = null;
            this.t_Ambient.TabIndex = 150;
            this.t_Ambient.Tag = "";
            this.t_Ambient.Text = "25.00";
            this.t_Ambient.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.t_Ambient.UnderRange = false;
            this.t_Ambient.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.t_Ambient.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.t_Ambient.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // d_LnManifold
            // 
            this.d_LnManifold.AccessibleDescription = "LN Manifold";
            this.d_LnManifold.AutoSize = true;
            this.d_LnManifold.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.d_LnManifold.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(193)))), ((int)(((byte)(221)))));
            this.d_LnManifold.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.d_LnManifold.ContextMenuStrip = this.tankMenu;
            this.d_LnManifold.Controls.Add(this.label39);
            this.d_LnManifold.Controls.Add(this.label16);
            this.d_LnManifold.Controls.Add(this.label14);
            this.d_LnManifold.Controls.Add(this.label13);
            this.d_LnManifold.Controls.Add(this.ts_LnManifold);
            this.d_LnManifold.Controls.Add(this.v_LN_VTC3);
            this.d_LnManifold.Controls.Add(this.v_LN_KV);
            this.d_LnManifold.Controls.Add(this.v_LN_VTC1);
            this.d_LnManifold.Controls.Add(this.v_LN_VTC2);
            this.d_LnManifold.Location = new System.Drawing.Point(467, 39);
            this.d_LnManifold.Name = "d_LnManifold";
            this.d_LnManifold.Padding = new System.Windows.Forms.Padding(3);
            this.d_LnManifold.Size = new System.Drawing.Size(105, 73);
            this.d_LnManifold.TabIndex = 541;
            this.d_LnManifold.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.d_LnManifold.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // tankMenu
            // 
            this.tankMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.LnManifoldTurnOnOffMenuItem,
            this.tankFillNowMenuItem});
            this.tankMenu.Name = "valveContextMenu";
            this.tankMenu.ShowImageMargin = false;
            this.tankMenu.Size = new System.Drawing.Size(93, 48);
            this.tankMenu.Tag = "";
            this.tankMenu.Opening += new System.ComponentModel.CancelEventHandler(this.LnManifoldMenu_Opening);
            // 
            // LnManifoldTurnOnOffMenuItem
            // 
            this.LnManifoldTurnOnOffMenuItem.Name = "LnManifoldTurnOnOffMenuItem";
            this.LnManifoldTurnOnOffMenuItem.Size = new System.Drawing.Size(92, 22);
            this.LnManifoldTurnOnOffMenuItem.Tag = "";
            this.LnManifoldTurnOnOffMenuItem.Text = "Turn On";
            this.LnManifoldTurnOnOffMenuItem.Click += new System.EventHandler(this.LnManifoldTurnOnOffMenuItem_Click);
            // 
            // tankFillNowMenuItem
            // 
            this.tankFillNowMenuItem.Name = "tankFillNowMenuItem";
            this.tankFillNowMenuItem.Size = new System.Drawing.Size(92, 22);
            this.tankFillNowMenuItem.Text = "Fill now";
            this.tankFillNowMenuItem.Click += new System.EventHandler(this.LnManifoldFillNowMenuItem_Click);
            // 
            // label39
            // 
            this.label39.AccessibleDescription = "LN Tank";
            this.label39.AccessibleName = "";
            this.label39.AutoSize = true;
            this.label39.BackColor = System.Drawing.Color.Transparent;
            this.label39.ContextMenuStrip = this.tankMenu;
            this.label39.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label39.Location = new System.Drawing.Point(32, 36);
            this.label39.Margin = new System.Windows.Forms.Padding(0);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(15, 9);
            this.label39.TabIndex = 550;
            this.label39.Text = "KV";
            this.label39.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label39.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.label39.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // label16
            // 
            this.label16.AccessibleDescription = "LN Tank";
            this.label16.AccessibleName = "";
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.ContextMenuStrip = this.tankMenu;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(4, 36);
            this.label16.Margin = new System.Windows.Forms.Padding(0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(24, 9);
            this.label16.TabIndex = 550;
            this.label16.Text = "VTT3";
            this.label16.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label16.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.label16.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // label14
            // 
            this.label14.AccessibleDescription = "LN Tank";
            this.label14.AccessibleName = "";
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.ContextMenuStrip = this.tankMenu;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(52, 36);
            this.label14.Margin = new System.Windows.Forms.Padding(0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(24, 9);
            this.label14.TabIndex = 550;
            this.label14.Text = "VTT2";
            this.label14.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label14.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.label14.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // label13
            // 
            this.label13.AccessibleDescription = "LN Tank";
            this.label13.AccessibleName = "";
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.ContextMenuStrip = this.tankMenu;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(76, 36);
            this.label13.Margin = new System.Windows.Forms.Padding(0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(24, 9);
            this.label13.TabIndex = 550;
            this.label13.Text = "VTT1";
            this.label13.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label13.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.label13.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ts_LnManifold
            // 
            this.ts_LnManifold.AccessibleDescription = "LN Manifold level sensor";
            this.ts_LnManifold.BackColor = System.Drawing.Color.Silver;
            this.ts_LnManifold.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ts_LnManifold.ClipMaximum = false;
            this.ts_LnManifold.ClipMinimum = false;
            this.ts_LnManifold.ContextMenuStrip = this.tankMenu;
            this.ts_LnManifold.Device = null;
            this.ts_LnManifold.DeviceOn = false;
            this.ts_LnManifold.DeviceState = null;
            this.ts_LnManifold.DisplayFormat = "0";
            this.ts_LnManifold.Error = 0;
            this.ts_LnManifold.LinkedControl = null;
            this.ts_LnManifold.Location = new System.Drawing.Point(30, 9);
            this.ts_LnManifold.Maximum = 500D;
            this.ts_LnManifold.Minimum = -196D;
            this.ts_LnManifold.Name = "ts_LnManifold";
            this.ts_LnManifold.OverRange = false;
            this.ts_LnManifold.Prefix = null;
            this.ts_LnManifold.SignificantDigits = 3;
            this.ts_LnManifold.Size = new System.Drawing.Size(46, 18);
            this.ts_LnManifold.Suffix = null;
            this.ts_LnManifold.TabIndex = 540;
            this.ts_LnManifold.Tag = "";
            this.ts_LnManifold.Text = "0";
            this.ts_LnManifold.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ts_LnManifold.UnderRange = false;
            this.ts_LnManifold.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.ts_LnManifold.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ts_LnManifold.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_LN_VTC3
            // 
            this.v_LN_VTC3.AccessibleDescription = "LN-VTC3 valve";
            this.v_LN_VTC3.BackColor = System.Drawing.Color.Blue;
            this.v_LN_VTC3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_LN_VTC3.ContextMenuStrip = this.valveMenu;
            this.v_LN_VTC3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_LN_VTC3.Device = null;
            this.v_LN_VTC3.ExtraResources = null;
            this.v_LN_VTC3.Location = new System.Drawing.Point(6, 46);
            this.v_LN_VTC3.Name = "v_LN_VTC3";
            this.v_LN_VTC3.Size = new System.Drawing.Size(19, 19);
            this.v_LN_VTC3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_LN_VTC3.TabIndex = 532;
            this.v_LN_VTC3.TabStop = false;
            this.v_LN_VTC3.Tag = "";
            this.v_LN_VTC3.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_LN_VTC3.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_LN_VTC3.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_LN_VTC3.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_LN_KV
            // 
            this.v_LN_KV.AccessibleDescription = "LN-KV valve";
            this.v_LN_KV.BackColor = System.Drawing.Color.Blue;
            this.v_LN_KV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_LN_KV.ContextMenuStrip = this.valveMenu;
            this.v_LN_KV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_LN_KV.Device = null;
            this.v_LN_KV.ExtraResources = null;
            this.v_LN_KV.Location = new System.Drawing.Point(30, 46);
            this.v_LN_KV.Name = "v_LN_KV";
            this.v_LN_KV.Size = new System.Drawing.Size(19, 19);
            this.v_LN_KV.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_LN_KV.TabIndex = 533;
            this.v_LN_KV.TabStop = false;
            this.v_LN_KV.Tag = "";
            this.v_LN_KV.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_LN_KV.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_LN_KV.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_LN_KV.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_LN_VTC1
            // 
            this.v_LN_VTC1.AccessibleDescription = "LN-VTC1 valve";
            this.v_LN_VTC1.BackColor = System.Drawing.Color.Blue;
            this.v_LN_VTC1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_LN_VTC1.ContextMenuStrip = this.valveMenu;
            this.v_LN_VTC1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_LN_VTC1.Device = null;
            this.v_LN_VTC1.ExtraResources = null;
            this.v_LN_VTC1.Location = new System.Drawing.Point(78, 46);
            this.v_LN_VTC1.Name = "v_LN_VTC1";
            this.v_LN_VTC1.Size = new System.Drawing.Size(19, 19);
            this.v_LN_VTC1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_LN_VTC1.TabIndex = 517;
            this.v_LN_VTC1.TabStop = false;
            this.v_LN_VTC1.Tag = "";
            this.v_LN_VTC1.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_LN_VTC1.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_LN_VTC1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_LN_VTC1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_LN_VTC2
            // 
            this.v_LN_VTC2.AccessibleDescription = "LN-VTC2 valve";
            this.v_LN_VTC2.BackColor = System.Drawing.Color.Blue;
            this.v_LN_VTC2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_LN_VTC2.ContextMenuStrip = this.valveMenu;
            this.v_LN_VTC2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_LN_VTC2.Device = null;
            this.v_LN_VTC2.ExtraResources = null;
            this.v_LN_VTC2.Location = new System.Drawing.Point(54, 46);
            this.v_LN_VTC2.Name = "v_LN_VTC2";
            this.v_LN_VTC2.Size = new System.Drawing.Size(19, 19);
            this.v_LN_VTC2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_LN_VTC2.TabIndex = 530;
            this.v_LN_VTC2.TabStop = false;
            this.v_LN_VTC2.Tag = "";
            this.v_LN_VTC2.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_LN_VTC2.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_LN_VTC2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_LN_VTC2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // debugLabel3
            // 
            this.debugLabel3.AccessibleDescription = "";
            this.debugLabel3.BackColor = System.Drawing.Color.LightGray;
            this.debugLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.debugLabel3.Location = new System.Drawing.Point(465, 513);
            this.debugLabel3.Margin = new System.Windows.Forms.Padding(0);
            this.debugLabel3.Name = "debugLabel3";
            this.debugLabel3.Size = new System.Drawing.Size(244, 12);
            this.debugLabel3.TabIndex = 521;
            // 
            // debugLabel2
            // 
            this.debugLabel2.AccessibleDescription = "";
            this.debugLabel2.BackColor = System.Drawing.Color.LightGray;
            this.debugLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.debugLabel2.Location = new System.Drawing.Point(465, 501);
            this.debugLabel2.Margin = new System.Windows.Forms.Padding(0);
            this.debugLabel2.Name = "debugLabel2";
            this.debugLabel2.Size = new System.Drawing.Size(244, 12);
            this.debugLabel2.TabIndex = 520;
            // 
            // debugLabel1
            // 
            this.debugLabel1.AccessibleDescription = "";
            this.debugLabel1.BackColor = System.Drawing.Color.LightGray;
            this.debugLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.debugLabel1.Location = new System.Drawing.Point(465, 489);
            this.debugLabel1.Margin = new System.Windows.Forms.Padding(0);
            this.debugLabel1.Name = "debugLabel1";
            this.debugLabel1.Size = new System.Drawing.Size(244, 12);
            this.debugLabel1.TabIndex = 519;
            // 
            // ts_LnOverflow
            // 
            this.ts_LnOverflow.AccessibleDescription = "LN overflow sensor";
            this.ts_LnOverflow.BackColor = System.Drawing.Color.Transparent;
            this.ts_LnOverflow.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ts_LnOverflow.ClipMaximum = false;
            this.ts_LnOverflow.ClipMinimum = false;
            this.ts_LnOverflow.Device = null;
            this.ts_LnOverflow.DeviceOn = false;
            this.ts_LnOverflow.DeviceState = null;
            this.ts_LnOverflow.DisplayFormat = "0";
            this.ts_LnOverflow.Error = 0;
            this.ts_LnOverflow.LinkedControl = null;
            this.ts_LnOverflow.Location = new System.Drawing.Point(467, 114);
            this.ts_LnOverflow.Maximum = 500D;
            this.ts_LnOverflow.Minimum = -196D;
            this.ts_LnOverflow.Name = "ts_LnOverflow";
            this.ts_LnOverflow.OverRange = false;
            this.ts_LnOverflow.Prefix = "LN overflow:  ";
            this.ts_LnOverflow.SignificantDigits = 3;
            this.ts_LnOverflow.Size = new System.Drawing.Size(106, 15);
            this.ts_LnOverflow.Suffix = " °C";
            this.ts_LnOverflow.TabIndex = 510;
            this.ts_LnOverflow.Tag = "";
            this.ts_LnOverflow.Text = "LN overflow:  25 °C";
            this.ts_LnOverflow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ts_LnOverflow.UnderRange = false;
            this.ts_LnOverflow.Decorate += new System.EventHandler(this.onTemperatureChanged);
            this.ts_LnOverflow.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ts_LnOverflow.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Location = new System.Drawing.Point(751, 29);
            this.label7.Margin = new System.Windows.Forms.Padding(0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(80, 13);
            this.label7.TabIndex = 362;
            this.label7.Text = "System Up time";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProcessComboBox
            // 
            this.ProcessComboBox.AccessibleDescription = "Select a process to run";
            this.ProcessComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.ProcessComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.ProcessComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.ProcessComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ProcessComboBox.FormattingEnabled = true;
            this.ProcessComboBox.IntegralHeight = false;
            this.ProcessComboBox.Location = new System.Drawing.Point(545, 424);
            this.ProcessComboBox.MaxDropDownItems = 10;
            this.ProcessComboBox.Name = "ProcessComboBox";
            this.ProcessComboBox.Size = new System.Drawing.Size(290, 21);
            this.ProcessComboBox.TabIndex = 7;
            this.ProcessComboBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ProcessListEnterKeyHandler);
            this.ProcessComboBox.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ProcessComboBox.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // RunTimeLabel
            // 
            this.RunTimeLabel.AccessibleDescription = "System up time";
            this.RunTimeLabel.BackColor = System.Drawing.Color.Silver;
            this.RunTimeLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.RunTimeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RunTimeLabel.Location = new System.Drawing.Point(748, 44);
            this.RunTimeLabel.Name = "RunTimeLabel";
            this.RunTimeLabel.Size = new System.Drawing.Size(87, 18);
            this.RunTimeLabel.TabIndex = 330;
            this.RunTimeLabel.Tag = "";
            this.RunTimeLabel.Text = "365 24:00:00.0";
            this.RunTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.RunTimeLabel.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.RunTimeLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ProcessTimeLabel
            // 
            this.ProcessTimeLabel.AccessibleDescription = "Active or most recent process time";
            this.ProcessTimeLabel.BackColor = System.Drawing.Color.Silver;
            this.ProcessTimeLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ProcessTimeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProcessTimeLabel.Location = new System.Drawing.Point(464, 426);
            this.ProcessTimeLabel.Name = "ProcessTimeLabel";
            this.ProcessTimeLabel.Size = new System.Drawing.Size(75, 19);
            this.ProcessTimeLabel.TabIndex = 329;
            this.ProcessTimeLabel.Tag = "";
            this.ProcessTimeLabel.Text = "24:00:00.000";
            this.ProcessTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ProcessTimeLabel.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ProcessTimeLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ProcessStepTimeLabel
            // 
            this.ProcessStepTimeLabel.AccessibleDescription = "Active or most recent process step time";
            this.ProcessStepTimeLabel.BackColor = System.Drawing.Color.Silver;
            this.ProcessStepTimeLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ProcessStepTimeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProcessStepTimeLabel.Location = new System.Drawing.Point(464, 446);
            this.ProcessStepTimeLabel.Name = "ProcessStepTimeLabel";
            this.ProcessStepTimeLabel.Size = new System.Drawing.Size(75, 19);
            this.ProcessStepTimeLabel.TabIndex = 328;
            this.ProcessStepTimeLabel.Tag = "";
            this.ProcessStepTimeLabel.Text = "24:00:00.000";
            this.ProcessStepTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ProcessStepTimeLabel.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ProcessStepTimeLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ProcessSubStepTimeLabel
            // 
            this.ProcessSubStepTimeLabel.AccessibleDescription = "Active or most recent process substep time";
            this.ProcessSubStepTimeLabel.BackColor = System.Drawing.Color.Silver;
            this.ProcessSubStepTimeLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ProcessSubStepTimeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProcessSubStepTimeLabel.Location = new System.Drawing.Point(464, 466);
            this.ProcessSubStepTimeLabel.Name = "ProcessSubStepTimeLabel";
            this.ProcessSubStepTimeLabel.Size = new System.Drawing.Size(75, 19);
            this.ProcessSubStepTimeLabel.TabIndex = 327;
            this.ProcessSubStepTimeLabel.Tag = "";
            this.ProcessSubStepTimeLabel.Text = "24:00:00.000";
            this.ProcessSubStepTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ProcessSubStepTimeLabel.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ProcessSubStepTimeLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ProcessSubStepLabel
            // 
            this.ProcessSubStepLabel.AccessibleDescription = "Current process sub-step";
            this.ProcessSubStepLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ProcessSubStepLabel.Location = new System.Drawing.Point(545, 466);
            this.ProcessSubStepLabel.Name = "ProcessSubStepLabel";
            this.ProcessSubStepLabel.Size = new System.Drawing.Size(290, 19);
            this.ProcessSubStepLabel.TabIndex = 212;
            this.ProcessSubStepLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ProcessSubStepLabel.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ProcessSubStepLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ProcessStepLabel
            // 
            this.ProcessStepLabel.AccessibleDescription = "Current process step";
            this.ProcessStepLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ProcessStepLabel.Location = new System.Drawing.Point(545, 446);
            this.ProcessStepLabel.Name = "ProcessStepLabel";
            this.ProcessStepLabel.Size = new System.Drawing.Size(290, 19);
            this.ProcessStepLabel.TabIndex = 211;
            this.ProcessStepLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ProcessStepLabel.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ProcessStepLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // startButton
            // 
            this.startButton.AutoSize = true;
            this.startButton.Location = new System.Drawing.Point(760, 488);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(75, 23);
            this.startButton.TabIndex = 8;
            this.startButton.Tag = "";
            this.startButton.Text = "Start";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            this.startButton.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.startButton.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_KVE_VM2
            // 
            this.v_KVE_VM2.AccessibleDescription = "KVE-VM2 valve";
            this.v_KVE_VM2.BackColor = System.Drawing.Color.Blue;
            this.v_KVE_VM2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_KVE_VM2.ContextMenuStrip = this.valveMenu;
            this.v_KVE_VM2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_KVE_VM2.Device = null;
            this.v_KVE_VM2.ExtraResources = null;
            this.v_KVE_VM2.Location = new System.Drawing.Point(766, 251);
            this.v_KVE_VM2.Name = "v_KVE_VM2";
            this.v_KVE_VM2.Size = new System.Drawing.Size(19, 19);
            this.v_KVE_VM2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_KVE_VM2.TabIndex = 188;
            this.v_KVE_VM2.TabStop = false;
            this.v_KVE_VM2.Tag = "";
            this.v_KVE_VM2.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_KVE_VM2.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_KVE_VM2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_KVE_VM2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_KV_KVE
            // 
            this.v_KV_KVE.AccessibleDescription = "KV-KVE valve";
            this.v_KV_KVE.BackColor = System.Drawing.Color.Blue;
            this.v_KV_KVE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_KV_KVE.ContextMenuStrip = this.valveMenu;
            this.v_KV_KVE.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_KV_KVE.Device = null;
            this.v_KV_KVE.ExtraResources = null;
            this.v_KV_KVE.Location = new System.Drawing.Point(740, 277);
            this.v_KV_KVE.Name = "v_KV_KVE";
            this.v_KV_KVE.Size = new System.Drawing.Size(19, 19);
            this.v_KV_KVE.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_KV_KVE.TabIndex = 188;
            this.v_KV_KVE.TabStop = false;
            this.v_KV_KVE.Tag = "";
            this.v_KV_KVE.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_KV_KVE.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_KV_KVE.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_KV_KVE.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_GKV_KV
            // 
            this.v_GKV_KV.AccessibleDescription = "GKV-KV valve";
            this.v_GKV_KV.BackColor = System.Drawing.Color.Blue;
            this.v_GKV_KV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_GKV_KV.ContextMenuStrip = this.valveMenu;
            this.v_GKV_KV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_GKV_KV.Device = null;
            this.v_GKV_KV.ExtraResources = null;
            this.v_GKV_KV.Location = new System.Drawing.Point(688, 303);
            this.v_GKV_KV.Name = "v_GKV_KV";
            this.v_GKV_KV.Size = new System.Drawing.Size(19, 19);
            this.v_GKV_KV.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_GKV_KV.TabIndex = 188;
            this.v_GKV_KV.TabStop = false;
            this.v_GKV_KV.Tag = "";
            this.v_GKV_KV.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_GKV_KV.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_GKV_KV.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_GKV_KV.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_NE_KV
            // 
            this.v_NE_KV.AccessibleDescription = "NE-KV valve";
            this.v_NE_KV.BackColor = System.Drawing.Color.Blue;
            this.v_NE_KV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_NE_KV.ContextMenuStrip = this.valveMenu;
            this.v_NE_KV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_NE_KV.Device = null;
            this.v_NE_KV.ExtraResources = null;
            this.v_NE_KV.Location = new System.Drawing.Point(662, 277);
            this.v_NE_KV.Name = "v_NE_KV";
            this.v_NE_KV.Size = new System.Drawing.Size(19, 19);
            this.v_NE_KV.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_NE_KV.TabIndex = 188;
            this.v_NE_KV.TabStop = false;
            this.v_NE_KV.Tag = "";
            this.v_NE_KV.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_NE_KV.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_NE_KV.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_NE_KV.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_NE_VM2
            // 
            this.v_NE_VM2.AccessibleDescription = "NE-VM2 valve";
            this.v_NE_VM2.BackColor = System.Drawing.Color.Blue;
            this.v_NE_VM2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_NE_VM2.ContextMenuStrip = this.valveMenu;
            this.v_NE_VM2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_NE_VM2.Device = null;
            this.v_NE_VM2.ExtraResources = null;
            this.v_NE_VM2.Location = new System.Drawing.Point(636, 251);
            this.v_NE_VM2.Name = "v_NE_VM2";
            this.v_NE_VM2.Size = new System.Drawing.Size(19, 19);
            this.v_NE_VM2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_NE_VM2.TabIndex = 188;
            this.v_NE_VM2.TabStop = false;
            this.v_NE_VM2.Tag = "";
            this.v_NE_VM2.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_NE_VM2.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_NE_VM2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_NE_VM2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_VTT3_NE
            // 
            this.v_VTT3_NE.AccessibleDescription = "VTT3-NE valve";
            this.v_VTT3_NE.BackColor = System.Drawing.Color.Blue;
            this.v_VTT3_NE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_VTT3_NE.ContextMenuStrip = this.valveMenu;
            this.v_VTT3_NE.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_VTT3_NE.Device = null;
            this.v_VTT3_NE.ExtraResources = null;
            this.v_VTT3_NE.Location = new System.Drawing.Point(610, 277);
            this.v_VTT3_NE.Name = "v_VTT3_NE";
            this.v_VTT3_NE.Size = new System.Drawing.Size(19, 19);
            this.v_VTT3_NE.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_VTT3_NE.TabIndex = 188;
            this.v_VTT3_NE.TabStop = false;
            this.v_VTT3_NE.Tag = "";
            this.v_VTT3_NE.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_VTT3_NE.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_VTT3_NE.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_VTT3_NE.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_CuAg_VTT3
            // 
            this.v_CuAg_VTT3.AccessibleDescription = "CuAg-VTT3 valve";
            this.v_CuAg_VTT3.BackColor = System.Drawing.Color.Blue;
            this.v_CuAg_VTT3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_CuAg_VTT3.ContextMenuStrip = this.valveMenu;
            this.v_CuAg_VTT3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_CuAg_VTT3.Device = null;
            this.v_CuAg_VTT3.ExtraResources = null;
            this.v_CuAg_VTT3.Location = new System.Drawing.Point(558, 277);
            this.v_CuAg_VTT3.Name = "v_CuAg_VTT3";
            this.v_CuAg_VTT3.Size = new System.Drawing.Size(19, 19);
            this.v_CuAg_VTT3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_CuAg_VTT3.TabIndex = 188;
            this.v_CuAg_VTT3.TabStop = false;
            this.v_CuAg_VTT3.Tag = "";
            this.v_CuAg_VTT3.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_CuAg_VTT3.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_CuAg_VTT3.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_CuAg_VTT3.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_VTT2_CuAg
            // 
            this.v_VTT2_CuAg.AccessibleDescription = "VTT2-CuAg valve";
            this.v_VTT2_CuAg.BackColor = System.Drawing.Color.Blue;
            this.v_VTT2_CuAg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_VTT2_CuAg.ContextMenuStrip = this.valveMenu;
            this.v_VTT2_CuAg.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_VTT2_CuAg.Device = null;
            this.v_VTT2_CuAg.ExtraResources = null;
            this.v_VTT2_CuAg.Location = new System.Drawing.Point(480, 277);
            this.v_VTT2_CuAg.Name = "v_VTT2_CuAg";
            this.v_VTT2_CuAg.Size = new System.Drawing.Size(19, 19);
            this.v_VTT2_CuAg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_VTT2_CuAg.TabIndex = 188;
            this.v_VTT2_CuAg.TabStop = false;
            this.v_VTT2_CuAg.Tag = "";
            this.v_VTT2_CuAg.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_VTT2_CuAg.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_VTT2_CuAg.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_VTT2_CuAg.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_QB_VTT2
            // 
            this.v_QB_VTT2.AccessibleDescription = "QB-VTT2 valve";
            this.v_QB_VTT2.BackColor = System.Drawing.Color.Blue;
            this.v_QB_VTT2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_QB_VTT2.ContextMenuStrip = this.valveMenu;
            this.v_QB_VTT2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_QB_VTT2.Device = null;
            this.v_QB_VTT2.ExtraResources = null;
            this.v_QB_VTT2.Location = new System.Drawing.Point(428, 251);
            this.v_QB_VTT2.Name = "v_QB_VTT2";
            this.v_QB_VTT2.Size = new System.Drawing.Size(19, 19);
            this.v_QB_VTT2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_QB_VTT2.TabIndex = 188;
            this.v_QB_VTT2.TabStop = false;
            this.v_QB_VTT2.Tag = "";
            this.v_QB_VTT2.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_QB_VTT2.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_QB_VTT2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_QB_VTT2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_VTT1_VTT2
            // 
            this.v_VTT1_VTT2.AccessibleDescription = "VTT1-VTT2 valve";
            this.v_VTT1_VTT2.BackColor = System.Drawing.Color.Blue;
            this.v_VTT1_VTT2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_VTT1_VTT2.ContextMenuStrip = this.valveMenu;
            this.v_VTT1_VTT2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_VTT1_VTT2.Device = null;
            this.v_VTT1_VTT2.ExtraResources = null;
            this.v_VTT1_VTT2.Location = new System.Drawing.Point(402, 277);
            this.v_VTT1_VTT2.Name = "v_VTT1_VTT2";
            this.v_VTT1_VTT2.Size = new System.Drawing.Size(19, 19);
            this.v_VTT1_VTT2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_VTT1_VTT2.TabIndex = 188;
            this.v_VTT1_VTT2.TabStop = false;
            this.v_VTT1_VTT2.Tag = "";
            this.v_VTT1_VTT2.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_VTT1_VTT2.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_VTT1_VTT2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_VTT1_VTT2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_VTT1_QB
            // 
            this.v_VTT1_QB.AccessibleDescription = "VTT1-QB valve";
            this.v_VTT1_QB.BackColor = System.Drawing.Color.Blue;
            this.v_VTT1_QB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_VTT1_QB.ContextMenuStrip = this.valveMenu;
            this.v_VTT1_QB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_VTT1_QB.Device = null;
            this.v_VTT1_QB.ExtraResources = null;
            this.v_VTT1_QB.Location = new System.Drawing.Point(350, 251);
            this.v_VTT1_QB.Name = "v_VTT1_QB";
            this.v_VTT1_QB.Size = new System.Drawing.Size(19, 19);
            this.v_VTT1_QB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_VTT1_QB.TabIndex = 188;
            this.v_VTT1_QB.TabStop = false;
            this.v_VTT1_QB.Tag = "";
            this.v_VTT1_QB.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_VTT1_QB.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_VTT1_QB.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_VTT1_QB.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_S1_VTT1
            // 
            this.v_S1_VTT1.AccessibleDescription = "S1-VTT1 valve";
            this.v_S1_VTT1.BackColor = System.Drawing.Color.Blue;
            this.v_S1_VTT1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_S1_VTT1.ContextMenuStrip = this.valveMenu;
            this.v_S1_VTT1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_S1_VTT1.Device = null;
            this.v_S1_VTT1.ExtraResources = null;
            this.v_S1_VTT1.Location = new System.Drawing.Point(324, 277);
            this.v_S1_VTT1.Name = "v_S1_VTT1";
            this.v_S1_VTT1.Size = new System.Drawing.Size(19, 19);
            this.v_S1_VTT1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_S1_VTT1.TabIndex = 188;
            this.v_S1_VTT1.TabStop = false;
            this.v_S1_VTT1.Tag = "";
            this.v_S1_VTT1.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_S1_VTT1.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_S1_VTT1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_S1_VTT1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_S1_VM1
            // 
            this.v_S1_VM1.AccessibleDescription = "S1-VM1 valve";
            this.v_S1_VM1.BackColor = System.Drawing.Color.Blue;
            this.v_S1_VM1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_S1_VM1.ContextMenuStrip = this.valveMenu;
            this.v_S1_VM1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_S1_VM1.Device = null;
            this.v_S1_VM1.ExtraResources = null;
            this.v_S1_VM1.Location = new System.Drawing.Point(298, 251);
            this.v_S1_VM1.Name = "v_S1_VM1";
            this.v_S1_VM1.Size = new System.Drawing.Size(19, 19);
            this.v_S1_VM1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_S1_VM1.TabIndex = 188;
            this.v_S1_VM1.TabStop = false;
            this.v_S1_VM1.Tag = "";
            this.v_S1_VM1.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_S1_VM1.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_S1_VM1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_S1_VM1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_S2_S1
            // 
            this.v_S2_S1.AccessibleDescription = "S2-S1 valve";
            this.v_S2_S1.BackColor = System.Drawing.Color.Blue;
            this.v_S2_S1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_S2_S1.ContextMenuStrip = this.valveMenu;
            this.v_S2_S1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_S2_S1.Device = null;
            this.v_S2_S1.ExtraResources = null;
            this.v_S2_S1.Location = new System.Drawing.Point(272, 277);
            this.v_S2_S1.Name = "v_S2_S1";
            this.v_S2_S1.Size = new System.Drawing.Size(19, 19);
            this.v_S2_S1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_S2_S1.TabIndex = 188;
            this.v_S2_S1.TabStop = false;
            this.v_S2_S1.Tag = "";
            this.v_S2_S1.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_S2_S1.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_S2_S1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_S2_S1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_S3_S2
            // 
            this.v_S3_S2.AccessibleDescription = "S3-S2 valve";
            this.v_S3_S2.BackColor = System.Drawing.Color.Blue;
            this.v_S3_S2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_S3_S2.ContextMenuStrip = this.valveMenu;
            this.v_S3_S2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_S3_S2.Device = null;
            this.v_S3_S2.ExtraResources = null;
            this.v_S3_S2.Location = new System.Drawing.Point(220, 277);
            this.v_S3_S2.Name = "v_S3_S2";
            this.v_S3_S2.Size = new System.Drawing.Size(19, 19);
            this.v_S3_S2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_S3_S2.TabIndex = 188;
            this.v_S3_S2.TabStop = false;
            this.v_S3_S2.Tag = "";
            this.v_S3_S2.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_S3_S2.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_S3_S2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_S3_S2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_GSM_S3
            // 
            this.v_GSM_S3.AccessibleDescription = "GSM-S3 valve";
            this.v_GSM_S3.BackColor = System.Drawing.Color.Blue;
            this.v_GSM_S3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_GSM_S3.ContextMenuStrip = this.valveMenu;
            this.v_GSM_S3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_GSM_S3.Device = null;
            this.v_GSM_S3.ExtraResources = null;
            this.v_GSM_S3.Location = new System.Drawing.Point(168, 277);
            this.v_GSM_S3.Name = "v_GSM_S3";
            this.v_GSM_S3.Size = new System.Drawing.Size(19, 19);
            this.v_GSM_S3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_GSM_S3.TabIndex = 188;
            this.v_GSM_S3.TabStop = false;
            this.v_GSM_S3.Tag = "";
            this.v_GSM_S3.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_GSM_S3.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_GSM_S3.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_GSM_S3.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_HV1
            // 
            this.v_HV1.AccessibleDescription = "High vacuum valve 1";
            this.v_HV1.BackColor = System.Drawing.Color.Blue;
            this.v_HV1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_HV1.ContextMenuStrip = this.valveMenu;
            this.v_HV1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_HV1.Device = null;
            this.v_HV1.ExtraResources = null;
            this.v_HV1.Location = new System.Drawing.Point(298, 173);
            this.v_HV1.Name = "v_HV1";
            this.v_HV1.Size = new System.Drawing.Size(19, 19);
            this.v_HV1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_HV1.TabIndex = 188;
            this.v_HV1.TabStop = false;
            this.v_HV1.Tag = "";
            this.v_HV1.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_HV1.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_HV1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_HV1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_B1
            // 
            this.v_B1.AccessibleDescription = "Turbo pump 1 backing valve";
            this.v_B1.BackColor = System.Drawing.Color.Blue;
            this.v_B1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_B1.ContextMenuStrip = this.valveMenu;
            this.v_B1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_B1.Device = null;
            this.v_B1.ExtraResources = null;
            this.v_B1.Location = new System.Drawing.Point(272, 111);
            this.v_B1.Name = "v_B1";
            this.v_B1.Size = new System.Drawing.Size(19, 19);
            this.v_B1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_B1.TabIndex = 188;
            this.v_B1.TabStop = false;
            this.v_B1.Tag = "";
            this.v_B1.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_B1.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_B1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_B1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_LV1
            // 
            this.v_LV1.AccessibleDescription = "Low vacuum valve 1";
            this.v_LV1.BackColor = System.Drawing.Color.Blue;
            this.v_LV1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_LV1.ContextMenuStrip = this.valveMenu;
            this.v_LV1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_LV1.Device = null;
            this.v_LV1.ExtraResources = null;
            this.v_LV1.Location = new System.Drawing.Point(194, 173);
            this.v_LV1.Name = "v_LV1";
            this.v_LV1.Size = new System.Drawing.Size(19, 19);
            this.v_LV1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_LV1.TabIndex = 188;
            this.v_LV1.TabStop = false;
            this.v_LV1.Tag = "";
            this.v_LV1.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_LV1.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_LV1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_LV1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // v_ST1
            // 
            this.v_ST1.AccessibleDescription = "ST1 valve";
            this.v_ST1.BackColor = System.Drawing.Color.Blue;
            this.v_ST1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.v_ST1.ContextMenuStrip = this.valveMenu;
            this.v_ST1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.v_ST1.Device = null;
            this.v_ST1.ExtraResources = null;
            this.v_ST1.Location = new System.Drawing.Point(298, 303);
            this.v_ST1.Name = "v_ST1";
            this.v_ST1.Size = new System.Drawing.Size(19, 19);
            this.v_ST1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.v_ST1.TabIndex = 188;
            this.v_ST1.TabStop = false;
            this.v_ST1.Tag = "";
            this.v_ST1.Decorate += new System.EventHandler(this.onValveChanged);
            this.v_ST1.DoubleClick += new System.EventHandler(this.valveDoubleClick);
            this.v_ST1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.v_ST1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(469, 23);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 13);
            this.label4.TabIndex = 166;
            this.label4.Text = "LN Manifold";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(93, 54);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 166;
            this.label3.Text = "Ambient";
            // 
            // ugCLabel
            // 
            this.ugCLabel.AutoSize = true;
            this.ugCLabel.BackColor = System.Drawing.Color.Transparent;
            this.ugCLabel.Location = new System.Drawing.Point(703, 368);
            this.ugCLabel.Margin = new System.Windows.Forms.Padding(0);
            this.ugCLabel.Name = "ugCLabel";
            this.ugCLabel.Size = new System.Drawing.Size(56, 13);
            this.ugCLabel.TabIndex = 166;
            this.ugCLabel.Text = "µgC in MC";
            // 
            // label66
            // 
            this.label66.AutoSize = true;
            this.label66.BackColor = System.Drawing.Color.Transparent;
            this.label66.Location = new System.Drawing.Point(137, 72);
            this.label66.Margin = new System.Windows.Forms.Padding(0);
            this.label66.Name = "label66";
            this.label66.Size = new System.Drawing.Size(26, 13);
            this.label66.TabIndex = 152;
            this.label66.Text = "Torr";
            this.label66.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(137, 90);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(18, 13);
            this.label1.TabIndex = 152;
            this.label1.Text = "°C";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ArLabel1
            // 
            this.ArLabel1.AutoSize = true;
            this.ArLabel1.BackColor = System.Drawing.Color.Transparent;
            this.ArLabel1.Location = new System.Drawing.Point(143, 176);
            this.ArLabel1.Margin = new System.Windows.Forms.Padding(0);
            this.ArLabel1.Name = "ArLabel1";
            this.ArLabel1.Size = new System.Drawing.Size(17, 13);
            this.ArLabel1.TabIndex = 124;
            this.ArLabel1.Text = "Ar";
            // 
            // CO2Label1
            // 
            this.CO2Label1.AutoSize = true;
            this.CO2Label1.BackColor = System.Drawing.Color.Transparent;
            this.CO2Label1.Location = new System.Drawing.Point(42, 400);
            this.CO2Label1.Margin = new System.Windows.Forms.Padding(0);
            this.CO2Label1.Name = "CO2Label1";
            this.CO2Label1.Size = new System.Drawing.Size(28, 13);
            this.CO2Label1.TabIndex = 122;
            this.CO2Label1.Text = "CO2";
            // 
            // O2Label1
            // 
            this.O2Label1.AutoSize = true;
            this.O2Label1.BackColor = System.Drawing.Color.Transparent;
            this.O2Label1.Location = new System.Drawing.Point(75, 149);
            this.O2Label1.Margin = new System.Windows.Forms.Padding(0);
            this.O2Label1.Name = "O2Label1";
            this.O2Label1.Size = new System.Drawing.Size(21, 13);
            this.O2Label1.TabIndex = 120;
            this.O2Label1.Text = "O2";
            // 
            // S2Box
            // 
            this.S2Box.AccessibleDescription = "Sample inlet 2";
            this.S2Box.BackColor = System.Drawing.Color.Transparent;
            this.S2Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.S2Box.ErrorImage = null;
            this.S2Box.InitialImage = null;
            this.S2Box.Location = new System.Drawing.Point(238, 271);
            this.S2Box.Name = "S2Box";
            this.S2Box.Size = new System.Drawing.Size(35, 31);
            this.S2Box.TabIndex = 562;
            this.S2Box.TabStop = false;
            this.S2Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.S2Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // S3Box
            // 
            this.S3Box.AccessibleDescription = "Sample inlet 3";
            this.S3Box.BackColor = System.Drawing.Color.Transparent;
            this.S3Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.S3Box.ErrorImage = null;
            this.S3Box.InitialImage = null;
            this.S3Box.Location = new System.Drawing.Point(186, 271);
            this.S3Box.Name = "S3Box";
            this.S3Box.Size = new System.Drawing.Size(35, 31);
            this.S3Box.TabIndex = 562;
            this.S3Box.TabStop = false;
            this.S3Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.S3Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // d_RP1
            // 
            this.d_RP1.AccessibleDescription = "Roughing pump 1";
            this.d_RP1.BackColor = System.Drawing.Color.Transparent;
            this.d_RP1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.d_RP1.ContextMenuStrip = this.VacuumSystemMenu;
            this.d_RP1.Location = new System.Drawing.Point(184, 69);
            this.d_RP1.Name = "d_RP1";
            this.d_RP1.Size = new System.Drawing.Size(39, 39);
            this.d_RP1.TabIndex = 582;
            this.d_RP1.TabStop = false;
            this.d_RP1.DoubleClick += new System.EventHandler(this.vacuumSystem_DoubleClick);
            this.d_RP1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.d_RP1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // VacuumSystemMenu
            // 
            this.VacuumSystemMenu.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.VacuumSystemMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.VacuumSystemMenuTitle});
            this.VacuumSystemMenu.Name = "valveContextMenu";
            this.VacuumSystemMenu.ShowCheckMargin = true;
            this.VacuumSystemMenu.ShowImageMargin = false;
            this.VacuumSystemMenu.Size = new System.Drawing.Size(159, 26);
            this.VacuumSystemMenu.Tag = "";
            this.VacuumSystemMenu.Opening += new System.ComponentModel.CancelEventHandler(this.VacuumSystemMenu_Opening);
            // 
            // VacuumSystemMenuTitle
            // 
            this.VacuumSystemMenuTitle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.VacuumSystemMenuTitle.Name = "VacuumSystemMenuTitle";
            this.VacuumSystemMenuTitle.Size = new System.Drawing.Size(158, 22);
            this.VacuumSystemMenuTitle.Tag = "";
            this.VacuumSystemMenuTitle.Text = "Vacuum System";
            // 
            // d_TP2
            // 
            this.d_TP2.AccessibleDescription = "Turbo pump 2";
            this.d_TP2.AccessibleName = "";
            this.d_TP2.BackColor = System.Drawing.Color.Transparent;
            this.d_TP2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.d_TP2.ContextMenuStrip = this.VacuumSystemMenu;
            this.d_TP2.ErrorImage = null;
            this.d_TP2.InitialImage = null;
            this.d_TP2.Location = new System.Drawing.Point(763, 106);
            this.d_TP2.Name = "d_TP2";
            this.d_TP2.Size = new System.Drawing.Size(25, 45);
            this.d_TP2.TabIndex = 102;
            this.d_TP2.TabStop = false;
            this.d_TP2.Tag = "";
            this.d_TP2.DoubleClick += new System.EventHandler(this.vacuumSystem_DoubleClick);
            this.d_TP2.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.d_TP2.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // d_TP1
            // 
            this.d_TP1.AccessibleDescription = "Turbo pump 1";
            this.d_TP1.AccessibleName = "";
            this.d_TP1.BackColor = System.Drawing.Color.Transparent;
            this.d_TP1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.d_TP1.ContextMenuStrip = this.VacuumSystemMenu;
            this.d_TP1.ErrorImage = null;
            this.d_TP1.InitialImage = null;
            this.d_TP1.Location = new System.Drawing.Point(295, 106);
            this.d_TP1.Name = "d_TP1";
            this.d_TP1.Size = new System.Drawing.Size(25, 45);
            this.d_TP1.TabIndex = 102;
            this.d_TP1.TabStop = false;
            this.d_TP1.Tag = "";
            this.d_TP1.DoubleClick += new System.EventHandler(this.vacuumSystem_DoubleClick);
            this.d_TP1.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.d_TP1.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // KVEBox
            // 
            this.KVEBox.AccessibleDescription = "Known Volume Evacuation";
            this.KVEBox.BackColor = System.Drawing.Color.Transparent;
            this.KVEBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.KVEBox.ErrorImage = null;
            this.KVEBox.InitialImage = null;
            this.KVEBox.Location = new System.Drawing.Point(759, 270);
            this.KVEBox.Name = "KVEBox";
            this.KVEBox.Size = new System.Drawing.Size(73, 33);
            this.KVEBox.TabIndex = 562;
            this.KVEBox.TabStop = false;
            this.KVEBox.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.KVEBox.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // NEBox
            // 
            this.NEBox.AccessibleDescription = "Nitrogen Evacuation";
            this.NEBox.BackColor = System.Drawing.Color.Transparent;
            this.NEBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.NEBox.ErrorImage = null;
            this.NEBox.InitialImage = null;
            this.NEBox.Location = new System.Drawing.Point(629, 269);
            this.NEBox.Name = "NEBox";
            this.NEBox.Size = new System.Drawing.Size(35, 35);
            this.NEBox.TabIndex = 562;
            this.NEBox.TabStop = false;
            this.NEBox.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.NEBox.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // KVBox
            // 
            this.KVBox.AccessibleDescription = "Known volume";
            this.KVBox.BackColor = System.Drawing.Color.Transparent;
            this.KVBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.KVBox.ErrorImage = null;
            this.KVBox.InitialImage = null;
            this.KVBox.Location = new System.Drawing.Point(680, 271);
            this.KVBox.Name = "KVBox";
            this.KVBox.Size = new System.Drawing.Size(61, 33);
            this.KVBox.TabIndex = 562;
            this.KVBox.TabStop = false;
            this.KVBox.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.KVBox.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // PA2Box
            // 
            this.PA2Box.AccessibleDescription = "Pinch ampoule 2";
            this.PA2Box.BackColor = System.Drawing.Color.Transparent;
            this.PA2Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.PA2Box.ContextMenuStrip = this.LinePortStateMenu;
            this.PA2Box.ErrorImage = null;
            this.PA2Box.InitialImage = null;
            this.PA2Box.Location = new System.Drawing.Point(809, 322);
            this.PA2Box.Name = "PA2Box";
            this.PA2Box.Size = new System.Drawing.Size(27, 62);
            this.PA2Box.TabIndex = 562;
            this.PA2Box.TabStop = false;
            this.PA2Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.PA2Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // PA1Box
            // 
            this.PA1Box.AccessibleDescription = "Pinch ampoule 1";
            this.PA1Box.BackColor = System.Drawing.Color.Transparent;
            this.PA1Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.PA1Box.ContextMenuStrip = this.LinePortStateMenu;
            this.PA1Box.ErrorImage = null;
            this.PA1Box.InitialImage = null;
            this.PA1Box.Location = new System.Drawing.Point(783, 322);
            this.PA1Box.Name = "PA1Box";
            this.PA1Box.Size = new System.Drawing.Size(27, 62);
            this.PA1Box.TabIndex = 562;
            this.PA1Box.TabStop = false;
            this.PA1Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.PA1Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // VTC3Box
            // 
            this.VTC3Box.AccessibleDescription = "Variable temperature coldfinger 3";
            this.VTC3Box.BackColor = System.Drawing.Color.Transparent;
            this.VTC3Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.VTC3Box.ContextMenuStrip = this.vtcMenu;
            this.VTC3Box.ErrorImage = null;
            this.VTC3Box.InitialImage = null;
            this.VTC3Box.Location = new System.Drawing.Point(576, 298);
            this.VTC3Box.Name = "VTC3Box";
            this.VTC3Box.Size = new System.Drawing.Size(35, 28);
            this.VTC3Box.TabIndex = 562;
            this.VTC3Box.TabStop = false;
            this.VTC3Box.Click += new System.EventHandler(this.toggleLinkedControlVisibility);
            this.VTC3Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.VTC3Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // vtcMenu
            // 
            this.vtcMenu.Name = "valveContextMenu";
            this.vtcMenu.ShowCheckMargin = true;
            this.vtcMenu.ShowImageMargin = false;
            this.vtcMenu.Size = new System.Drawing.Size(61, 4);
            this.vtcMenu.Tag = "";
            this.vtcMenu.Opening += new System.ComponentModel.CancelEventHandler(this.VtcMenu_Opening);
            // 
            // VTC2Box
            // 
            this.VTC2Box.AccessibleDescription = "Variable temperature coldfinger 2";
            this.VTC2Box.BackColor = System.Drawing.Color.Transparent;
            this.VTC2Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.VTC2Box.ContextMenuStrip = this.vtcMenu;
            this.VTC2Box.ErrorImage = null;
            this.VTC2Box.InitialImage = null;
            this.VTC2Box.Location = new System.Drawing.Point(420, 299);
            this.VTC2Box.Name = "VTC2Box";
            this.VTC2Box.Size = new System.Drawing.Size(37, 28);
            this.VTC2Box.TabIndex = 562;
            this.VTC2Box.TabStop = false;
            this.VTC2Box.Click += new System.EventHandler(this.toggleLinkedControlVisibility);
            this.VTC2Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.VTC2Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // VTC1Box
            // 
            this.VTC1Box.AccessibleDescription = "Variable temperature coldfinger 1";
            this.VTC1Box.BackColor = System.Drawing.Color.Transparent;
            this.VTC1Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.VTC1Box.ContextMenuStrip = this.vtcMenu;
            this.VTC1Box.ErrorImage = null;
            this.VTC1Box.InitialImage = null;
            this.VTC1Box.Location = new System.Drawing.Point(342, 299);
            this.VTC1Box.Name = "VTC1Box";
            this.VTC1Box.Size = new System.Drawing.Size(38, 27);
            this.VTC1Box.TabIndex = 562;
            this.VTC1Box.TabStop = false;
            this.VTC1Box.Click += new System.EventHandler(this.toggleLinkedControlVisibility);
            this.VTC1Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.VTC1Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // GSMBox
            // 
            this.GSMBox.AccessibleDescription = "Gas supply manifold";
            this.GSMBox.BackColor = System.Drawing.Color.Transparent;
            this.GSMBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.GSMBox.ErrorImage = null;
            this.GSMBox.InitialImage = null;
            this.GSMBox.Location = new System.Drawing.Point(140, 230);
            this.GSMBox.Name = "GSMBox";
            this.GSMBox.Size = new System.Drawing.Size(28, 66);
            this.GSMBox.TabIndex = 562;
            this.GSMBox.TabStop = false;
            this.GSMBox.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.GSMBox.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // PYCBox
            // 
            this.PYCBox.AccessibleDescription = "PY1 & PY2";
            this.PYCBox.BackColor = System.Drawing.Color.Transparent;
            this.PYCBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.PYCBox.ContextMenuStrip = this.AutoManualMenu;
            this.PYCBox.ErrorImage = null;
            this.PYCBox.InitialImage = null;
            this.PYCBox.Location = new System.Drawing.Point(220, 326);
            this.PYCBox.Name = "PYCBox";
            this.PYCBox.Size = new System.Drawing.Size(53, 47);
            this.PYCBox.TabIndex = 590;
            this.PYCBox.TabStop = false;
            this.PYCBox.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.PYCBox.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // VM1Box
            // 
            this.VM1Box.AccessibleDescription = "Vacuum manifold 1";
            this.VM1Box.BackColor = System.Drawing.Color.Transparent;
            this.VM1Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.VM1Box.ContextMenuStrip = this.VacuumSystemMenu;
            this.VM1Box.ErrorImage = null;
            this.VM1Box.InitialImage = null;
            this.VM1Box.Location = new System.Drawing.Point(186, 191);
            this.VM1Box.Name = "VM1Box";
            this.VM1Box.Size = new System.Drawing.Size(140, 61);
            this.VM1Box.TabIndex = 562;
            this.VM1Box.TabStop = false;
            this.VM1Box.DoubleClick += new System.EventHandler(this.vacuumSystem_DoubleClick);
            this.VM1Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.VM1Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // VM2Box
            // 
            this.VM2Box.AccessibleDescription = "Vacuum manifold 2";
            this.VM2Box.BackColor = System.Drawing.Color.Transparent;
            this.VM2Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.VM2Box.ContextMenuStrip = this.VacuumSystemMenu;
            this.VM2Box.ErrorImage = null;
            this.VM2Box.InitialImage = null;
            this.VM2Box.Location = new System.Drawing.Point(629, 191);
            this.VM2Box.Name = "VM2Box";
            this.VM2Box.Size = new System.Drawing.Size(164, 61);
            this.VM2Box.TabIndex = 562;
            this.VM2Box.TabStop = false;
            this.VM2Box.DoubleClick += new System.EventHandler(this.vacuumSystem_DoubleClick);
            this.VM2Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.VM2Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // S1Box
            // 
            this.S1Box.AccessibleDescription = "Sample inlet 1";
            this.S1Box.BackColor = System.Drawing.Color.Transparent;
            this.S1Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.S1Box.ErrorImage = null;
            this.S1Box.InitialImage = null;
            this.S1Box.Location = new System.Drawing.Point(290, 269);
            this.S1Box.Name = "S1Box";
            this.S1Box.Size = new System.Drawing.Size(34, 35);
            this.S1Box.TabIndex = 562;
            this.S1Box.TabStop = false;
            this.S1Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.S1Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // FL1Box
            // 
            this.FL1Box.AccessibleDescription = "Foreline 1";
            this.FL1Box.BackColor = System.Drawing.Color.Transparent;
            this.FL1Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.FL1Box.ContextMenuStrip = this.VacuumSystemMenu;
            this.FL1Box.ErrorImage = null;
            this.FL1Box.InitialImage = null;
            this.FL1Box.Location = new System.Drawing.Point(186, 106);
            this.FL1Box.Name = "FL1Box";
            this.FL1Box.Size = new System.Drawing.Size(140, 90);
            this.FL1Box.TabIndex = 562;
            this.FL1Box.TabStop = false;
            this.FL1Box.DoubleClick += new System.EventHandler(this.vacuumSystem_DoubleClick);
            this.FL1Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.FL1Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // FL2Box
            // 
            this.FL2Box.AccessibleDescription = "Foreline 2";
            this.FL2Box.BackColor = System.Drawing.Color.Transparent;
            this.FL2Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.FL2Box.ContextMenuStrip = this.VacuumSystemMenu;
            this.FL2Box.ErrorImage = null;
            this.FL2Box.InitialImage = null;
            this.FL2Box.Location = new System.Drawing.Point(629, 99);
            this.FL2Box.Name = "FL2Box";
            this.FL2Box.Size = new System.Drawing.Size(164, 97);
            this.FL2Box.TabIndex = 562;
            this.FL2Box.TabStop = false;
            this.FL2Box.DoubleClick += new System.EventHandler(this.vacuumSystem_DoubleClick);
            this.FL2Box.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.FL2Box.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // Valco6Box
            // 
            this.Valco6Box.AccessibleDescription = "Valco6 section";
            this.Valco6Box.BackColor = System.Drawing.Color.Transparent;
            this.Valco6Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Valco6Box.ErrorImage = null;
            this.Valco6Box.InitialImage = null;
            this.Valco6Box.Location = new System.Drawing.Point(46, 230);
            this.Valco6Box.Name = "Valco6Box";
            this.Valco6Box.Size = new System.Drawing.Size(76, 46);
            this.Valco6Box.TabIndex = 563;
            this.Valco6Box.TabStop = false;
            // 
            // IP_ST1Box
            // 
            this.IP_ST1Box.AccessibleDescription = "Sapphire tube 1";
            this.IP_ST1Box.BackColor = System.Drawing.Color.Transparent;
            this.IP_ST1Box.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.IP_ST1Box.ContextMenuStrip = this.LinePortStateMenu;
            this.IP_ST1Box.ErrorImage = null;
            this.IP_ST1Box.InitialImage = null;
            this.IP_ST1Box.Location = new System.Drawing.Point(272, 322);
            this.IP_ST1Box.Name = "IP_ST1Box";
            this.IP_ST1Box.Size = new System.Drawing.Size(53, 114);
            this.IP_ST1Box.TabIndex = 611;
            this.IP_ST1Box.TabStop = false;
            // 
            // AlertTestButton
            // 
            this.AlertTestButton.AutoSize = true;
            this.AlertTestButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.AlertTestButton.Location = new System.Drawing.Point(202, 33);
            this.AlertTestButton.Name = "AlertTestButton";
            this.AlertTestButton.Size = new System.Drawing.Size(62, 23);
            this.AlertTestButton.TabIndex = 514;
            this.AlertTestButton.Text = "Alert Test";
            this.AlertTestButton.UseVisualStyleBackColor = true;
            this.AlertTestButton.Click += new System.EventHandler(this.AlertTestButton_Click);
            // 
            // ClipPressureCheckBox
            // 
            this.ClipPressureCheckBox.AccessibleDescription = "Indicate certain negative pressures as 0";
            this.ClipPressureCheckBox.AutoSize = true;
            this.ClipPressureCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ClipPressureCheckBox.Checked = true;
            this.ClipPressureCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ClipPressureCheckBox.Location = new System.Drawing.Point(170, 119);
            this.ClipPressureCheckBox.Name = "ClipPressureCheckBox";
            this.ClipPressureCheckBox.Size = new System.Drawing.Size(110, 17);
            this.ClipPressureCheckBox.TabIndex = 8;
            this.ClipPressureCheckBox.Text = "Clip Pressures < 0";
            this.ClipPressureCheckBox.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ClipPressureCheckBox.UseVisualStyleBackColor = true;
            this.ClipPressureCheckBox.CheckedChanged += new System.EventHandler(this.ClipPressureCheckBox_CheckedChanged);
            this.ClipPressureCheckBox.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ClipPressureCheckBox.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ClipTemperatureCheckBox
            // 
            this.ClipTemperatureCheckBox.AccessibleDescription = "Limit low temperature indication to -196.8 °C";
            this.ClipTemperatureCheckBox.AutoSize = true;
            this.ClipTemperatureCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ClipTemperatureCheckBox.Checked = true;
            this.ClipTemperatureCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ClipTemperatureCheckBox.Location = new System.Drawing.Point(143, 137);
            this.ClipTemperatureCheckBox.Name = "ClipTemperatureCheckBox";
            this.ClipTemperatureCheckBox.Size = new System.Drawing.Size(137, 17);
            this.ClipTemperatureCheckBox.TabIndex = 9;
            this.ClipTemperatureCheckBox.Text = "Clip Temperatures < LN";
            this.ClipTemperatureCheckBox.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ClipTemperatureCheckBox.UseVisualStyleBackColor = true;
            this.ClipTemperatureCheckBox.CheckedChanged += new System.EventHandler(this.ClipTemperatureCheckBox_CheckedChanged);
            this.ClipTemperatureCheckBox.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ClipTemperatureCheckBox.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // DevicePopupsCheckBox
            // 
            this.DevicePopupsCheckBox.AccessibleDescription = "Show device state popup on mouse hover";
            this.DevicePopupsCheckBox.AutoSize = true;
            this.DevicePopupsCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.DevicePopupsCheckBox.Checked = true;
            this.DevicePopupsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.DevicePopupsCheckBox.Location = new System.Drawing.Point(182, 101);
            this.DevicePopupsCheckBox.Name = "DevicePopupsCheckBox";
            this.DevicePopupsCheckBox.Size = new System.Drawing.Size(98, 17);
            this.DevicePopupsCheckBox.TabIndex = 7;
            this.DevicePopupsCheckBox.Text = "Device popups";
            this.DevicePopupsCheckBox.UseVisualStyleBackColor = true;
            this.DevicePopupsCheckBox.CheckedChanged += new System.EventHandler(this.EnableAutozeroCheckBox_CheckedChanged);
            this.DevicePopupsCheckBox.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.DevicePopupsCheckBox.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // EnableAutozeroCheckBox
            // 
            this.EnableAutozeroCheckBox.AccessibleDescription = "Automatically zero evacuated pressure gauges";
            this.EnableAutozeroCheckBox.AutoSize = true;
            this.EnableAutozeroCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.EnableAutozeroCheckBox.Checked = true;
            this.EnableAutozeroCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.EnableAutozeroCheckBox.Location = new System.Drawing.Point(176, 83);
            this.EnableAutozeroCheckBox.Name = "EnableAutozeroCheckBox";
            this.EnableAutozeroCheckBox.Size = new System.Drawing.Size(104, 17);
            this.EnableAutozeroCheckBox.TabIndex = 6;
            this.EnableAutozeroCheckBox.Text = "Enable Autozero";
            this.EnableAutozeroCheckBox.UseVisualStyleBackColor = true;
            this.EnableAutozeroCheckBox.CheckedChanged += new System.EventHandler(this.EnableAutozeroCheckBox_CheckedChanged);
            this.EnableAutozeroCheckBox.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.EnableAutozeroCheckBox.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // EnableWatchdogsCheckBox
            // 
            this.EnableWatchdogsCheckBox.AccessibleDescription = "Monitor & protect against dangerous system configurations";
            this.EnableWatchdogsCheckBox.AutoSize = true;
            this.EnableWatchdogsCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.EnableWatchdogsCheckBox.Checked = true;
            this.EnableWatchdogsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.EnableWatchdogsCheckBox.Location = new System.Drawing.Point(163, 65);
            this.EnableWatchdogsCheckBox.Name = "EnableWatchdogsCheckBox";
            this.EnableWatchdogsCheckBox.Size = new System.Drawing.Size(117, 17);
            this.EnableWatchdogsCheckBox.TabIndex = 5;
            this.EnableWatchdogsCheckBox.Text = "Enable Watchdogs";
            this.EnableWatchdogsCheckBox.UseVisualStyleBackColor = true;
            this.EnableWatchdogsCheckBox.CheckedChanged += new System.EventHandler(this.EnableWatchdogsCheckBox_CheckedChanged);
            this.EnableWatchdogsCheckBox.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.EnableWatchdogsCheckBox.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ApplicationBackColor
            // 
            this.ApplicationBackColor.AccessibleDescription = "Background color for application";
            this.ApplicationBackColor.BackColor = settings1.AppBackColor;
            this.ApplicationBackColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ApplicationBackColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "AppBackColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ApplicationBackColor.Location = new System.Drawing.Point(10, 317);
            this.ApplicationBackColor.Name = "ApplicationBackColor";
            this.ApplicationBackColor.Size = new System.Drawing.Size(18, 18);
            this.ApplicationBackColor.TabIndex = 141;
            this.ApplicationBackColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ApplicationBackColor.Click += new System.EventHandler(this.color_Click);
            this.ApplicationBackColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ApplicationBackColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ApplicationBackColorLabel
            // 
            this.ApplicationBackColorLabel.AccessibleDescription = "Background color for application";
            this.ApplicationBackColorLabel.AutoSize = true;
            this.ApplicationBackColorLabel.Location = new System.Drawing.Point(34, 320);
            this.ApplicationBackColorLabel.Name = "ApplicationBackColorLabel";
            this.ApplicationBackColorLabel.Size = new System.Drawing.Size(120, 13);
            this.ApplicationBackColorLabel.TabIndex = 140;
            this.ApplicationBackColorLabel.Text = "Application Background";
            this.ApplicationBackColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ClosedColor
            // 
            this.ClosedColor.AccessibleDescription = "Color for closed valve";
            this.ClosedColor.BackColor = settings1.ClosedColor;
            this.ClosedColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ClosedColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "ClosedColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ClosedColor.Location = new System.Drawing.Point(10, 137);
            this.ClosedColor.Name = "ClosedColor";
            this.ClosedColor.Size = new System.Drawing.Size(18, 18);
            this.ClosedColor.TabIndex = 107;
            this.ClosedColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ClosedColor.Click += new System.EventHandler(this.color_Click);
            this.ClosedColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ClosedColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ClosedColorLabel
            // 
            this.ClosedColorLabel.AccessibleDescription = "Color for closed valve";
            this.ClosedColorLabel.AutoSize = true;
            this.ClosedColorLabel.Location = new System.Drawing.Point(34, 140);
            this.ClosedColorLabel.Name = "ClosedColorLabel";
            this.ClosedColorLabel.Size = new System.Drawing.Size(39, 13);
            this.ClosedColorLabel.TabIndex = 106;
            this.ClosedColorLabel.Text = "Closed";
            this.ClosedColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ClosedColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ClosingColor
            // 
            this.ClosingColor.AccessibleDescription = "Color for closing valve";
            this.ClosingColor.BackColor = settings1.ClosingColor;
            this.ClosingColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ClosingColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "ClosingColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ClosingColor.Location = new System.Drawing.Point(10, 155);
            this.ClosingColor.Name = "ClosingColor";
            this.ClosingColor.Size = new System.Drawing.Size(18, 18);
            this.ClosingColor.TabIndex = 111;
            this.ClosingColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ClosingColor.Click += new System.EventHandler(this.color_Click);
            this.ClosingColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ClosingColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ClosingColorLabel
            // 
            this.ClosingColorLabel.AccessibleDescription = "Color for closing valve";
            this.ClosingColorLabel.AutoSize = true;
            this.ClosingColorLabel.Location = new System.Drawing.Point(34, 158);
            this.ClosingColorLabel.Name = "ClosingColorLabel";
            this.ClosingColorLabel.Size = new System.Drawing.Size(41, 13);
            this.ClosingColorLabel.TabIndex = 110;
            this.ClosingColorLabel.Text = "Closing";
            this.ClosingColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ClosingColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ColdColor
            // 
            this.ColdColor.AccessibleDescription = "Color for cryogenic temperature";
            this.ColdColor.BackColor = settings1.ColdColor;
            this.ColdColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ColdColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "ColdColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ColdColor.Location = new System.Drawing.Point(10, 227);
            this.ColdColor.Name = "ColdColor";
            this.ColdColor.Size = new System.Drawing.Size(18, 18);
            this.ColdColor.TabIndex = 124;
            this.ColdColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ColdColor.Click += new System.EventHandler(this.color_Click);
            this.ColdColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ColdColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ColdColorLabel
            // 
            this.ColdColorLabel.AccessibleDescription = "Color for cryogenic temperature";
            this.ColdColorLabel.AutoSize = true;
            this.ColdColorLabel.Location = new System.Drawing.Point(35, 230);
            this.ColdColorLabel.Name = "ColdColorLabel";
            this.ColdColorLabel.Size = new System.Drawing.Size(28, 13);
            this.ColdColorLabel.TabIndex = 123;
            this.ColdColorLabel.Text = "Cold";
            this.ColdColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ColdColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // CoolColor
            // 
            this.CoolColor.AccessibleDescription = "Color for cool temperature";
            this.CoolColor.BackColor = settings1.CoolColor;
            this.CoolColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CoolColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "CoolColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.CoolColor.Location = new System.Drawing.Point(10, 245);
            this.CoolColor.Name = "CoolColor";
            this.CoolColor.Size = new System.Drawing.Size(18, 18);
            this.CoolColor.TabIndex = 126;
            this.CoolColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CoolColor.Click += new System.EventHandler(this.color_Click);
            this.CoolColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.CoolColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // CoolColorLabel
            // 
            this.CoolColorLabel.AccessibleDescription = "Color for cool temperature";
            this.CoolColorLabel.AutoSize = true;
            this.CoolColorLabel.Location = new System.Drawing.Point(34, 248);
            this.CoolColorLabel.Name = "CoolColorLabel";
            this.CoolColorLabel.Size = new System.Drawing.Size(28, 13);
            this.CoolColorLabel.TabIndex = 125;
            this.CoolColorLabel.Text = "Cool";
            this.CoolColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CoolColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // DeviceLabel
            // 
            this.DeviceLabel.AutoSize = true;
            this.DeviceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeviceLabel.Location = new System.Drawing.Point(13, 14);
            this.DeviceLabel.Name = "DeviceLabel";
            this.DeviceLabel.Size = new System.Drawing.Size(0, 20);
            this.DeviceLabel.TabIndex = 558;
            // 
            // ErrorColor
            // 
            this.ErrorColor.AccessibleDescription = "Color for error condition";
            this.ErrorColor.BackColor = settings1.ErrorColor;
            this.ErrorColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ErrorColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "ErrorColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.ErrorColor.Location = new System.Drawing.Point(10, 66);
            this.ErrorColor.Name = "ErrorColor";
            this.ErrorColor.Size = new System.Drawing.Size(18, 18);
            this.ErrorColor.TabIndex = 136;
            this.ErrorColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ErrorColor.Click += new System.EventHandler(this.color_Click);
            this.ErrorColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.ErrorColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // ErrorColorLabel
            // 
            this.ErrorColorLabel.AccessibleDescription = "Color for error condition";
            this.ErrorColorLabel.AutoSize = true;
            this.ErrorColorLabel.Location = new System.Drawing.Point(34, 69);
            this.ErrorColorLabel.Name = "ErrorColorLabel";
            this.ErrorColorLabel.Size = new System.Drawing.Size(29, 13);
            this.ErrorColorLabel.TabIndex = 135;
            this.ErrorColorLabel.Text = "Error";
            this.ErrorColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ErrorColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // GaugePressureColor
            // 
            this.GaugePressureColor.AccessibleDescription = "Color for pressure > ambient atmospheric pressure";
            this.GaugePressureColor.BackColor = settings1.GaugePressureColor;
            this.GaugePressureColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.GaugePressureColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "GaugePressureColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.GaugePressureColor.Location = new System.Drawing.Point(10, 299);
            this.GaugePressureColor.Name = "GaugePressureColor";
            this.GaugePressureColor.Size = new System.Drawing.Size(18, 18);
            this.GaugePressureColor.TabIndex = 139;
            this.GaugePressureColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.GaugePressureColor.Click += new System.EventHandler(this.color_Click);
            this.GaugePressureColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.GaugePressureColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // GaugePressureColorLabel
            // 
            this.GaugePressureColorLabel.AccessibleDescription = "Color for pressure > ambient atmospheric pressure";
            this.GaugePressureColorLabel.AutoSize = true;
            this.GaugePressureColorLabel.Location = new System.Drawing.Point(34, 302);
            this.GaugePressureColorLabel.Name = "GaugePressureColorLabel";
            this.GaugePressureColorLabel.Size = new System.Drawing.Size(83, 13);
            this.GaugePressureColorLabel.TabIndex = 133;
            this.GaugePressureColorLabel.Text = "Gauge Pressure";
            this.GaugePressureColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.GaugePressureColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // HighVacuumColor
            // 
            this.HighVacuumColor.AccessibleDescription = "Color for pressure < 0.3 Torr";
            this.HighVacuumColor.BackColor = settings1.HighVacuumColor;
            this.HighVacuumColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.HighVacuumColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "HighVacuumColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.HighVacuumColor.Location = new System.Drawing.Point(10, 263);
            this.HighVacuumColor.Name = "HighVacuumColor";
            this.HighVacuumColor.Size = new System.Drawing.Size(18, 18);
            this.HighVacuumColor.TabIndex = 128;
            this.HighVacuumColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.HighVacuumColor.Click += new System.EventHandler(this.color_Click);
            this.HighVacuumColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.HighVacuumColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // HighVacuumColorLabel
            // 
            this.HighVacuumColorLabel.AccessibleDescription = "Color for pressure < 0.2 Torr";
            this.HighVacuumColorLabel.AutoSize = true;
            this.HighVacuumColorLabel.Location = new System.Drawing.Point(34, 266);
            this.HighVacuumColorLabel.Name = "HighVacuumColorLabel";
            this.HighVacuumColorLabel.Size = new System.Drawing.Size(71, 13);
            this.HighVacuumColorLabel.TabIndex = 127;
            this.HighVacuumColorLabel.Text = "High Vacuum";
            this.HighVacuumColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.HighVacuumColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // HotColor
            // 
            this.HotColor.AccessibleDescription = "Color for high temperature";
            this.HotColor.BackColor = settings1.HotColor;
            this.HotColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.HotColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "HotColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.HotColor.Location = new System.Drawing.Point(10, 191);
            this.HotColor.Name = "HotColor";
            this.HotColor.Size = new System.Drawing.Size(18, 18);
            this.HotColor.TabIndex = 120;
            this.HotColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.HotColor.Click += new System.EventHandler(this.color_Click);
            this.HotColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.HotColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // HotColorLabel
            // 
            this.HotColorLabel.AccessibleDescription = "Color for high temperature";
            this.HotColorLabel.AutoSize = true;
            this.HotColorLabel.Location = new System.Drawing.Point(34, 194);
            this.HotColorLabel.Name = "HotColorLabel";
            this.HotColorLabel.Size = new System.Drawing.Size(24, 13);
            this.HotColorLabel.TabIndex = 119;
            this.HotColorLabel.Text = "Hot";
            this.HotColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.HotColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Location = new System.Drawing.Point(13, 47);
            this.label10.Margin = new System.Windows.Forms.Padding(0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(70, 13);
            this.label10.TabIndex = 153;
            this.label10.Text = "Mains Detect";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.BackColor = System.Drawing.Color.Transparent;
            this.label18.Location = new System.Drawing.Point(15, 67);
            this.label18.Margin = new System.Windows.Forms.Padding(0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(68, 13);
            this.label18.TabIndex = 320;
            this.label18.Text = "Servo Power";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(57, 27);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 13);
            this.label2.TabIndex = 153;
            this.label2.Text = "+5V";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pVM1TargetLabel
            // 
            this.pVM1TargetLabel.AccessibleDescription = "VM1 target pressure";
            this.pVM1TargetLabel.AutoSize = true;
            this.pVM1TargetLabel.BackColor = System.Drawing.Color.Transparent;
            this.pVM1TargetLabel.Location = new System.Drawing.Point(150, 27);
            this.pVM1TargetLabel.Margin = new System.Windows.Forms.Padding(0);
            this.pVM1TargetLabel.Name = "pVM1TargetLabel";
            this.pVM1TargetLabel.Size = new System.Drawing.Size(65, 13);
            this.pVM1TargetLabel.TabIndex = 361;
            this.pVM1TargetLabel.Text = "pVM1 target";
            this.pVM1TargetLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label35
            // 
            this.label35.AccessibleDescription = "Compressed air heater state";
            this.label35.AutoSize = true;
            this.label35.BackColor = System.Drawing.Color.Transparent;
            this.label35.Location = new System.Drawing.Point(191, 15);
            this.label35.Margin = new System.Windows.Forms.Padding(0);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(76, 13);
            this.label35.TabIndex = 513;
            this.label35.Text = "Alert recipients";
            this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // NeutralColor
            // 
            this.NeutralColor.AccessibleDescription = "Color for device with unremarkable condition.";
            this.NeutralColor.BackColor = settings1.NeutralColor;
            this.NeutralColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NeutralColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "NeutralColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.NeutralColor.Location = new System.Drawing.Point(10, 173);
            this.NeutralColor.Name = "NeutralColor";
            this.NeutralColor.Size = new System.Drawing.Size(18, 18);
            this.NeutralColor.TabIndex = 138;
            this.NeutralColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.NeutralColor.Click += new System.EventHandler(this.color_Click);
            this.NeutralColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.NeutralColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // NeutralColorLabel
            // 
            this.NeutralColorLabel.AccessibleDescription = "Color for device with unremarkable condition.";
            this.NeutralColorLabel.AutoSize = true;
            this.NeutralColorLabel.Location = new System.Drawing.Point(34, 176);
            this.NeutralColorLabel.Name = "NeutralColorLabel";
            this.NeutralColorLabel.Size = new System.Drawing.Size(41, 13);
            this.NeutralColorLabel.TabIndex = 137;
            this.NeutralColorLabel.Text = "Neutral";
            this.NeutralColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.NeutralColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // OffColor
            // 
            this.OffColor.AccessibleDescription = "Color for device which is powered Off";
            this.OffColor.BackColor = settings1.OffColor;
            this.OffColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.OffColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "OffColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.OffColor.Location = new System.Drawing.Point(10, 30);
            this.OffColor.Name = "OffColor";
            this.OffColor.Size = new System.Drawing.Size(18, 18);
            this.OffColor.TabIndex = 118;
            this.OffColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.OffColor.Click += new System.EventHandler(this.color_Click);
            this.OffColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.OffColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // OffColorLabel
            // 
            this.OffColorLabel.AccessibleDescription = "Color for device which is powered Off";
            this.OffColorLabel.AutoSize = true;
            this.OffColorLabel.Location = new System.Drawing.Point(34, 33);
            this.OffColorLabel.Name = "OffColorLabel";
            this.OffColorLabel.Size = new System.Drawing.Size(21, 13);
            this.OffColorLabel.TabIndex = 117;
            this.OffColorLabel.Text = "Off";
            this.OffColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.OffColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // OnColor
            // 
            this.OnColor.AccessibleDescription = "Color for device which is powered On";
            this.OnColor.BackColor = settings1.OnColor;
            this.OnColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.OnColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "OnColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.OnColor.Location = new System.Drawing.Point(10, 12);
            this.OnColor.Name = "OnColor";
            this.OnColor.Size = new System.Drawing.Size(18, 18);
            this.OnColor.TabIndex = 116;
            this.OnColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.OnColor.Click += new System.EventHandler(this.color_Click);
            this.OnColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.OnColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // OnColorLabel
            // 
            this.OnColorLabel.AccessibleDescription = "Color for device which is powered On";
            this.OnColorLabel.AutoSize = true;
            this.OnColorLabel.Location = new System.Drawing.Point(34, 15);
            this.OnColorLabel.Name = "OnColorLabel";
            this.OnColorLabel.Size = new System.Drawing.Size(21, 13);
            this.OnColorLabel.TabIndex = 115;
            this.OnColorLabel.Text = "On";
            this.OnColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.OnColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // OpenedColor
            // 
            this.OpenedColor.AccessibleDescription = "Color for opened valve";
            this.OpenedColor.BackColor = settings1.OpenedColor;
            this.OpenedColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.OpenedColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "OpenedColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.OpenedColor.Location = new System.Drawing.Point(10, 102);
            this.OpenedColor.Name = "OpenedColor";
            this.OpenedColor.Size = new System.Drawing.Size(18, 18);
            this.OpenedColor.TabIndex = 105;
            this.OpenedColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.OpenedColor.Click += new System.EventHandler(this.color_Click);
            this.OpenedColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.OpenedColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // OpenedColorLabel
            // 
            this.OpenedColorLabel.AccessibleDescription = "Color for opened valve";
            this.OpenedColorLabel.AutoSize = true;
            this.OpenedColorLabel.Location = new System.Drawing.Point(34, 105);
            this.OpenedColorLabel.Name = "OpenedColorLabel";
            this.OpenedColorLabel.Size = new System.Drawing.Size(45, 13);
            this.OpenedColorLabel.TabIndex = 104;
            this.OpenedColorLabel.Text = "Opened";
            this.OpenedColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.OpenedColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // OpeningColor
            // 
            this.OpeningColor.AccessibleDescription = "Color for opening valve";
            this.OpeningColor.BackColor = settings1.OpeningColor;
            this.OpeningColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.OpeningColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "OpeningColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.OpeningColor.Location = new System.Drawing.Point(10, 119);
            this.OpeningColor.Name = "OpeningColor";
            this.OpeningColor.Size = new System.Drawing.Size(18, 18);
            this.OpeningColor.TabIndex = 109;
            this.OpeningColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.OpeningColor.Click += new System.EventHandler(this.color_Click);
            this.OpeningColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.OpeningColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // OpeningColorLabel
            // 
            this.OpeningColorLabel.AccessibleDescription = "Color for opening valve";
            this.OpeningColorLabel.AutoSize = true;
            this.OpeningColorLabel.Location = new System.Drawing.Point(34, 122);
            this.OpeningColorLabel.Name = "OpeningColorLabel";
            this.OpeningColorLabel.Size = new System.Drawing.Size(47, 13);
            this.OpeningColorLabel.TabIndex = 108;
            this.OpeningColorLabel.Text = "Opening";
            this.OpeningColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.OpeningColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // separator1
            // 
            this.separator1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.separator1.Location = new System.Drawing.Point(9, 36);
            this.separator1.Name = "separator1";
            this.separator1.Size = new System.Drawing.Size(333, 2);
            this.separator1.TabIndex = 556;
            this.separator1.Visible = false;
            // 
            // UnknownColor
            // 
            this.UnknownColor.AccessibleDescription = "Color for unknown state";
            this.UnknownColor.BackColor = settings1.UnknownColor;
            this.UnknownColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.UnknownColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "UnknownColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.UnknownColor.Location = new System.Drawing.Point(10, 48);
            this.UnknownColor.Name = "UnknownColor";
            this.UnknownColor.Size = new System.Drawing.Size(18, 18);
            this.UnknownColor.TabIndex = 113;
            this.UnknownColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.UnknownColor.Click += new System.EventHandler(this.color_Click);
            this.UnknownColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.UnknownColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // UnknownColorLabel
            // 
            this.UnknownColorLabel.AccessibleDescription = "Color for unknown state";
            this.UnknownColorLabel.AutoSize = true;
            this.UnknownColorLabel.Location = new System.Drawing.Point(34, 51);
            this.UnknownColorLabel.Name = "UnknownColorLabel";
            this.UnknownColorLabel.Size = new System.Drawing.Size(53, 13);
            this.UnknownColorLabel.TabIndex = 112;
            this.UnknownColorLabel.Text = "Unknown";
            this.UnknownColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.UnknownColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // V_SPS
            // 
            this.V_SPS.AccessibleDescription = "Servo actuator power supply voltage";
            this.V_SPS.BackColor = System.Drawing.Color.Silver;
            this.V_SPS.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.V_SPS.Location = new System.Drawing.Point(86, 63);
            this.V_SPS.Name = "V_SPS";
            this.V_SPS.Size = new System.Drawing.Size(42, 20);
            this.V_SPS.TabIndex = 322;
            this.V_SPS.Text = "5.000";
            this.V_SPS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.V_SPS.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.V_SPS.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // VacuumColor
            // 
            this.VacuumColor.AccessibleDescription = "Color for pressure between 0.3 Torr and ambient atmospheric pressure";
            this.VacuumColor.BackColor = settings1.VacuumColor;
            this.VacuumColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.VacuumColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "VacuumColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.VacuumColor.Location = new System.Drawing.Point(10, 281);
            this.VacuumColor.Name = "VacuumColor";
            this.VacuumColor.Size = new System.Drawing.Size(18, 18);
            this.VacuumColor.TabIndex = 132;
            this.VacuumColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.VacuumColor.Click += new System.EventHandler(this.color_Click);
            this.VacuumColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.VacuumColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // VacuumColorLabel
            // 
            this.VacuumColorLabel.AccessibleDescription = "Color for pressure between 0.3 Torr and ambient atmospheric pressure";
            this.VacuumColorLabel.AutoSize = true;
            this.VacuumColorLabel.Location = new System.Drawing.Point(35, 284);
            this.VacuumColorLabel.Name = "VacuumColorLabel";
            this.VacuumColorLabel.Size = new System.Drawing.Size(46, 13);
            this.VacuumColorLabel.TabIndex = 131;
            this.VacuumColorLabel.Text = "Vacuum";
            this.VacuumColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.VacuumColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // WarmColor
            // 
            this.WarmColor.AccessibleDescription = "Color for warm device";
            this.WarmColor.BackColor = settings1.WarmColor;
            this.WarmColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.WarmColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "WarmColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.WarmColor.Location = new System.Drawing.Point(10, 209);
            this.WarmColor.Name = "WarmColor";
            this.WarmColor.Size = new System.Drawing.Size(18, 18);
            this.WarmColor.TabIndex = 122;
            this.WarmColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.WarmColor.Click += new System.EventHandler(this.color_Click);
            this.WarmColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.WarmColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // WarmColorLabel
            // 
            this.WarmColorLabel.AccessibleDescription = "Color for warm device";
            this.WarmColorLabel.AutoSize = true;
            this.WarmColorLabel.Location = new System.Drawing.Point(34, 212);
            this.WarmColorLabel.Name = "WarmColorLabel";
            this.WarmColorLabel.Size = new System.Drawing.Size(35, 13);
            this.WarmColorLabel.TabIndex = 121;
            this.WarmColorLabel.Text = "Warm";
            this.WarmColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.WarmColorLabel.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // WarningColor
            // 
            this.WarningColor.AccessibleDescription = "Color for warning condition";
            this.WarningColor.BackColor = settings1.WarningColor;
            this.WarningColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.WarningColor.DataBindings.Add(new System.Windows.Forms.Binding("BackColor", settings1, "WarningColor", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.WarningColor.Location = new System.Drawing.Point(10, 84);
            this.WarningColor.Name = "WarningColor";
            this.WarningColor.Size = new System.Drawing.Size(18, 18);
            this.WarningColor.TabIndex = 510;
            this.WarningColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.WarningColor.Click += new System.EventHandler(this.color_Click);
            this.WarningColor.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.WarningColor.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // WarningColorLabel
            // 
            this.WarningColorLabel.AccessibleDescription = "Color for warning condition";
            this.WarningColorLabel.AutoSize = true;
            this.WarningColorLabel.Location = new System.Drawing.Point(34, 87);
            this.WarningColorLabel.Name = "WarningColorLabel";
            this.WarningColorLabel.Size = new System.Drawing.Size(47, 13);
            this.WarningColorLabel.TabIndex = 509;
            this.WarningColorLabel.Text = "Warning";
            this.WarningColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DevicesPanel
            // 
            this.DevicesPanel.Controls.Add(this.DeviceSearchBox);
            this.DevicesPanel.Controls.Add(this.DeviceNavTree);
            this.DevicesPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.DevicesPanel.Location = new System.Drawing.Point(0, 0);
            this.DevicesPanel.Margin = new System.Windows.Forms.Padding(0);
            this.DevicesPanel.Name = "DevicesPanel";
            this.DevicesPanel.Size = new System.Drawing.Size(231, 697);
            this.DevicesPanel.TabIndex = 561;
            // 
            // DeviceSearchBox
            // 
            this.DeviceSearchBox.Location = new System.Drawing.Point(14, 17);
            this.DeviceSearchBox.Name = "DeviceSearchBox";
            this.DeviceSearchBox.Size = new System.Drawing.Size(212, 20);
            this.DeviceSearchBox.TabIndex = 560;
            this.DeviceSearchBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.DeviceSearchBox_KeyUp);
            // 
            // DeviceNavTree
            // 
            this.DeviceNavTree.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.DeviceNavTree.Location = new System.Drawing.Point(14, 41);
            this.DeviceNavTree.Name = "DeviceNavTree";
            this.DeviceNavTree.Size = new System.Drawing.Size(212, 604);
            this.DeviceNavTree.TabIndex = 559;
            this.DeviceNavTree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.DeviceNavTree_AfterSelect);
            // 
            // ScrollPanel
            // 
            this.ScrollPanel.AutoScroll = true;
            this.ScrollPanel.Controls.Add(this.SettingsPanel);
            this.ScrollPanel.Controls.Add(this.DeviceLabel);
            this.ScrollPanel.Controls.Add(this.separator1);
            this.ScrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ScrollPanel.Location = new System.Drawing.Point(231, 0);
            this.ScrollPanel.Name = "ScrollPanel";
            this.ScrollPanel.Size = new System.Drawing.Size(1127, 697);
            this.ScrollPanel.TabIndex = 562;
            // 
            // SettingsPanel
            // 
            this.SettingsPanel.AutoSize = true;
            this.SettingsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.SettingsPanel.Location = new System.Drawing.Point(10, 42);
            this.SettingsPanel.MinimumSize = new System.Drawing.Size(330, 0);
            this.SettingsPanel.Name = "SettingsPanel";
            this.SettingsPanel.Size = new System.Drawing.Size(330, 0);
            this.SettingsPanel.TabIndex = 555;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabControlPanel);
            this.tabControl1.Controls.Add(this.tabBackPanel);
            this.tabControl1.Controls.Add(this.tabSettings);
            this.tabControl1.Controls.Add(this.tabDeviceSettings);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(0);
            this.tabControl1.Multiline = true;
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.Padding = new System.Drawing.Point(0, 0);
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1370, 727);
            this.tabControl1.TabIndex = 66;
            this.tabControl1.TabStop = false;
            // 
            // tabControlPanel
            // 
            this.tabControlPanel.AutoScroll = true;
            this.tabControlPanel.BackColor = System.Drawing.Color.Silver;
            this.tabControlPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabControlPanel.Controls.Add(this.mainPanel);
            this.tabControlPanel.Controls.Add(this.sp_L5);
            this.tabControlPanel.Controls.Add(this.h_L5);
            this.tabControlPanel.Controls.Add(this.sp_L4);
            this.tabControlPanel.Controls.Add(this.h_L4);
            this.tabControlPanel.Location = new System.Drawing.Point(4, 22);
            this.tabControlPanel.Margin = new System.Windows.Forms.Padding(0);
            this.tabControlPanel.Name = "tabControlPanel";
            this.tabControlPanel.Size = new System.Drawing.Size(1362, 701);
            this.tabControlPanel.TabIndex = 0;
            this.tabControlPanel.Text = "Control Panel";
            // 
            // tabBackPanel
            // 
            this.tabBackPanel.BackColor = System.Drawing.Color.Silver;
            this.tabBackPanel.Controls.Add(this.sbTextBox);
            this.tabBackPanel.Controls.Add(this.ljTextBox);
            this.tabBackPanel.Controls.Add(this.pVM2TargetLabel);
            this.tabBackPanel.Controls.Add(this.pVM1TargetLabel);
            this.tabBackPanel.Controls.Add(this.V_SPS);
            this.tabBackPanel.Controls.Add(this.pVM2Target);
            this.tabBackPanel.Controls.Add(this.pVM1Target);
            this.tabBackPanel.Controls.Add(this.label18);
            this.tabBackPanel.Controls.Add(this.label10);
            this.tabBackPanel.Controls.Add(this.label2);
            this.tabBackPanel.Controls.Add(this.V_MainsDetect);
            this.tabBackPanel.Controls.Add(this.V_DC5V);
            this.tabBackPanel.Location = new System.Drawing.Point(4, 22);
            this.tabBackPanel.Name = "tabBackPanel";
            this.tabBackPanel.Size = new System.Drawing.Size(1362, 701);
            this.tabBackPanel.TabIndex = 3;
            this.tabBackPanel.Text = "Back Panel";
            // 
            // sbTextBox
            // 
            this.sbTextBox.BackColor = System.Drawing.Color.Silver;
            this.sbTextBox.Location = new System.Drawing.Point(342, 129);
            this.sbTextBox.Multiline = true;
            this.sbTextBox.Name = "sbTextBox";
            this.sbTextBox.ReadOnly = true;
            this.sbTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.sbTextBox.Size = new System.Drawing.Size(326, 222);
            this.sbTextBox.TabIndex = 519;
            // 
            // ljTextBox
            // 
            this.ljTextBox.BackColor = System.Drawing.Color.Silver;
            this.ljTextBox.Location = new System.Drawing.Point(10, 129);
            this.ljTextBox.Multiline = true;
            this.ljTextBox.Name = "ljTextBox";
            this.ljTextBox.ReadOnly = true;
            this.ljTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.ljTextBox.Size = new System.Drawing.Size(326, 222);
            this.ljTextBox.TabIndex = 518;
            // 
            // pVM2TargetLabel
            // 
            this.pVM2TargetLabel.AccessibleDescription = "VM2 target pressure";
            this.pVM2TargetLabel.AutoSize = true;
            this.pVM2TargetLabel.BackColor = System.Drawing.Color.Transparent;
            this.pVM2TargetLabel.Location = new System.Drawing.Point(150, 47);
            this.pVM2TargetLabel.Margin = new System.Windows.Forms.Padding(0);
            this.pVM2TargetLabel.Name = "pVM2TargetLabel";
            this.pVM2TargetLabel.Size = new System.Drawing.Size(65, 13);
            this.pVM2TargetLabel.TabIndex = 361;
            this.pVM2TargetLabel.Text = "pVM2 target";
            this.pVM2TargetLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pVM2Target
            // 
            this.pVM2Target.AccessibleDescription = "Desired process VM2 pressure";
            this.pVM2Target.BackColor = System.Drawing.Color.Gainsboro;
            this.pVM2Target.Location = new System.Drawing.Point(215, 44);
            this.pVM2Target.Margin = new System.Windows.Forms.Padding(0);
            this.pVM2Target.Name = "pVM2Target";
            this.pVM2Target.Size = new System.Drawing.Size(45, 20);
            this.pVM2Target.TabIndex = 360;
            this.pVM2Target.Tag = "";
            this.pVM2Target.Text = "2.0e-4";
            this.pVM2Target.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.pVM2Target.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.exitKeyHandler);
            this.pVM2Target.Leave += new System.EventHandler(this.Leave_pVM_targetTextBox);
            this.pVM2Target.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.pVM2Target.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // pVM1Target
            // 
            this.pVM1Target.AccessibleDescription = "Desired process VM1 pressure";
            this.pVM1Target.BackColor = System.Drawing.Color.Gainsboro;
            this.pVM1Target.Location = new System.Drawing.Point(215, 24);
            this.pVM1Target.Margin = new System.Windows.Forms.Padding(0);
            this.pVM1Target.Name = "pVM1Target";
            this.pVM1Target.Size = new System.Drawing.Size(45, 20);
            this.pVM1Target.TabIndex = 360;
            this.pVM1Target.Tag = "";
            this.pVM1Target.Text = "2.0e-4";
            this.pVM1Target.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.pVM1Target.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.exitKeyHandler);
            this.pVM1Target.Leave += new System.EventHandler(this.Leave_pVM_targetTextBox);
            this.pVM1Target.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.pVM1Target.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // V_MainsDetect
            // 
            this.V_MainsDetect.AccessibleDescription = "Mains Power detection";
            this.V_MainsDetect.BackColor = System.Drawing.Color.Silver;
            this.V_MainsDetect.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.V_MainsDetect.ClipMaximum = false;
            this.V_MainsDetect.ClipMinimum = false;
            this.V_MainsDetect.Device = null;
            this.V_MainsDetect.DeviceOn = false;
            this.V_MainsDetect.DeviceState = null;
            this.V_MainsDetect.DisplayFormat = "0.000";
            this.V_MainsDetect.Error = 0;
            this.V_MainsDetect.LinkedControl = null;
            this.V_MainsDetect.Location = new System.Drawing.Point(86, 43);
            this.V_MainsDetect.Maximum = 7.5D;
            this.V_MainsDetect.Minimum = 0D;
            this.V_MainsDetect.Name = "V_MainsDetect";
            this.V_MainsDetect.OverRange = false;
            this.V_MainsDetect.Prefix = null;
            this.V_MainsDetect.SignificantDigits = 3;
            this.V_MainsDetect.Size = new System.Drawing.Size(42, 20);
            this.V_MainsDetect.Suffix = null;
            this.V_MainsDetect.TabIndex = 151;
            this.V_MainsDetect.Tag = "";
            this.V_MainsDetect.Text = "5.000";
            this.V_MainsDetect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.V_MainsDetect.UnderRange = false;
            this.V_MainsDetect.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.V_MainsDetect.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // V_DC5V
            // 
            this.V_DC5V.AccessibleDescription = "+5V power supply voltage";
            this.V_DC5V.BackColor = System.Drawing.Color.Silver;
            this.V_DC5V.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.V_DC5V.ClipMaximum = false;
            this.V_DC5V.ClipMinimum = false;
            this.V_DC5V.Device = null;
            this.V_DC5V.DeviceOn = false;
            this.V_DC5V.DeviceState = null;
            this.V_DC5V.DisplayFormat = "0.000";
            this.V_DC5V.Error = 0;
            this.V_DC5V.LinkedControl = null;
            this.V_DC5V.Location = new System.Drawing.Point(86, 23);
            this.V_DC5V.Maximum = 7.5D;
            this.V_DC5V.Minimum = 0D;
            this.V_DC5V.Name = "V_DC5V";
            this.V_DC5V.OverRange = false;
            this.V_DC5V.Prefix = null;
            this.V_DC5V.SignificantDigits = 3;
            this.V_DC5V.Size = new System.Drawing.Size(42, 20);
            this.V_DC5V.Suffix = null;
            this.V_DC5V.TabIndex = 151;
            this.V_DC5V.Tag = "";
            this.V_DC5V.Text = "5.000";
            this.V_DC5V.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.V_DC5V.UnderRange = false;
            this.V_DC5V.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.V_DC5V.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // tabSettings
            // 
            this.tabSettings.AutoScroll = true;
            this.tabSettings.BackColor = System.Drawing.Color.Silver;
            this.tabSettings.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabSettings.Controls.Add(this.AlertTestButton);
            this.tabSettings.Controls.Add(this.DevicePopupsCheckBox);
            this.tabSettings.Controls.Add(this.EnableAutozeroCheckBox);
            this.tabSettings.Controls.Add(this.EnableWatchdogsCheckBox);
            this.tabSettings.Controls.Add(this.label35);
            this.tabSettings.Controls.Add(this.AlertRecipientsTextBox);
            this.tabSettings.Controls.Add(this.WarningColorLabel);
            this.tabSettings.Controls.Add(this.ClipPressureCheckBox);
            this.tabSettings.Controls.Add(this.ClipTemperatureCheckBox);
            this.tabSettings.Controls.Add(this.ApplicationBackColorLabel);
            this.tabSettings.Controls.Add(this.OpenedColorLabel);
            this.tabSettings.Controls.Add(this.UnknownColorLabel);
            this.tabSettings.Controls.Add(this.NeutralColorLabel);
            this.tabSettings.Controls.Add(this.ClosedColorLabel);
            this.tabSettings.Controls.Add(this.ErrorColorLabel);
            this.tabSettings.Controls.Add(this.GaugePressureColorLabel);
            this.tabSettings.Controls.Add(this.ClosingColorLabel);
            this.tabSettings.Controls.Add(this.VacuumColorLabel);
            this.tabSettings.Controls.Add(this.OpeningColorLabel);
            this.tabSettings.Controls.Add(this.HighVacuumColorLabel);
            this.tabSettings.Controls.Add(this.CoolColorLabel);
            this.tabSettings.Controls.Add(this.ColdColorLabel);
            this.tabSettings.Controls.Add(this.WarmColorLabel);
            this.tabSettings.Controls.Add(this.HotColorLabel);
            this.tabSettings.Controls.Add(this.OffColorLabel);
            this.tabSettings.Controls.Add(this.OnColorLabel);
            this.tabSettings.Controls.Add(this.WarningColor);
            this.tabSettings.Controls.Add(this.ApplicationBackColor);
            this.tabSettings.Controls.Add(this.OpenedColor);
            this.tabSettings.Controls.Add(this.UnknownColor);
            this.tabSettings.Controls.Add(this.GaugePressureColor);
            this.tabSettings.Controls.Add(this.NeutralColor);
            this.tabSettings.Controls.Add(this.ClosingColor);
            this.tabSettings.Controls.Add(this.ClosedColor);
            this.tabSettings.Controls.Add(this.OpeningColor);
            this.tabSettings.Controls.Add(this.ErrorColor);
            this.tabSettings.Controls.Add(this.VacuumColor);
            this.tabSettings.Controls.Add(this.HighVacuumColor);
            this.tabSettings.Controls.Add(this.CoolColor);
            this.tabSettings.Controls.Add(this.ColdColor);
            this.tabSettings.Controls.Add(this.WarmColor);
            this.tabSettings.Controls.Add(this.HotColor);
            this.tabSettings.Controls.Add(this.OffColor);
            this.tabSettings.Controls.Add(this.OnColor);
            this.tabSettings.Location = new System.Drawing.Point(4, 22);
            this.tabSettings.Name = "tabSettings";
            this.tabSettings.Padding = new System.Windows.Forms.Padding(3);
            this.tabSettings.Size = new System.Drawing.Size(1362, 701);
            this.tabSettings.TabIndex = 1;
            this.tabSettings.Text = "Settings";
            this.tabSettings.MouseClick += new System.Windows.Forms.MouseEventHandler(this.blankArea_MouseClick);
            this.tabSettings.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.blankArea_MouseDoubleClick);
            // 
            // AlertRecipientsTextBox
            // 
            this.AlertRecipientsTextBox.AccessibleDescription = "List of alert recipients";
            this.AlertRecipientsTextBox.BackColor = System.Drawing.Color.Gainsboro;
            this.AlertRecipientsTextBox.Location = new System.Drawing.Point(267, 12);
            this.AlertRecipientsTextBox.Margin = new System.Windows.Forms.Padding(0);
            this.AlertRecipientsTextBox.Multiline = true;
            this.AlertRecipientsTextBox.Name = "AlertRecipientsTextBox";
            this.AlertRecipientsTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.AlertRecipientsTextBox.Size = new System.Drawing.Size(217, 52);
            this.AlertRecipientsTextBox.TabIndex = 4;
            this.AlertRecipientsTextBox.Tag = "";
            this.AlertRecipientsTextBox.WordWrap = false;
            this.AlertRecipientsTextBox.Leave += new System.EventHandler(this.LeaveAlertRecipientsTextBox);
            this.AlertRecipientsTextBox.MouseLeave += new System.EventHandler(this.control_MouseLeave);
            this.AlertRecipientsTextBox.MouseHover += new System.EventHandler(this.control_MouseHover);
            // 
            // tabDeviceSettings
            // 
            this.tabDeviceSettings.AutoScroll = true;
            this.tabDeviceSettings.AutoScrollMargin = new System.Drawing.Size(3, 3);
            this.tabDeviceSettings.BackColor = System.Drawing.Color.Silver;
            this.tabDeviceSettings.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabDeviceSettings.Controls.Add(this.ScrollPanel);
            this.tabDeviceSettings.Controls.Add(this.DevicesPanel);
            this.tabDeviceSettings.Location = new System.Drawing.Point(4, 22);
            this.tabDeviceSettings.Name = "tabDeviceSettings";
            this.tabDeviceSettings.Size = new System.Drawing.Size(1362, 701);
            this.tabDeviceSettings.TabIndex = 2;
            this.tabDeviceSettings.Text = "Devices";
            this.tabDeviceSettings.MouseClick += new System.Windows.Forms.MouseEventHandler(this.blankArea_MouseClick);
            this.tabDeviceSettings.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.blankArea_MouseDoubleClick);
            // 
            // UpdateTimer
            // 
            this.UpdateTimer.Interval = 50;
            this.UpdateTimer.Tick += new System.EventHandler(this.UpdateTimer_Tick);
            // 
            // DeviceStatePopupLabel
            // 
            this.DeviceStatePopupLabel.AutoSize = true;
            this.DeviceStatePopupLabel.BackColor = System.Drawing.Color.Beige;
            this.DeviceStatePopupLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DeviceStatePopupLabel.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeviceStatePopupLabel.Location = new System.Drawing.Point(17, 564);
            this.DeviceStatePopupLabel.Name = "DeviceStatePopupLabel";
            this.DeviceStatePopupLabel.Size = new System.Drawing.Size(105, 15);
            this.DeviceStatePopupLabel.TabIndex = 338;
            this.DeviceStatePopupLabel.Text = "DeviceStateLabel";
            this.DeviceStatePopupLabel.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Location = new System.Drawing.Point(326, 450);
            this.label6.Margin = new System.Windows.Forms.Padding(0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 13);
            this.label6.TabIndex = 612;
            this.label6.Text = "S3-VTT2 tape";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Location = new System.Drawing.Point(312, 472);
            this.label9.Margin = new System.Windows.Forms.Padding(0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(88, 13);
            this.label9.TabIndex = 613;
            this.label9.Text = "VTT2-VTT3 tape";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Location = new System.Drawing.Point(318, 497);
            this.label11.Margin = new System.Windows.Forms.Padding(0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(82, 13);
            this.label11.TabIndex = 614;
            this.label11.Text = "VTT3-KVE tape";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // UserInterface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScrollMargin = new System.Drawing.Size(10, 10);
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.DeviceStatePopupLabel);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.statusStrip1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "UserInterface";
            this.Text = "DCELL";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.UserInterface_FormClosing);
            this.Load += new System.EventHandler(this.UserInterface_Load);
            this.Shown += new System.EventHandler(this.UserInterface_Shown);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SpikeBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HP1Box)).EndInit();
            this.meterDisplayMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.IG1Box)).EndInit();
            this.AutoManualMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.v_CT_flow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mvCO2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vCO2Shutoff)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VTT3Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VTT2Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VTT1Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.KVBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HP2Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dIF1)).EndInit();
            this.OnOffMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.IG2Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PY2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PYLasers)).EndInit();
            this.LinePortStateMenu.ResumeLayout(false);
            this.SampleGroupBox.ResumeLayout(false);
            this.SampleGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mvGasFlow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PY1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.S1Fan2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.S1Fan1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.h_QB)).EndInit();
            this.heaterMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.v_HV2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_LV2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_B2)).EndInit();
            this.VTC3Panel.ResumeLayout(false);
            this.VTC2Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.h_CuAg)).EndInit();
            this.VTC1Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.v_Ar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_GSM_GKV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_Valco6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_CO2_GSM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_CO2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_O2)).EndInit();
            this.d_LnManifold.ResumeLayout(false);
            this.d_LnManifold.PerformLayout();
            this.tankMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.v_LN_VTC3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_LN_KV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_LN_VTC1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_LN_VTC2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_KVE_VM2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_KV_KVE)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_GKV_KV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_NE_KV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_NE_VM2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_VTT3_NE)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_CuAg_VTT3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_VTT2_CuAg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_QB_VTT2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_VTT1_VTT2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_VTT1_QB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_S1_VTT1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_S1_VM1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_S2_S1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_S3_S2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_GSM_S3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_HV1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_B1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_LV1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.v_ST1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.S2Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.S3Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.d_RP1)).EndInit();
            this.VacuumSystemMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.d_TP2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.d_TP1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.KVEBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NEBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.KVBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PA2Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PA1Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VTC3Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VTC2Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VTC1Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GSMBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PYCBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VM1Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VM2Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.S1Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FL1Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FL2Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Valco6Box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IP_ST1Box)).EndInit();
            this.DevicesPanel.ResumeLayout(false);
            this.DevicesPanel.PerformLayout();
            this.ScrollPanel.ResumeLayout(false);
            this.ScrollPanel.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabControlPanel.ResumeLayout(false);
            this.tabControlPanel.PerformLayout();
            this.tabBackPanel.ResumeLayout(false);
            this.tabBackPanel.PerformLayout();
            this.tabSettings.ResumeLayout(false);
            this.tabSettings.PerformLayout();
            this.tabDeviceSettings.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion
		public System.Windows.Forms.OpenFileDialog openFileDialog1;
		public System.Windows.Forms.ColorDialog colorDialog1;
		public System.Windows.Forms.ContextMenuStrip valveMenu;
		public HACS.WinForms.ValveIndicator v_O2;
		public HACS.WinForms.Gauge p_KV;
		public HACS.WinForms.Gauge p_VTT1;
		public HACS.WinForms.Gauge IF1;
		public HACS.WinForms.Gauge ts_KV_CF;
		public System.Windows.Forms.Panel mainPanel;
		public System.Windows.Forms.ToolStripStatusLabel controlDescription;
		public System.Windows.Forms.StatusStrip statusStrip1;
		public System.Windows.Forms.TextBox sp_S1;
		public System.Windows.Forms.TabControl tabControl1;
		public System.Windows.Forms.TabPage tabControlPanel;
		public System.Windows.Forms.TabPage tabSettings;
		public System.Windows.Forms.Label ClosedColor;
		public System.Windows.Forms.Label ClosedColorLabel;
		public System.Windows.Forms.Label OpenedColor;
		public System.Windows.Forms.Label OpenedColorLabel;
		public System.Windows.Forms.Label UnknownColor;
		public System.Windows.Forms.Label UnknownColorLabel;
		public System.Windows.Forms.Label ClosingColor;
		public System.Windows.Forms.Label ClosingColorLabel;
		public System.Windows.Forms.Label OpeningColor;
		public System.Windows.Forms.Label OpeningColorLabel;
		public System.Windows.Forms.Timer UpdateTimer;
		public System.Windows.Forms.Label OnColor;
		public System.Windows.Forms.Label OnColorLabel;
		public System.Windows.Forms.Label HotColor;
		public System.Windows.Forms.Label HotColorLabel;
		public System.Windows.Forms.Label OffColor;
		public System.Windows.Forms.Label OffColorLabel;
		public System.Windows.Forms.Label ColdColor;
		public System.Windows.Forms.Label ColdColorLabel;
		public System.Windows.Forms.Label WarmColor;
		public System.Windows.Forms.Label WarmColorLabel;
		public System.Windows.Forms.Label CoolColor;
		public System.Windows.Forms.Label CoolColorLabel;
		public System.Windows.Forms.PictureBox h_CuAg;
		public System.Windows.Forms.Label ErrorColor;
		public System.Windows.Forms.Label ErrorColorLabel;
		public System.Windows.Forms.Label GaugePressureColorLabel;
		public System.Windows.Forms.Label VacuumColor;
		public System.Windows.Forms.Label VacuumColorLabel;
		public System.Windows.Forms.Label HighVacuumColor;
		public System.Windows.Forms.Label HighVacuumColorLabel;
		public HACS.WinForms.Gauge p_Ambient;
		public System.Windows.Forms.Label NeutralColor;
		public System.Windows.Forms.Label NeutralColorLabel;
		public System.Windows.Forms.Label O2Label1;
		public System.Windows.Forms.Label CO2Label1;
		public System.Windows.Forms.Label ArLabel1;
		public System.Windows.Forms.Label GaugePressureColor;
		public System.Windows.Forms.Label d_IGV2;
		public System.Windows.Forms.ToolStripStatusLabel errorMessage;
		public System.Windows.Forms.PictureBox h_QB;
		public System.Windows.Forms.Label ApplicationBackColor;
		public System.Windows.Forms.Label ApplicationBackColorLabel;
		public HACS.WinForms.Gauge t_KV;
		public HACS.WinForms.Gauge t_Ambient;
		public System.Windows.Forms.Label label1;
		public System.Windows.Forms.Label ugCLabel;
		public System.Windows.Forms.ContextMenuStrip meterDisplayMenu;
		public System.Windows.Forms.ToolStripMenuItem meterZeroNowMenuItem;
		public HACS.WinForms.ValveIndicator v_Ar;
		public HACS.WinForms.ValveIndicator v_B2;
		public HACS.WinForms.ValveIndicator v_LV2;
		public HACS.WinForms.ValveIndicator v_HV2;
		public System.Windows.Forms.Button startButton;
		public System.Windows.Forms.Label ProcessSubStepLabel;
		public System.Windows.Forms.Label ProcessStepLabel;
		public System.Windows.Forms.ContextMenuStrip ftcMenu;
		public System.Windows.Forms.ContextMenuStrip tankMenu;
		public System.Windows.Forms.ToolStripMenuItem LnManifoldTurnOnOffMenuItem;
		public System.Windows.Forms.Label ProcessTimeLabel;
		public System.Windows.Forms.Label ProcessStepTimeLabel;
		public System.Windows.Forms.Label ProcessSubStepTimeLabel;
		public System.Windows.Forms.Label RunTimeLabel;
		public HACS.WinForms.MouseTransparentLabel DeviceStatePopupLabel;
		public System.Windows.Forms.Label IP_ST1_StateLabel;
		public HACS.WinForms.CustomComboBox ProcessComboBox;
		public System.Windows.Forms.ToolStripMenuItem tankFillNowMenuItem;
		public System.Windows.Forms.ContextMenuStrip heaterMenu;
		public System.Windows.Forms.ToolStripMenuItem HtrPowerMenuItem;
		public HACS.WinForms.Gauge ts_LnOverflow;
		public System.Windows.Forms.ContextMenuStrip LinePortStateMenu;
		public System.Windows.Forms.ToolStripMenuItem LinePortStateMenuTitle;
		public System.Windows.Forms.Label WarningColorLabel;
		public System.Windows.Forms.Label WarningColor;
		public System.Windows.Forms.ToolStripStatusLabel alertMessage;
		public System.Windows.Forms.Label label35;
		public System.Windows.Forms.TextBox AlertRecipientsTextBox;
		public HACS.WinForms.ValveIndicator v_LN_VTC1;
		public System.Windows.Forms.Label debugLabel1;
		public System.Windows.Forms.Label debugLabel3;
		public System.Windows.Forms.Label debugLabel2;
		public System.Windows.Forms.CheckBox ClipTemperatureCheckBox;
		public System.Windows.Forms.CheckBox ClipPressureCheckBox;
		public System.Windows.Forms.CheckBox EnableWatchdogsCheckBox;
		private System.Windows.Forms.TabPage tabDeviceSettings;
		public HACS.WinForms.ValveIndicator v_LN_KV;
		public HACS.WinForms.ValveIndicator v_LN_VTC3;
		public HACS.WinForms.ValveIndicator v_LN_VTC2;
		public HACS.WinForms.Gauge ts_LnManifold;
		private System.Windows.Forms.Panel d_LnManifold;
		public HACS.WinForms.Gauge ts_VTC1_wire;
		public HACS.WinForms.Gauge ts_VTC1_CF;
		public HACS.WinForms.Gauge h_VTC1;
		public System.Windows.Forms.TextBox sp_VTT1;
		public HACS.WinForms.Gauge ts_VTC1_top;
		public System.Windows.Forms.Label label39;
		public System.Windows.Forms.Label label16;
		public System.Windows.Forms.Label label14;
		public System.Windows.Forms.Label label13;
		public System.Windows.Forms.Label label66;
		public System.Windows.Forms.Panel VTC1Panel;
		public System.Windows.Forms.ContextMenuStrip vtcMenu;
		public System.Windows.Forms.Label label7;
		public System.Windows.Forms.CheckBox EnableAutozeroCheckBox;
		public System.Windows.Forms.CheckBox DevicePopupsCheckBox;
		private System.Windows.Forms.PictureBox GSMBox;
		public System.Windows.Forms.ContextMenuStrip OnOffMenu;
		public System.Windows.Forms.ToolStripMenuItem OnMenuItem;
		public System.Windows.Forms.ContextMenuStrip AutoManualMenu;
		public System.Windows.Forms.ToolStripMenuItem AutoMenuItem;
		private System.Windows.Forms.ToolStripMenuItem ManualOnMenuItem;
		private System.Windows.Forms.Label DeviceLabel;
		private System.Windows.Forms.Label separator1;
		private System.Windows.Forms.TextBox DeviceSearchBox;
		private System.Windows.Forms.Panel SettingsPanel;
		private System.Windows.Forms.TreeView DeviceNavTree;
		private System.Windows.Forms.Panel DevicesPanel;
		private System.Windows.Forms.Panel ScrollPanel;
		public System.Windows.Forms.ContextMenuStrip VacuumSystemMenu;
		public System.Windows.Forms.ToolStripMenuItem VacuumSystemMenuTitle;
		private System.Windows.Forms.Button AlertTestButton;
		public HACS.WinForms.ValveIndicator v_ST1;
		private System.Windows.Forms.Label NullSampleLabel;
		public HACS.WinForms.Gauge p_VM2;
		public HACS.WinForms.Gauge ugCinKV;
        public HACS.WinForms.ValveIndicator v_Valco6;
        public HACS.WinForms.ValveIndicator v_CO2;
        public HACS.WinForms.ValveIndicator v_KVE_VM2;
        public HACS.WinForms.ValveIndicator v_KV_KVE;
        public HACS.WinForms.ValveIndicator v_GKV_KV;
        public HACS.WinForms.ValveIndicator v_NE_KV;
        public HACS.WinForms.ValveIndicator v_NE_VM2;
        public HACS.WinForms.ValveIndicator v_VTT3_NE;
        public HACS.WinForms.ValveIndicator v_CuAg_VTT3;
        public HACS.WinForms.ValveIndicator v_VTT2_CuAg;
        public HACS.WinForms.ValveIndicator v_VTT1_VTT2;
        public HACS.WinForms.ValveIndicator v_VTT1_QB;
        public HACS.WinForms.ValveIndicator v_S1_VTT1;
        public HACS.WinForms.ValveIndicator v_S1_VM1;
        public HACS.WinForms.ValveIndicator v_S2_S1;
        public HACS.WinForms.ValveIndicator v_S3_S2;
        public HACS.WinForms.ValveIndicator v_GSM_S3;
        public HACS.WinForms.ValveIndicator v_HV1;
        public HACS.WinForms.ValveIndicator v_B1;
        public HACS.WinForms.ValveIndicator v_LV1;
        public System.Windows.Forms.TextBox sp_VTT3;
        public System.Windows.Forms.TextBox sp_VTT2;
        public HACS.WinForms.Gauge h_VTC3;
        public HACS.WinForms.Gauge h_VTC2;
        public System.Windows.Forms.Panel VTC3Panel;
        public HACS.WinForms.Gauge ts_VTC3_wire;
        public HACS.WinForms.Gauge ts_VTC3_top;
        public HACS.WinForms.Gauge ts_VTC3_CF;
        public System.Windows.Forms.Panel VTC2Panel;
        public HACS.WinForms.Gauge ts_VTC2_wire;
        public HACS.WinForms.Gauge ts_VTC2_top;
        public HACS.WinForms.Gauge ts_VTC2_CF;
        public HACS.WinForms.Gauge p_VTT3;
        public HACS.WinForms.Gauge p_VTT2;
        public HACS.WinForms.Gauge p_VM1;
        public System.Windows.Forms.Label d_IGV1;
        public HACS.WinForms.Gauge p_FL1;
        private System.Windows.Forms.PictureBox S3Box;
        private System.Windows.Forms.PictureBox VTC3Box;
        private System.Windows.Forms.PictureBox VTC2Box;
        private System.Windows.Forms.PictureBox VTC1Box;
        private System.Windows.Forms.PictureBox S1Box;
        private System.Windows.Forms.PictureBox S2Box;
        public System.Windows.Forms.PictureBox d_TP1;
        private System.Windows.Forms.PictureBox KVBox;
        private System.Windows.Forms.PictureBox PA2Box;
        private System.Windows.Forms.PictureBox PA1Box;
        private System.Windows.Forms.PictureBox VM2Box;
        private System.Windows.Forms.PictureBox FL2Box;
        private System.Windows.Forms.PictureBox FL1Box;
        private System.Windows.Forms.PictureBox VM1Box;
        private System.Windows.Forms.PictureBox mvGasFlow;
        public System.Windows.Forms.PictureBox d_TP2;
        private System.Windows.Forms.PictureBox d_RP1;
        private System.Windows.Forms.TabPage tabBackPanel;
        private System.Windows.Forms.TextBox sbTextBox;
        private System.Windows.Forms.TextBox ljTextBox;
        public System.Windows.Forms.Label pVM1TargetLabel;
        public System.Windows.Forms.Label V_SPS;
        public System.Windows.Forms.TextBox pVM1Target;
        public System.Windows.Forms.Label label18;
        public System.Windows.Forms.Label label10;
        public System.Windows.Forms.Label label2;
        public HACS.WinForms.Gauge V_MainsDetect;
        public HACS.WinForms.Gauge V_DC5V;
        private HACS.WinForms.CustomGroupBox SampleGroupBox;
        public System.Windows.Forms.Label label45;
        private System.Windows.Forms.Label AliquotDisplay;
        public System.Windows.Forms.Label label43;
        private System.Windows.Forms.Label ProcessDisplay;
        private System.Windows.Forms.Label MassDisplay;
        public System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label22;
        public System.Windows.Forms.Label pVM2TargetLabel;
        public System.Windows.Forms.TextBox pVM2Target;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox KVEBox;
        private System.Windows.Forms.PictureBox NEBox;
        private System.Windows.Forms.PictureBox KVBox2;
        public HACS.WinForms.ValveIndicator v_CO2_GSM;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.Label label8;
        public System.Windows.Forms.PictureBox S1Fan2;
        public System.Windows.Forms.PictureBox S1Fan1;
        private System.Windows.Forms.PictureBox PYLasers;
        public System.Windows.Forms.PictureBox PY1;
        public System.Windows.Forms.PictureBox PY2;
        private System.Windows.Forms.PictureBox IG1Box;
        private System.Windows.Forms.PictureBox IG2Box;
        private System.Windows.Forms.PictureBox PYCBox;
        public System.Windows.Forms.PictureBox dIF1;
        private System.Windows.Forms.PictureBox HP2Box;
        private System.Windows.Forms.PictureBox HP1Box;
        public HACS.WinForms.ValveIndicator v_GSM_GKV;
        private System.Windows.Forms.PictureBox VTT1Box;
        private System.Windows.Forms.PictureBox VTT3Box;
        private System.Windows.Forms.PictureBox VTT2Box;
        public HACS.WinForms.Gauge p_Spike;
        private System.Windows.Forms.PictureBox mvCO2;
        private System.Windows.Forms.PictureBox vCO2Shutoff;
        public HACS.WinForms.Gauge h_L1;
        public System.Windows.Forms.TextBox sp_L1;
        public HACS.WinForms.Gauge h_L2;
        public System.Windows.Forms.TextBox sp_L2;
        public HACS.WinForms.Gauge h_L3;
        public System.Windows.Forms.TextBox sp_L3;
        public HACS.WinForms.Gauge h_L4;
        public System.Windows.Forms.TextBox sp_L4;
        public HACS.WinForms.Gauge h_L5;
        public System.Windows.Forms.TextBox sp_L5;
        public HACS.WinForms.ValveIndicator v_CT_flow;
        private System.Windows.Forms.PictureBox IP_ST1Box;
        private System.Windows.Forms.PictureBox SpikeBox;
        private System.Windows.Forms.PictureBox Valco6Box;
        public HACS.WinForms.ValveIndicator v_QB_VTT2;
        public System.Windows.Forms.Label label6;
        public System.Windows.Forms.Label label11;
        public System.Windows.Forms.Label label9;
    }
}

