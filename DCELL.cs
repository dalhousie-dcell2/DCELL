using HACS.Components;
using HACS.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using Utilities;
using static Utilities.Utility;

namespace ApplicationNamespace
{
    public class DCELL : ProcessManager, ISampleOwner
    {
        /// <summary>
        /// Next available Sample Number. Provides a unique Sample.Name for each sample processed.
        /// </summary>
        [JsonProperty]
        static int SampleCounter { get; set; }
        /// <summary>
        /// Generates a new unique Sample Name.
        /// </summary>
        public static string AssignSampleName => $"{SampleCounter++}";

        #region Component Implementation

        [HacsPreConnect]
        protected virtual void PreConnect()
        {
            // HacsLog needs these early
            HacsLog.LogFolder = LogFolder;
            HacsLog.ArchiveFolder = ArchiveFolder;

            #region Data Logs
            VM1PLog = Find<HacsLog>("VM1PLog");
            VM2PLog = Find<HacsLog>("VM2PLog");
            VLog = Find<HacsLog>("VLog");
            TLog = Find<HacsLog>("TLog");
            PYLog = Find<HacsLog>("PYLog");
            PLog = Find<HacsLog>("PLog");
            AmbientLog = Find<HacsLog>("AmbientLog");
            KVLog = Find<HacsLog>("KVLog");
            VTT1Log = Find<HacsLog>("VTT1Log");
            VTT2Log = Find<HacsLog>("VTT2Log");
            VTT3Log = Find<HacsLog>("VTT3Log");
            SampleLog = Find<HacsLog>("SampleLog");
            EventLog = Find<HacsLog>("EventLog");
            HTLog = Find<HacsLog>("HTLog");

            VM1PLog.Update = logP_VM1Status;
            VM2PLog.Update = logP_VM2Status;
            TLog.Update = logTemperatureStatus;
            PYLog.Update = logPyrometerStatus;
            PLog.Update = logPressureStatus;
            AmbientLog.Update = logAmbientStatus;
            KVLog.Update = logKVStatus;
            VTT1Log.Update = logVTT1Status;
            VTT2Log.Update = logVTT2Status;
            VTT3Log.Update = logVTT3Status;
            HTLog.Update = logHTStatus;
            #endregion Data Logs
        }

        [HacsConnect]
        protected virtual void Connect()
        {
            #region VacuumSystems
            VS1 = Find<VacuumSystem>("VS1");
            VS2 = Find<VacuumSystem>("VS2");
            #endregion VacuumSystems

            #region Valves
            v_Valco6 = Find<DualActionValve>("v_Valco6");
            #endregion Valves

            #region Chambers, Ports, Sections
            Ambient = Find<Chamber>("Ambient");

            // VacuumManifold sections
            GSM_S1 = Find<Section>("GSM_S1");
            GSM_VM1 = Find<Section>("GSM_VM1");
            GSM_FoL = Find<Section>("GSM_FoL");
            BoL = Find<Section>("BoL");
            S1_S3 = Find<Section>("S1_S3");
            S1_VTT1 = Find<Section>("S1_VTT1");
            S3_CuAg = Find<Section>("S3_CuAg");
            VTT3_KV = Find<Section>("VTT3_KV");
            VTT1_NE = Find<Section>("VTT1_NE"); // includes QB
            VTT1_KVE = Find<Section>("VTT1_KVE"); //does not include QB

            Valco6 = Find<Section>("Valco6");
            Valco6_GSM = Find<Section>("Valco6_GSM");
            Valco6_S1 = Find<Section>("Valco6_S1");
            GSM = Find<Section>("GSM");
            S3 = Find<Section>("S3");
            S2 = Find<Section>("S2");
            S1 = Find<Section>("S1");
            VTT1 = Find<Section>("VTT1");
            QB = Find<Section>("QB");
            VTT2 = Find<Section>("VTT2");
            CuAg = Find<Section>("CuAg");
            VTT3 = Find<Section>("VTT3");
            NE = Find<Section>("NE");
            KV = Find<Section>("KV");
            KVE = Find<Section>("KVE");

            S1_VM1 = Find<Section>("S1_VM1");
            S2_S3 = Find<Section>("S2_S3");
            VTT1_VTT2 = Find<Section>("VTT1_VTT2"); // includes QB
            VTT2_VTT3 = Find<Section>("VTT2_VTT3");
            VTT3_NE = Find<Section>("VTT3_NE");
            KV_KVE = Find<Section>("KV_KVE");

            VTT1Chamber = Find<Chamber>("VTT1");
            VTT2Chamber = Find<Chamber>("VTT2");
            VTT3Chamber = Find<Chamber>("VTT3");
            GSMChamber = Find<Chamber>("GSM");

            IP_ST1 = Find<InletPort>("IP_ST1");

            InletPorts = new CachedList<InletPort>();
            #endregion Chambers, Ports, Sections

            #region OnOffDevices
            S1Fan1 = Find<OnOffDevice>("S1Fan1");
            S1Fan2 = Find<OnOffDevice>("S1Fan2");
            #endregion OnOffDevices

            #region DynamicQuantities
            ugCinKV = Find<DynamicQuantity>("ugCinKV");
            #endregion DynamicQuantities

            #region GasSupplies
            gs_O2_S1_VM1 = Find<GasSupply>("gs_O2_S1_VM1");
            gs_Ar_Valco6_GSM = Find<GasSupply>("gs_Ar_Valco6_GSM");
            gs_Ar_S1_VM1 = Find<GasSupply>("gs_Ar_S1_VM1");
            gs_Ar_GSM_VM1 = Find<GasSupply>("gs_Ar_GSM_VM1");
            gs_Ar_FoL = Find<GasSupply>("gs_Ar_FoL");
            gs_Ar_BoL = Find<GasSupply>("gs_Ar_BoL");
            #endregion GasSupplies

            #region TubeFurnaces
            IF1 = Find<InductionFurnace>("IF1");
            PYC = Find<Pyrometer>("PYC");
            PY1 = Find<Pyrometer>("PY1");
            PY2 = Find<Pyrometer>("PY2");
            #endregion TubeFurnaces

            #region Heaters
            h_CuAg = Find<Heater>("h_CuAg");
            h_QB = Find<Heater>("h_QB");
            h_L1 = Find<Heater>("h_L1");
            h_L2 = Find<Heater>("h_L2");
            h_L3 = Find<Heater>("h_L3");
            #endregion Heaters

            Power = Find<Power>("Power");
            InletPort = Find<InletPort>(_inletPortName);
            Sample = Find<Sample>(_sampleName);
        }

        [HacsPostConnect]
        protected virtual void PostConnect()
        {
            //#region FTCs
            ftc_KV = Find<Chamber>("KV").Coldfinger;
            //#endregion FTCs

            //#region VTColdfingers
            VTC1 = VTT1Chamber.VTColdfinger;
            VTC2 = VTT2Chamber.VTColdfinger;
            VTC3 = VTT3Chamber.VTColdfinger;
            //#endregion VTColdfingers

            Power.MainsDown += OnMainsDown;
            Power.MainsFailed += OnMainsFailed;
            Power.MainsRestored += OnMainsRestored;

            foreach (var x in LnManifolds.Values)
            {
                x.OverflowDetected += OnOverflowDetected;
                x.SlowToFill += OnSlowToFill;
            }

            AlertManager.EventLog = EventLog;

            KV.Pressure.StateChanged += updateSampleMeasurement;
            KV.Temperature.StateChanged += updateSampleMeasurement;

            VTT1Chamber.Clean = clean_VTT1;
            VTT2Chamber.Clean = clean_VTT2;
            VTT3Chamber.Clean = clean_VTT3;

            VS1.ProcessStep = ProcessSubStep;
            VS2.ProcessStep = ProcessSubStep;

            //foreach (var c in GasSupplies.Values)
            //{
            //    c.Alert = Alert;
            //    if (c.Destination.VacuumSystem == VacuumSystem)
            //        c.ProcessStep = ProcessSubStep;
            //}

            //foreach (var c in VolumeCalibrations.Values)
            //{
            //    c.ProcessStep = ProcessStep;
            //    c.ProcessSubStep = ProcessSubStep;
            //    c.OpenLine = openLine;
            //    c.pressure_ok = pressure_ok;
            //    c.Measurement = ugCinKV;
            //    c.Log = SampleLog;
            //}

            calculateDerivedConstants();
        }

        [HacsPostStart]
        protected virtual void PostStart()
        {
            SystemRunTime.Start();
            startThreads();
            Started = true;

            SaveSettingsToFile("startup.json");
        }

        [HacsPreStop]
        protected virtual void PreStop()
        {
            try
            {
                EventLog.Record("System shutting down");
                ShuttingDown = true;

                lowPrioritySignal.Set();
                while (lowPriorityThread != null && lowPriorityThread.IsAlive)
                    Thread.Sleep(1);

                updateTimer.Dispose();

                // closeLNValves();     // TODO: should no longer be necessary, TEST THIS

                // Note: controllers of multiple devices should shutdown in Stop()
                // The devices they control should have their shutdown states effected in PreStop()

            }
            catch (Exception e)
            {
                Notice.Send(e.ToString());
            }
        }

        [HacsPostStop]
        protected virtual void PostStop()
        {
            SerialPortMonitor.Stop();
        }

        #endregion Component Implementation

        #region System configuration

        #region Component lists
        [JsonProperty] public Dictionary<string, ActuatorController> ActuatorControllers { get; set; }
        [JsonProperty] public Dictionary<string, Chamber> Chambers { get; set; }
        [JsonProperty] public Dictionary<string, IDaq> Daqs { get; set; }
        [JsonProperty] public Dictionary<string, DynamicQuantity> DynamicQuantities { get; set; }
        [JsonProperty] public Dictionary<string, FTColdfinger> FTColdfingers { get; set; }
        [JsonProperty] public Dictionary<string, GasSupply> GasSupplies { get; set; }
        [JsonProperty] public Dictionary<string, HacsLog> HacsLogs { get; set; }
        [JsonProperty] public Dictionary<string, Heater> Heaters { get; set; }
        [JsonProperty] public Dictionary<string, LinePort> LinePorts { get; set; }
        [JsonProperty] public Dictionary<string, LnManifold> LnManifolds { get; set; }
        [JsonProperty] public Dictionary<string, Meter> Meters { get; set; }
        [JsonProperty] public Dictionary<string, OnOffDevice> OnOffDevices { get; set; }
        [JsonProperty] public Dictionary<string, Port> Ports { get; set; }
        [JsonProperty] public Dictionary<string, Pyrometer> Pyrometers { get; set; }
        [JsonProperty] public Dictionary<string, Sample> Samples { get; set; }
        [JsonProperty] public Dictionary<string, Section> Sections { get; set; }
        [JsonProperty] public Dictionary<string, SwitchBank> SwitchBanks { get; set; }
        [JsonProperty] public Dictionary<string, TempSensor> TempSensors { get; set; }
        [JsonProperty] public Dictionary<string, ThermalController> ThermalControllers { get; set; }
        [JsonProperty] public Dictionary<string, TubeFurnace> TubeFurnaces { get; set; }
        [JsonProperty] public Dictionary<string, VacuumSystem> VacuumSystems { get; set; }
        [JsonProperty] public Dictionary<string, CpwValve> CpwValves { get; set; }
        [JsonProperty] public Dictionary<string, RS232Valve> RS232Valves { get; set; }
        [JsonProperty] public Dictionary<string, SolenoidValve> SolenoidValves { get; set; }
        [JsonProperty] public Dictionary<string, PneumaticValve> PneumaticValves { get; set; }
        [JsonProperty] public Dictionary<string, DualActionValve> DualActionValves { get; set; }

        //        [JsonProperty] public Dictionary<string, VolumeCalibration> VolumeCalibrations { get; set; }
        [JsonProperty] public Dictionary<string, VSPressure> VSPressures { get; set; }
        [JsonProperty] public Dictionary<string, VTColdfinger> VTColdfingers { get; set; }
        [JsonProperty] public Dictionary<string, XGS_600> GaugeControllers { get; set; }

        #endregion Component lists

        #region HacsComponents
        [JsonProperty] public Power Power { get; set; }

        #region Data Logs
        public HacsLog VM1PLog;
        public HacsLog VM2PLog;
        public HacsLog VLog;
        public HacsLog TLog;
        public HacsLog PYLog;
        public HacsLog PLog;
        public HacsLog AmbientLog;
        public HacsLog KVLog;
        public HacsLog VTT1Log;
        public HacsLog VTT2Log;
        public HacsLog VTT3Log;
        public HacsLog SampleLog;
        public HacsLog HTLog;
        #endregion Data Logs

        #region VacuumSystems
        public VacuumSystem VS1;
        public VacuumSystem VS2;
        #endregion VacuumSystems

        #region Valves
        public DualActionValve v_Valco6;
        #endregion Valves

        #region TubeFurnaces
        public InductionFurnace IF1;
        public Pyrometer PYC;
        public Pyrometer PY1;
        public Pyrometer PY2;
        #endregion TubeFurnaces

        #region Heaters
        public Heater h_CuAg;
        public Heater h_QB;
        public Heater h_L1;
        public Heater h_L2;
        public Heater h_L3;
        #endregion Heaters

        #region Sections, Chambers, Ports
        public Chamber Ambient;

        public Section S1_S3;
        public Section S1_VTT1;
        public Section S3_CuAg;
        public Section VTT3_KV;
        public Section VTT1_NE;
        public Section VTT1_KVE;

        public Section Valco6;
        public Section Valco6_GSM;
        public Section Valco6_S1;
        public Section GSM;
        public Section GKV;
        public Section S3;
        public Section S2;
        public Section S1;
        public Section VTT1;
        public Section QB;
        public Section VTT2;
        public Section CuAg;
        public Section VTT3;
        public Section NE;
        public Section KV;
        public Section KVE;

        public Section S2_S3;
        public Section VTT1_QB;
        public Section QB_VTT2;
        public Section VTT1_QB_VTT2;
        public Section VTT1_VTT2;
        public Section VTT2_VTT3;
        public Section VTT3_NE;
        public Section KV_KVE;

        public Section S1_VM1;
        public Section NE_VM2;
        public Section GSM_S1;
        public Section GSM_VM1;
        public Section GSM_FoL;
        public Section BoL;

        public Chamber VTT1Chamber;
        public Chamber VTT2Chamber;
        public Chamber VTT3Chamber;
        public Chamber GSMChamber;

        #endregion Sections, Chambers, Ports

        #region Freeze-Thaw Coldfingers
        public FTColdfinger ftc_KV;
        #endregion Freeze-Thaw Coldfingers

        #region Variable Temperature Coldfingers
        public VTColdfinger VTC1;
        public VTColdfinger VTC2;
        public VTColdfinger VTC3;
        #endregion Variable Temperature Coldfingers

        #region Line Ports
        public InletPort IP_ST1;
        #endregion Line Ports

        #region OnOffDevices
        public OnOffDevice S1Fan1;
        public OnOffDevice S1Fan2;
        #endregion OnOffDevices

        #region Dynamic Quantitites
        public DynamicQuantity ugCinKV;
        #endregion Dynamic Quantities

        #region Gas Supplies
        public GasSupply gs_O2_S1_VM1;
        public GasSupply gs_O2_Valco6;
        public GasSupply gs_Ar_Valco6_GSM;
        public GasSupply gs_Ar_S1_VM1;
        public GasSupply gs_Ar_GSM_VM1;
        public GasSupply gs_Ar_FoL;
        public GasSupply gs_Ar_BoL;
        #endregion Gas Supplies

        #endregion HacsComponents

        #region Globals

        #region UI Communications
        public Func<bool> VerifySampleInfo;
        public Func<List<string>, List<string>, bool> VerifyRunSampleCheckList;

        public void PlaySound() => Notice.Send("PlaySound", Notice.Type.Tell);

        #endregion UI Communications

        #region Logging

        [JsonProperty, DefaultValue(@"log\")] public string LogFolder { get; set; } = @"log\";
        [JsonProperty, DefaultValue(@"log\archive\")] public string ArchiveFolder { get; set; } = @"log\archive\";

        #endregion Logging

        #region System state & operations
        [JsonProperty, DefaultValue(true)] public bool EnableWatchdogs { get; set; } = true;
        [JsonProperty, DefaultValue(true)] public bool EnableAutozero { get; set; } = true;

        public string LastAlertMessage => AlertManager.LastAlertMessage;

        #endregion System state & operations

        CachedList<InletPort> InletPorts;

        public InletPort SelectedInletPort { get; set; }

        [JsonProperty("InletPort")]
        string inletPortName { get => InletPort?.Name; set => _inletPortName = value; }
        string _inletPortName;
        protected InletPort InletPort { get; set; }

        [JsonProperty("Sample")]
        string sampleName { get => Sample?.Name; set => _sampleName = value; }
        string _sampleName;
        protected Sample Sample { get; set; }

        #endregion Globals

        #region Constants
        // The only way to alter constants is to edit settings file.

        #region Pressure Constants

        /// <summary>
        /// clean enough to join sections for drying 
        /// </summary>
        [JsonProperty, DefaultValue(0.005)] public double pressure_ok { get; set; } = 0.005;
        /// <summary>
        /// clean enough to start a new sample
        /// </summary>
		[JsonProperty, DefaultValue(0.0002)] public double pressure_clean { get; set; } = 0.0002;
        /// <summary>
        /// oxygen pressure for combustion
        /// </summary>
        [JsonProperty, DefaultValue(50.0)] public double pressure_combust { get; set; } = 50.0;
        /// <summary>
        /// Argon pressure for flush
        /// </summary>
        [JsonProperty, DefaultValue(770.0)] public double pressure_over_atm { get; set; } = 770.0;
        /// <summary>
        /// Argon pressure for flush
        /// </summary>
        [JsonProperty, DefaultValue(0.0001)] public double pressure_collect { get; set; } = 0.0001;

        #endregion Pressure Constants


        #region Time Constants
        /// <summary>
        /// How long after turn-on the quartz bed takes to reach its functional temperature range.
        /// </summary>
		[JsonProperty, DefaultValue(10)] public int minutes_QB_Warmup { get; set; } = 10;
        /// <summary>
        /// gas section is cleaned by scroll pump
        /// </summary>
        [JsonProperty, DefaultValue(0.05)] public double pressure_gas_clean { get; set; } = 0.05;
        /// <summary>
        /// How long after turn-on the CuAg chemical trap takes to reach its functional temperature range.
        /// </summary>
		[JsonProperty, DefaultValue(10)] public int minutes_CuAg_Warmup { get; set; } = 10;
        /// <summary>
        /// How long after turn-on the induction furnace for bakeout takes to reach its bakeout temperature range.
        /// </summary>
        [JsonProperty, DefaultValue(60)] public int minutes_bake_Warmup { get; set; } = 60;
        /// <summary>
        /// How long at bakeout temperature to wait between flush cycles.
        /// </summary>
        [JsonProperty, DefaultValue(40)] public int minutes_bakeout { get; set; } = 40;
        /// <summary>
        /// How long after turn-on the induction furnace for combustion takes to reach its combustion temperature range.
        /// </summary>
        [JsonProperty, DefaultValue(120)] public int seconds_combust_Warmup { get; set; } = 120;
        /// <summary>
        /// How long to combust the sample.
        /// </summary>
        [JsonProperty, DefaultValue(180)] public int minutes_combust { get; set; } = 180;
        /// <summary>
        /// How long to combust the sample.
        /// </summary>
        [JsonProperty, DefaultValue(3)] public int minutes_collect { get; set; } = 3;
        /// <summary>
        /// System "tick" time. Determines how often the system checks polled conditions and updates passive devices.
        /// </summary>
		[JsonProperty, DefaultValue(50)] public int milliseconds_UpdateLoop_interval { get; set; } = 50;
        #endregion Time Constants

        #region Temperature Constants
        /// <summary>
        /// Temperature setpoint for bakeout
        /// </summary>
        [JsonProperty, DefaultValue(1.0)] public double setpoint_bakeout { get; set; } = 1.0;
        /// <summary>
        /// Temperature setpoint for combustion
        /// </summary>
        [JsonProperty, DefaultValue(19.0)] public double setpoint_combust { get; set; } = 19.0;
        /// <summary>
        /// Temperature for bakeout
        /// </summary>
        [JsonProperty, DefaultValue(500.0)] public double temperature_bakeout { get; set; } = 500.0;
        /// <summary>
        /// Temperature for combustion
        /// </summary>
        [JsonProperty, DefaultValue(1200.0)] public double temperature_combust { get; set; } = 1200.0;
        /// <summary>
        /// Temperature setpoint for chemical trap
        /// </summary>
        [JsonProperty, DefaultValue(500.0)] public double temperature_ct { get; set; } = 500.0;
        /// <summary>
        /// Temperature of line
        /// </summary>
        [JsonProperty, DefaultValue(100.0)] public double temperature_line { get; set; } = 100.0;
        /// <summary>
        /// VTC temperature - evolve CO2 #1
        /// </summary>
        [JsonProperty, DefaultValue(-84.0)] public double targetTemp_evolve1 { get; set; } = -84.0;
        /// <summary>
        /// VTC temperature - evolve CO2 #2
        /// </summary>
        [JsonProperty, DefaultValue(-160.0)] public double targetTemp_evolve2 { get; set; } = -160.0;
        /// <summary>
        /// VTC temperature - evolve CO2 #3
        /// </summary>
        [JsonProperty, DefaultValue(-130.0)] public double targetTemp_evolve3 { get; set; } = -130.0;
        #endregion Temperature Constants

        #region Ramp Rates
        /// <summary>
        /// Ramp rate for bakeout temperature
        /// </summary>
        [JsonProperty, DefaultValue(10)] public int ramprate_bakeout { get; set; } = 10;
        /// <summary>
        /// Ramp rate for combustion temperature
        /// </summary>
		[JsonProperty, DefaultValue(10)] public int ramprate_combust { get; set; } = 10;
        #endregion Ramp Rates


        #region Sample Measurement Constants
        //
        // fundamental constants
        //
        /// <summary>
        /// Avogadro's number (particles/mol)
        /// </summary>
        [JsonProperty, DefaultValue(6.022140857E+23)] public double L { get; set; } = 6.022140857E+23;
        /// <summary>
        /// Boltzmann constant (Pa * m^3 / K)
        /// </summary>
		[JsonProperty, DefaultValue(1.38064852E-23)] public double kB { get; set; } = 1.38064852E-23;
        /// <summary>
        /// Pascals per atm
        /// </summary>
        [JsonProperty, DefaultValue(101325.0)] public double Pa { get; set; } = 101325.0;
        /// <summary>
        /// Torr per atm
        /// </summary>
		[JsonProperty, DefaultValue(760.0)] public double Torr { get; set; } = 760.0;
        /// <summary>
        /// milliliters per liter
        /// </summary>
		[JsonProperty, DefaultValue(1000.0)] public double mL { get; set; } = 1000.0;
        /// <summary>
        /// cubic meters per liter
        /// </summary>
		[JsonProperty, DefaultValue(0.001)] public double m3 { get; set; } = 0.001;
        /// <summary>
        /// 0 °C in kelvins
        /// </summary>
		[JsonProperty, DefaultValue(273.15)] public double ZeroDegreesC { get; set; } = 273.15;
        /// <summary>
        /// mass of carbon per mole, in micrograms, assuming standard isotopic composition
        /// </summary>
		[JsonProperty, DefaultValue(12010600.0)] public double ugC_mol { get; set; } = 12010600.0;

        /// <summary>
        ///  Boltzmann constant (Torr * mL / K)
        /// </summary>
        public double kB_Torr_mL;
        /// <summary>
        /// average number of carbon atoms per microgram
        /// </summary>
		public double nC_ug;

        #endregion Sample Measurement Constants

        /// <summary>
        /// Reference data for CO2 phase equilibrium temperature as a function of pressure
        /// </summary>
        LookupTable CO2EqTable = new LookupTable(@"CO2 eq.dat");

        #endregion Constants

        #endregion System configuration

        #region System elements not saved/restored in Settings

        public virtual bool Started { get; set; }

        #region Threading

        protected Timer updateTimer;

        // logging
        protected Thread systemLogThread;
        protected AutoResetEvent systemLogSignal = new AutoResetEvent(false);

        // low priority activity (primarily SaveSettings)
        protected Thread lowPriorityThread;
        protected AutoResetEvent lowPrioritySignal = new AutoResetEvent(false);

        #endregion Threading

        // system conditions
        public Stopwatch SystemRunTime { get; set; } = new Stopwatch();
        public bool ShuttingDown = false;

        // process management
        public bool SampleIsRunning => ProcessType == ProcessTypes.Sequence && !RunCompleted;

        #endregion System elements not saved in/restored from Settings

        #region Startup and ShutDown

        protected void calculateDerivedConstants()
        {
            #region Sample measurement constants
            kB_Torr_mL = kB * Torr / Pa * mL / m3;
            nC_ug = L / ugC_mol;        // number of atoms per microgram of carbon, assuming standard isotopic composition
            #endregion Sample measurement constants
        }

        protected void startThreads()
        {
            //Alert("System Alert", "System Started");
            EventLog.Record("System Started");

            systemLogThread = new Thread(logSystemStatus)
            {
                Name = $"{Name} logSystemStatus",
                IsBackground = true
            };
            systemLogThread.Start();

            lowPriorityThread = new Thread(lowPriorityActivities)
            {
                Name = $"{Name} lowPriorityActivities",
                IsBackground = true
            };
            lowPriorityThread.Start();

            updateTimer = new Timer(UpdateTimerCallback, null, 0, milliseconds_UpdateLoop_interval);
        }

        #endregion Startup and ShutDown

        #region elementary utility functions

        /// <summary>
        /// From (pv = nkt): n = pv / kt
        /// </summary>
        /// <param name="pressure">Torr</param>
        /// <param name="volume">mL</param>
        /// <param name="temperature">°C</param>
        /// <returns></returns>
        double nParticles(double pressure, double volume, double temperature)
        { return pressure * volume / kB_Torr_mL / (ZeroDegreesC + temperature); }

        /// <summary>
        /// From (pv = nkt): p = nkt / v.
        /// Units are Torr, K, milliliters
        /// </summary>
        /// <param name="pressure">Torr</param>
        /// <param name="volume">mL</param>
        /// <param name="temperature">°C</param>
        /// <returns></returns>
        double pressure(double nParticles, double volume, double temperature)
        { return nParticles * kB_Torr_mL * (ZeroDegreesC + temperature) / volume; }

        /// <summary>
        /// Temperature-dependent pressure for number of particles in a fixed volume (in milliliters).
        /// </summary>
        /// <param name="nParticles"></param>
        /// <param name="volume">milliliters</param>
        /// <returns></returns>
        double TorrPerKelvin(double nParticles, double volume)
        { return nParticles * kB_Torr_mL / volume; }

        /// <summary>
        /// The mass of carbon (in micrograms) in the chamber, assuming it contains only gaseous CO2.
        /// </summary>
        /// <param name="ch"></param>
        /// <returns></returns>
        double ugC(IChamber ch) => ugC(ch.Pressure, ch.MilliLiters, ch.Temperature);

        /// <summary>
        /// The mass of carbon, in micrograms, given a pressure of CO2, and its volume and temperature.
        /// </summary>
        /// <param name="pressure">Torr</param>
        /// <param name="volume">mL</param>
        /// <param name="temperature">°C</param>
        /// <returns></returns>
        double ugC(double pressure, double volume, double temperature)
        { return nParticles(pressure, volume, temperature) / nC_ug; }

        #endregion elementary utility functions

        #region Periodic system activities & maintenance

        #region Logging

        protected class logData
        {
            public double[] oldValues;
            public double[] values;
            public double[] limits;
            public string[] formats;

            int index = 0;
            public logData(int n)
            {
                values = new double[n];
                limits = new double[n];
                formats = new string[n];
                addMethod = addEverything;
                Start();
            }

            public void Start() => index = 0;

            Action<double, double, string> addMethod;

            void addEverything(double value, double limit, string format)
            {
                if (oldValues is null)
                {
                    limits[index] = limit;
                    formats[index] = format;
                }
                values[index++] = value;
            }
            void justAddValue(double value, double limit, string format) => values[index++] = value;

            public void Add(double value, double limit, string format) =>
                addMethod(value, limit, format);

            void save()
            {
                oldValues = values;
                values = new double[oldValues.Length];
                addMethod = justAddValue;
            }

            public bool Changed()
            {
                if (oldValues == null) return true;
                for (index = 0; index < values.Length; ++index)
                    if (Math.Abs(oldValues[index] - values[index]) > limits[index])
                        break;
                return index < values.Length;
            }

            public string Report()
            {
                var sb = new StringBuilder($"{values[0].ToString(formats[0])}");
                for (int i = 1; i < values.Length; ++i)
                    sb.Append($"\t{values[i].ToString(formats[i])}");
                save();
                return sb.ToString();
            }
        }

        public double old_VS1Pressure;
        public string VM1rpt = "";
        protected virtual void logP_VM1Status() =>
            logPvmStatus(VM1PLog, VS1.Pressure, ref old_VS1Pressure, ref VM1rpt);

        public double old_VS2Pressure;
        public string VM2rpt = "";
        protected virtual void logP_VM2Status() =>
            logPvmStatus(VM2PLog, VS2.Pressure, ref old_VS2Pressure, ref VM2rpt);

        protected virtual void logPvmStatus(HacsLog log, VSPressure p, ref double pPrior, ref string rptPrior)
        {
            string rpt = $"{log.TimeStamp()}{p.Pressure:0.00e0}\t{p.p_IG.Value:0.00e0}\t{p.p_HP.Value:0.00e0}";
            if (VSPressure.SignificantChange(pPrior, p) || log.ElapsedMilliseconds > 60000)
            {
                pPrior = p;
                if (rptPrior != "") log.WriteLine(rptPrior);
                log.WriteLine(rpt);
                rptPrior = "";
            }
            else
            {
                rptPrior = rpt;    // most recent value observed but not recorded
            }
        }

        logData VTT1LogData = new logData(5);
        protected virtual void logVTT1Status() => logVTTStatus(VTT1Log, VTT1LogData, VTT1Chamber);

        logData VTT2LogData = new logData(5);
        protected virtual void logVTT2Status() => logVTTStatus(VTT2Log, VTT2LogData, VTT2Chamber);

        logData VTT3LogData = new logData(5);
        protected virtual void logVTT3Status() => logVTTStatus(VTT3Log, VTT3LogData, VTT3Chamber);


        protected virtual void logVTTStatus(HacsLog log, logData logData, Chamber ch)
        {
            //if (logData == null)
            //    logData = new logData(5);

            var cf = ch.VTColdfinger;
            logData.Start();
            logData.Add(ch.Pressure, 0.003, "0.000");
            logData.Add(cf.Temperature, 0.4, "0.0");
            logData.Add(cf.Coldfinger.Temperature, double.MaxValue, "0.0");
            logData.Add(cf.WireTempSensor.Temperature, double.MaxValue, "0.0");
            logData.Add(cf.TopTempSensor.Temperature, double.MaxValue, "0.0");

            if (log.ElapsedMilliseconds > 60000 || logData.Changed())
                log.Record(logData.Report());
        }

        logData KVLogData;
        protected virtual void logKVStatus()
        {
            if (KVLogData == null)
                KVLogData = new logData(4);

            KVLogData.Start();
            KVLogData.Add(KV.Pressure, double.MaxValue, "0.000");
            KVLogData.Add(KV.Temperature, double.MaxValue, "0.00");
            KVLogData.Add(ugCinKV, 0.3, "0.0");
            KVLogData.Add(ftc_KV.Temperature, double.MaxValue, "0.0");

            if (KVLog.ElapsedMilliseconds > 30000 || KVLogData.Changed())
                KVLog.Record(KVLogData.Report());
        }

        logData PLogData;
        protected virtual void logPressureStatus()
        {
            if (PLogData == null)
                PLogData = new logData(8);

            PLogData.Start();
            PLogData.Add(Ambient.Pressure, double.MaxValue, "0.00");
            PLogData.Add(VTT1.Pressure, 0.9, "0");
            PLogData.Add(VTT2.Pressure, double.MaxValue, "0.0000");
            PLogData.Add(VTT3.Pressure, double.MaxValue, "0.0000");
            PLogData.Add(VS1.pForeline, 0.1, "0.0000");
            PLogData.Add(VS2.pForeline, 0.1, "0.0000");
            PLogData.Add(VS1.Pressure, double.MaxValue, "0.0e0");
            PLogData.Add(VS2.Pressure, double.MaxValue, "0.0e0");

            if (PLog.ElapsedMilliseconds > 30000 || PLogData.Changed())
                PLog.Record(PLogData.Report());
        }

        logData TSLogData;
        protected virtual void logTemperatureStatus()
        {
            if (TSLogData == null)
                TSLogData = new logData(1);

            TSLogData.Start();
            //            TSLogData.Add(x.Temperature, 0.2, "0.0");

            if (TLog.ElapsedMilliseconds > 300000 || TSLogData.Changed())
                TLog.Record(TSLogData.Report());
        }

        logData HTLogData;
        protected virtual void logHTStatus()
        {
            if (HTLogData == null)
                HTLogData = new logData(3);

            HTLogData.Start();
            HTLogData.Add(h_L1.Temperature, 0.5, "0.0");
            HTLogData.Add(h_L2.Temperature, 0.5, "0.0");
            HTLogData.Add(h_L3.Temperature, 0.5, "0.0");

            if (HTLog.ElapsedMilliseconds > 300000 || HTLogData.Changed())
                HTLog.Record(HTLogData.Report());
        }

        logData PYLogData;
        protected virtual void logPyrometerStatus()
        {
            if (PYLogData == null)
                PYLogData = new logData(3);

            PYLogData.Start();
            PYLogData.Add(PYC.Temperature, 1, "0");
            PYLogData.Add(PY1.Temperature, 1, "0");
            PYLogData.Add(PY2.Temperature, 1, "0");

            if (PYLog.ElapsedMilliseconds > 300000 || PYLogData.Changed())
                PYLog.Record(PYLogData.Report());
        }



        logData AmbientLogData;
        protected virtual void logAmbientStatus()
        {
            if (AmbientLogData == null)
                AmbientLogData = new logData(4 + 3 * LnManifolds.Count);

            AmbientLogData.Start();
            AmbientLogData.Add(Ambient.Pressure, double.MaxValue, "0.00");
            AmbientLogData.Add(Ambient.Temperature, 0.04, "0.00");
            AmbientLogData.Add(Ambient.Temperature.RoC * 60, double.MaxValue, "0.00");  // degC per min
            AmbientLogData.Add(KV.Temperature, double.MaxValue, "0.00");
            // TODO Add ThermalController cold-junction temperatures?
            // TODO Add auxiliary device temperatures? (QB, etc)
            foreach (var x in LnManifolds.Values)
            {
                AmbientLogData.Add(x.OverflowSensor, double.MaxValue, "0.0");
                AmbientLogData.Add(x.LevelSensor, double.MaxValue, "0.0");
                AmbientLogData.Add(x.Liters, double.MaxValue, "0.0");
            }
            if (AmbientLog.ElapsedMilliseconds > 30000 || AmbientLogData.Changed())
                AmbientLog.Record(AmbientLogData.Report());
        }

        protected void logSystemStatus()
        {
            try
            {
                while (true)
                {
                    if (ShuttingDown) break;
                    if (systemLogSignal.WaitOne(500))
                    {
                        if (!Started) continue;
                        try { HacsLog.UpdateAll(); }
                        catch (Exception e) { Notice.Send(e.ToString()); }
                    }
                }
            }
            catch (Exception e) { Notice.Send(e.ToString()); }
        }

        #endregion Logging

        protected void UpdateTimerCallback(object state)
        {
            try
            {
                if (!ShuttingDown)
                    Update();
            }
            catch (Exception e) { Notice.Send(e.ToString()); }
        }

        public int msUpdateLoop = 0;
        public bool AllDaqsOk = false;
        protected void Update()
        {
            #region DAQs
            var daqsOk = true;
            foreach (IDaq daq in Daqs.Values)
            {
                if (!daq.IsUp)
                {
                    daqsOk = false;
                    if (!daq.IsStreaming)
                        EventLog.LogParsimoniously(daq.Name + " is not streaming");
                    else if (!daq.DataAcquired)
                        EventLog.LogParsimoniously(daq.Name + ": waiting for stream to start");
                    else
                    {
                        var error = daq.Error;
                        if (error != default)
                            EventLog.LogParsimoniously(error);
                        daq.ClearError();
                    }
                }
            }
            AllDaqsOk = daqsOk;
            #endregion DAQs

            #region Power failure watchdog
            if (Started && EnableWatchdogs)
                Power.Update();
            #endregion Power failure watchdog

            #region 100 ms
            //if (daqsOk && msUpdateLoop % 100 == 0)
            //{
            //}
            #endregion 100 ms

            #region 200 ms
            if (daqsOk && msUpdateLoop % 200 == 0)
            {
                systemLogSignal.Set();  // logSystemStatus();
            }
            #endregion 200 ms

            #region 500 ms
            if (msUpdateLoop % 500 == 0)
            {
                if (daqsOk && Started)
                {
                    if (EnableAutozero) ZeroPressureGauges();

                    #region manage InletPorts
                    InletPorts?.ForEach(ip => ip.Update());
                    #endregion manage InletPorts

                    //lowPrioritySignal.Set();
                }
                lowPrioritySignal.Set();
            }
            #endregion 500 ms

            #region 1 minute
            if (daqsOk && msUpdateLoop % 60000 == 0)
            {
                VLog.LogParsimoniously($"{Power.DC5V:0.000}");
            }
            #endregion 1 minute

            if (msUpdateLoop % 3600000 == 0) msUpdateLoop = 0;
            msUpdateLoop += milliseconds_UpdateLoop_interval;
        }

        #region device event handlers

        void OnMainsDown() =>
            Alert("System Warning", "Mains Power is down");

        void OnMainsRestored() =>
            Alert("System Message", $"Mains Power restored (down {Power.MainsDownTimer.ElapsedMilliseconds} ms)");

        void OnMainsFailed()
        {
            Alert("System Failure", "Mains Power Failure");
            Notice.Send("System Failure", "Mains Power Failure", Notice.Type.Tell);

            // TODO: Here, put the system in a safe state.
            //AbortRunningProcess();
            //VS1.Isolate();
            //VS1.IsolateManifold();
            //VS2.Isolate();
            //VS2.IsolateManifold();
        }

        void OnOverflowDetected() =>
            Alert("System Alert!", "LN Containment Failure");

        void OnSlowToFill() =>
            Alert("System Warning!", "LN Manifold is slow to fill!");

        #endregion device event handlers

        // i/o bound; handed off to avoid clogging main system control loop
        protected void lowPriorityActivities()
        {
            try
            {
                while (!ShuttingDown)
                {
                    if (lowPrioritySignal.WaitOne(500))
                        SaveSettings();
                }
            }
            catch (Exception e)
            { Notice.Send(e.ToString()); }
        }

        /// <summary>
        /// Event handler for KV temperature and pressure changes
        /// </summary>
        protected void updateSampleMeasurement()
        {
            ugCinKV.Update(ugC(KV));
        }

        // value > Km * sensitivity ==> meter needs zeroing
        protected void ZeroIfNeeded(DynamicQuantity q, double Kq)
        {
            if (Math.Abs(q) >= Kq * q.Sensitivity)
                q.ZeroNow();
        }

        protected virtual void ZeroPressureGauges()
        {
            if (VTT1.VacuumSystem.BaselineTimer.Elapsed.TotalSeconds >= 10 && VTT1.PathToVacuum.IsOpened())
                ZeroIfNeeded(VTT1.Pressure, 5);

            if (VTT2.VacuumSystem.BaselineTimer.Elapsed.TotalSeconds >= 10 && VTT2.PathToVacuum.IsOpened())
                ZeroIfNeeded(VTT2.Pressure, 5);

            if (VTT3.VacuumSystem.BaselineTimer.Elapsed.TotalSeconds >= 10 && VTT3.PathToVacuum.IsOpened())
                ZeroIfNeeded(VTT3.Pressure, 5);

            if (KV.VacuumSystem.BaselineTimer.Elapsed.TotalSeconds >= 10 && KV.PathToVacuum.IsOpened())
                ZeroIfNeeded(KV.Pressure, 5);
        }

        #endregion Periodic system activities & maintenance

        #region Alerts

        public void Alert(string subject, string message) => AlertManager.Alert(subject, message);

        #endregion Alerts

        #region Process Management

        #region Process Manager

        protected override void BuildProcessDictionary()
        {
            ProcessDictionary.Add("Run selected sample", runSelectedSample);
            ProcessDictionary.Add("Open and evacuate line", openLine);
            ProcessDictionary.Add("Open and evacuate front of line", openFrontOfLine);
            ProcessDictionary.Add("Open and evacuate back of line", openBackOfLine);
            ProcessDictionary.Add("Prepare line for sample loading", samplePreparation);
            ProcessDictionary.Add("Bakeout sample", bakeout);
            ProcessDictionary.Add("Combust sample", combust);
            ProcessDictionary.Add("Collect CO2 from sample", collection);
            ProcessDictionary.Add("Clean CO2 and extract to KV", cleanSample);
            //ProcessDictionary.Add("Extract CO2 to KV", extractAtKV);
            ProcessDictionary.Add("Measure extracted CO2 at KV", measure);

            ProcessDictionary.Add("Extract CO2 to ampoule", extractAtAmpoule);
            //            ProcessDictionary.Add("Transfer CO2 Spike to Known Volume", transferSpiketoKV);
            //            ProcessDictionary.Add("Transfer CO2 Spike to VTT1", spiketoVTT1);
            //            ProcessDictionary.Add("Final water removal from sample", finalWaterRemoval);

            ProcessDictionary.Add("Prepare new Pinch Ampoules_", prepareNewAmpoules);

            ProcessDictionary.Add("Freeze VTT1", freeze_VTT1);
            ProcessDictionary.Add("Freeze VTT2", freeze_VTT2);
            ProcessDictionary.Add("Freeze VTT3", freeze_VTT3);
            ProcessDictionary.Add("Extract, etc.", extract_etc);
            //            ProcessDictionary.Add("Extract", extract);
            ProcessDictionary.Add("Measure, etc.", measure_etc);
            ProcessDictionary.Add("Measure", measure);
            //            ProcessDictionary.Add("Discard excess CO2 by splits", split);
            ProcessDictionary.Add("Discard KV gases", discardKVGases);
            //            ProcessDictionary.Add("Divide sample into aliquots", divideAliquots);
            //            ProcessDictionary.Add("Clean CuAg", cleanCuAg);
            ProcessDictionary.Add("Clean Gas Line", cleanGasLine);
            ProcessDictionary.Add("clean_VTT1", clean_VTT1);
            ProcessDictionary.Add("clean_VTT2", clean_VTT2);
            ProcessDictionary.Add("clean_VTT3", clean_VTT3);
            ProcessDictionary.Add("Wait for Operator_", waitForOperator);

            ProcessDictionary.Add("Edit Process Sequences", editProcessSequences);
            ProcessDictionary.Add("Exercise all Opened valves", exerciseAllValves);
            ProcessDictionary.Add("Exercise all LN Manifold valves", exerciseLNValves);
            //			ProcessDictionary.Add("Measure CO2 extraction yield", measureCO2ExtractionYield);
            //            ProcessDictionary.Add("Transfer CO2 from last GR to MC", transferCO2FromGRToMC);
            ProcessDictionary.Add("Test", test);

            base.BuildProcessDictionary();
        }


        protected void waitForOperator()
        {
            Alert("Operator Needed", "Operator needed");
            Notice.Send("Operator needed",
                "Waiting for Operator.\r\n" +
                "Press Ok to continue");
        }

        protected void editProcessSequences()
        {
            ShowProcessSequenceEditor(this);
        }

        #endregion Process Manager


        #region Valve operation

        protected virtual void exerciseAllValves()
        {
            ProcessStep.Start("Exercise all opened valves");
            foreach (var v in CpwValves?.Values) if (v.IsOpened) v.Exercise();
            foreach (var v in PneumaticValves?.Values) if (v.IsOpened) v.Exercise();
            ProcessStep.End();
        }

        protected virtual void exerciseLNValves()
        {
            ProcessStep.Start("Exercise all LN Manifold valves");
            foreach (var ftc in FTColdfingers?.Values) ftc.LNValve.Exercise();
            ProcessStep.End();
        }

        protected virtual void closeLNValves()
        {
            foreach (var ftc in FTColdfingers?.Values) ftc.LNValve.Close();
        }

        #endregion Valve operation

        #region Support and general purpose functions

        protected void heatQuartz(bool openLine)
        {
            //ProcessStep.Start($"Heat quartz bed ({minutes_QB_Warmup}) minutes)");
            //Find<Chamber>("QB").Heater.TurnOn();
            //if (openLine) openFrontOfLine();
            //WaitRemaining(minutes_QB_Warmup);
            //ProcessStep.End();
        }

        protected void heatQuartzOpenLine()
        {
            heatQuartz(true);
        }

        protected void admit(GasSupply gasSupply, Port port, double pressure, bool closePortsFirst = true)
        {
            if (closePortsFirst) gasSupply.Destination.ClosePorts();
            gasSupply.Admit(pressure);

            if (gasSupply.Value < pressure)
            {
                var subject = "Process Alert!";
                var message = $"Couldn't admit {pressure} {gasSupply.Value.UnitSymbol} of {gasSupply.GasName} into {gasSupply.Destination.Name}";
                Alert(subject, message);    // notify remote operator
                Notice.Send(subject, message, Notice.Type.Warn);    // give local operator option to continue or abort process
            }

            if (port != null)
            {
                port.Open();
                Wait(2000);
                port.Close();
                Wait(5000);
            }
        }

        protected void admitS1O2(double pressure, bool closePortsFirst = true) =>
            admit(gs_O2_S1_VM1, null, pressure, closePortsFirst);

        protected void admitSpikeO2(double pressure) =>
            admit(gs_O2_Valco6, null, pressure);

        protected void admitS1Ar(double pressure) =>
            admit(gs_Ar_S1_VM1, null, pressure);


        protected void ArFlushST1()
        {
            gs_Ar_GSM_VM1.Flush(pressure_over_atm, 1e-3, 3, IP_ST1);
        }

        protected void discardS1Gases()
        {
            ProcessStep.Start($"Discard gases at ({S1?.Name})");
            S1.Evacuate(pressure_ok);   // allow for high pressure due to water
            ProcessStep.End();
        }

        protected void discardKVGases()
        {
            ProcessStep.Start("Discard sample from KV");
            KV.Evacuate();
            ProcessStep.End();
        }

        //protected void purgeS1()
        //{
        //    IP_S1.State = LinePort.States.InProcess;
        //    S1.Evacuate();
        //    HeFlushS1();

        //    // Residual He is undesirable only to the extent that it
        //    // displaces O2. An O2 concentration of 99.99% -- more than
        //    // adequate for perfect combustion -- equates to 0.01% He.
        //    // The admitted O2 pressure always exceeds 1000 Torr; 
        //    // 0.01% of 1000 is 0.1 Torr.
        //    waitForVSPressure(0.1);
        //    S1.Isolate();
        //}

        protected void freeze_VTT1() => freeze_VTT(VTT1);
        protected void freeze_VTT2() => freeze_VTT(VTT2);
        protected void freeze_VTT3() => freeze_VTT(VTT3);

        protected void freeze_VTT(Section vtt)
        {
            var ch = vtt.Chambers[0];
            var vtc = ch.VTColdfinger;

            ProcessStep.Start($"Freeze {vtt.Name}");

            vtc.Freeze();
            ProcessSubStep.Start($"Wait for {vtt.Name} to freeze");
            if (!WaitFor(() => vtc.Temperature <= vtc.TemperatureCold, 10*60000))
            {
                vtt.Isolate();
                vtc.Standby();
                Alert("System error", $"{vtc.Name} won't freeze and has been set to Standby.");
                Notice.Send("System error",
                     $"{vtc.Name} won't freeze and has been set to Standby.\r\n" +
                     $"{vtt.Name} has been isolated.\r\n" +
                    "Ok to continue?");
            }

            ProcessSubStep.End();

            ProcessStep.End();
        }

        protected void regulate_VTT(Section vtt, double temperature)
        {
            var ch = vtt.Chambers[0];
            var vtc = ch.VTColdfinger;

            vtt.Isolate();
            ProcessStep.Start($"Regulate {vtt.Name}");
            vtc.Regulate(temperature);

            ProcessSubStep.Start($"Wait for {vtt.Name} to reach {temperature:0} °C");
            while (vtt.Temperature < temperature - 2)
                Wait();
            ProcessSubStep.End();

            ProcessStep.End();
        }

        protected void wait_VTT(Section vtt, double pressure)
        {
            ProcessStep.Start($"Wait for {vtt.Name} pressure <= {pressure:0} Torr");
            while (vtt.Pressure > pressure)
                Wait();
            ProcessStep.End();
        }

        protected void clean_VTT1() => clean_VTT(VTT1);
        protected void clean_VTT2() => clean_VTT(VTT2);
        protected void clean_VTT3() => clean_VTT(VTT3);

        protected void clean_VTT(Section vtt)
        {
            var ch = vtt.Chambers[0];
            var vtc = ch.VTColdfinger;
            vtc.Regulate(vtc.TemperatureCleanup);
            vtt.Evacuate();
            while (vtt.Temperature < (vtc.TemperatureCleanup - 5) && vtt.VacuumSystem.Pressure > pressure_ok)
                Wait();
            ch.Dirty = false;
        }

        bool VTT_KVStable(Chamber vtt)
        {
            var kv = KV.Chambers[0];
            double delta = Math.Abs(vtt.Pressure - kv.Pressure);
            double div = Math.Max(Math.Min(vtt.Pressure, kv.Pressure), 0.060);
            double imbalance = delta / div;

            // Comment out this debugging/tweaking message for release
            //ProcessSubStep.CurrentStep.Description = 
            //  $"imb={imbalance:0.00} {vtt.Name}.RoC={vtt.Pressure.RoC.Value:0.000} ugCinKV.RoC={ugCinKV.RoC.Value:0.00}";

            return imbalance < 0.35 && vtt.Pressure.IsStable && ugCinKV.IsStable;
        }

        protected void wait_VTT_KV_stable(Chamber vtt)
        {
            ProcessSubStep.Start($"Wait for {vtt.Name}..KV pressure to stabilize");
            Stopwatch sw = new Stopwatch();
            while (sw.Elapsed.TotalSeconds < 15)
            {
                if (VTT_KVStable(vtt))
                {
                    if (!sw.IsRunning) sw.Restart();
                    Wait();
                }
                else
                {
                    sw.Reset();
                    while (!VTT_KVStable(vtt)) Wait();
                }
            }
            ProcessSubStep.End();
        }

        protected void zero_VTT_MC(Chamber vtt)
        {
            ProcessSubStep.Start("Wait for foreline pressure stability");
            while (KV.VacuumSystem.BaselineTimer.Elapsed.TotalSeconds < 10) Wait();
            ProcessSubStep.End();
            vtt.Pressure.ZeroNow();
            KV.Pressure.ZeroNow();
            while (vtt.Pressure.Zeroing || KV.Pressure.Zeroing) Wait();
        }

        protected void waitForKVStable() => waitForKVStable(5);

        protected void waitForKVStable(int seconds)
        {
            ProcessSubStep.Start($"Wait for μgC in KV to stabilize for {ToUnitsString(seconds, "second")}");
            ugCinKV.WaitForStable(seconds);
            ProcessSubStep.End();
        }

        protected void zero_KV()
        {
            waitForKVStable();
            ProcessSubStep.Start("Zero KV manometer");
            KV.Pressure.ZeroNow();
            while (KV.Pressure.Zeroing) Wait();
            ProcessSubStep.End();
        }


        #endregion Support and general purpose functions

        #region Clean Gas Section

        protected virtual void closeGasSupplies()
        {
            ProcessSubStep.Start("Close gas supplies");
            foreach (GasSupply g in GasSupplies.Values)
                g.ShutOff();

            // close gas flow valves after all shutoff valves are closed
            foreach (GasSupply g in GasSupplies.Values)
                g.v_flow?.CloseWait();

            ProcessSubStep.End();
        }

        protected virtual void admitAr()
        {
            Valco6_GSM.Isolate();
            //Flush gas section with Argon
            gs_Ar_Valco6_GSM.Admit();
            Wait(2000);
            gs_Ar_Valco6_GSM.ShutOff();
        }

        protected virtual void evacuateGasSection()
        {
            ProcessSubStep.Start("Evacuate gas section");
            closeGasSupplies();
            //Connect Valco section to GSM Chamber
            v_Valco6.Open(); //Opened = Flush Spike Volume

            // Continue or abort?
            if (Notice.Send(
                "Not implemented", 
                "evacuateGasSection() is not implemented. Ok to continue? Cancel to abort process.", 
                Notice.Type.Warn).Text != "Ok")
            {
                AbortRunningProcess();
            }

            //Evacuate gas section
            //valco6_gsm.isolate();
            //valco6_gsm.open();
            //vs1.isolate();
            //vs1.standby();
            //vs1.v_backing.closewait();
            //var v_gsm_fl1 = find<pneumaticvalve>("v_gsm_fl1");
            //v_gsm_fl1.openwait();
            //while (vs1.pforeline > pressure_gas_clean)
            //    wait();
            //v_gsm_fl1.closewait();
            //vs1.isolate();

            ProcessSubStep.End();
        }


        protected virtual void cleanGasLine()
        {
            evacuateGasSection();

            ProcessSubStep.Start("Admit Argon into gas section");
            admitAr();

            evacuateGasSection();

            //Valco6.Close();       // should v_CO2_GSM be open so Valco6 valve is filled with Ar?
            v_Valco6.Close();

            ProcessSubStep.Start("Isolate gas section with Argon");
            admitAr();
            ProcessSubStep.End();

            GSMChamber.Dirty = false;
            
            ProcessStep.End();
        }
        #endregion Clean Gas Section

        #region Open Line
        protected virtual void openLine()
        {
            openFrontOfLine();
            openBackOfLine();
        }

        /// <summary>
        /// Restore front of line (S3 to CuAg) from any state to standard idle condition
        /// </summary>
        protected virtual void openFrontOfLine()
        {
            ProcessStep.Start("Open front of line");

            closeGasSupplies();
            foreach (var c in GSM_FoL.Chambers)
                if (c.Dirty) c.Clean?.Invoke();

            GSM_FoL.Isolate();
            if (Notice.Send(
                    "System Alert!",
                    $"Also evacuate sapphire tube?" +
                        "Press OK for yes, or Cancel for no.",
                    Notice.Type.Warn).Text == "Ok")
                IP_ST1.Open();

            GSM_FoL.Open();
            GSM_FoL.Evacuate(pressure_ok);

            ProcessStep.End();
        }

        /// <summary>
        /// Restore back of line (VTT3 to KV) from any state to standard idle condition
        /// </summary>
        protected virtual void openBackOfLine()
        {
            ProcessStep.Start("Open back of line");

            closeGasSupplies();
            foreach (var c in BoL.Chambers)
                if (c.Dirty) c.Clean?.Invoke();

            var VTT3_NE_Opened = VTT3_NE.IsOpened && VS2.State == VacuumSystem.States.HighVacuum;
            var KV_KVE_Opened = KV_KVE.IsOpened && VS2.State == VacuumSystem.States.HighVacuum;

            if (!VTT3_NE_Opened)
            {
                VTT3_NE.Isolate();
                VTT3_NE.Open();
                VTT3_NE.Evacuate(pressure_ok);
            }

            if (!KV_KVE_Opened)
            {
                KV_KVE.Isolate();

                Notice.Send("Make sure the Pinch Ampoule valves are closed.\r\nPress Ok to Continue.");

                KV_KVE.Open();
                KV_KVE.Evacuate(pressure_ok);
            }

            VTT3_NE.JoinToVacuum();
            KV_KVE.JoinToVacuum();
            BoL.Open();

            ProcessStep.End();
        }


        #endregion Open Line

        #region Running samples

        public override void RunProcess(string processToRun)
        {
            ensureProcessStartConditions();
            if (processToRun == "Run selected sample")
                runSelectedSample();
            else if (processToRun == "Run all samples")
                runAllSamples();
            else
                base.RunProcess(processToRun);
        }

        /// <summary>
        /// These conditions are assumed at the start of a process. 
        /// Sometimes they are changed during a process, which should always
        /// restore them to the "normal" state before or on completion. However,
        /// if the process is abnormally interrupted (e.g. aborted) they can 
        /// be left in the incorrect state.
        /// </summary>
        protected void ensureProcessStartConditions()
        {
            foreach (var vs in VacuumSystems.Values)
                vs.IonGaugeAuto = true;
            //? GasSupplies.ForEach(gs => gs.ShutOff());
        }

        protected void runSample()
        {
            if (Sample == null)
            {
                if (InletPort != null)
                    Notice.Send("Error!",
                        $"{InletPort.Name} does not contain a sample.",
                        Notice.Type.Tell);
                else
                    Notice.Send("Error!",
                        $"No sample to run.",
                        Notice.Type.Tell);
                return;
            }

            if (InletPort != null && InletPort.State > LinePort.States.Prepared)
            {
                Notice.Send("Error!",
                    $"{InletPort.Name} is not ready to run.",
                    Notice.Type.Tell);
                return;
            }


            // This will do nothing unless there is an LN scale to track the amount of LN available.
            if (LnManifolds.Values.All(x => x.SupplyEmpty))
            {
                double liters = LnManifolds.Values.Sum(x => x.Liters);
                if (Notice.Send(
                        "System Alert!",
                        $"There might not be enough LN! ({liters:0.0} L)\r\n" +
                            "Press OK to proceed anyway, or Cancel to abort.",
                        Notice.Type.Warn).Text != "Ok")
                    return;
            }

            if (!(ProcessSequences[Sample.Process] is ProcessSequence ps))
            {
                Notice.Send("Error!",
                    $"No such Process Sequence: '{Sample.Process}'",
                    Notice.Type.Tell);
                return;
            }

            SampleLog.WriteLine("");
            SampleLog.Record(
                $"Start Process:\t{Sample.Process}\r\n" +
                $"\t{Sample.ID}\t{Sample.milligrams:0.0000}\tmg\r\n");

            base.RunProcess(Sample.Process);
        }

        protected void runSelectedSample() =>
            runSamples(new List<InletPort>() { SelectedInletPort });

        protected void runAllSamples() =>
            runSamples(InletPorts.FindAll(ip => ip.State < LinePort.States.InProcess));

        protected void runSamples(List<InletPort> ips)
        {
            if (ips.Count < 1)
            {
                Notice.Send("Error!",
                    "No InletPorts contain samples ready to run!",
                    Notice.Type.Tell);
                return;
            }

            var sampleStrings = new List<string>();
            var processes = new List<ProcessSequence>();
            ips.ForEach(ip =>
            {
                var process = ip.SampleInfo.Process;
                sampleStrings.Add($"{ip.Name}: {ip.SampleInfo.ID} ({process})");
                processes.Add(ProcessSequences[process]);
            });

            var checklist = new List<string>();
            processes.ForEach(p => checklist = checklist.Union(p.CheckList).ToList());

            if (checklist.Count > 0 && !VerifyRunSampleCheckList(sampleStrings, checklist))
                return;

            ips.ForEach(ip =>
            {
                InletPort = ip;
                if (ip.SampleInfo.Name is string name)
                    Sample = Samples[name];
                else
                {
                    Sample = new Sample(InletPort.SampleInfo);
                    Samples[Sample.Name] = Sample;
                }
                runSample();
            });
        }

        protected override void ProcessEnded()
        {
            string msg = (ProcessType == ProcessTypes.Sequence ? Sample.Process : ProcessToRun) +
                $" process {(RunCompleted ? "complete" : "aborted")}";

            if (ProcessType == ProcessTypes.Sequence)
                SampleLog.Record(msg + "\r\n\t" + Sample.ID);

            Alert("System Status", msg);
            base.ProcessEnded();
        }

        #endregion Running samples

        #region Sample loading and preparation
        /// <summary>
        /// Exits method with Sample being evacuated from V1
        /// </summary>
        protected virtual void samplePreparation()
        {
            ProcessStep.Start("Prepare to Open");

            //Check 
            if (GSMChamber.Dirty) cleanGasLine();
            S1_VTT1.OpenAndEvacuate(pressure_clean);

            //Isolate VTT1 from S1
            VTT1.Isolate();

            IP_ST1.Close();

            //Empty Gas Line and fill to S1 with Argon
            // admitS1Ar(pressure_over_atm); //NEED TO COMMENT OUT TO RUN IF NOT CONNECTED TO GAS
            //gs_Ar_S1_VM1.Admit(); //keeps the gas flowing NEED TO COMMENT OUT TO RUN IF NOT CONNECTED 

            //Alert operator they can open and insert the sample
            Alert("Operator Needed", "Sample loading port.");
            Notice.Send("Operator needed",
                "Insert sample now and seal sapphire tube.\r\n" +
                "Press Ok to continue");

            Notice.Send("Are you sure?",
                 "Is it ok to evacuate the sapphire tube now?\r\n" +
                "Press Ok to continue");

            //gs_Ar_S1_VM1.ShutOff(); //turn off Argon gas supply NEED TO COMMENT OUT TO RUN IF NOT CONNECTED 

            //Evacuate section
            S1.Isolate();
            IP_ST1.Open();
            S1.OpenAndEvacuate(pressure_ok);
            h_CuAg.Manual(3); //turns CuAg on to 3% power manually

            ProcessStep.End();
        }
        #endregion Sample loading and preparation

        #region Sample heating

        /// <summary>
        /// Exits method with Sample at pressure_ok and IF1 at temperature_bakeout
        /// </summary>
        protected virtual void bakeout()
        {
            ProcessStep.Start("Bakeout sample");

            ProcessSubStep.Start("Prepare for bakeout");
            Notice.Send("Operator needed",
                 $"Turn the chiller on and start the {IF1.Name} power supply.\r\n" +
                "Ok to continue");

            S1Fan1.TurnOn();
            S1Fan2.TurnOn();

            S1.Isolate();
            IP_ST1.Open();
            S1.Evacuate(pressure_clean);

            //ArFlushST1(); //ADD BACK IN WHEN ARGON IS CONNECTED
            // remove this section after the line above is re-instated
            {
                IP_ST1.Open();
                GSM_S1.Evacuate();
                GSM_S1.Close();         // remove after we get good pressure @ GSM
            }
            VS1.WaitForPressure(pressure_clean);
            IP_ST1.Close();
            //Empty gas line and fill S1 with O2
            Valco6_GSM.OpenAndEvacuate(1e-3 /* TODO: change to pressure_clean */);
            GSM.Isolate();
            S1.Isolate();
            IP_ST1.Open();
            admitS1O2(pressure_combust, false);
            IP_ST1.Close();
            Valco6_GSM.OpenAndEvacuate(1e-3 /* TODO: change to pressure_clean */);
            S1_VTT1.OpenAndEvacuate();
            ProcessSubStep.End();

            ProcessSubStep.Start("Heat induction furnace - bakeout");
            //Begin bakeout - 60 minutes at temperature_bakeout
            IF1.ResetControlMode();
            IF1.TurnOn(setpoint_bakeout);

            if (!WaitFor(() => IF1.Temperature >= temperature_bakeout, 2*60000 ))
            {
                IF1.TurnOff();
                Notice.Send("System error",
                     "Bakeout temperature not reached\r\n" +
                     $"{IF1.Name} has been turned off.\r\n" +
                    "Ok to continue?");
            }

            if (WaitFor(() => IF1.Temperature > temperature_bakeout + 100, minutes_bakeout * 60000, 1000))
            {
                IF1.TurnOff();
                Notice.Send("System error",
                     $"{IF1.Name}: Bakeout temperature exceeded (reached {IF1.Temperature} °C).\r\n" +
                     $"{IF1.Name} has been turned off.\r\n" +
                    "Ok to continue?");
            }

            IF1.TurnOff();

            ProcessSubStep.End();

            ProcessSubStep.Start($"Evacuate {IP_ST1.Name}");
            S1.Isolate();
            IP_ST1.Open();
            S1.Evacuate(pressure_clean);
            IP_ST1.Close();
            ProcessSubStep.End();

            ProcessStep.End();
        }


        protected virtual void combust()
        {
            ProcessStep.Start("Combust sample");

            ProcessSubStep.Start("Prepare for combustion");

            // Chiller could still be on from prior step
            Notice.Send("Operator needed",
                 $"Ready to begin combustion. Make sure chiller and furnace are on.\r\n" +
                "Ok to continue?");

            Alert("Process status update", $"Beginning sample combustion.");

            S1Fan1.TurnOn();
            S1Fan2.TurnOn();

            S1.Isolate();
            IP_ST1.Open();
            S1.Evacuate(pressure_clean);

            //ArFlushST1(); //ADD BACK IN WHEN ARGON IS CONNECTED
            // remove this section after the line above is re-instated
            {
                IP_ST1.Open();
                GSM_S1.Evacuate();
                GSM_S1.Close();         // remove after we get good pressure @ GSM
            }
            VS1.WaitForPressure(pressure_clean);
            IP_ST1.Close();
            //Empty gas line and fill S1 with O2
            Valco6_GSM.OpenAndEvacuate(1e-3 /* TODO: change to pressure_clean */);
            GSM.Isolate();
            S1.Isolate();
            IP_ST1.Open();
            admitS1O2(pressure_combust, false);
            IP_ST1.Close();
            Valco6_GSM.OpenAndEvacuate(1e-3 /* TODO: change to pressure_clean */);
            S1_VTT1.OpenAndEvacuate();
            ProcessSubStep.End();

            ProcessSubStep.Start("Heat induction furnace - combust");
            //Ramp up to setpoint_combust
            IF1.ResetControlMode();
            double spStep = ramprate_combust;
            double sp = 0.0;
            while (sp < setpoint_combust)
            {
                sp = Math.Min(sp + spStep, setpoint_combust);
                ProcessSubStep.Start($"Set furnace power to {sp}%");
                IF1.TurnOn(sp);
                Wait(seconds_combust_Warmup * 1000);
                ProcessSubStep.End();
            }

            if (!WaitFor(() => IF1.Temperature >= temperature_combust, 5 * 60000))
            {
                IF1.TurnOff();
                Notice.Send("System error",
                     "Combustion temperature not reached\r\n" +
                     $"{IF1.Name} has been turned off.\r\n" +
                    "Ok to continue?");
            }

            if (WaitFor(() => IF1.Temperature > 1500, minutes_combust * 60000, 1000))
            {
                IF1.TurnOff();
                Notice.Send("System error",
                     $"{IF1.Name}: Combustion temperature exceeded (reached {IF1.Temperature} °C).\r\n" +
                     $"{IF1.Name} has been turned off.\r\n" +
                    "Ok to continue?");
            }

            while (sp > setpoint_bakeout)
            {
                sp = Math.Max(sp - spStep, 1);
                ProcessSubStep.Start($"Set furnace power to {sp}%");
                IF1.TurnOn(sp);
                Wait(seconds_combust_Warmup * 1000);
                ProcessSubStep.End();
            }

            IF1.TurnOff();

            Alert("Operator needed", "Turn off chiller and induction furnace.");
            Notice.Send("Operator needed", "Turn off chiller and induction furnace.", Notice.Type.Tell);

            ProcessSubStep.End();

            ProcessStep.End();
        }



        #endregion Sample heating

        #region Collection

        protected virtual void ZeroManometer(Section section)
        {
            if (section?.Pressure != null)
            {
                section.Pressure.ZeroNow();
                WaitFor(() => !section.Pressure.Zeroing);
            }
        }

        /// <summary>
        /// Collects CO2 from sample into VTT1.  Exits method with IF1 off and VTT1 frozen.
        /// </summary>
        protected virtual void collection()
        {
            ProcessStep.Start($"Collect in {VTT1.Name} at {VTC1.Coldfinger.FrozenTemperature:0} °C");
            IP_ST1.Close();

            VTT2.OpenAndEvacuate();
            S1_VTT1.OpenAndEvacuate(pressure_clean);
            ZeroManometer(VTT1);
            S1_VTT1.Isolate();


            //Connect S1 to VTT1
            ProcessSubStep.Start($"Trapping CO2 in VTT1");
            freeze_VTT1();
            S1_VTT1.Open();
            IP_ST1.Open();
            WaitMinutes(minutes_collect);
            ProcessSubStep.End();


            // VTT2 pressure
            ProcessSubStep.Start($"Evacuate VTT2");
            VS2.WaitForPressure(pressure_clean);
            ZeroManometer(VTT2);
            ProcessSubStep.End();

            ProcessSubStep.Start($"Trapping excess CO2 in VTT2");
            VTT1_VTT2.Isolate();
            VTT1_VTT2.Open();
            freeze_VTT2();
            WaitMinutes(minutes_collect);
            ProcessSubStep.End();

            ProcessSubStep.Start("Evacuate incondensable gases");
            VTT2.Evacuate(pressure_clean);
            VTT1_VTT2.Isolate();
            VTT1_VTT2.Open();
            VTT1_VTT2.OpenAndEvacuate(pressure_clean);
            ProcessSubStep.End();


            ProcessSubStep.Start("Transfer CO2 to VTT2");
            VTT1_VTT2.Isolate();
            VTT1_VTT2.Open();
            VTC1.Regulate(targetTemp_evolve1);
            if(!WaitFor(() => VTC1.Temperature >= targetTemp_evolve1 - 2, 10 * 60000))
            {
                VTT1.Isolate();
                VTC1.Standby();
                Notice.Send("System error",
                     $"{VTC1.Name} can't reach {targetTemp_evolve1} °C\r\n" +
                     $"{VTT1.Name} has been isolated and {VTC1.Name} set to standby.\r\n" +
                    "Ok to continue?");
            }
            WaitMinutes(minutes_collect);
            VTT2.Isolate();
            ProcessSubStep.End();

            ProcessSubStep.Start("Cleanup S1..VTT1");
            VTC1.Thaw();
            S1_VTT1.OpenAndEvacuate(pressure_clean);
            ProcessSubStep.End();

            S1Fan1.TurnOff();
            S1Fan2.TurnOff();

            ProcessStep.End();

        }

        #endregion Collection

        #region Sample Cleaning
        /// <summary>
        /// Transfer CO2 from VTT1 to VTT3 via CuAg removing contaminents
        /// </summary>
        protected virtual void cleanSample()
        {
            ProcessSubStep.Start($"Extract CO2 from {VTT2.Name} into {VTT3.Name}");
            VTT3.Evacuate(pressure_clean);
            ZeroManometer(VTT3);
            VTT2_VTT3.Evacuate(pressure_clean);
            VTT2_VTT3.Isolate();
            freeze_VTT3();
            VTC2.Regulate(targetTemp_evolve2);

            if (!WaitFor(() => VTC2.Temperature >= targetTemp_evolve2 - 2, 10 * 60000))
            {
                VTT2.Isolate();
                VTC2.Standby();
                VTT3.Isolate();
                VTC3.Standby();
                Notice.Send("System error",
                     $"{VTC2.Name} can't reach {targetTemp_evolve2} °C\r\n" +
                     $"{VTT2.Name} and {VTT3.Name} have been isolated and their VTCs set to standby.\r\n" +
                    "Ok to continue?");
            }
            WaitMinutes(minutes_collect);
            VTT3.Isolate();
            VTC2.Thaw();
            ProcessSubStep.End();

            ProcessSubStep.Start($"Extract CO2 from {VTT3.Name} into {KV.Name}");
            KV.Evacuate(pressure_clean);
            ZeroManometer(KV);
            VTT3_KV.Evacuate(pressure_clean);
            VTT3_KV.Isolate();
            freeze_VTT3();
            VTC3.Regulate(targetTemp_evolve3);

            if (!WaitFor(() => VTC3.Temperature >= targetTemp_evolve3 - 2, 10 * 60000))
            {
                VTT3.Isolate();
                VTC3.Standby();
                KV.Isolate();
                ftc_KV.Standby();
                Notice.Send("System error",
                     $"{VTC3.Name} can't reach {targetTemp_evolve3} °C\r\n" +
                     $"{VTT3.Name} and {KV.Name} have been isolated and their FTCs set to standby.\r\n" +
                    "Ok to continue?");
            }
            WaitMinutes(minutes_collect);
            KV.Isolate();
            ProcessSubStep.End();
        }
        #endregion Sample Cleaning

        #region Sample extraction and measurement

         // need one for each VTT, and extract(from, to) is desirable
        protected void extractAtAmpoule()
        {
            KV.Isolate();
            KVE.Isolate();

            //Alert operator they can conduct sample extraction at pinch ampoule
            Alert("Operator Needed", "Prepare pinch ampoule.");
            Notice.Send("Operator needed",
                "Place LN on selected ampoule and open manual valve.\r\n" +
                "Press Ok to continue");

            KV_KVE.Open();
            waitForKVStable();

            //Alert operator they can conduct sample extraction at pinch ampoule
            Alert("Operator Needed", "Pinch ampoule.");
            Notice.Send("Operator needed",
                "Seal pinch ampoule and close manual valve when complete.\r\n" +
                "Press Ok to continue");

            if (KV.Pressure > pressure_collect)
            {
                //Alert operator they can conduct sample extraction at pinch ampoule
                Alert("Warning", "Ampoule Breach.");
                Notice.Send("Warning",
                    "Pressure in KV detected - ampoule breached.\r\n" +
                    "Press Ok to continue");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="first">Set to true if this is the first measurement of the sample, before any splits are discarded</param>
        protected void takeMeasurement(bool first)
        {
            ProcessStep.Start("Take measurement");
            waitForKVStable();

            // this is the measurement
            ProcessSubStep.Start("Averaging sample measurement over 30 seconds.");
            double ugC = ugCinKV.WaitForAverage(30);
            ProcessSubStep.End();

            Sample.ugC = ugC - Sample.ugDC;

            var yield = 100 * Sample.ugC / Sample.micrograms;

            string yieldString = 
                $"\tYield:\t{yield:0.00}%";

            SampleLog.Record(
                "Sample measurement:\r\n" +
                $"\t{Sample.ID}\t{Sample.milligrams:0.0000}\tmg\r\n" +
                $"\tCarbon:\t{Sample.ugC:0.0}\tugC{yieldString}"
                );

            ProcessStep.End();
        }

        protected void measure()
        {
            ProcessStep.Start("Prepare to measure KV contents");
            KV.Isolate();

            if (ftc_KV.IsActivelyCooling)
            {
                ProcessStep.Start("Release incondensables");
                ftc_KV.RaiseLN(ProcessSubStep);
                ftc_KV.WaitForLNpeak(ProcessSubStep);
                KV.JoinToVacuum();
                KV.OpenAndEvacuate(pressure_clean);
                zero_KV();
                ProcessStep.End();

                KV.IsolateFromVacuum();
            }

            if (!ftc_KV.Thawed)
            {
                ProcessSubStep.Start("Thaw the KV coldfinger");
                ftc_KV.Thaw();
                while (!ftc_KV.Thawed) Wait();

                ProcessSubStep.End();
            }

            ProcessStep.End();

            ProcessStep.Start("Measure Sample");
            takeMeasurement(true);
            ProcessStep.End();

            Alert("Operator needed", "Sample measurement complete");
        }

        protected void prepareNewAmpoules()
        {
            KVE.Isolate();
            //Alert operator they can replace pinch ampoule
            Alert("Operator Needed", "Pinch ampoule replacement.");
            Notice.Send("Operator needed",
                "Replace pinch ampoule now.\r\n" +
                "Press Ok to continue");

            KVE.OpenAndEvacuate(pressure_clean);
            openFrontOfLine();
        }

        protected void split()
        {
            //ProcessStep.Start("Discard Excess sample");
            //while (Sample.Aliquots[0].ugC > ugC_sample_max)
            //{
            //    ProcessSubStep.Start("Evacuate Split");
            //    Split.Evacuate(0);
            //    ProcessSubStep.End();

            //    ProcessSubStep.Start("Split sample");
            //    Split.IsolateFromVacuum();
            //    MC_Split.Open();
            //    Wait(5000);
            //    MC_Split.Close();
            //    ProcessSubStep.End();

            //    ProcessSubStep.Start("Discard split");
            //    Split.Evacuate(0);
            //    ProcessSubStep.End();

            //    takeMeasurement(false);
            //}
            //GM.JoinToVacuum();
            //ProcessStep.End();
        }

        protected void dilute()
        {
            //if (Sample.ugC > mass_small_sample) return;

            //double ugCdg_needed = (double)mass_diluted_sample - Sample.ugC;

            //ProcessStep.Start("Dilute sample");

            //Alert("Sample Alert!", $"Small sample! ({Sample.ugC:0.0} ugC) Diluting...");

            //// Should we pre-evacuate the CuAg via VTT? The release of incondensables 
            //// later should remove any residuals now present in CuAg. And the only trash
            //// in the CuAg would have come from the sample anyway, and should not contain 
            //// condensables. It's probably better to avoid possible water from the VTT, 
            //// although that could be prevented also by re-freezing it, or keeping it frozen
            //// longer, at the expense of some time, in either case. 
            //// We could clean the VTT as soon as the sample has been extracted into the MC;
            //// then that PathToVacuum would be available, although the VTT might still have an 
            //// elevated pressure at this point.
            //// If the VTT were clean at this point, we could hold the sample there, and also
            //// transfer the dilution gas there, and extract the mixture for a cleaner sample.

            //VTT_CuAg.Close();
            //ftc_CuAg.Freeze();

            //ftc_MC.Thaw();
            //CuAg_MC.Open();

            //ProcessSubStep.Start("Wait for MC coldfinger to thaw.");
            //while (ftc_MC.Temperature < MC.Temperature - 5) Wait();
            //ProcessSubStep.End();

            //ProcessSubStep.Start("Wait for sample to freeze in the CuAg coldfinger.");
            //while (ProcessSubStep.Elapsed.TotalMinutes < 1 ||
            //        (ugCinKV > 0.5 || ugCinKV.RoC < 0) &&
            //        ProcessSubStep.Elapsed.TotalMinutes < 4)
            //    Wait();
            //Wait(30000);
            //ProcessSubStep.End();

            //ftc_CuAg.Raise();

            //ProcessSubStep.Start("Wait 15 seconds with LN raised.");
            //Wait(15000);
            //CuAg_MC.Close();
            //ProcessSubStep.End();

            //// get the dilution gas into the MC
            //admitDeadCO2(ugCdg_needed);

            //// At this point, it would be useful to pass the dilution gas
            //// through the VTT. But how to make that possible?

            //// discard unused dilution gas, if necessary
            //gs_CO2_MC?.Path?.JoinToVacuum();
            //evacuate();

            //ProcessSubStep.Start("Take measurement");
            //waitForMCStable();
            //Sample.ugDC = ugCinKV;
            //SampleLog.Record($"Dilution gas measurement:\t{Sample.ugDC:0.0}\tugC");
            //ProcessSubStep.End();

            //ProcessSubStep.Start("Freeze dilution gas");
            //ftc_MC.FreezeWait(ProcessSubStep);

            //while (ProcessSubStep.Elapsed.TotalSeconds < 5 ||
            //    (ugCinKV > 0.5 || ugCinKV.RoC < 0) &&
            //        ProcessSubStep.Elapsed.TotalMinutes < 1)
            //    Wait();
            //ProcessSubStep.End();

            //ProcessSubStep.Start("Combine sample and dilution gas");
            //ftc_CuAg.Thaw();
            //CuAg_MC.Open();

            //while (ProcessSubStep.Elapsed.TotalSeconds < 30 ||
            //        (ftc_CuAg.Temperature < 0 || ugCinKV > 0.5 || ugCinKV.RoC < 0) &&
            //        ProcessSubStep.Elapsed.TotalMinutes < 2)
            //    Wait();

            //ftc_MC.RaiseLN(ProcessSubStep);

            //CuAg_MC.Close();
            //ProcessSubStep.End();

            //ftc_CuAg.Standby();
            //ProcessSubStep.End();

            //ProcessStep.End();

            //// measure diluted sample
            //measure();
        }


        /// <summary>
        ///  exits with MC..GM joined and evacuating via Split-VM
        /// </summary>
        protected void cleanCuAg()
        {
            //if (Find<Chamber>("CuAg") is Chamber c && (c.Heater?.IsOn ?? false))
            //{
            //    ProcessStep.Start("Start cleaning CuAg");
            //    if (GM.Pressure > 50)                   // if there is pressure, assume it is H2
            //        gs_H2_GM.IsolateDestination();
            //    else
            //        gs_H2_GM.Pressurize(100);       // just enough to clean the CuAg

            //    CuAg_MC.Isolate();
            //    CuAg_MC.Open();
            //    MC_GM.Open();
            //    Wait(1000);
            //    CuAg.Isolate();
            //    MC_GM.OpenAndEvacuate(pressure_ok);
            //    ProcessStep.End();
            //    c.Dirty = false;
            //}
            //else
            //{
            //    MC_GM.OpenAndEvacuate(pressure_ok);
            //    CuAg_MC?.InternalValves?.Close();
            //    return;
            //}
        }

        public void extract_etc()
        {
            //extract();
            //measure_etc();
        }

        protected void measure_etc()
        {
            measure();
            ///???
        }

        #endregion Sample extraction and measurement

        #region Transfer CO2 spike to KV

        //protected void transferSpiketoKV()
        //{
        //    ProcessStep.Start("Transfer CO2 Spike to KV");
        //    KV.Isolate();
        //    KV.Evacuate(pressure_clean);

        //    //Clean gas section and fill the CO2 spike volume
        //    cleanGasLine();
        //    Valco6_GSM.Isolate();
        //    Valco6_GSM.Evacuate();

        //    //Prepare the KV
        //    KV.Isolate();
        //    KV.Evacuate();
        //    ftc_KV.Freeze();

        //    //Connect gas section to KV
        //    //NEED TO CREATE SECTION FROM GSM TO KV
        //    //GSM_KV.Isolate();
        //    //GSM_KV.Open();

        //    //Push Spike to KV and measure CO2
        //    Valco6.Isolate();
        //    admitSpikeO2();
        //    //NEED TO CREATE SECTION FROM Valco6 to KV 
        //    //Valco6_KV.Open();
        //    v_Valco6.Open();

        //    //Collect Spike in KV and measure
        //    measure();

        //    ProcessStep.End();

        //}

        #endregion Transfer CO2 spike to KV

        #region Transfer Spike to VTT1

        //protected void spiketoVTT1l()
        //{
        //    ProcessStep.Start("Transfer Spike from KV to VTT1");
        //    //Prepare VTT1
        //    VTT1_NE.Isolate();
        //    VTT1_NE.Evacuate();

        //    //Transfer Spike to VTT3
        //    VTT3.Isolate();
        //    freeze_VTT3();
        //    VTT3_KV.Isolate();
        //    VTT3_KV.Open();

        //    wait_VTT(VTT3, pressure_collect);

        //    VTT3.Isolate();

        //    //Transfer Spike to VTT2
        //    freeze_VTT2();
        //    VTT2_VTT3.Isolate();
        //    VTT2_VTT3.Open();

        //    wait_VTT(VTT2, pressure_collect);

        //    VTT2.Isolate();

        //    //Transfer Sample to VTT1
        //    freeze_VTT1();
        //    VTT1_VTT2.Isolate();
        //    VTT1_VTT2.Open();

        //    wait_VTT(VTT1, pressure_collect);

        //    VTT1.Isolate();

        //    ProcessStep.End();

        //}

        #endregion Transfer Spike to VTT1

        #region Final water removal from sample

        //protected void finalWaterRemoval()
        //{
        //    ProcessStep.Start("Transfer Sample to VTT3");
        //    //Clean out VTT3 and NE
        //    VTT3_NE.Isolate();
        //    VTT3_NE.Evacuate();

        //    //Transfer Sample to VTT3
        //    freeze_VTT3();
        //    VTT3_KV.Isolate();
        //    VTT3_KV.Open();

        //    wait_VTT(VTT3, pressure_collect);

        //    VTT3.Isolate();

        //    ProcessStep.Start($"Extract at {targetTemp_evolve3:0} °C");
        //    SampleLog.Record($"\tKV Extraction target temperature:\t{targetTemp_evolve3:0}\t°C");

        //    ProcessSubStep.Start($"Transfer CO2 to KV from VTT3 at {targetTemp_evolve3:0} °C");
        //    regulate_VTT(VTT3, targetTemp_evolve3);
        //    ftc_KV.FreezeWait();

        //    VTT3_KV.Isolate();
        //    VTT3_KV.Open();

        //    ProcessSubStep.Start($"Wait for KV pressure <= {pressure_collect:0} Torr");
        //    while (KV.Pressure > pressure_collect)
        //        Wait();
        //    ProcessSubStep.End();

        //    KV.Isolate();
        //    VTC3.Standby();

        //    ProcessStep.End();

        //    }

        #endregion Final water removal from sample

        #endregion Process Management

        #region Calibration and Test

        ///// <summary>
        ///// Transfers CO2 from MC to IP, adds some carrier gas, then performs
        ///// bleed(), extract() and measure()
        ///// </summary>
        //protected void CO2_MC_IP_MC_loop()
        //{
        //    freeze_VTT();
        //    transferCO2FromMCToIP();
        //    admitCarrier();

        //    Alert("Operator Needed", "Thaw inlet port.");
        //    Notice.Send("Operator needed",
        //        "Remove LN from inlet port and thaw the coldfinger.\r\n" +
        //        "Press Ok to continue");

        //    VacuumSystem.Evacuate();
        //    SampleLog.Record($"IM pressureBleed target: {pressure_VTT_bleed_sample} Torr");
        //    bleed();
        //    extract();
        //    measure();
        //    closeAllGRs();              // ? is this needed still ?
        //}


        ///// <summary>
        ///// Transfers CO2 from MC to VTT, then performs extract() and measure()
        ///// </summary>
        //protected virtual void cleanupCO2inMC()
        //{
        //    transferCO2FromMCToVTT();
        //    extract();
        //    measure();
        //}

        //protected virtual void admitIPO2EvacuateIM()
        //{
        //    admitS1O2();
        //    evacuateIM();
        //}

        //protected virtual void measureExtractEfficiency()
        //{
        //    SampleLog.WriteLine("\r\n");
        //    SampleLog.Record("Measure VTT extract efficiency");
        //    SampleLog.Record($"Bleed target: {pressure_VTT_bleed_sample} Torr");
        //    measureProcessEfficiency(cleanupCO2inMC);
        //}

        //protected Action admitCarrier;
        //protected int amountOfCarrier;
        //protected virtual void measureIPExtractEfficiency()
        //{
        //    SampleLog.WriteLine("\r\n");
        //    SampleLog.Record("IP bleed yield test");
        //    SampleLog.Record($"Bleed target: {pressure_VTT_bleed_sample} Torr");
        //    admitCarrier = admitIPPuffs;
        //    amountOfCarrier = 3;    // puffs
        //    measureProcessEfficiency(CO2_MC_IP_MC_loop);
        //}

        ///// <summary>
        ///// Simulates an organic extraction
        ///// </summary>
        //protected virtual void measureOrganicExtractEfficiency()
        //{
        //    SampleLog.WriteLine("\r\n");
        //    SampleLog.Record("Organic bleed yield test");
        //    SampleLog.Record($"Bleed target: {pressure_VTT_bleed_sample} Torr");
        //    admitCarrier = admitIPO2EvacuateIM;
        //    measureProcessEfficiency(CO2_MC_IP_MC_loop);
        //}




        ///// <summary>
        ///// Set the Sample ID to the desired number of loops
        ///// Set the Sample mass to the desired starting quantity
        ///// If there is at least 80% of the desired starting quantity
        ///// already in the measurement chamber, that will be used
        ///// instead of admitting fresh gas.
        ///// </summary>
        ///// <param name="transferLoop">method to move sample from MC to somewhere else and back</param>
        //protected virtual void measureProcessEfficiency(Action transferLoop)
        //{
        //    ProcessStep.Start("Measure transfer efficiency");
        //    if (ugCinKV < Sample.micrograms * 0.8)
        //    {
        //        Find<Chamber>("VTT").Dirty = false;  // keep cold
        //        openLine();
        //        waitForVSPressure(pressure_clean);
        //        admitDeadCO2(Sample.micrograms);
        //    }
        //    cleanupCO2inMC();

        //    int n; try { n = int.Parse(Sample.ID); } catch { n = 1; }
        //    for (int repeats = 0; repeats < n; repeats++)
        //    {
        //        Sample.micrograms = Sample.ugC;
        //        transferLoop();
        //    }
        //    ProcessStep.End();
        //}


        //// Discards the MC contents soon after they reach the 
        //// temperature at which they were extracted.
        //protected void discardExtractedGases()
        //{
        //    ProcessStep.Start("Discard extracted gases");
        //    ftc_MC.Thaw();
        //    ProcessSubStep.Start("Wait for MC coldfinger to thaw enough.");
        //    while (ftc_MC.Temperature <= VTC.Setpoint + 10) Wait();
        //    ProcessSubStep.End();
        //    ftc_MC.Standby();   // stop thawing to save time

        //    // record pressure
        //    SampleLog.Record($"\tPressure of pre-CO2 discarded gases:\t{MC.Pressure:0.000}\tTorr");

        //    VTT_MC.OpenAndEvacuate(pressure_ok);
        //    VTT_MC.IsolateFromVacuum();
        //    ProcessStep.End();
        //}

        //protected void stepExtract()
        //{
        //    pressurizeVTT_MC();
        //    // The equilibrium temperature of HCl at pressures from ~(1e-5..1e1)
        //    // is about 14 degC or more colder than CO2 at the same pressure.
        //    pressurizedExtract(-13);        // targets HCl
        //    discardExtractedGases();
        //    pressurizedExtract(1);      // targets CO2
        //}

        //protected void stepExtractionYieldTest()
        //{
        //    Sample.ID = "Step Extraction Yield Test";
        //    //admitDeadCO2(1000);
        //    measure();

        //    transferCO2FromMCToVTT();
        //    extract();
        //    measure();

        //    //transfer_CO2_MC_VTT();
        //    //step_extract();
        //    //VTT.Stop();
        //    //measure();
        //}

        protected virtual void IF1test()
        {
            var sw = new Stopwatch();
            int powerLevel = 1;
            for (; powerLevel < 20; ++powerLevel)
            {
                IF1.TurnOn(powerLevel);
                sw.Restart();
                while (sw.Elapsed.TotalMinutes < 3)
                {
                    if (IF1.Temperature > 1250)
                    {
                        --powerLevel;
                        continue;
                    }
                    Wait(2000);
                }
            }
            for (; powerLevel > 1; powerLevel -= 2)
            {
                IF1.TurnOn(powerLevel);
                sw.Restart();
                while (sw.Elapsed.TotalMinutes < 2)
                    Wait(2000);
            }
            IF1.TurnOff();
        }

        protected virtual void test()
        {
        }
        #endregion Calibration and Test
    }
}
