namespace VisionMotionPlatform
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.sts_Motion = new System.Windows.Forms.StatusStrip();
            this.tsl_CardConnectionLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsl_CardConnectionState = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsl_XLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsl_XPosition = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsl_YLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsl_YPosition = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsl_ZLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsl_ZPosition = new System.Windows.Forms.ToolStripStatusLabel();
            this.grp_ImageDisplay = new Sunny.UI.UIGroupBox();
            this.grp_WorkImage = new Sunny.UI.UIGroupBox();
            this.pic_WorkImage = new System.Windows.Forms.PictureBox();
            this.grp_LiveImage = new Sunny.UI.UIGroupBox();
            this.pic_LiveImage = new System.Windows.Forms.PictureBox();
            this.tab_Main = new Sunny.UI.UITabControl();
            this.tp_MotionControl = new System.Windows.Forms.TabPage();
            this.pnl_MotionControl = new Sunny.UI.UIPanel();
            this.grp_InitialParameters = new Sunny.UI.UIGroupBox();
            this.lbl_StartSpeed = new Sunny.UI.UILabel();
            this.txt_StartSpeed = new Sunny.UI.UITextBox();
            this.lbl_MaxSpeed = new Sunny.UI.UILabel();
            this.txt_MaxSpeed = new Sunny.UI.UITextBox();
            this.lbl_AccelTime = new Sunny.UI.UILabel();
            this.txt_AccelTime = new Sunny.UI.UITextBox();
            this.lbl_DecelTime = new Sunny.UI.UILabel();
            this.txt_DecelTime = new Sunny.UI.UITextBox();
            this.lbl_SCurveTime = new Sunny.UI.UILabel();
            this.txt_SCurveTime = new Sunny.UI.UITextBox();
            this.lbl_StopSpeed = new Sunny.UI.UILabel();
            this.txt_StopSpeed = new Sunny.UI.UITextBox();
            this.grp_SpeedProfile = new Sunny.UI.UIGroupBox();
            this.rad_SCurve = new Sunny.UI.UIRadioButton();
            this.rad_TCurve = new Sunny.UI.UIRadioButton();
            this.grp_Interpolation = new Sunny.UI.UIGroupBox();
            this.lbl_InterpolateX = new Sunny.UI.UILabel();
            this.txt_InterpolateX = new Sunny.UI.UITextBox();
            this.lbl_InterpolateY = new Sunny.UI.UILabel();
            this.txt_InterpolateY = new Sunny.UI.UITextBox();
            this.lbl_InterpolateZ = new Sunny.UI.UILabel();
            this.txt_InterpolateZ = new Sunny.UI.UITextBox();
            this.btn_Linear = new Sunny.UI.UIButton();
            this.grp_Manual = new Sunny.UI.UIGroupBox();
            this.btn_JogYPlus = new Sunny.UI.UIImageButton();
            this.btn_JogZPlus = new Sunny.UI.UIImageButton();
            this.btn_JogXMinus = new Sunny.UI.UIImageButton();
            this.btn_Stop = new Sunny.UI.UIImageButton();
            this.btn_JogXPlus = new Sunny.UI.UIImageButton();
            this.btn_EmergencyStop = new Sunny.UI.UIImageButton();
            this.btn_JogYMinus = new Sunny.UI.UIImageButton();
            this.btn_JogZMinus = new Sunny.UI.UIImageButton();
            this.btn_RotateLeft = new Sunny.UI.UIImageButton();
            this.btn_RotateRight = new Sunny.UI.UIImageButton();
            this.grp_RecordedPositions = new Sunny.UI.UIGroupBox();
            this.btn_RecordPosition0 = new Sunny.UI.UIButton();
            this.btn_RecordPosition1 = new Sunny.UI.UIButton();
            this.btn_RecordPosition2 = new Sunny.UI.UIButton();
            this.btn_RecordPosition3 = new Sunny.UI.UIButton();
            this.btn_RecordPosition4 = new Sunny.UI.UIButton();
            this.btn_RecordPosition5 = new Sunny.UI.UIButton();
            this.btn_RecordPosition6 = new Sunny.UI.UIButton();
            this.btn_RecordPosition7 = new Sunny.UI.UIButton();
            this.btn_RecordPosition8 = new Sunny.UI.UIButton();
            this.grp_ControlSettings = new Sunny.UI.UIGroupBox();
            this.chk_HomeX = new Sunny.UI.UICheckBox();
            this.chk_HomeY = new Sunny.UI.UICheckBox();
            this.chk_HomeZ = new Sunny.UI.UICheckBox();
            this.grp_HomeSpeed = new Sunny.UI.UIGroupBox();
            this.rad_HomeSlow = new Sunny.UI.UIRadioButton();
            this.rad_HomeFast = new Sunny.UI.UIRadioButton();
            this.grp_HomeDirection = new Sunny.UI.UIGroupBox();
            this.rad_HomePositive = new Sunny.UI.UIRadioButton();
            this.rad_HomeNegative = new Sunny.UI.UIRadioButton();
            this.lbl_HomeMode = new Sunny.UI.UILabel();
            this.cmb_HomeMode = new Sunny.UI.UIComboBox();
            this.btn_Home = new Sunny.UI.UIButton();
            this.grp_OnlineMotion = new Sunny.UI.UIGroupBox();
            this.btn_AbsoluteX = new Sunny.UI.UIButton();
            this.txt_AbsoluteX = new Sunny.UI.UITextBox();
            this.btn_ChangeSpeedX = new Sunny.UI.UIButton();
            this.txt_ChangeSpeedX = new Sunny.UI.UITextBox();
            this.btn_ChangePositionX = new Sunny.UI.UIButton();
            this.txt_ChangePositionX = new Sunny.UI.UITextBox();
            this.grp_Offsets = new Sunny.UI.UIGroupBox();
            this.lbl_OffsetX = new Sunny.UI.UILabel();
            this.txt_OffsetX = new Sunny.UI.UITextBox();
            this.lbl_OffsetY = new Sunny.UI.UILabel();
            this.txt_OffsetY = new Sunny.UI.UITextBox();
            this.pnl_MotionBackground = new Sunny.UI.UIPanel();
            this.tp_HandEyeCalibration = new System.Windows.Forms.TabPage();
            this.pnl_HandEyeCalibration = new Sunny.UI.UIPanel();
            this.grp_Calibration = new Sunny.UI.UIGroupBox();
            this.btn_CameraPosition = new Sunny.UI.UIButton();
            this.pic_CalibrationStep0 = new System.Windows.Forms.PictureBox();
            this.btn_Capture = new Sunny.UI.UIButton();
            this.pic_CalibrationStep1 = new System.Windows.Forms.PictureBox();
            this.btn_ExtractPoints = new Sunny.UI.UIButton();
            this.pic_CalibrationStep2 = new System.Windows.Forms.PictureBox();
            this.btn_Calibrate = new Sunny.UI.UIButton();
            this.pic_CalibrationStep3 = new System.Windows.Forms.PictureBox();
            this.btn_SaveCalibration = new Sunny.UI.UIButton();
            this.pnl_CalibrationBlur = new Sunny.UI.UIPanel();
            this.trk_MeanValue = new DevComponents.DotNetBar.Controls.Slider();
            this.lbl_MeanValue = new Sunny.UI.UILabel();
            this.txt_MeanValue = new Sunny.UI.UITextBox();
            this.pnl_CalibrationThreshold = new Sunny.UI.UIPanel();
            this.trk_DynValue = new DevComponents.DotNetBar.Controls.Slider();
            this.lbl_DynValue = new Sunny.UI.UILabel();
            this.txt_DynValue = new Sunny.UI.UITextBox();
            this.pnl_CalibrationMaxArea = new Sunny.UI.UIPanel();
            this.trk_AreaMax = new DevComponents.DotNetBar.Controls.Slider();
            this.lbl_AreaMax = new Sunny.UI.UILabel();
            this.txt_AreaMax = new Sunny.UI.UITextBox();
            this.pnl_CalibrationMinArea = new Sunny.UI.UIPanel();
            this.trk_AreaMin = new DevComponents.DotNetBar.Controls.Slider();
            this.lbl_AreaMin = new Sunny.UI.UILabel();
            this.txt_AreaMin = new Sunny.UI.UITextBox();
            this.pnl_PixelPoints = new Sunny.UI.UIPanel();
            this.lbl_PixelX = new Sunny.UI.UILabel();
            this.lbl_PixelY = new Sunny.UI.UILabel();
            this.lbl_PixelPoint0 = new Sunny.UI.UILabel();
            this.txt_Col0 = new Sunny.UI.UITextBox();
            this.txt_Row0 = new Sunny.UI.UITextBox();
            this.lbl_PixelPoint1 = new Sunny.UI.UILabel();
            this.txt_Col1 = new Sunny.UI.UITextBox();
            this.txt_Row1 = new Sunny.UI.UITextBox();
            this.lbl_PixelPoint2 = new Sunny.UI.UILabel();
            this.txt_Col2 = new Sunny.UI.UITextBox();
            this.txt_Row2 = new Sunny.UI.UITextBox();
            this.lbl_PixelPoint3 = new Sunny.UI.UILabel();
            this.txt_Col3 = new Sunny.UI.UITextBox();
            this.txt_Row3 = new Sunny.UI.UITextBox();
            this.lbl_PixelPoint4 = new Sunny.UI.UILabel();
            this.txt_Col4 = new Sunny.UI.UITextBox();
            this.txt_Row4 = new Sunny.UI.UITextBox();
            this.lbl_PixelPoint5 = new Sunny.UI.UILabel();
            this.txt_Col5 = new Sunny.UI.UITextBox();
            this.txt_Row5 = new Sunny.UI.UITextBox();
            this.lbl_PixelPoint6 = new Sunny.UI.UILabel();
            this.txt_Col6 = new Sunny.UI.UITextBox();
            this.txt_Row6 = new Sunny.UI.UITextBox();
            this.lbl_PixelPoint7 = new Sunny.UI.UILabel();
            this.txt_Col7 = new Sunny.UI.UITextBox();
            this.txt_Row7 = new Sunny.UI.UITextBox();
            this.lbl_PixelPoint8 = new Sunny.UI.UILabel();
            this.txt_Col8 = new Sunny.UI.UITextBox();
            this.txt_Row8 = new Sunny.UI.UITextBox();
            this.btn_SavePixelPoints = new Sunny.UI.UIButton();
            this.btn_ReadPixelPoints = new Sunny.UI.UIButton();
            this.grp_RobotPoints = new Sunny.UI.UIGroupBox();
            this.lbl_RobotX = new Sunny.UI.UILabel();
            this.lbl_RobotY = new Sunny.UI.UILabel();
            this.lbl_RobotPoint0 = new Sunny.UI.UILabel();
            this.txt_RobotX0 = new Sunny.UI.UITextBox();
            this.txt_RobotY0 = new Sunny.UI.UITextBox();
            this.lbl_RobotPoint1 = new Sunny.UI.UILabel();
            this.txt_RobotX1 = new Sunny.UI.UITextBox();
            this.txt_RobotY1 = new Sunny.UI.UITextBox();
            this.lbl_RobotPoint2 = new Sunny.UI.UILabel();
            this.txt_RobotX2 = new Sunny.UI.UITextBox();
            this.txt_RobotY2 = new Sunny.UI.UITextBox();
            this.lbl_RobotPoint3 = new Sunny.UI.UILabel();
            this.txt_RobotX3 = new Sunny.UI.UITextBox();
            this.txt_RobotY3 = new Sunny.UI.UITextBox();
            this.lbl_RobotPoint4 = new Sunny.UI.UILabel();
            this.txt_RobotX4 = new Sunny.UI.UITextBox();
            this.txt_RobotY4 = new Sunny.UI.UITextBox();
            this.lbl_RobotPoint5 = new Sunny.UI.UILabel();
            this.txt_RobotX5 = new Sunny.UI.UITextBox();
            this.txt_RobotY5 = new Sunny.UI.UITextBox();
            this.lbl_RobotPoint6 = new Sunny.UI.UILabel();
            this.txt_RobotX6 = new Sunny.UI.UITextBox();
            this.txt_RobotY6 = new Sunny.UI.UITextBox();
            this.lbl_RobotPoint7 = new Sunny.UI.UILabel();
            this.txt_RobotX7 = new Sunny.UI.UITextBox();
            this.txt_RobotY7 = new Sunny.UI.UITextBox();
            this.lbl_RobotPoint8 = new Sunny.UI.UILabel();
            this.txt_RobotX8 = new Sunny.UI.UITextBox();
            this.txt_RobotY8 = new Sunny.UI.UITextBox();
            this.btn_SaveRobotPoints = new Sunny.UI.UIButton();
            this.btn_ReadRobotPoints = new Sunny.UI.UIButton();
            this.tp_ProductPicking = new System.Windows.Forms.TabPage();
            this.pnl_ProductPicking = new Sunny.UI.UIPanel();
            this.grp_LocationMode = new Sunny.UI.UIGroupBox();
            this.rad_Blob = new Sunny.UI.UIRadioButton();
            this.rad_Template = new Sunny.UI.UIRadioButton();
            this.pnl_Blob = new Sunny.UI.UIPanel();
            this.trk_BlobBlur = new DevComponents.DotNetBar.Controls.Slider();
            this.txt_BlobBlur = new Sunny.UI.UITextBox();
            this.trk_BlobThreshold = new DevComponents.DotNetBar.Controls.Slider();
            this.txt_BlobThreshold = new Sunny.UI.UITextBox();
            this.trk_BlobMaxArea = new DevComponents.DotNetBar.Controls.Slider();
            this.txt_BlobMaxArea = new Sunny.UI.UITextBox();
            this.trk_BlobMinArea = new DevComponents.DotNetBar.Controls.Slider();
            this.txt_BlobMinArea = new Sunny.UI.UITextBox();
            this.rad_Black = new Sunny.UI.UIRadioButton();
            this.rad_White = new Sunny.UI.UIRadioButton();
            this.pnl_Template = new Sunny.UI.UIPanel();
            this.trk_TemplateContrast = new DevComponents.DotNetBar.Controls.Slider();
            this.lbl_TemplateContrastValue = new Sunny.UI.UILabel();
            this.trk_MinScore = new DevComponents.DotNetBar.Controls.Slider();
            this.lbl_MinScoreValue = new Sunny.UI.UILabel();
            this.trk_Greediness = new DevComponents.DotNetBar.Controls.Slider();
            this.lbl_GreedinessValue = new Sunny.UI.UILabel();
            this.trk_ProductContrast = new DevComponents.DotNetBar.Controls.Slider();
            this.lbl_ProductContrastValue = new Sunny.UI.UILabel();
            this.trk_Overlap = new DevComponents.DotNetBar.Controls.Slider();
            this.lbl_OverlapValue = new Sunny.UI.UILabel();
            this.chk_Auto = new Sunny.UI.UICheckBox();
            this.lbl_MaterialCount = new Sunny.UI.UILabel();
            this.txt_MaterialCount = new Sunny.UI.UITextBox();
            this.btn_CreateTemplate = new Sunny.UI.UIButton();
            this.btn_FindTemplate = new Sunny.UI.UIButton();
            this.btn_ReferencePosition = new Sunny.UI.UIButton();
            this.pic_PickStep1 = new System.Windows.Forms.PictureBox();
            this.btn_ProductCapture = new Sunny.UI.UIButton();
            this.pic_PickStep2 = new System.Windows.Forms.PictureBox();
            this.btn_Recognize = new Sunny.UI.UIButton();
            this.pic_PickStep3 = new System.Windows.Forms.PictureBox();
            this.btn_PickPlace = new Sunny.UI.UIButton();
            this.tp_ContourTracking = new System.Windows.Forms.TabPage();
            this.pnl_ContourTracking = new Sunny.UI.UIPanel();
            this.rad_CaptureContour = new Sunny.UI.UIRadioButton();
            this.btn_LoadImage = new Sunny.UI.UIButton();
            this.btn_ExtractContour = new Sunny.UI.UIButton();
            this.btn_AutoDraw = new Sunny.UI.UIButton();
            this.pic_ContourStep0 = new System.Windows.Forms.PictureBox();
            this.pic_ContourStep1 = new System.Windows.Forms.PictureBox();
            this.pnl_ContourBackground = new Sunny.UI.UIPanel();
            this.tp_IOMonitor = new System.Windows.Forms.TabPage();
            this.pnl_IOMonitor = new Sunny.UI.UIPanel();
            this.grp_AxisSignals = new Sunny.UI.UIGroupBox();
            this.lbl_Axis0 = new Sunny.UI.UILabel();
            this.lbl_Axis1 = new Sunny.UI.UILabel();
            this.lbl_Axis2 = new Sunny.UI.UILabel();
            this.lbl_Axis3 = new Sunny.UI.UILabel();
            this.lbl_SignalElPlus = new Sunny.UI.UILabel();
            this.pic_EL0p = new System.Windows.Forms.PictureBox();
            this.pic_EL1p = new System.Windows.Forms.PictureBox();
            this.pic_EL2p = new System.Windows.Forms.PictureBox();
            this.pic_EL3p = new System.Windows.Forms.PictureBox();
            this.lbl_SignalElMinus = new Sunny.UI.UILabel();
            this.pic_EL0n = new System.Windows.Forms.PictureBox();
            this.pic_EL1n = new System.Windows.Forms.PictureBox();
            this.pic_EL2n = new System.Windows.Forms.PictureBox();
            this.pic_EL3n = new System.Windows.Forms.PictureBox();
            this.lbl_SignalOrg = new Sunny.UI.UILabel();
            this.pic_ORG0 = new System.Windows.Forms.PictureBox();
            this.pic_ORG1 = new System.Windows.Forms.PictureBox();
            this.pic_ORG2 = new System.Windows.Forms.PictureBox();
            this.pic_ORG3 = new System.Windows.Forms.PictureBox();
            this.lbl_SignalAlm = new Sunny.UI.UILabel();
            this.pic_ALM0 = new System.Windows.Forms.PictureBox();
            this.pic_ALM1 = new System.Windows.Forms.PictureBox();
            this.pic_ALM2 = new System.Windows.Forms.PictureBox();
            this.pic_ALM3 = new System.Windows.Forms.PictureBox();
            this.lbl_SignalRdy = new Sunny.UI.UILabel();
            this.pic_RDY0 = new System.Windows.Forms.PictureBox();
            this.pic_RDY1 = new System.Windows.Forms.PictureBox();
            this.pic_RDY2 = new System.Windows.Forms.PictureBox();
            this.pic_RDY3 = new System.Windows.Forms.PictureBox();
            this.lbl_SignalInp = new Sunny.UI.UILabel();
            this.pic_INP0 = new System.Windows.Forms.PictureBox();
            this.pic_INP1 = new System.Windows.Forms.PictureBox();
            this.pic_INP2 = new System.Windows.Forms.PictureBox();
            this.pic_INP3 = new System.Windows.Forms.PictureBox();
            this.lbl_SignalSevon = new Sunny.UI.UILabel();
            this.SEVON0 = new System.Windows.Forms.PictureBox();
            this.SEVON1 = new System.Windows.Forms.PictureBox();
            this.SEVON2 = new System.Windows.Forms.PictureBox();
            this.SEVON3 = new System.Windows.Forms.PictureBox();
            this.lbl_SignalErc = new Sunny.UI.UILabel();
            this.ERC0 = new System.Windows.Forms.PictureBox();
            this.ERC1 = new System.Windows.Forms.PictureBox();
            this.ERC2 = new System.Windows.Forms.PictureBox();
            this.ERC3 = new System.Windows.Forms.PictureBox();
            this.grp_InputSignals = new Sunny.UI.UIGroupBox();
            this.pnl_Input0 = new Sunny.UI.UIPanel();
            this.lbl_Input0 = new Sunny.UI.UILabel();
            this.IN0 = new System.Windows.Forms.PictureBox();
            this.lbl_Input1 = new Sunny.UI.UILabel();
            this.IN1 = new System.Windows.Forms.PictureBox();
            this.lbl_Input2 = new Sunny.UI.UILabel();
            this.IN2 = new System.Windows.Forms.PictureBox();
            this.lbl_Input3 = new Sunny.UI.UILabel();
            this.IN3 = new System.Windows.Forms.PictureBox();
            this.pnl_Input1 = new Sunny.UI.UIPanel();
            this.lbl_Input4 = new Sunny.UI.UILabel();
            this.IN4 = new System.Windows.Forms.PictureBox();
            this.lbl_Input5 = new Sunny.UI.UILabel();
            this.IN5 = new System.Windows.Forms.PictureBox();
            this.lbl_Input6 = new Sunny.UI.UILabel();
            this.IN6 = new System.Windows.Forms.PictureBox();
            this.lbl_Input7 = new Sunny.UI.UILabel();
            this.IN7 = new System.Windows.Forms.PictureBox();
            this.pnl_Input2 = new Sunny.UI.UIPanel();
            this.lbl_Input8 = new Sunny.UI.UILabel();
            this.IN8 = new System.Windows.Forms.PictureBox();
            this.lbl_Input9 = new Sunny.UI.UILabel();
            this.IN9 = new System.Windows.Forms.PictureBox();
            this.lbl_Input10 = new Sunny.UI.UILabel();
            this.IN10 = new System.Windows.Forms.PictureBox();
            this.lbl_Input11 = new Sunny.UI.UILabel();
            this.IN11 = new System.Windows.Forms.PictureBox();
            this.pnl_Input3 = new Sunny.UI.UIPanel();
            this.lbl_Input12 = new Sunny.UI.UILabel();
            this.IN12 = new System.Windows.Forms.PictureBox();
            this.lbl_Input13 = new Sunny.UI.UILabel();
            this.IN13 = new System.Windows.Forms.PictureBox();
            this.lbl_Input14 = new Sunny.UI.UILabel();
            this.IN14 = new System.Windows.Forms.PictureBox();
            this.lbl_Input15 = new Sunny.UI.UILabel();
            this.IN15 = new System.Windows.Forms.PictureBox();
            this.grp_OutputSignals = new Sunny.UI.UIGroupBox();
            this.pnl_Output0 = new Sunny.UI.UIPanel();
            this.lbl_Output0 = new Sunny.UI.UILabel();
            this.OUT0 = new System.Windows.Forms.PictureBox();
            this.lbl_Output1 = new Sunny.UI.UILabel();
            this.OUT1 = new System.Windows.Forms.PictureBox();
            this.lbl_Output2 = new Sunny.UI.UILabel();
            this.OUT2 = new System.Windows.Forms.PictureBox();
            this.lbl_Output3 = new Sunny.UI.UILabel();
            this.OUT3 = new System.Windows.Forms.PictureBox();
            this.pnl_Output1 = new Sunny.UI.UIPanel();
            this.lbl_Output4 = new Sunny.UI.UILabel();
            this.OUT4 = new System.Windows.Forms.PictureBox();
            this.lbl_Output5 = new Sunny.UI.UILabel();
            this.OUT5 = new System.Windows.Forms.PictureBox();
            this.lbl_Output6 = new Sunny.UI.UILabel();
            this.OUT6 = new System.Windows.Forms.PictureBox();
            this.lbl_Output7 = new Sunny.UI.UILabel();
            this.OUT7 = new System.Windows.Forms.PictureBox();
            this.pnl_Output2 = new Sunny.UI.UIPanel();
            this.lbl_Output8 = new Sunny.UI.UILabel();
            this.OUT8 = new System.Windows.Forms.PictureBox();
            this.lbl_Output9 = new Sunny.UI.UILabel();
            this.OUT9 = new System.Windows.Forms.PictureBox();
            this.lbl_Output10 = new Sunny.UI.UILabel();
            this.OUT10 = new System.Windows.Forms.PictureBox();
            this.lbl_Output11 = new Sunny.UI.UILabel();
            this.OUT11 = new System.Windows.Forms.PictureBox();
            this.pnl_Output3 = new Sunny.UI.UIPanel();
            this.lbl_Output12 = new Sunny.UI.UILabel();
            this.OUT12 = new System.Windows.Forms.PictureBox();
            this.lbl_Output13 = new Sunny.UI.UILabel();
            this.OUT13 = new System.Windows.Forms.PictureBox();
            this.lbl_Output14 = new Sunny.UI.UILabel();
            this.OUT14 = new System.Windows.Forms.PictureBox();
            this.lbl_Output15 = new Sunny.UI.UILabel();
            this.OUT15 = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.sts_Motion.SuspendLayout();
            this.grp_ImageDisplay.SuspendLayout();
            this.grp_WorkImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_WorkImage)).BeginInit();
            this.grp_LiveImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_LiveImage)).BeginInit();
            this.tab_Main.SuspendLayout();
            this.tp_MotionControl.SuspendLayout();
            this.pnl_MotionControl.SuspendLayout();
            this.grp_InitialParameters.SuspendLayout();
            this.grp_SpeedProfile.SuspendLayout();
            this.grp_Interpolation.SuspendLayout();
            this.grp_Manual.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btn_JogYPlus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_JogZPlus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_JogXMinus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_Stop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_JogXPlus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_EmergencyStop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_JogYMinus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_JogZMinus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_RotateLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_RotateRight)).BeginInit();
            this.grp_RecordedPositions.SuspendLayout();
            this.grp_ControlSettings.SuspendLayout();
            this.grp_HomeSpeed.SuspendLayout();
            this.grp_HomeDirection.SuspendLayout();
            this.grp_OnlineMotion.SuspendLayout();
            this.grp_Offsets.SuspendLayout();
            this.tp_HandEyeCalibration.SuspendLayout();
            this.pnl_HandEyeCalibration.SuspendLayout();
            this.grp_Calibration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_CalibrationStep0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_CalibrationStep1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_CalibrationStep2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_CalibrationStep3)).BeginInit();
            this.pnl_CalibrationBlur.SuspendLayout();
            this.pnl_CalibrationThreshold.SuspendLayout();
            this.pnl_CalibrationMaxArea.SuspendLayout();
            this.pnl_CalibrationMinArea.SuspendLayout();
            this.pnl_PixelPoints.SuspendLayout();
            this.grp_RobotPoints.SuspendLayout();
            this.tp_ProductPicking.SuspendLayout();
            this.pnl_ProductPicking.SuspendLayout();
            this.grp_LocationMode.SuspendLayout();
            this.pnl_Blob.SuspendLayout();
            this.pnl_Template.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_PickStep1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_PickStep2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_PickStep3)).BeginInit();
            this.tp_ContourTracking.SuspendLayout();
            this.pnl_ContourTracking.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ContourStep0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ContourStep1)).BeginInit();
            this.tp_IOMonitor.SuspendLayout();
            this.pnl_IOMonitor.SuspendLayout();
            this.grp_AxisSignals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL0p)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL1p)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL2p)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL3p)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL0n)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL1n)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL2n)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL3n)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ORG0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ORG1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ORG2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ORG3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ALM0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ALM1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ALM2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ALM3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_RDY0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_RDY1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_RDY2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_RDY3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_INP0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_INP1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_INP2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_INP3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SEVON0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SEVON1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SEVON2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SEVON3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ERC0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ERC1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ERC2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ERC3)).BeginInit();
            this.grp_InputSignals.SuspendLayout();
            this.pnl_Input0.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IN0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN3)).BeginInit();
            this.pnl_Input1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IN4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN7)).BeginInit();
            this.pnl_Input2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IN8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN11)).BeginInit();
            this.pnl_Input3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IN12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN15)).BeginInit();
            this.grp_OutputSignals.SuspendLayout();
            this.pnl_Output0.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.OUT0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT3)).BeginInit();
            this.pnl_Output1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.OUT4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT7)).BeginInit();
            this.pnl_Output2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.OUT8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT11)).BeginInit();
            this.pnl_Output3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.OUT12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT15)).BeginInit();
            this.SuspendLayout();
            // 
            // sts_Motion
            // 
            this.sts_Motion.AutoSize = false;
            this.sts_Motion.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.sts_Motion.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsl_CardConnectionLabel,
            this.tsl_CardConnectionState,
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2,
            this.tsl_XLabel,
            this.tsl_XPosition,
            this.tsl_YLabel,
            this.tsl_YPosition,
            this.tsl_ZLabel,
            this.tsl_ZPosition});
            this.sts_Motion.Location = new System.Drawing.Point(0, 724);
            this.sts_Motion.Name = "sts_Motion";
            this.sts_Motion.Size = new System.Drawing.Size(1480, 26);
            this.sts_Motion.SizingGrip = false;
            this.sts_Motion.TabIndex = 0;
            this.sts_Motion.Text = "sts_Motion";
            // 
            // tsl_CardConnectionLabel
            // 
            this.tsl_CardConnectionLabel.Name = "tsl_CardConnectionLabel";
            this.tsl_CardConnectionLabel.Size = new System.Drawing.Size(100, 19);
            this.tsl_CardConnectionLabel.Text = "轴卡连接：";
            // 
            // tsl_CardConnectionState
            // 
            this.tsl_CardConnectionState.BackColor = System.Drawing.Color.Red;
            this.tsl_CardConnectionState.Name = "tsl_CardConnectionState";
            this.tsl_CardConnectionState.Size = new System.Drawing.Size(65, 19);
            this.tsl_CardConnectionState.Text = "           ";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(100, 19);
            this.toolStripStatusLabel1.Text = "运动状态：";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.BackColor = System.Drawing.Color.Red;
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(65, 19);
            this.toolStripStatusLabel2.Text = "           ";
            // 
            // tsl_XLabel
            // 
            this.tsl_XLabel.Name = "tsl_XLabel";
            this.tsl_XLabel.Size = new System.Drawing.Size(26, 19);
            this.tsl_XLabel.Text = "X:";
            // 
            // tsl_XPosition
            // 
            this.tsl_XPosition.Name = "tsl_XPosition";
            this.tsl_XPosition.Size = new System.Drawing.Size(47, 19);
            this.tsl_XPosition.Text = "0.00";
            // 
            // tsl_YLabel
            // 
            this.tsl_YLabel.Name = "tsl_YLabel";
            this.tsl_YLabel.Size = new System.Drawing.Size(25, 19);
            this.tsl_YLabel.Text = "Y:";
            // 
            // tsl_YPosition
            // 
            this.tsl_YPosition.Name = "tsl_YPosition";
            this.tsl_YPosition.Size = new System.Drawing.Size(47, 19);
            this.tsl_YPosition.Text = "0.00";
            // 
            // tsl_ZLabel
            // 
            this.tsl_ZLabel.Name = "tsl_ZLabel";
            this.tsl_ZLabel.Size = new System.Drawing.Size(25, 19);
            this.tsl_ZLabel.Text = "Z:";
            // 
            // tsl_ZPosition
            // 
            this.tsl_ZPosition.Name = "tsl_ZPosition";
            this.tsl_ZPosition.Size = new System.Drawing.Size(47, 19);
            this.tsl_ZPosition.Text = "0.00";
            // 
            // grp_ImageDisplay
            // 
            this.grp_ImageDisplay.Controls.Add(this.grp_WorkImage);
            this.grp_ImageDisplay.Controls.Add(this.grp_LiveImage);
            this.grp_ImageDisplay.Dock = System.Windows.Forms.DockStyle.Left;
            this.grp_ImageDisplay.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_ImageDisplay.Location = new System.Drawing.Point(0, 35);
            this.grp_ImageDisplay.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_ImageDisplay.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_ImageDisplay.Name = "grp_ImageDisplay";
            this.grp_ImageDisplay.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_ImageDisplay.Size = new System.Drawing.Size(461, 689);
            this.grp_ImageDisplay.TabIndex = 1;
            this.grp_ImageDisplay.Text = "图像展示";
            this.grp_ImageDisplay.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grp_WorkImage
            // 
            this.grp_WorkImage.Controls.Add(this.pic_WorkImage);
            this.grp_WorkImage.Dock = System.Windows.Forms.DockStyle.Top;
            this.grp_WorkImage.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_WorkImage.Location = new System.Drawing.Point(0, 359);
            this.grp_WorkImage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_WorkImage.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_WorkImage.Name = "grp_WorkImage";
            this.grp_WorkImage.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_WorkImage.Size = new System.Drawing.Size(461, 327);
            this.grp_WorkImage.TabIndex = 1;
            this.grp_WorkImage.Text = "作业图像";
            this.grp_WorkImage.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pic_WorkImage
            // 
            this.pic_WorkImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pic_WorkImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pic_WorkImage.Location = new System.Drawing.Point(0, 32);
            this.pic_WorkImage.Name = "pic_WorkImage";
            this.pic_WorkImage.Size = new System.Drawing.Size(461, 295);
            this.pic_WorkImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_WorkImage.TabIndex = 0;
            this.pic_WorkImage.TabStop = false;
            // 
            // grp_LiveImage
            // 
            this.grp_LiveImage.Controls.Add(this.pic_LiveImage);
            this.grp_LiveImage.Dock = System.Windows.Forms.DockStyle.Top;
            this.grp_LiveImage.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_LiveImage.Location = new System.Drawing.Point(0, 32);
            this.grp_LiveImage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_LiveImage.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_LiveImage.Name = "grp_LiveImage";
            this.grp_LiveImage.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_LiveImage.Size = new System.Drawing.Size(461, 327);
            this.grp_LiveImage.TabIndex = 0;
            this.grp_LiveImage.Text = "实时图像";
            this.grp_LiveImage.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pic_LiveImage
            // 
            this.pic_LiveImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pic_LiveImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pic_LiveImage.Location = new System.Drawing.Point(0, 32);
            this.pic_LiveImage.Name = "pic_LiveImage";
            this.pic_LiveImage.Size = new System.Drawing.Size(461, 295);
            this.pic_LiveImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_LiveImage.TabIndex = 0;
            this.pic_LiveImage.TabStop = false;
            // 
            // tab_Main
            // 
            this.tab_Main.Controls.Add(this.tp_MotionControl);
            this.tab_Main.Controls.Add(this.tp_HandEyeCalibration);
            this.tab_Main.Controls.Add(this.tp_ProductPicking);
            this.tab_Main.Controls.Add(this.tp_ContourTracking);
            this.tab_Main.Controls.Add(this.tp_IOMonitor);
            this.tab_Main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_Main.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tab_Main.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.tab_Main.ItemSize = new System.Drawing.Size(201, 40);
            this.tab_Main.Location = new System.Drawing.Point(461, 35);
            this.tab_Main.MainPage = "";
            this.tab_Main.Name = "tab_Main";
            this.tab_Main.SelectedIndex = 0;
            this.tab_Main.Size = new System.Drawing.Size(1019, 689);
            this.tab_Main.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tab_Main.TabIndex = 2;
            this.tab_Main.Tag = "";
            this.tab_Main.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            // 
            // tp_MotionControl
            // 
            this.tp_MotionControl.Controls.Add(this.pnl_MotionControl);
            this.tp_MotionControl.Location = new System.Drawing.Point(0, 40);
            this.tp_MotionControl.Name = "tp_MotionControl";
            this.tp_MotionControl.Size = new System.Drawing.Size(1019, 649);
            this.tp_MotionControl.TabIndex = 0;
            this.tp_MotionControl.Text = "运动控制";
            this.tp_MotionControl.UseVisualStyleBackColor = true;
            // 
            // pnl_MotionControl
            // 
            this.pnl_MotionControl.Controls.Add(this.grp_InitialParameters);
            this.pnl_MotionControl.Controls.Add(this.grp_SpeedProfile);
            this.pnl_MotionControl.Controls.Add(this.grp_Interpolation);
            this.pnl_MotionControl.Controls.Add(this.grp_Manual);
            this.pnl_MotionControl.Controls.Add(this.grp_RecordedPositions);
            this.pnl_MotionControl.Controls.Add(this.grp_ControlSettings);
            this.pnl_MotionControl.Controls.Add(this.grp_OnlineMotion);
            this.pnl_MotionControl.Controls.Add(this.grp_Offsets);
            this.pnl_MotionControl.Controls.Add(this.pnl_MotionBackground);
            this.pnl_MotionControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_MotionControl.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.pnl_MotionControl.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_MotionControl.Location = new System.Drawing.Point(0, 0);
            this.pnl_MotionControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_MotionControl.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_MotionControl.Name = "pnl_MotionControl";
            this.pnl_MotionControl.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.pnl_MotionControl.Size = new System.Drawing.Size(1019, 649);
            this.pnl_MotionControl.StyleCustomMode = true;
            this.pnl_MotionControl.TabIndex = 0;
            this.pnl_MotionControl.Text = null;
            this.pnl_MotionControl.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grp_InitialParameters
            // 
            this.grp_InitialParameters.Controls.Add(this.lbl_StartSpeed);
            this.grp_InitialParameters.Controls.Add(this.txt_StartSpeed);
            this.grp_InitialParameters.Controls.Add(this.lbl_MaxSpeed);
            this.grp_InitialParameters.Controls.Add(this.txt_MaxSpeed);
            this.grp_InitialParameters.Controls.Add(this.lbl_AccelTime);
            this.grp_InitialParameters.Controls.Add(this.txt_AccelTime);
            this.grp_InitialParameters.Controls.Add(this.lbl_DecelTime);
            this.grp_InitialParameters.Controls.Add(this.txt_DecelTime);
            this.grp_InitialParameters.Controls.Add(this.lbl_SCurveTime);
            this.grp_InitialParameters.Controls.Add(this.txt_SCurveTime);
            this.grp_InitialParameters.Controls.Add(this.lbl_StopSpeed);
            this.grp_InitialParameters.Controls.Add(this.txt_StopSpeed);
            this.grp_InitialParameters.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_InitialParameters.Location = new System.Drawing.Point(8, 3);
            this.grp_InitialParameters.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_InitialParameters.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_InitialParameters.Name = "grp_InitialParameters";
            this.grp_InitialParameters.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_InitialParameters.Size = new System.Drawing.Size(258, 288);
            this.grp_InitialParameters.TabIndex = 0;
            this.grp_InitialParameters.Text = "初始参数";
            this.grp_InitialParameters.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_StartSpeed
            // 
            this.lbl_StartSpeed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_StartSpeed.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_StartSpeed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_StartSpeed.Location = new System.Drawing.Point(12, 33);
            this.lbl_StartSpeed.Name = "lbl_StartSpeed";
            this.lbl_StartSpeed.Size = new System.Drawing.Size(116, 34);
            this.lbl_StartSpeed.TabIndex = 0;
            this.lbl_StartSpeed.Text = "初始速度：";
            this.lbl_StartSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_StartSpeed
            // 
            this.txt_StartSpeed.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_StartSpeed.DoubleValue = 2500D;
            this.txt_StartSpeed.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_StartSpeed.IntValue = 2500;
            this.txt_StartSpeed.Location = new System.Drawing.Point(130, 33);
            this.txt_StartSpeed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_StartSpeed.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_StartSpeed.Name = "txt_StartSpeed";
            this.txt_StartSpeed.Padding = new System.Windows.Forms.Padding(5);
            this.txt_StartSpeed.ShowText = false;
            this.txt_StartSpeed.Size = new System.Drawing.Size(114, 34);
            this.txt_StartSpeed.TabIndex = 1;
            this.txt_StartSpeed.Text = "2500";
            this.txt_StartSpeed.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_StartSpeed.Watermark = "";
            // 
            // lbl_MaxSpeed
            // 
            this.lbl_MaxSpeed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_MaxSpeed.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_MaxSpeed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_MaxSpeed.Location = new System.Drawing.Point(12, 74);
            this.lbl_MaxSpeed.Name = "lbl_MaxSpeed";
            this.lbl_MaxSpeed.Size = new System.Drawing.Size(116, 34);
            this.lbl_MaxSpeed.TabIndex = 2;
            this.lbl_MaxSpeed.Text = "最大速度：";
            this.lbl_MaxSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_MaxSpeed
            // 
            this.txt_MaxSpeed.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_MaxSpeed.DoubleValue = 2500D;
            this.txt_MaxSpeed.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_MaxSpeed.IntValue = 2500;
            this.txt_MaxSpeed.Location = new System.Drawing.Point(130, 74);
            this.txt_MaxSpeed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_MaxSpeed.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_MaxSpeed.Name = "txt_MaxSpeed";
            this.txt_MaxSpeed.Padding = new System.Windows.Forms.Padding(5);
            this.txt_MaxSpeed.ShowText = false;
            this.txt_MaxSpeed.Size = new System.Drawing.Size(114, 34);
            this.txt_MaxSpeed.TabIndex = 3;
            this.txt_MaxSpeed.Text = "2500";
            this.txt_MaxSpeed.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_MaxSpeed.Watermark = "";
            // 
            // lbl_AccelTime
            // 
            this.lbl_AccelTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_AccelTime.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_AccelTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_AccelTime.Location = new System.Drawing.Point(12, 115);
            this.lbl_AccelTime.Name = "lbl_AccelTime";
            this.lbl_AccelTime.Size = new System.Drawing.Size(116, 34);
            this.lbl_AccelTime.TabIndex = 4;
            this.lbl_AccelTime.Text = "加速时间：";
            this.lbl_AccelTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_AccelTime
            // 
            this.txt_AccelTime.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_AccelTime.DoubleValue = 0.1D;
            this.txt_AccelTime.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_AccelTime.Location = new System.Drawing.Point(130, 115);
            this.txt_AccelTime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_AccelTime.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_AccelTime.Name = "txt_AccelTime";
            this.txt_AccelTime.Padding = new System.Windows.Forms.Padding(5);
            this.txt_AccelTime.ShowText = false;
            this.txt_AccelTime.Size = new System.Drawing.Size(114, 34);
            this.txt_AccelTime.TabIndex = 5;
            this.txt_AccelTime.Text = "0.1";
            this.txt_AccelTime.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_AccelTime.Watermark = "";
            // 
            // lbl_DecelTime
            // 
            this.lbl_DecelTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_DecelTime.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_DecelTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_DecelTime.Location = new System.Drawing.Point(12, 156);
            this.lbl_DecelTime.Name = "lbl_DecelTime";
            this.lbl_DecelTime.Size = new System.Drawing.Size(116, 34);
            this.lbl_DecelTime.TabIndex = 6;
            this.lbl_DecelTime.Text = "减速时间：";
            this.lbl_DecelTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_DecelTime
            // 
            this.txt_DecelTime.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_DecelTime.DoubleValue = 0.1D;
            this.txt_DecelTime.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_DecelTime.Location = new System.Drawing.Point(130, 156);
            this.txt_DecelTime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_DecelTime.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_DecelTime.Name = "txt_DecelTime";
            this.txt_DecelTime.Padding = new System.Windows.Forms.Padding(5);
            this.txt_DecelTime.ShowText = false;
            this.txt_DecelTime.Size = new System.Drawing.Size(114, 34);
            this.txt_DecelTime.TabIndex = 7;
            this.txt_DecelTime.Text = "0.1";
            this.txt_DecelTime.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_DecelTime.Watermark = "";
            // 
            // lbl_SCurveTime
            // 
            this.lbl_SCurveTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_SCurveTime.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_SCurveTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_SCurveTime.Location = new System.Drawing.Point(12, 197);
            this.lbl_SCurveTime.Name = "lbl_SCurveTime";
            this.lbl_SCurveTime.Size = new System.Drawing.Size(116, 34);
            this.lbl_SCurveTime.TabIndex = 8;
            this.lbl_SCurveTime.Text = "S 段时间：";
            this.lbl_SCurveTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_SCurveTime
            // 
            this.txt_SCurveTime.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_SCurveTime.DoubleValue = 0.05D;
            this.txt_SCurveTime.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_SCurveTime.Location = new System.Drawing.Point(130, 197);
            this.txt_SCurveTime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_SCurveTime.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_SCurveTime.Name = "txt_SCurveTime";
            this.txt_SCurveTime.Padding = new System.Windows.Forms.Padding(5);
            this.txt_SCurveTime.ShowText = false;
            this.txt_SCurveTime.Size = new System.Drawing.Size(114, 34);
            this.txt_SCurveTime.TabIndex = 9;
            this.txt_SCurveTime.Text = "0.05";
            this.txt_SCurveTime.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_SCurveTime.Watermark = "";
            // 
            // lbl_StopSpeed
            // 
            this.lbl_StopSpeed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_StopSpeed.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_StopSpeed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_StopSpeed.Location = new System.Drawing.Point(12, 238);
            this.lbl_StopSpeed.Name = "lbl_StopSpeed";
            this.lbl_StopSpeed.Size = new System.Drawing.Size(116, 34);
            this.lbl_StopSpeed.TabIndex = 10;
            this.lbl_StopSpeed.Text = "停止速度：";
            this.lbl_StopSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_StopSpeed
            // 
            this.txt_StopSpeed.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_StopSpeed.DoubleValue = 200D;
            this.txt_StopSpeed.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_StopSpeed.IntValue = 200;
            this.txt_StopSpeed.Location = new System.Drawing.Point(130, 238);
            this.txt_StopSpeed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_StopSpeed.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_StopSpeed.Name = "txt_StopSpeed";
            this.txt_StopSpeed.Padding = new System.Windows.Forms.Padding(5);
            this.txt_StopSpeed.ShowText = false;
            this.txt_StopSpeed.Size = new System.Drawing.Size(114, 34);
            this.txt_StopSpeed.TabIndex = 11;
            this.txt_StopSpeed.Text = "200";
            this.txt_StopSpeed.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_StopSpeed.Watermark = "";
            // 
            // grp_SpeedProfile
            // 
            this.grp_SpeedProfile.Controls.Add(this.rad_SCurve);
            this.grp_SpeedProfile.Controls.Add(this.rad_TCurve);
            this.grp_SpeedProfile.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_SpeedProfile.Location = new System.Drawing.Point(8, 299);
            this.grp_SpeedProfile.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_SpeedProfile.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_SpeedProfile.Name = "grp_SpeedProfile";
            this.grp_SpeedProfile.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_SpeedProfile.Size = new System.Drawing.Size(258, 110);
            this.grp_SpeedProfile.TabIndex = 1;
            this.grp_SpeedProfile.Text = "速度控制方式";
            this.grp_SpeedProfile.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rad_SCurve
            // 
            this.rad_SCurve.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.rad_SCurve.Checked = true;
            this.rad_SCurve.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rad_SCurve.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.rad_SCurve.Location = new System.Drawing.Point(20, 48);
            this.rad_SCurve.MinimumSize = new System.Drawing.Size(1, 1);
            this.rad_SCurve.Name = "rad_SCurve";
            this.rad_SCurve.Size = new System.Drawing.Size(90, 34);
            this.rad_SCurve.TabIndex = 0;
            this.rad_SCurve.Text = "S 型";
            // 
            // rad_TCurve
            // 
            this.rad_TCurve.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.rad_TCurve.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rad_TCurve.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.rad_TCurve.Location = new System.Drawing.Point(145, 48);
            this.rad_TCurve.MinimumSize = new System.Drawing.Size(1, 1);
            this.rad_TCurve.Name = "rad_TCurve";
            this.rad_TCurve.Size = new System.Drawing.Size(90, 34);
            this.rad_TCurve.TabIndex = 1;
            this.rad_TCurve.Text = "T 型";
            // 
            // grp_Interpolation
            // 
            this.grp_Interpolation.Controls.Add(this.lbl_InterpolateX);
            this.grp_Interpolation.Controls.Add(this.txt_InterpolateX);
            this.grp_Interpolation.Controls.Add(this.lbl_InterpolateY);
            this.grp_Interpolation.Controls.Add(this.txt_InterpolateY);
            this.grp_Interpolation.Controls.Add(this.lbl_InterpolateZ);
            this.grp_Interpolation.Controls.Add(this.txt_InterpolateZ);
            this.grp_Interpolation.Controls.Add(this.btn_Linear);
            this.grp_Interpolation.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_Interpolation.Location = new System.Drawing.Point(8, 417);
            this.grp_Interpolation.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_Interpolation.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_Interpolation.Name = "grp_Interpolation";
            this.grp_Interpolation.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_Interpolation.Size = new System.Drawing.Size(258, 225);
            this.grp_Interpolation.TabIndex = 2;
            this.grp_Interpolation.Text = "插补测试";
            this.grp_Interpolation.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_InterpolateX
            // 
            this.lbl_InterpolateX.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_InterpolateX.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_InterpolateX.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_InterpolateX.Location = new System.Drawing.Point(12, 32);
            this.lbl_InterpolateX.Name = "lbl_InterpolateX";
            this.lbl_InterpolateX.Size = new System.Drawing.Size(112, 34);
            this.lbl_InterpolateX.TabIndex = 0;
            this.lbl_InterpolateX.Text = "X  轴：";
            this.lbl_InterpolateX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_InterpolateX
            // 
            this.txt_InterpolateX.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_InterpolateX.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_InterpolateX.Location = new System.Drawing.Point(130, 32);
            this.txt_InterpolateX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_InterpolateX.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_InterpolateX.Name = "txt_InterpolateX";
            this.txt_InterpolateX.Padding = new System.Windows.Forms.Padding(5);
            this.txt_InterpolateX.ShowText = false;
            this.txt_InterpolateX.Size = new System.Drawing.Size(114, 34);
            this.txt_InterpolateX.TabIndex = 1;
            this.txt_InterpolateX.Text = "0";
            this.txt_InterpolateX.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_InterpolateX.Watermark = "";
            // 
            // lbl_InterpolateY
            // 
            this.lbl_InterpolateY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_InterpolateY.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_InterpolateY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_InterpolateY.Location = new System.Drawing.Point(12, 72);
            this.lbl_InterpolateY.Name = "lbl_InterpolateY";
            this.lbl_InterpolateY.Size = new System.Drawing.Size(112, 34);
            this.lbl_InterpolateY.TabIndex = 2;
            this.lbl_InterpolateY.Text = "Y  轴：";
            this.lbl_InterpolateY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_InterpolateY
            // 
            this.txt_InterpolateY.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_InterpolateY.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_InterpolateY.Location = new System.Drawing.Point(130, 72);
            this.txt_InterpolateY.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_InterpolateY.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_InterpolateY.Name = "txt_InterpolateY";
            this.txt_InterpolateY.Padding = new System.Windows.Forms.Padding(5);
            this.txt_InterpolateY.ShowText = false;
            this.txt_InterpolateY.Size = new System.Drawing.Size(114, 34);
            this.txt_InterpolateY.TabIndex = 3;
            this.txt_InterpolateY.Text = "0";
            this.txt_InterpolateY.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_InterpolateY.Watermark = "";
            // 
            // lbl_InterpolateZ
            // 
            this.lbl_InterpolateZ.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_InterpolateZ.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_InterpolateZ.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_InterpolateZ.Location = new System.Drawing.Point(12, 112);
            this.lbl_InterpolateZ.Name = "lbl_InterpolateZ";
            this.lbl_InterpolateZ.Size = new System.Drawing.Size(112, 34);
            this.lbl_InterpolateZ.TabIndex = 4;
            this.lbl_InterpolateZ.Text = "Z  轴：";
            this.lbl_InterpolateZ.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_InterpolateZ
            // 
            this.txt_InterpolateZ.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_InterpolateZ.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_InterpolateZ.Location = new System.Drawing.Point(130, 112);
            this.txt_InterpolateZ.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_InterpolateZ.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_InterpolateZ.Name = "txt_InterpolateZ";
            this.txt_InterpolateZ.Padding = new System.Windows.Forms.Padding(5);
            this.txt_InterpolateZ.ShowText = false;
            this.txt_InterpolateZ.Size = new System.Drawing.Size(114, 34);
            this.txt_InterpolateZ.TabIndex = 5;
            this.txt_InterpolateZ.Text = "0";
            this.txt_InterpolateZ.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_InterpolateZ.Watermark = "";
            // 
            // btn_Linear
            // 
            this.btn_Linear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Linear.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_Linear.Location = new System.Drawing.Point(70, 161);
            this.btn_Linear.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Linear.Name = "btn_Linear";
            this.btn_Linear.Size = new System.Drawing.Size(111, 50);
            this.btn_Linear.TabIndex = 6;
            this.btn_Linear.Text = "直线插补";
            this.btn_Linear.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Linear.Click += new System.EventHandler(this.btn_Linear_Click);
            // 
            // grp_Manual
            // 
            this.grp_Manual.Controls.Add(this.btn_JogYPlus);
            this.grp_Manual.Controls.Add(this.btn_JogZPlus);
            this.grp_Manual.Controls.Add(this.btn_JogXMinus);
            this.grp_Manual.Controls.Add(this.btn_Stop);
            this.grp_Manual.Controls.Add(this.btn_JogXPlus);
            this.grp_Manual.Controls.Add(this.btn_EmergencyStop);
            this.grp_Manual.Controls.Add(this.btn_JogYMinus);
            this.grp_Manual.Controls.Add(this.btn_JogZMinus);
            this.grp_Manual.Controls.Add(this.btn_RotateLeft);
            this.grp_Manual.Controls.Add(this.btn_RotateRight);
            this.grp_Manual.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_Manual.Location = new System.Drawing.Point(274, 3);
            this.grp_Manual.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_Manual.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_Manual.Name = "grp_Manual";
            this.grp_Manual.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_Manual.Size = new System.Drawing.Size(355, 332);
            this.grp_Manual.TabIndex = 3;
            this.grp_Manual.Text = "手动控制";
            this.grp_Manual.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_JogYPlus
            // 
            this.btn_JogYPlus.AccessibleName = "Y 轴正向";
            this.btn_JogYPlus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btn_JogYPlus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_JogYPlus.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_JogYPlus.Image = global::VisionMotionPlatform.Properties.Resources.ArrowUp;
            this.btn_JogYPlus.Location = new System.Drawing.Point(143, 31);
            this.btn_JogYPlus.Name = "btn_JogYPlus";
            this.btn_JogYPlus.Size = new System.Drawing.Size(69, 63);
            this.btn_JogYPlus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_JogYPlus.TabIndex = 0;
            this.btn_JogYPlus.TabStop = false;
            this.btn_JogYPlus.Tag = "1,1";
            this.btn_JogYPlus.Text = null;
            this.btn_JogYPlus.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseDown);
            this.btn_JogYPlus.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseUp);
            // 
            // btn_JogZPlus
            // 
            this.btn_JogZPlus.AccessibleName = "Z 轴正向";
            this.btn_JogZPlus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btn_JogZPlus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_JogZPlus.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_JogZPlus.Image = global::VisionMotionPlatform.Properties.Resources.向上箭头粗小;
            this.btn_JogZPlus.Location = new System.Drawing.Point(235, 31);
            this.btn_JogZPlus.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_JogZPlus.Name = "btn_JogZPlus";
            this.btn_JogZPlus.Size = new System.Drawing.Size(69, 63);
            this.btn_JogZPlus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_JogZPlus.TabIndex = 1;
            this.btn_JogZPlus.TabStop = false;
            this.btn_JogZPlus.Tag = "2,1";
            this.btn_JogZPlus.Text = null;
            this.btn_JogZPlus.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseDown);
            this.btn_JogZPlus.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseUp);
            // 
            // btn_JogXMinus
            // 
            this.btn_JogXMinus.AccessibleName = "X 轴负向";
            this.btn_JogXMinus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btn_JogXMinus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_JogXMinus.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_JogXMinus.Image = global::VisionMotionPlatform.Properties.Resources.左箭头_3;
            this.btn_JogXMinus.Location = new System.Drawing.Point(51, 107);
            this.btn_JogXMinus.Name = "btn_JogXMinus";
            this.btn_JogXMinus.Size = new System.Drawing.Size(69, 63);
            this.btn_JogXMinus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_JogXMinus.TabIndex = 2;
            this.btn_JogXMinus.TabStop = false;
            this.btn_JogXMinus.Tag = "0,0";
            this.btn_JogXMinus.Text = null;
            this.btn_JogXMinus.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseDown);
            this.btn_JogXMinus.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseUp);
            // 
            // btn_Stop
            // 
            this.btn_Stop.AccessibleName = "停止";
            this.btn_Stop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btn_Stop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Stop.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_Stop.Image = global::VisionMotionPlatform.Properties.Resources.StopAxis;
            this.btn_Stop.Location = new System.Drawing.Point(143, 107);
            this.btn_Stop.Name = "btn_Stop";
            this.btn_Stop.Size = new System.Drawing.Size(69, 63);
            this.btn_Stop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_Stop.TabIndex = 3;
            this.btn_Stop.TabStop = false;
            this.btn_Stop.Text = null;
            this.btn_Stop.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // btn_JogXPlus
            // 
            this.btn_JogXPlus.AccessibleName = "X 轴正向";
            this.btn_JogXPlus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btn_JogXPlus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_JogXPlus.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_JogXPlus.Image = global::VisionMotionPlatform.Properties.Resources.NextStep;
            this.btn_JogXPlus.Location = new System.Drawing.Point(235, 107);
            this.btn_JogXPlus.Name = "btn_JogXPlus";
            this.btn_JogXPlus.Size = new System.Drawing.Size(69, 63);
            this.btn_JogXPlus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_JogXPlus.TabIndex = 4;
            this.btn_JogXPlus.TabStop = false;
            this.btn_JogXPlus.Tag = "0,1";
            this.btn_JogXPlus.Text = null;
            this.btn_JogXPlus.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseDown);
            this.btn_JogXPlus.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseUp);
            // 
            // btn_EmergencyStop
            // 
            this.btn_EmergencyStop.AccessibleName = "急停";
            this.btn_EmergencyStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btn_EmergencyStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_EmergencyStop.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_EmergencyStop.Image = global::VisionMotionPlatform.Properties.Resources.EmergencyStop;
            this.btn_EmergencyStop.Location = new System.Drawing.Point(51, 183);
            this.btn_EmergencyStop.Name = "btn_EmergencyStop";
            this.btn_EmergencyStop.Size = new System.Drawing.Size(69, 63);
            this.btn_EmergencyStop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_EmergencyStop.TabIndex = 5;
            this.btn_EmergencyStop.TabStop = false;
            this.btn_EmergencyStop.Text = null;
            this.btn_EmergencyStop.Click += new System.EventHandler(this.btn_EmergencyStop_Click);
            // 
            // btn_JogYMinus
            // 
            this.btn_JogYMinus.AccessibleName = "Y 轴负向";
            this.btn_JogYMinus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btn_JogYMinus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_JogYMinus.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_JogYMinus.Image = global::VisionMotionPlatform.Properties.Resources.DownStep;
            this.btn_JogYMinus.Location = new System.Drawing.Point(143, 183);
            this.btn_JogYMinus.Name = "btn_JogYMinus";
            this.btn_JogYMinus.Size = new System.Drawing.Size(69, 63);
            this.btn_JogYMinus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_JogYMinus.TabIndex = 6;
            this.btn_JogYMinus.TabStop = false;
            this.btn_JogYMinus.Tag = "1,0";
            this.btn_JogYMinus.Text = null;
            this.btn_JogYMinus.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseDown);
            this.btn_JogYMinus.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseUp);
            // 
            // btn_JogZMinus
            // 
            this.btn_JogZMinus.AccessibleName = "Z 轴负向";
            this.btn_JogZMinus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btn_JogZMinus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_JogZMinus.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_JogZMinus.Image = global::VisionMotionPlatform.Properties.Resources._向下箭头粗小;
            this.btn_JogZMinus.Location = new System.Drawing.Point(235, 183);
            this.btn_JogZMinus.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_JogZMinus.Name = "btn_JogZMinus";
            this.btn_JogZMinus.Size = new System.Drawing.Size(69, 63);
            this.btn_JogZMinus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_JogZMinus.TabIndex = 7;
            this.btn_JogZMinus.TabStop = false;
            this.btn_JogZMinus.Tag = "2,0";
            this.btn_JogZMinus.Text = null;
            this.btn_JogZMinus.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseDown);
            this.btn_JogZMinus.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseUp);
            // 
            // btn_RotateLeft
            // 
            this.btn_RotateLeft.AccessibleName = "逆时针旋转";
            this.btn_RotateLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btn_RotateLeft.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_RotateLeft.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_RotateLeft.Image = global::VisionMotionPlatform.Properties.Resources.RotateLeft;
            this.btn_RotateLeft.Location = new System.Drawing.Point(51, 259);
            this.btn_RotateLeft.Name = "btn_RotateLeft";
            this.btn_RotateLeft.Size = new System.Drawing.Size(69, 63);
            this.btn_RotateLeft.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_RotateLeft.TabIndex = 8;
            this.btn_RotateLeft.TabStop = false;
            this.btn_RotateLeft.Tag = "3,0";
            this.btn_RotateLeft.Text = null;
            this.btn_RotateLeft.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseDown);
            this.btn_RotateLeft.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseUp);
            // 
            // btn_RotateRight
            // 
            this.btn_RotateRight.AccessibleName = "顺时针旋转";
            this.btn_RotateRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btn_RotateRight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_RotateRight.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_RotateRight.Image = global::VisionMotionPlatform.Properties.Resources.RotateRight;
            this.btn_RotateRight.Location = new System.Drawing.Point(235, 259);
            this.btn_RotateRight.Name = "btn_RotateRight";
            this.btn_RotateRight.Size = new System.Drawing.Size(69, 63);
            this.btn_RotateRight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_RotateRight.TabIndex = 9;
            this.btn_RotateRight.TabStop = false;
            this.btn_RotateRight.Tag = "3,1";
            this.btn_RotateRight.Text = null;
            this.btn_RotateRight.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseDown);
            this.btn_RotateRight.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_JogYPlus_MouseUp);
            // 
            // grp_RecordedPositions
            // 
            this.grp_RecordedPositions.Controls.Add(this.btn_RecordPosition0);
            this.grp_RecordedPositions.Controls.Add(this.btn_RecordPosition1);
            this.grp_RecordedPositions.Controls.Add(this.btn_RecordPosition2);
            this.grp_RecordedPositions.Controls.Add(this.btn_RecordPosition3);
            this.grp_RecordedPositions.Controls.Add(this.btn_RecordPosition4);
            this.grp_RecordedPositions.Controls.Add(this.btn_RecordPosition5);
            this.grp_RecordedPositions.Controls.Add(this.btn_RecordPosition6);
            this.grp_RecordedPositions.Controls.Add(this.btn_RecordPosition7);
            this.grp_RecordedPositions.Controls.Add(this.btn_RecordPosition8);
            this.grp_RecordedPositions.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_RecordedPositions.Location = new System.Drawing.Point(274, 343);
            this.grp_RecordedPositions.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_RecordedPositions.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_RecordedPositions.Name = "grp_RecordedPositions";
            this.grp_RecordedPositions.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_RecordedPositions.Size = new System.Drawing.Size(355, 299);
            this.grp_RecordedPositions.TabIndex = 4;
            this.grp_RecordedPositions.Text = "记录机械手位置";
            this.grp_RecordedPositions.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_RecordPosition0
            // 
            this.btn_RecordPosition0.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_RecordPosition0.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_RecordPosition0.Location = new System.Drawing.Point(8, 32);
            this.btn_RecordPosition0.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_RecordPosition0.Name = "btn_RecordPosition0";
            this.btn_RecordPosition0.Size = new System.Drawing.Size(109, 82);
            this.btn_RecordPosition0.TabIndex = 0;
            this.btn_RecordPosition0.Tag = "0";
            this.btn_RecordPosition0.Text = "记录位置0";
            this.btn_RecordPosition0.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_RecordPosition0.Click += new System.EventHandler(this.btn_RecordPosition0_Click);
            // 
            // btn_RecordPosition1
            // 
            this.btn_RecordPosition1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_RecordPosition1.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_RecordPosition1.Location = new System.Drawing.Point(123, 32);
            this.btn_RecordPosition1.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_RecordPosition1.Name = "btn_RecordPosition1";
            this.btn_RecordPosition1.Size = new System.Drawing.Size(109, 82);
            this.btn_RecordPosition1.TabIndex = 1;
            this.btn_RecordPosition1.Tag = "1";
            this.btn_RecordPosition1.Text = "记录位置1";
            this.btn_RecordPosition1.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_RecordPosition1.Click += new System.EventHandler(this.btn_RecordPosition0_Click);
            // 
            // btn_RecordPosition2
            // 
            this.btn_RecordPosition2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_RecordPosition2.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_RecordPosition2.Location = new System.Drawing.Point(238, 32);
            this.btn_RecordPosition2.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_RecordPosition2.Name = "btn_RecordPosition2";
            this.btn_RecordPosition2.Size = new System.Drawing.Size(109, 82);
            this.btn_RecordPosition2.TabIndex = 2;
            this.btn_RecordPosition2.Tag = "2";
            this.btn_RecordPosition2.Text = "记录位置2";
            this.btn_RecordPosition2.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_RecordPosition2.Click += new System.EventHandler(this.btn_RecordPosition0_Click);
            // 
            // btn_RecordPosition3
            // 
            this.btn_RecordPosition3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_RecordPosition3.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_RecordPosition3.Location = new System.Drawing.Point(8, 120);
            this.btn_RecordPosition3.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_RecordPosition3.Name = "btn_RecordPosition3";
            this.btn_RecordPosition3.Size = new System.Drawing.Size(109, 82);
            this.btn_RecordPosition3.TabIndex = 3;
            this.btn_RecordPosition3.Tag = "3";
            this.btn_RecordPosition3.Text = "记录位置3";
            this.btn_RecordPosition3.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_RecordPosition3.Click += new System.EventHandler(this.btn_RecordPosition0_Click);
            // 
            // btn_RecordPosition4
            // 
            this.btn_RecordPosition4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_RecordPosition4.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_RecordPosition4.Location = new System.Drawing.Point(123, 120);
            this.btn_RecordPosition4.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_RecordPosition4.Name = "btn_RecordPosition4";
            this.btn_RecordPosition4.Size = new System.Drawing.Size(109, 82);
            this.btn_RecordPosition4.TabIndex = 4;
            this.btn_RecordPosition4.Tag = "4";
            this.btn_RecordPosition4.Text = "记录位置4";
            this.btn_RecordPosition4.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_RecordPosition4.Click += new System.EventHandler(this.btn_RecordPosition0_Click);
            // 
            // btn_RecordPosition5
            // 
            this.btn_RecordPosition5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_RecordPosition5.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_RecordPosition5.Location = new System.Drawing.Point(238, 120);
            this.btn_RecordPosition5.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_RecordPosition5.Name = "btn_RecordPosition5";
            this.btn_RecordPosition5.Size = new System.Drawing.Size(109, 82);
            this.btn_RecordPosition5.TabIndex = 5;
            this.btn_RecordPosition5.Tag = "5";
            this.btn_RecordPosition5.Text = "记录位置5";
            this.btn_RecordPosition5.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_RecordPosition5.Click += new System.EventHandler(this.btn_RecordPosition0_Click);
            // 
            // btn_RecordPosition6
            // 
            this.btn_RecordPosition6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_RecordPosition6.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_RecordPosition6.Location = new System.Drawing.Point(8, 208);
            this.btn_RecordPosition6.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_RecordPosition6.Name = "btn_RecordPosition6";
            this.btn_RecordPosition6.Size = new System.Drawing.Size(109, 82);
            this.btn_RecordPosition6.TabIndex = 6;
            this.btn_RecordPosition6.Tag = "6";
            this.btn_RecordPosition6.Text = "记录位置6";
            this.btn_RecordPosition6.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_RecordPosition6.Click += new System.EventHandler(this.btn_RecordPosition0_Click);
            // 
            // btn_RecordPosition7
            // 
            this.btn_RecordPosition7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_RecordPosition7.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_RecordPosition7.Location = new System.Drawing.Point(123, 208);
            this.btn_RecordPosition7.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_RecordPosition7.Name = "btn_RecordPosition7";
            this.btn_RecordPosition7.Size = new System.Drawing.Size(109, 82);
            this.btn_RecordPosition7.TabIndex = 7;
            this.btn_RecordPosition7.Tag = "7";
            this.btn_RecordPosition7.Text = "记录位置7";
            this.btn_RecordPosition7.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_RecordPosition7.Click += new System.EventHandler(this.btn_RecordPosition0_Click);
            // 
            // btn_RecordPosition8
            // 
            this.btn_RecordPosition8.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_RecordPosition8.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_RecordPosition8.Location = new System.Drawing.Point(238, 208);
            this.btn_RecordPosition8.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_RecordPosition8.Name = "btn_RecordPosition8";
            this.btn_RecordPosition8.Size = new System.Drawing.Size(109, 82);
            this.btn_RecordPosition8.TabIndex = 8;
            this.btn_RecordPosition8.Tag = "8";
            this.btn_RecordPosition8.Text = "记录位置8";
            this.btn_RecordPosition8.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_RecordPosition8.Click += new System.EventHandler(this.btn_RecordPosition0_Click);
            // 
            // grp_ControlSettings
            // 
            this.grp_ControlSettings.Controls.Add(this.chk_HomeX);
            this.grp_ControlSettings.Controls.Add(this.chk_HomeY);
            this.grp_ControlSettings.Controls.Add(this.chk_HomeZ);
            this.grp_ControlSettings.Controls.Add(this.grp_HomeSpeed);
            this.grp_ControlSettings.Controls.Add(this.grp_HomeDirection);
            this.grp_ControlSettings.Controls.Add(this.lbl_HomeMode);
            this.grp_ControlSettings.Controls.Add(this.cmb_HomeMode);
            this.grp_ControlSettings.Controls.Add(this.btn_Home);
            this.grp_ControlSettings.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_ControlSettings.Location = new System.Drawing.Point(637, 3);
            this.grp_ControlSettings.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_ControlSettings.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_ControlSettings.Name = "grp_ControlSettings";
            this.grp_ControlSettings.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_ControlSettings.Size = new System.Drawing.Size(370, 245);
            this.grp_ControlSettings.TabIndex = 5;
            this.grp_ControlSettings.Text = "控制设置";
            this.grp_ControlSettings.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chk_HomeX
            // 
            this.chk_HomeX.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.chk_HomeX.Checked = true;
            this.chk_HomeX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chk_HomeX.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.chk_HomeX.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.chk_HomeX.Location = new System.Drawing.Point(20, 33);
            this.chk_HomeX.MinimumSize = new System.Drawing.Size(1, 1);
            this.chk_HomeX.Name = "chk_HomeX";
            this.chk_HomeX.Size = new System.Drawing.Size(90, 30);
            this.chk_HomeX.TabIndex = 0;
            this.chk_HomeX.Text = "X轴";
            // 
            // chk_HomeY
            // 
            this.chk_HomeY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.chk_HomeY.Checked = true;
            this.chk_HomeY.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chk_HomeY.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.chk_HomeY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.chk_HomeY.Location = new System.Drawing.Point(146, 33);
            this.chk_HomeY.MinimumSize = new System.Drawing.Size(1, 1);
            this.chk_HomeY.Name = "chk_HomeY";
            this.chk_HomeY.Size = new System.Drawing.Size(90, 30);
            this.chk_HomeY.TabIndex = 1;
            this.chk_HomeY.Text = "Y轴";
            // 
            // chk_HomeZ
            // 
            this.chk_HomeZ.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.chk_HomeZ.Checked = true;
            this.chk_HomeZ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chk_HomeZ.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.chk_HomeZ.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.chk_HomeZ.Location = new System.Drawing.Point(272, 33);
            this.chk_HomeZ.MinimumSize = new System.Drawing.Size(1, 1);
            this.chk_HomeZ.Name = "chk_HomeZ";
            this.chk_HomeZ.Size = new System.Drawing.Size(90, 30);
            this.chk_HomeZ.TabIndex = 2;
            this.chk_HomeZ.Text = "Z轴";
            // 
            // grp_HomeSpeed
            // 
            this.grp_HomeSpeed.Controls.Add(this.rad_HomeSlow);
            this.grp_HomeSpeed.Controls.Add(this.rad_HomeFast);
            this.grp_HomeSpeed.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_HomeSpeed.Location = new System.Drawing.Point(8, 68);
            this.grp_HomeSpeed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_HomeSpeed.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_HomeSpeed.Name = "grp_HomeSpeed";
            this.grp_HomeSpeed.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_HomeSpeed.Size = new System.Drawing.Size(166, 68);
            this.grp_HomeSpeed.TabIndex = 3;
            this.grp_HomeSpeed.Text = "回原速度";
            this.grp_HomeSpeed.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rad_HomeSlow
            // 
            this.rad_HomeSlow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.rad_HomeSlow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rad_HomeSlow.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.rad_HomeSlow.Location = new System.Drawing.Point(10, 29);
            this.rad_HomeSlow.MinimumSize = new System.Drawing.Size(1, 1);
            this.rad_HomeSlow.Name = "rad_HomeSlow";
            this.rad_HomeSlow.Size = new System.Drawing.Size(62, 30);
            this.rad_HomeSlow.TabIndex = 0;
            this.rad_HomeSlow.Text = "低";
            // 
            // rad_HomeFast
            // 
            this.rad_HomeFast.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.rad_HomeFast.Checked = true;
            this.rad_HomeFast.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rad_HomeFast.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.rad_HomeFast.Location = new System.Drawing.Point(88, 29);
            this.rad_HomeFast.MinimumSize = new System.Drawing.Size(1, 1);
            this.rad_HomeFast.Name = "rad_HomeFast";
            this.rad_HomeFast.Size = new System.Drawing.Size(65, 30);
            this.rad_HomeFast.TabIndex = 1;
            this.rad_HomeFast.Text = "高";
            // 
            // grp_HomeDirection
            // 
            this.grp_HomeDirection.Controls.Add(this.rad_HomePositive);
            this.grp_HomeDirection.Controls.Add(this.rad_HomeNegative);
            this.grp_HomeDirection.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_HomeDirection.Location = new System.Drawing.Point(182, 68);
            this.grp_HomeDirection.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_HomeDirection.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_HomeDirection.Name = "grp_HomeDirection";
            this.grp_HomeDirection.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_HomeDirection.Size = new System.Drawing.Size(180, 68);
            this.grp_HomeDirection.TabIndex = 4;
            this.grp_HomeDirection.Text = "回原方向";
            this.grp_HomeDirection.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rad_HomePositive
            // 
            this.rad_HomePositive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.rad_HomePositive.Checked = true;
            this.rad_HomePositive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rad_HomePositive.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.rad_HomePositive.Location = new System.Drawing.Point(9, 29);
            this.rad_HomePositive.MinimumSize = new System.Drawing.Size(1, 1);
            this.rad_HomePositive.Name = "rad_HomePositive";
            this.rad_HomePositive.Size = new System.Drawing.Size(76, 30);
            this.rad_HomePositive.TabIndex = 0;
            this.rad_HomePositive.Text = "正向";
            // 
            // rad_HomeNegative
            // 
            this.rad_HomeNegative.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.rad_HomeNegative.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rad_HomeNegative.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.rad_HomeNegative.Location = new System.Drawing.Point(95, 29);
            this.rad_HomeNegative.MinimumSize = new System.Drawing.Size(1, 1);
            this.rad_HomeNegative.Name = "rad_HomeNegative";
            this.rad_HomeNegative.Size = new System.Drawing.Size(76, 30);
            this.rad_HomeNegative.TabIndex = 1;
            this.rad_HomeNegative.Text = "负向";
            // 
            // lbl_HomeMode
            // 
            this.lbl_HomeMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_HomeMode.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_HomeMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_HomeMode.Location = new System.Drawing.Point(12, 144);
            this.lbl_HomeMode.Name = "lbl_HomeMode";
            this.lbl_HomeMode.Size = new System.Drawing.Size(124, 35);
            this.lbl_HomeMode.TabIndex = 5;
            this.lbl_HomeMode.Text = "回原点模式：";
            this.lbl_HomeMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmb_HomeMode
            // 
            this.cmb_HomeMode.DataSource = null;
            this.cmb_HomeMode.FillColor = System.Drawing.Color.White;
            this.cmb_HomeMode.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.cmb_HomeMode.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.cmb_HomeMode.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cmb_HomeMode.Location = new System.Drawing.Point(140, 144);
            this.cmb_HomeMode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_HomeMode.MinimumSize = new System.Drawing.Size(63, 0);
            this.cmb_HomeMode.Name = "cmb_HomeMode";
            this.cmb_HomeMode.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cmb_HomeMode.Size = new System.Drawing.Size(220, 35);
            this.cmb_HomeMode.SymbolSize = 24;
            this.cmb_HomeMode.TabIndex = 6;
            this.cmb_HomeMode.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmb_HomeMode.Watermark = "";
            // 
            // btn_Home
            // 
            this.btn_Home.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Home.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_Home.Location = new System.Drawing.Point(10, 188);
            this.btn_Home.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Home.Name = "btn_Home";
            this.btn_Home.Size = new System.Drawing.Size(350, 46);
            this.btn_Home.TabIndex = 7;
            this.btn_Home.Text = "回原点";
            this.btn_Home.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Home.Click += new System.EventHandler(this.btn_Home_Click);
            // 
            // grp_OnlineMotion
            // 
            this.grp_OnlineMotion.Controls.Add(this.btn_AbsoluteX);
            this.grp_OnlineMotion.Controls.Add(this.txt_AbsoluteX);
            this.grp_OnlineMotion.Controls.Add(this.btn_ChangeSpeedX);
            this.grp_OnlineMotion.Controls.Add(this.txt_ChangeSpeedX);
            this.grp_OnlineMotion.Controls.Add(this.btn_ChangePositionX);
            this.grp_OnlineMotion.Controls.Add(this.txt_ChangePositionX);
            this.grp_OnlineMotion.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_OnlineMotion.Location = new System.Drawing.Point(637, 256);
            this.grp_OnlineMotion.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_OnlineMotion.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_OnlineMotion.Name = "grp_OnlineMotion";
            this.grp_OnlineMotion.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_OnlineMotion.Size = new System.Drawing.Size(370, 204);
            this.grp_OnlineMotion.TabIndex = 6;
            this.grp_OnlineMotion.Text = "测试在线变速，在线变位";
            this.grp_OnlineMotion.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_AbsoluteX
            // 
            this.btn_AbsoluteX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AbsoluteX.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_AbsoluteX.Location = new System.Drawing.Point(10, 34);
            this.btn_AbsoluteX.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_AbsoluteX.Name = "btn_AbsoluteX";
            this.btn_AbsoluteX.Size = new System.Drawing.Size(194, 44);
            this.btn_AbsoluteX.TabIndex = 0;
            this.btn_AbsoluteX.Text = "去绝对位置：";
            this.btn_AbsoluteX.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_AbsoluteX.Click += new System.EventHandler(this.btn_AbsoluteX_Click);
            // 
            // txt_AbsoluteX
            // 
            this.txt_AbsoluteX.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_AbsoluteX.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_AbsoluteX.Location = new System.Drawing.Point(212, 34);
            this.txt_AbsoluteX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_AbsoluteX.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_AbsoluteX.Name = "txt_AbsoluteX";
            this.txt_AbsoluteX.Padding = new System.Windows.Forms.Padding(5);
            this.txt_AbsoluteX.ShowText = false;
            this.txt_AbsoluteX.Size = new System.Drawing.Size(148, 44);
            this.txt_AbsoluteX.TabIndex = 1;
            this.txt_AbsoluteX.Text = "0";
            this.txt_AbsoluteX.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_AbsoluteX.Watermark = "";
            // 
            // btn_ChangeSpeedX
            // 
            this.btn_ChangeSpeedX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ChangeSpeedX.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_ChangeSpeedX.Location = new System.Drawing.Point(10, 89);
            this.btn_ChangeSpeedX.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_ChangeSpeedX.Name = "btn_ChangeSpeedX";
            this.btn_ChangeSpeedX.Size = new System.Drawing.Size(194, 44);
            this.btn_ChangeSpeedX.TabIndex = 2;
            this.btn_ChangeSpeedX.Text = "在线变速：";
            this.btn_ChangeSpeedX.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_ChangeSpeedX.Click += new System.EventHandler(this.btn_ChangeSpeedX_Click);
            // 
            // txt_ChangeSpeedX
            // 
            this.txt_ChangeSpeedX.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_ChangeSpeedX.DoubleValue = 500D;
            this.txt_ChangeSpeedX.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_ChangeSpeedX.IntValue = 500;
            this.txt_ChangeSpeedX.Location = new System.Drawing.Point(212, 89);
            this.txt_ChangeSpeedX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_ChangeSpeedX.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_ChangeSpeedX.Name = "txt_ChangeSpeedX";
            this.txt_ChangeSpeedX.Padding = new System.Windows.Forms.Padding(5);
            this.txt_ChangeSpeedX.ShowText = false;
            this.txt_ChangeSpeedX.Size = new System.Drawing.Size(148, 44);
            this.txt_ChangeSpeedX.TabIndex = 3;
            this.txt_ChangeSpeedX.Text = "500";
            this.txt_ChangeSpeedX.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_ChangeSpeedX.Watermark = "";
            // 
            // btn_ChangePositionX
            // 
            this.btn_ChangePositionX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ChangePositionX.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_ChangePositionX.Location = new System.Drawing.Point(10, 144);
            this.btn_ChangePositionX.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_ChangePositionX.Name = "btn_ChangePositionX";
            this.btn_ChangePositionX.Size = new System.Drawing.Size(194, 44);
            this.btn_ChangePositionX.TabIndex = 4;
            this.btn_ChangePositionX.Text = "在线换位：";
            this.btn_ChangePositionX.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_ChangePositionX.Click += new System.EventHandler(this.btn_ChangePositionX_Click);
            // 
            // txt_ChangePositionX
            // 
            this.txt_ChangePositionX.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_ChangePositionX.DoubleValue = 10000D;
            this.txt_ChangePositionX.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_ChangePositionX.IntValue = 10000;
            this.txt_ChangePositionX.Location = new System.Drawing.Point(212, 144);
            this.txt_ChangePositionX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_ChangePositionX.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_ChangePositionX.Name = "txt_ChangePositionX";
            this.txt_ChangePositionX.Padding = new System.Windows.Forms.Padding(5);
            this.txt_ChangePositionX.ShowText = false;
            this.txt_ChangePositionX.Size = new System.Drawing.Size(148, 44);
            this.txt_ChangePositionX.TabIndex = 5;
            this.txt_ChangePositionX.Text = "10000";
            this.txt_ChangePositionX.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_ChangePositionX.Watermark = "";
            // 
            // grp_Offsets
            // 
            this.grp_Offsets.Controls.Add(this.lbl_OffsetX);
            this.grp_Offsets.Controls.Add(this.txt_OffsetX);
            this.grp_Offsets.Controls.Add(this.lbl_OffsetY);
            this.grp_Offsets.Controls.Add(this.txt_OffsetY);
            this.grp_Offsets.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_Offsets.Location = new System.Drawing.Point(637, 468);
            this.grp_Offsets.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_Offsets.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_Offsets.Name = "grp_Offsets";
            this.grp_Offsets.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_Offsets.Size = new System.Drawing.Size(370, 174);
            this.grp_Offsets.TabIndex = 7;
            this.grp_Offsets.Text = "偏移量设置";
            this.grp_Offsets.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_OffsetX
            // 
            this.lbl_OffsetX.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_OffsetX.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_OffsetX.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_OffsetX.Location = new System.Drawing.Point(28, 45);
            this.lbl_OffsetX.Name = "lbl_OffsetX";
            this.lbl_OffsetX.Size = new System.Drawing.Size(136, 36);
            this.lbl_OffsetX.TabIndex = 0;
            this.lbl_OffsetX.Text = "X轴偏移量：";
            this.lbl_OffsetX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_OffsetX
            // 
            this.txt_OffsetX.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_OffsetX.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_OffsetX.Location = new System.Drawing.Point(174, 45);
            this.txt_OffsetX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_OffsetX.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_OffsetX.Name = "txt_OffsetX";
            this.txt_OffsetX.Padding = new System.Windows.Forms.Padding(5);
            this.txt_OffsetX.ShowText = false;
            this.txt_OffsetX.Size = new System.Drawing.Size(168, 36);
            this.txt_OffsetX.TabIndex = 1;
            this.txt_OffsetX.Text = "0";
            this.txt_OffsetX.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_OffsetX.Watermark = "";
            // 
            // lbl_OffsetY
            // 
            this.lbl_OffsetY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_OffsetY.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_OffsetY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_OffsetY.Location = new System.Drawing.Point(28, 98);
            this.lbl_OffsetY.Name = "lbl_OffsetY";
            this.lbl_OffsetY.Size = new System.Drawing.Size(136, 36);
            this.lbl_OffsetY.TabIndex = 2;
            this.lbl_OffsetY.Text = "Y轴偏移量：";
            this.lbl_OffsetY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_OffsetY
            // 
            this.txt_OffsetY.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_OffsetY.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_OffsetY.Location = new System.Drawing.Point(174, 98);
            this.txt_OffsetY.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_OffsetY.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_OffsetY.Name = "txt_OffsetY";
            this.txt_OffsetY.Padding = new System.Windows.Forms.Padding(5);
            this.txt_OffsetY.ShowText = false;
            this.txt_OffsetY.Size = new System.Drawing.Size(168, 36);
            this.txt_OffsetY.TabIndex = 3;
            this.txt_OffsetY.Text = "0";
            this.txt_OffsetY.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_OffsetY.Watermark = "";
            // 
            // pnl_MotionBackground
            // 
            this.pnl_MotionBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_MotionBackground.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_MotionBackground.Location = new System.Drawing.Point(0, 0);
            this.pnl_MotionBackground.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_MotionBackground.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_MotionBackground.Name = "pnl_MotionBackground";
            this.pnl_MotionBackground.Size = new System.Drawing.Size(1019, 649);
            this.pnl_MotionBackground.TabIndex = 8;
            this.pnl_MotionBackground.Text = null;
            this.pnl_MotionBackground.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tp_HandEyeCalibration
            // 
            this.tp_HandEyeCalibration.Controls.Add(this.pnl_HandEyeCalibration);
            this.tp_HandEyeCalibration.Location = new System.Drawing.Point(0, 40);
            this.tp_HandEyeCalibration.Name = "tp_HandEyeCalibration";
            this.tp_HandEyeCalibration.Size = new System.Drawing.Size(200, 60);
            this.tp_HandEyeCalibration.TabIndex = 1;
            this.tp_HandEyeCalibration.Text = "手眼标定";
            this.tp_HandEyeCalibration.UseVisualStyleBackColor = true;
            // 
            // pnl_HandEyeCalibration
            // 
            this.pnl_HandEyeCalibration.Controls.Add(this.grp_Calibration);
            this.pnl_HandEyeCalibration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_HandEyeCalibration.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_HandEyeCalibration.Location = new System.Drawing.Point(0, 0);
            this.pnl_HandEyeCalibration.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_HandEyeCalibration.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_HandEyeCalibration.Name = "pnl_HandEyeCalibration";
            this.pnl_HandEyeCalibration.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.pnl_HandEyeCalibration.Size = new System.Drawing.Size(200, 60);
            this.pnl_HandEyeCalibration.StyleCustomMode = true;
            this.pnl_HandEyeCalibration.TabIndex = 1;
            this.pnl_HandEyeCalibration.Text = null;
            this.pnl_HandEyeCalibration.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grp_Calibration
            // 
            this.grp_Calibration.Controls.Add(this.btn_CameraPosition);
            this.grp_Calibration.Controls.Add(this.pic_CalibrationStep0);
            this.grp_Calibration.Controls.Add(this.btn_Capture);
            this.grp_Calibration.Controls.Add(this.pic_CalibrationStep1);
            this.grp_Calibration.Controls.Add(this.btn_ExtractPoints);
            this.grp_Calibration.Controls.Add(this.pic_CalibrationStep2);
            this.grp_Calibration.Controls.Add(this.btn_Calibrate);
            this.grp_Calibration.Controls.Add(this.pic_CalibrationStep3);
            this.grp_Calibration.Controls.Add(this.btn_SaveCalibration);
            this.grp_Calibration.Controls.Add(this.pnl_CalibrationBlur);
            this.grp_Calibration.Controls.Add(this.pnl_CalibrationThreshold);
            this.grp_Calibration.Controls.Add(this.pnl_CalibrationMaxArea);
            this.grp_Calibration.Controls.Add(this.pnl_CalibrationMinArea);
            this.grp_Calibration.Controls.Add(this.pnl_PixelPoints);
            this.grp_Calibration.Controls.Add(this.grp_RobotPoints);
            this.grp_Calibration.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_Calibration.Location = new System.Drawing.Point(0, 0);
            this.grp_Calibration.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_Calibration.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_Calibration.Name = "grp_Calibration";
            this.grp_Calibration.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_Calibration.Size = new System.Drawing.Size(1015, 646);
            this.grp_Calibration.TabIndex = 0;
            this.grp_Calibration.Text = "图像处理区域(像素坐标记录)";
            this.grp_Calibration.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_CameraPosition
            // 
            this.btn_CameraPosition.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_CameraPosition.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_CameraPosition.Location = new System.Drawing.Point(10, 37);
            this.btn_CameraPosition.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_CameraPosition.Name = "btn_CameraPosition";
            this.btn_CameraPosition.Size = new System.Drawing.Size(176, 79);
            this.btn_CameraPosition.TabIndex = 0;
            this.btn_CameraPosition.Text = "运动到拍照位置";
            this.btn_CameraPosition.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_CameraPosition.Click += new System.EventHandler(this.btn_CameraPosition_Click);
            // 
            // pic_CalibrationStep0
            // 
            this.pic_CalibrationStep0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.pic_CalibrationStep0.Image = global::VisionMotionPlatform.Properties.Resources.DownStep;
            this.pic_CalibrationStep0.Location = new System.Drawing.Point(71, 124);
            this.pic_CalibrationStep0.Name = "pic_CalibrationStep0";
            this.pic_CalibrationStep0.Size = new System.Drawing.Size(54, 32);
            this.pic_CalibrationStep0.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_CalibrationStep0.TabIndex = 1;
            this.pic_CalibrationStep0.TabStop = false;
            // 
            // btn_Capture
            // 
            this.btn_Capture.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Capture.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_Capture.Location = new System.Drawing.Point(10, 164);
            this.btn_Capture.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Capture.Name = "btn_Capture";
            this.btn_Capture.Size = new System.Drawing.Size(176, 79);
            this.btn_Capture.TabIndex = 2;
            this.btn_Capture.Text = "点击抓图";
            this.btn_Capture.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Capture.Click += new System.EventHandler(this.btn_Capture_Click);
            // 
            // pic_CalibrationStep1
            // 
            this.pic_CalibrationStep1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.pic_CalibrationStep1.Image = global::VisionMotionPlatform.Properties.Resources.DownStep;
            this.pic_CalibrationStep1.Location = new System.Drawing.Point(71, 251);
            this.pic_CalibrationStep1.Name = "pic_CalibrationStep1";
            this.pic_CalibrationStep1.Size = new System.Drawing.Size(54, 32);
            this.pic_CalibrationStep1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_CalibrationStep1.TabIndex = 3;
            this.pic_CalibrationStep1.TabStop = false;
            // 
            // btn_ExtractPoints
            // 
            this.btn_ExtractPoints.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ExtractPoints.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_ExtractPoints.Location = new System.Drawing.Point(10, 291);
            this.btn_ExtractPoints.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_ExtractPoints.Name = "btn_ExtractPoints";
            this.btn_ExtractPoints.Size = new System.Drawing.Size(176, 79);
            this.btn_ExtractPoints.TabIndex = 4;
            this.btn_ExtractPoints.Text = "提取九点坐标";
            this.btn_ExtractPoints.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_ExtractPoints.Click += new System.EventHandler(this.btn_ExtractPoints_Click);
            // 
            // pic_CalibrationStep2
            // 
            this.pic_CalibrationStep2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.pic_CalibrationStep2.Image = global::VisionMotionPlatform.Properties.Resources.DownStep;
            this.pic_CalibrationStep2.Location = new System.Drawing.Point(71, 378);
            this.pic_CalibrationStep2.Name = "pic_CalibrationStep2";
            this.pic_CalibrationStep2.Size = new System.Drawing.Size(54, 32);
            this.pic_CalibrationStep2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_CalibrationStep2.TabIndex = 5;
            this.pic_CalibrationStep2.TabStop = false;
            // 
            // btn_Calibrate
            // 
            this.btn_Calibrate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Calibrate.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_Calibrate.Location = new System.Drawing.Point(10, 418);
            this.btn_Calibrate.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Calibrate.Name = "btn_Calibrate";
            this.btn_Calibrate.Size = new System.Drawing.Size(176, 79);
            this.btn_Calibrate.TabIndex = 6;
            this.btn_Calibrate.Text = "开始标定";
            this.btn_Calibrate.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Calibrate.Click += new System.EventHandler(this.btn_Calibrate_Click);
            // 
            // pic_CalibrationStep3
            // 
            this.pic_CalibrationStep3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.pic_CalibrationStep3.Image = global::VisionMotionPlatform.Properties.Resources.DownStep;
            this.pic_CalibrationStep3.Location = new System.Drawing.Point(71, 505);
            this.pic_CalibrationStep3.Name = "pic_CalibrationStep3";
            this.pic_CalibrationStep3.Size = new System.Drawing.Size(54, 32);
            this.pic_CalibrationStep3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_CalibrationStep3.TabIndex = 7;
            this.pic_CalibrationStep3.TabStop = false;
            // 
            // btn_SaveCalibration
            // 
            this.btn_SaveCalibration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_SaveCalibration.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_SaveCalibration.Location = new System.Drawing.Point(10, 545);
            this.btn_SaveCalibration.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_SaveCalibration.Name = "btn_SaveCalibration";
            this.btn_SaveCalibration.Size = new System.Drawing.Size(176, 79);
            this.btn_SaveCalibration.TabIndex = 8;
            this.btn_SaveCalibration.Text = "保存标定结果";
            this.btn_SaveCalibration.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SaveCalibration.Click += new System.EventHandler(this.btn_SaveCalibration_Click);
            // 
            // pnl_CalibrationBlur
            // 
            this.pnl_CalibrationBlur.Controls.Add(this.trk_MeanValue);
            this.pnl_CalibrationBlur.Controls.Add(this.lbl_MeanValue);
            this.pnl_CalibrationBlur.Controls.Add(this.txt_MeanValue);
            this.pnl_CalibrationBlur.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_CalibrationBlur.Location = new System.Drawing.Point(196, 37);
            this.pnl_CalibrationBlur.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_CalibrationBlur.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_CalibrationBlur.Name = "pnl_CalibrationBlur";
            this.pnl_CalibrationBlur.Size = new System.Drawing.Size(240, 140);
            this.pnl_CalibrationBlur.TabIndex = 9;
            this.pnl_CalibrationBlur.Text = null;
            this.pnl_CalibrationBlur.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trk_MeanValue
            // 
            this.trk_MeanValue.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_MeanValue.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_MeanValue.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_MeanValue.LabelWidth = 90;
            this.trk_MeanValue.Location = new System.Drawing.Point(6, 18);
            this.trk_MeanValue.Maximum = 1000;
            this.trk_MeanValue.Minimum = 3;
            this.trk_MeanValue.Name = "trk_MeanValue";
            this.trk_MeanValue.Size = new System.Drawing.Size(228, 38);
            this.trk_MeanValue.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_MeanValue.TabIndex = 1;
            this.trk_MeanValue.Text = "均值阈值";
            this.trk_MeanValue.Value = 300;
            // 
            // lbl_MeanValue
            // 
            this.lbl_MeanValue.BackColor = System.Drawing.Color.SkyBlue;
            this.lbl_MeanValue.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_MeanValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_MeanValue.Location = new System.Drawing.Point(6, 81);
            this.lbl_MeanValue.Name = "lbl_MeanValue";
            this.lbl_MeanValue.Size = new System.Drawing.Size(100, 36);
            this.lbl_MeanValue.TabIndex = 2;
            this.lbl_MeanValue.Text = "均值模糊";
            this.lbl_MeanValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_MeanValue
            // 
            this.txt_MeanValue.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_MeanValue.DoubleValue = 300D;
            this.txt_MeanValue.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_MeanValue.IntValue = 300;
            this.txt_MeanValue.Location = new System.Drawing.Point(115, 81);
            this.txt_MeanValue.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_MeanValue.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_MeanValue.Name = "txt_MeanValue";
            this.txt_MeanValue.Padding = new System.Windows.Forms.Padding(5);
            this.txt_MeanValue.ShowText = false;
            this.txt_MeanValue.Size = new System.Drawing.Size(119, 36);
            this.txt_MeanValue.TabIndex = 3;
            this.txt_MeanValue.Text = "300";
            this.txt_MeanValue.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_MeanValue.Watermark = "";
            // 
            // pnl_CalibrationThreshold
            // 
            this.pnl_CalibrationThreshold.Controls.Add(this.trk_DynValue);
            this.pnl_CalibrationThreshold.Controls.Add(this.lbl_DynValue);
            this.pnl_CalibrationThreshold.Controls.Add(this.txt_DynValue);
            this.pnl_CalibrationThreshold.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_CalibrationThreshold.Location = new System.Drawing.Point(196, 186);
            this.pnl_CalibrationThreshold.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_CalibrationThreshold.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_CalibrationThreshold.Name = "pnl_CalibrationThreshold";
            this.pnl_CalibrationThreshold.Size = new System.Drawing.Size(240, 140);
            this.pnl_CalibrationThreshold.TabIndex = 10;
            this.pnl_CalibrationThreshold.Text = null;
            this.pnl_CalibrationThreshold.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trk_DynValue
            // 
            this.trk_DynValue.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_DynValue.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_DynValue.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_DynValue.LabelWidth = 90;
            this.trk_DynValue.Location = new System.Drawing.Point(6, 18);
            this.trk_DynValue.Maximum = 255;
            this.trk_DynValue.Minimum = 1;
            this.trk_DynValue.Name = "trk_DynValue";
            this.trk_DynValue.Size = new System.Drawing.Size(228, 38);
            this.trk_DynValue.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_DynValue.TabIndex = 1;
            this.trk_DynValue.Text = "动态阈值";
            this.trk_DynValue.Value = 50;
            // 
            // lbl_DynValue
            // 
            this.lbl_DynValue.BackColor = System.Drawing.Color.SkyBlue;
            this.lbl_DynValue.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_DynValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_DynValue.Location = new System.Drawing.Point(6, 81);
            this.lbl_DynValue.Name = "lbl_DynValue";
            this.lbl_DynValue.Size = new System.Drawing.Size(100, 36);
            this.lbl_DynValue.TabIndex = 2;
            this.lbl_DynValue.Text = "动态阈值";
            this.lbl_DynValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_DynValue
            // 
            this.txt_DynValue.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_DynValue.DoubleValue = 50D;
            this.txt_DynValue.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_DynValue.IntValue = 50;
            this.txt_DynValue.Location = new System.Drawing.Point(115, 81);
            this.txt_DynValue.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_DynValue.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_DynValue.Name = "txt_DynValue";
            this.txt_DynValue.Padding = new System.Windows.Forms.Padding(5);
            this.txt_DynValue.ShowText = false;
            this.txt_DynValue.Size = new System.Drawing.Size(119, 36);
            this.txt_DynValue.TabIndex = 3;
            this.txt_DynValue.Text = "50";
            this.txt_DynValue.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_DynValue.Watermark = "";
            // 
            // pnl_CalibrationMaxArea
            // 
            this.pnl_CalibrationMaxArea.Controls.Add(this.trk_AreaMax);
            this.pnl_CalibrationMaxArea.Controls.Add(this.lbl_AreaMax);
            this.pnl_CalibrationMaxArea.Controls.Add(this.txt_AreaMax);
            this.pnl_CalibrationMaxArea.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_CalibrationMaxArea.Location = new System.Drawing.Point(196, 335);
            this.pnl_CalibrationMaxArea.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_CalibrationMaxArea.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_CalibrationMaxArea.Name = "pnl_CalibrationMaxArea";
            this.pnl_CalibrationMaxArea.Size = new System.Drawing.Size(240, 140);
            this.pnl_CalibrationMaxArea.TabIndex = 11;
            this.pnl_CalibrationMaxArea.Text = null;
            this.pnl_CalibrationMaxArea.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trk_AreaMax
            // 
            this.trk_AreaMax.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_AreaMax.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_AreaMax.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_AreaMax.LabelWidth = 90;
            this.trk_AreaMax.Location = new System.Drawing.Point(6, 18);
            this.trk_AreaMax.Maximum = 999999999;
            this.trk_AreaMax.Minimum = 1;
            this.trk_AreaMax.Name = "trk_AreaMax";
            this.trk_AreaMax.Size = new System.Drawing.Size(228, 38);
            this.trk_AreaMax.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_AreaMax.TabIndex = 1;
            this.trk_AreaMax.Text = "面积上限";
            this.trk_AreaMax.Value = 999999999;
            // 
            // lbl_AreaMax
            // 
            this.lbl_AreaMax.BackColor = System.Drawing.Color.SkyBlue;
            this.lbl_AreaMax.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_AreaMax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_AreaMax.Location = new System.Drawing.Point(6, 81);
            this.lbl_AreaMax.Name = "lbl_AreaMax";
            this.lbl_AreaMax.Size = new System.Drawing.Size(100, 36);
            this.lbl_AreaMax.TabIndex = 2;
            this.lbl_AreaMax.Text = "面积上限";
            this.lbl_AreaMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_AreaMax
            // 
            this.txt_AreaMax.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_AreaMax.DoubleValue = 999999999D;
            this.txt_AreaMax.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_AreaMax.IntValue = 999999999;
            this.txt_AreaMax.Location = new System.Drawing.Point(115, 81);
            this.txt_AreaMax.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_AreaMax.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_AreaMax.Name = "txt_AreaMax";
            this.txt_AreaMax.Padding = new System.Windows.Forms.Padding(5);
            this.txt_AreaMax.ShowText = false;
            this.txt_AreaMax.Size = new System.Drawing.Size(119, 36);
            this.txt_AreaMax.TabIndex = 3;
            this.txt_AreaMax.Text = "999999999";
            this.txt_AreaMax.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_AreaMax.Watermark = "";
            // 
            // pnl_CalibrationMinArea
            // 
            this.pnl_CalibrationMinArea.Controls.Add(this.trk_AreaMin);
            this.pnl_CalibrationMinArea.Controls.Add(this.lbl_AreaMin);
            this.pnl_CalibrationMinArea.Controls.Add(this.txt_AreaMin);
            this.pnl_CalibrationMinArea.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_CalibrationMinArea.Location = new System.Drawing.Point(196, 484);
            this.pnl_CalibrationMinArea.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_CalibrationMinArea.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_CalibrationMinArea.Name = "pnl_CalibrationMinArea";
            this.pnl_CalibrationMinArea.Size = new System.Drawing.Size(240, 140);
            this.pnl_CalibrationMinArea.TabIndex = 12;
            this.pnl_CalibrationMinArea.Text = null;
            this.pnl_CalibrationMinArea.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trk_AreaMin
            // 
            this.trk_AreaMin.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_AreaMin.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_AreaMin.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_AreaMin.LabelWidth = 90;
            this.trk_AreaMin.Location = new System.Drawing.Point(6, 18);
            this.trk_AreaMin.Maximum = 999999999;
            this.trk_AreaMin.Name = "trk_AreaMin";
            this.trk_AreaMin.Size = new System.Drawing.Size(228, 38);
            this.trk_AreaMin.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_AreaMin.TabIndex = 1;
            this.trk_AreaMin.Text = "面积下限";
            this.trk_AreaMin.Value = 500;
            // 
            // lbl_AreaMin
            // 
            this.lbl_AreaMin.BackColor = System.Drawing.Color.SkyBlue;
            this.lbl_AreaMin.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_AreaMin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_AreaMin.Location = new System.Drawing.Point(6, 81);
            this.lbl_AreaMin.Name = "lbl_AreaMin";
            this.lbl_AreaMin.Size = new System.Drawing.Size(100, 36);
            this.lbl_AreaMin.TabIndex = 2;
            this.lbl_AreaMin.Text = "面积下限";
            this.lbl_AreaMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_AreaMin
            // 
            this.txt_AreaMin.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_AreaMin.DoubleValue = 500D;
            this.txt_AreaMin.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_AreaMin.IntValue = 500;
            this.txt_AreaMin.Location = new System.Drawing.Point(115, 81);
            this.txt_AreaMin.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_AreaMin.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_AreaMin.Name = "txt_AreaMin";
            this.txt_AreaMin.Padding = new System.Windows.Forms.Padding(5);
            this.txt_AreaMin.ShowText = false;
            this.txt_AreaMin.Size = new System.Drawing.Size(119, 36);
            this.txt_AreaMin.TabIndex = 3;
            this.txt_AreaMin.Text = "500";
            this.txt_AreaMin.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_AreaMin.Watermark = "";
            // 
            // pnl_PixelPoints
            // 
            this.pnl_PixelPoints.Controls.Add(this.lbl_PixelX);
            this.pnl_PixelPoints.Controls.Add(this.lbl_PixelY);
            this.pnl_PixelPoints.Controls.Add(this.lbl_PixelPoint0);
            this.pnl_PixelPoints.Controls.Add(this.txt_Col0);
            this.pnl_PixelPoints.Controls.Add(this.txt_Row0);
            this.pnl_PixelPoints.Controls.Add(this.lbl_PixelPoint1);
            this.pnl_PixelPoints.Controls.Add(this.txt_Col1);
            this.pnl_PixelPoints.Controls.Add(this.txt_Row1);
            this.pnl_PixelPoints.Controls.Add(this.lbl_PixelPoint2);
            this.pnl_PixelPoints.Controls.Add(this.txt_Col2);
            this.pnl_PixelPoints.Controls.Add(this.txt_Row2);
            this.pnl_PixelPoints.Controls.Add(this.lbl_PixelPoint3);
            this.pnl_PixelPoints.Controls.Add(this.txt_Col3);
            this.pnl_PixelPoints.Controls.Add(this.txt_Row3);
            this.pnl_PixelPoints.Controls.Add(this.lbl_PixelPoint4);
            this.pnl_PixelPoints.Controls.Add(this.txt_Col4);
            this.pnl_PixelPoints.Controls.Add(this.txt_Row4);
            this.pnl_PixelPoints.Controls.Add(this.lbl_PixelPoint5);
            this.pnl_PixelPoints.Controls.Add(this.txt_Col5);
            this.pnl_PixelPoints.Controls.Add(this.txt_Row5);
            this.pnl_PixelPoints.Controls.Add(this.lbl_PixelPoint6);
            this.pnl_PixelPoints.Controls.Add(this.txt_Col6);
            this.pnl_PixelPoints.Controls.Add(this.txt_Row6);
            this.pnl_PixelPoints.Controls.Add(this.lbl_PixelPoint7);
            this.pnl_PixelPoints.Controls.Add(this.txt_Col7);
            this.pnl_PixelPoints.Controls.Add(this.txt_Row7);
            this.pnl_PixelPoints.Controls.Add(this.lbl_PixelPoint8);
            this.pnl_PixelPoints.Controls.Add(this.txt_Col8);
            this.pnl_PixelPoints.Controls.Add(this.txt_Row8);
            this.pnl_PixelPoints.Controls.Add(this.btn_SavePixelPoints);
            this.pnl_PixelPoints.Controls.Add(this.btn_ReadPixelPoints);
            this.pnl_PixelPoints.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_PixelPoints.Location = new System.Drawing.Point(446, 37);
            this.pnl_PixelPoints.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_PixelPoints.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_PixelPoints.Name = "pnl_PixelPoints";
            this.pnl_PixelPoints.Size = new System.Drawing.Size(274, 587);
            this.pnl_PixelPoints.TabIndex = 13;
            this.pnl_PixelPoints.Text = null;
            this.pnl_PixelPoints.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_PixelX
            // 
            this.lbl_PixelX.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_PixelX.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_PixelX.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_PixelX.Location = new System.Drawing.Point(77, 30);
            this.lbl_PixelX.Name = "lbl_PixelX";
            this.lbl_PixelX.Size = new System.Drawing.Size(90, 33);
            this.lbl_PixelX.TabIndex = 0;
            this.lbl_PixelX.Text = "Column";
            this.lbl_PixelX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_PixelY
            // 
            this.lbl_PixelY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_PixelY.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_PixelY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_PixelY.Location = new System.Drawing.Point(175, 30);
            this.lbl_PixelY.Name = "lbl_PixelY";
            this.lbl_PixelY.Size = new System.Drawing.Size(90, 33);
            this.lbl_PixelY.TabIndex = 1;
            this.lbl_PixelY.Text = "Row";
            this.lbl_PixelY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_PixelPoint0
            // 
            this.lbl_PixelPoint0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_PixelPoint0.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_PixelPoint0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_PixelPoint0.Location = new System.Drawing.Point(5, 68);
            this.lbl_PixelPoint0.Name = "lbl_PixelPoint0";
            this.lbl_PixelPoint0.Size = new System.Drawing.Size(67, 36);
            this.lbl_PixelPoint0.TabIndex = 2;
            this.lbl_PixelPoint0.Text = "0号点";
            this.lbl_PixelPoint0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Col0
            // 
            this.txt_Col0.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Col0.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Col0.Location = new System.Drawing.Point(77, 68);
            this.txt_Col0.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Col0.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Col0.Name = "txt_Col0";
            this.txt_Col0.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Col0.ShowText = false;
            this.txt_Col0.Size = new System.Drawing.Size(90, 36);
            this.txt_Col0.TabIndex = 3;
            this.txt_Col0.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Col0.Watermark = "";
            // 
            // txt_Row0
            // 
            this.txt_Row0.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Row0.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Row0.Location = new System.Drawing.Point(175, 68);
            this.txt_Row0.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Row0.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Row0.Name = "txt_Row0";
            this.txt_Row0.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Row0.ShowText = false;
            this.txt_Row0.Size = new System.Drawing.Size(90, 36);
            this.txt_Row0.TabIndex = 4;
            this.txt_Row0.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Row0.Watermark = "";
            // 
            // lbl_PixelPoint1
            // 
            this.lbl_PixelPoint1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_PixelPoint1.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_PixelPoint1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_PixelPoint1.Location = new System.Drawing.Point(5, 114);
            this.lbl_PixelPoint1.Name = "lbl_PixelPoint1";
            this.lbl_PixelPoint1.Size = new System.Drawing.Size(67, 36);
            this.lbl_PixelPoint1.TabIndex = 5;
            this.lbl_PixelPoint1.Text = "1号点";
            this.lbl_PixelPoint1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Col1
            // 
            this.txt_Col1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Col1.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Col1.Location = new System.Drawing.Point(77, 114);
            this.txt_Col1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Col1.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Col1.Name = "txt_Col1";
            this.txt_Col1.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Col1.ShowText = false;
            this.txt_Col1.Size = new System.Drawing.Size(90, 36);
            this.txt_Col1.TabIndex = 6;
            this.txt_Col1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Col1.Watermark = "";
            // 
            // txt_Row1
            // 
            this.txt_Row1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Row1.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Row1.Location = new System.Drawing.Point(175, 114);
            this.txt_Row1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Row1.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Row1.Name = "txt_Row1";
            this.txt_Row1.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Row1.ShowText = false;
            this.txt_Row1.Size = new System.Drawing.Size(90, 36);
            this.txt_Row1.TabIndex = 7;
            this.txt_Row1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Row1.Watermark = "";
            // 
            // lbl_PixelPoint2
            // 
            this.lbl_PixelPoint2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_PixelPoint2.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_PixelPoint2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_PixelPoint2.Location = new System.Drawing.Point(5, 160);
            this.lbl_PixelPoint2.Name = "lbl_PixelPoint2";
            this.lbl_PixelPoint2.Size = new System.Drawing.Size(67, 36);
            this.lbl_PixelPoint2.TabIndex = 8;
            this.lbl_PixelPoint2.Text = "2号点";
            this.lbl_PixelPoint2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Col2
            // 
            this.txt_Col2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Col2.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Col2.Location = new System.Drawing.Point(77, 160);
            this.txt_Col2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Col2.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Col2.Name = "txt_Col2";
            this.txt_Col2.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Col2.ShowText = false;
            this.txt_Col2.Size = new System.Drawing.Size(90, 36);
            this.txt_Col2.TabIndex = 9;
            this.txt_Col2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Col2.Watermark = "";
            // 
            // txt_Row2
            // 
            this.txt_Row2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Row2.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Row2.Location = new System.Drawing.Point(175, 160);
            this.txt_Row2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Row2.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Row2.Name = "txt_Row2";
            this.txt_Row2.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Row2.ShowText = false;
            this.txt_Row2.Size = new System.Drawing.Size(90, 36);
            this.txt_Row2.TabIndex = 10;
            this.txt_Row2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Row2.Watermark = "";
            // 
            // lbl_PixelPoint3
            // 
            this.lbl_PixelPoint3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_PixelPoint3.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_PixelPoint3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_PixelPoint3.Location = new System.Drawing.Point(5, 206);
            this.lbl_PixelPoint3.Name = "lbl_PixelPoint3";
            this.lbl_PixelPoint3.Size = new System.Drawing.Size(67, 36);
            this.lbl_PixelPoint3.TabIndex = 11;
            this.lbl_PixelPoint3.Text = "3号点";
            this.lbl_PixelPoint3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Col3
            // 
            this.txt_Col3.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Col3.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Col3.Location = new System.Drawing.Point(77, 206);
            this.txt_Col3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Col3.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Col3.Name = "txt_Col3";
            this.txt_Col3.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Col3.ShowText = false;
            this.txt_Col3.Size = new System.Drawing.Size(90, 36);
            this.txt_Col3.TabIndex = 12;
            this.txt_Col3.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Col3.Watermark = "";
            // 
            // txt_Row3
            // 
            this.txt_Row3.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Row3.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Row3.Location = new System.Drawing.Point(175, 206);
            this.txt_Row3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Row3.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Row3.Name = "txt_Row3";
            this.txt_Row3.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Row3.ShowText = false;
            this.txt_Row3.Size = new System.Drawing.Size(90, 36);
            this.txt_Row3.TabIndex = 13;
            this.txt_Row3.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Row3.Watermark = "";
            // 
            // lbl_PixelPoint4
            // 
            this.lbl_PixelPoint4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_PixelPoint4.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_PixelPoint4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_PixelPoint4.Location = new System.Drawing.Point(5, 252);
            this.lbl_PixelPoint4.Name = "lbl_PixelPoint4";
            this.lbl_PixelPoint4.Size = new System.Drawing.Size(67, 36);
            this.lbl_PixelPoint4.TabIndex = 14;
            this.lbl_PixelPoint4.Text = "4号点";
            this.lbl_PixelPoint4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Col4
            // 
            this.txt_Col4.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Col4.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Col4.Location = new System.Drawing.Point(77, 252);
            this.txt_Col4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Col4.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Col4.Name = "txt_Col4";
            this.txt_Col4.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Col4.ShowText = false;
            this.txt_Col4.Size = new System.Drawing.Size(90, 36);
            this.txt_Col4.TabIndex = 15;
            this.txt_Col4.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Col4.Watermark = "";
            // 
            // txt_Row4
            // 
            this.txt_Row4.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Row4.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Row4.Location = new System.Drawing.Point(175, 252);
            this.txt_Row4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Row4.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Row4.Name = "txt_Row4";
            this.txt_Row4.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Row4.ShowText = false;
            this.txt_Row4.Size = new System.Drawing.Size(90, 36);
            this.txt_Row4.TabIndex = 16;
            this.txt_Row4.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Row4.Watermark = "";
            // 
            // lbl_PixelPoint5
            // 
            this.lbl_PixelPoint5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_PixelPoint5.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_PixelPoint5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_PixelPoint5.Location = new System.Drawing.Point(5, 298);
            this.lbl_PixelPoint5.Name = "lbl_PixelPoint5";
            this.lbl_PixelPoint5.Size = new System.Drawing.Size(67, 36);
            this.lbl_PixelPoint5.TabIndex = 17;
            this.lbl_PixelPoint5.Text = "5号点";
            this.lbl_PixelPoint5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Col5
            // 
            this.txt_Col5.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Col5.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Col5.Location = new System.Drawing.Point(77, 298);
            this.txt_Col5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Col5.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Col5.Name = "txt_Col5";
            this.txt_Col5.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Col5.ShowText = false;
            this.txt_Col5.Size = new System.Drawing.Size(90, 36);
            this.txt_Col5.TabIndex = 18;
            this.txt_Col5.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Col5.Watermark = "";
            // 
            // txt_Row5
            // 
            this.txt_Row5.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Row5.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Row5.Location = new System.Drawing.Point(175, 298);
            this.txt_Row5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Row5.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Row5.Name = "txt_Row5";
            this.txt_Row5.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Row5.ShowText = false;
            this.txt_Row5.Size = new System.Drawing.Size(90, 36);
            this.txt_Row5.TabIndex = 19;
            this.txt_Row5.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Row5.Watermark = "";
            // 
            // lbl_PixelPoint6
            // 
            this.lbl_PixelPoint6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_PixelPoint6.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_PixelPoint6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_PixelPoint6.Location = new System.Drawing.Point(5, 344);
            this.lbl_PixelPoint6.Name = "lbl_PixelPoint6";
            this.lbl_PixelPoint6.Size = new System.Drawing.Size(67, 36);
            this.lbl_PixelPoint6.TabIndex = 20;
            this.lbl_PixelPoint6.Text = "6号点";
            this.lbl_PixelPoint6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Col6
            // 
            this.txt_Col6.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Col6.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Col6.Location = new System.Drawing.Point(77, 344);
            this.txt_Col6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Col6.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Col6.Name = "txt_Col6";
            this.txt_Col6.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Col6.ShowText = false;
            this.txt_Col6.Size = new System.Drawing.Size(90, 36);
            this.txt_Col6.TabIndex = 21;
            this.txt_Col6.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Col6.Watermark = "";
            // 
            // txt_Row6
            // 
            this.txt_Row6.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Row6.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Row6.Location = new System.Drawing.Point(175, 344);
            this.txt_Row6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Row6.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Row6.Name = "txt_Row6";
            this.txt_Row6.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Row6.ShowText = false;
            this.txt_Row6.Size = new System.Drawing.Size(90, 36);
            this.txt_Row6.TabIndex = 22;
            this.txt_Row6.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Row6.Watermark = "";
            // 
            // lbl_PixelPoint7
            // 
            this.lbl_PixelPoint7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_PixelPoint7.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_PixelPoint7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_PixelPoint7.Location = new System.Drawing.Point(5, 390);
            this.lbl_PixelPoint7.Name = "lbl_PixelPoint7";
            this.lbl_PixelPoint7.Size = new System.Drawing.Size(67, 36);
            this.lbl_PixelPoint7.TabIndex = 23;
            this.lbl_PixelPoint7.Text = "7号点";
            this.lbl_PixelPoint7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Col7
            // 
            this.txt_Col7.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Col7.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Col7.Location = new System.Drawing.Point(77, 390);
            this.txt_Col7.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Col7.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Col7.Name = "txt_Col7";
            this.txt_Col7.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Col7.ShowText = false;
            this.txt_Col7.Size = new System.Drawing.Size(90, 36);
            this.txt_Col7.TabIndex = 24;
            this.txt_Col7.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Col7.Watermark = "";
            // 
            // txt_Row7
            // 
            this.txt_Row7.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Row7.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Row7.Location = new System.Drawing.Point(175, 390);
            this.txt_Row7.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Row7.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Row7.Name = "txt_Row7";
            this.txt_Row7.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Row7.ShowText = false;
            this.txt_Row7.Size = new System.Drawing.Size(90, 36);
            this.txt_Row7.TabIndex = 25;
            this.txt_Row7.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Row7.Watermark = "";
            // 
            // lbl_PixelPoint8
            // 
            this.lbl_PixelPoint8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_PixelPoint8.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_PixelPoint8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_PixelPoint8.Location = new System.Drawing.Point(5, 436);
            this.lbl_PixelPoint8.Name = "lbl_PixelPoint8";
            this.lbl_PixelPoint8.Size = new System.Drawing.Size(67, 36);
            this.lbl_PixelPoint8.TabIndex = 26;
            this.lbl_PixelPoint8.Text = "8号点";
            this.lbl_PixelPoint8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Col8
            // 
            this.txt_Col8.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Col8.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Col8.Location = new System.Drawing.Point(77, 436);
            this.txt_Col8.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Col8.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Col8.Name = "txt_Col8";
            this.txt_Col8.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Col8.ShowText = false;
            this.txt_Col8.Size = new System.Drawing.Size(90, 36);
            this.txt_Col8.TabIndex = 27;
            this.txt_Col8.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Col8.Watermark = "";
            // 
            // txt_Row8
            // 
            this.txt_Row8.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Row8.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_Row8.Location = new System.Drawing.Point(175, 436);
            this.txt_Row8.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Row8.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_Row8.Name = "txt_Row8";
            this.txt_Row8.Padding = new System.Windows.Forms.Padding(5);
            this.txt_Row8.ShowText = false;
            this.txt_Row8.Size = new System.Drawing.Size(90, 36);
            this.txt_Row8.TabIndex = 28;
            this.txt_Row8.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_Row8.Watermark = "";
            // 
            // btn_SavePixelPoints
            // 
            this.btn_SavePixelPoints.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_SavePixelPoints.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_SavePixelPoints.Location = new System.Drawing.Point(9, 516);
            this.btn_SavePixelPoints.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_SavePixelPoints.Name = "btn_SavePixelPoints";
            this.btn_SavePixelPoints.Size = new System.Drawing.Size(123, 50);
            this.btn_SavePixelPoints.TabIndex = 29;
            this.btn_SavePixelPoints.Text = "保存位置";
            this.btn_SavePixelPoints.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SavePixelPoints.Click += new System.EventHandler(this.btn_SavePixelPoints_Click);
            // 
            // btn_ReadPixelPoints
            // 
            this.btn_ReadPixelPoints.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ReadPixelPoints.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_ReadPixelPoints.Location = new System.Drawing.Point(142, 516);
            this.btn_ReadPixelPoints.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_ReadPixelPoints.Name = "btn_ReadPixelPoints";
            this.btn_ReadPixelPoints.Size = new System.Drawing.Size(123, 50);
            this.btn_ReadPixelPoints.TabIndex = 30;
            this.btn_ReadPixelPoints.Text = "读取位置";
            this.btn_ReadPixelPoints.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_ReadPixelPoints.Click += new System.EventHandler(this.btn_ReadPixelPoints_Click);
            // 
            // grp_RobotPoints
            // 
            this.grp_RobotPoints.Controls.Add(this.lbl_RobotX);
            this.grp_RobotPoints.Controls.Add(this.lbl_RobotY);
            this.grp_RobotPoints.Controls.Add(this.lbl_RobotPoint0);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotX0);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotY0);
            this.grp_RobotPoints.Controls.Add(this.lbl_RobotPoint1);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotX1);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotY1);
            this.grp_RobotPoints.Controls.Add(this.lbl_RobotPoint2);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotX2);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotY2);
            this.grp_RobotPoints.Controls.Add(this.lbl_RobotPoint3);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotX3);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotY3);
            this.grp_RobotPoints.Controls.Add(this.lbl_RobotPoint4);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotX4);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotY4);
            this.grp_RobotPoints.Controls.Add(this.lbl_RobotPoint5);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotX5);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotY5);
            this.grp_RobotPoints.Controls.Add(this.lbl_RobotPoint6);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotX6);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotY6);
            this.grp_RobotPoints.Controls.Add(this.lbl_RobotPoint7);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotX7);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotY7);
            this.grp_RobotPoints.Controls.Add(this.lbl_RobotPoint8);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotX8);
            this.grp_RobotPoints.Controls.Add(this.txt_RobotY8);
            this.grp_RobotPoints.Controls.Add(this.btn_SaveRobotPoints);
            this.grp_RobotPoints.Controls.Add(this.btn_ReadRobotPoints);
            this.grp_RobotPoints.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_RobotPoints.Location = new System.Drawing.Point(730, 27);
            this.grp_RobotPoints.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_RobotPoints.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_RobotPoints.Name = "grp_RobotPoints";
            this.grp_RobotPoints.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_RobotPoints.Size = new System.Drawing.Size(275, 597);
            this.grp_RobotPoints.TabIndex = 14;
            this.grp_RobotPoints.Text = "机械手坐标记录(测试脉冲)";
            this.grp_RobotPoints.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_RobotX
            // 
            this.lbl_RobotX.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_RobotX.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_RobotX.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_RobotX.Location = new System.Drawing.Point(77, 40);
            this.lbl_RobotX.Name = "lbl_RobotX";
            this.lbl_RobotX.Size = new System.Drawing.Size(90, 33);
            this.lbl_RobotX.TabIndex = 0;
            this.lbl_RobotX.Text = "X坐标";
            this.lbl_RobotX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_RobotY
            // 
            this.lbl_RobotY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_RobotY.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_RobotY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_RobotY.Location = new System.Drawing.Point(175, 40);
            this.lbl_RobotY.Name = "lbl_RobotY";
            this.lbl_RobotY.Size = new System.Drawing.Size(90, 33);
            this.lbl_RobotY.TabIndex = 1;
            this.lbl_RobotY.Text = "Y坐标";
            this.lbl_RobotY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_RobotPoint0
            // 
            this.lbl_RobotPoint0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_RobotPoint0.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_RobotPoint0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_RobotPoint0.Location = new System.Drawing.Point(5, 78);
            this.lbl_RobotPoint0.Name = "lbl_RobotPoint0";
            this.lbl_RobotPoint0.Size = new System.Drawing.Size(67, 36);
            this.lbl_RobotPoint0.TabIndex = 2;
            this.lbl_RobotPoint0.Text = "0号点";
            this.lbl_RobotPoint0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_RobotX0
            // 
            this.txt_RobotX0.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotX0.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotX0.Location = new System.Drawing.Point(77, 78);
            this.txt_RobotX0.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotX0.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotX0.Name = "txt_RobotX0";
            this.txt_RobotX0.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotX0.ShowText = false;
            this.txt_RobotX0.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotX0.TabIndex = 3;
            this.txt_RobotX0.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotX0.Watermark = "";
            // 
            // txt_RobotY0
            // 
            this.txt_RobotY0.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotY0.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotY0.Location = new System.Drawing.Point(175, 78);
            this.txt_RobotY0.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotY0.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotY0.Name = "txt_RobotY0";
            this.txt_RobotY0.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotY0.ShowText = false;
            this.txt_RobotY0.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotY0.TabIndex = 4;
            this.txt_RobotY0.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotY0.Watermark = "";
            // 
            // lbl_RobotPoint1
            // 
            this.lbl_RobotPoint1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_RobotPoint1.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_RobotPoint1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_RobotPoint1.Location = new System.Drawing.Point(5, 124);
            this.lbl_RobotPoint1.Name = "lbl_RobotPoint1";
            this.lbl_RobotPoint1.Size = new System.Drawing.Size(67, 36);
            this.lbl_RobotPoint1.TabIndex = 5;
            this.lbl_RobotPoint1.Text = "1号点";
            this.lbl_RobotPoint1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_RobotX1
            // 
            this.txt_RobotX1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotX1.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotX1.Location = new System.Drawing.Point(77, 124);
            this.txt_RobotX1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotX1.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotX1.Name = "txt_RobotX1";
            this.txt_RobotX1.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotX1.ShowText = false;
            this.txt_RobotX1.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotX1.TabIndex = 6;
            this.txt_RobotX1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotX1.Watermark = "";
            // 
            // txt_RobotY1
            // 
            this.txt_RobotY1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotY1.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotY1.Location = new System.Drawing.Point(175, 124);
            this.txt_RobotY1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotY1.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotY1.Name = "txt_RobotY1";
            this.txt_RobotY1.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotY1.ShowText = false;
            this.txt_RobotY1.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotY1.TabIndex = 7;
            this.txt_RobotY1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotY1.Watermark = "";
            // 
            // lbl_RobotPoint2
            // 
            this.lbl_RobotPoint2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_RobotPoint2.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_RobotPoint2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_RobotPoint2.Location = new System.Drawing.Point(5, 170);
            this.lbl_RobotPoint2.Name = "lbl_RobotPoint2";
            this.lbl_RobotPoint2.Size = new System.Drawing.Size(67, 36);
            this.lbl_RobotPoint2.TabIndex = 8;
            this.lbl_RobotPoint2.Text = "2号点";
            this.lbl_RobotPoint2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_RobotX2
            // 
            this.txt_RobotX2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotX2.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotX2.Location = new System.Drawing.Point(77, 170);
            this.txt_RobotX2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotX2.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotX2.Name = "txt_RobotX2";
            this.txt_RobotX2.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotX2.ShowText = false;
            this.txt_RobotX2.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotX2.TabIndex = 9;
            this.txt_RobotX2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotX2.Watermark = "";
            // 
            // txt_RobotY2
            // 
            this.txt_RobotY2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotY2.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotY2.Location = new System.Drawing.Point(175, 170);
            this.txt_RobotY2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotY2.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotY2.Name = "txt_RobotY2";
            this.txt_RobotY2.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotY2.ShowText = false;
            this.txt_RobotY2.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotY2.TabIndex = 10;
            this.txt_RobotY2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotY2.Watermark = "";
            // 
            // lbl_RobotPoint3
            // 
            this.lbl_RobotPoint3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_RobotPoint3.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_RobotPoint3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_RobotPoint3.Location = new System.Drawing.Point(5, 216);
            this.lbl_RobotPoint3.Name = "lbl_RobotPoint3";
            this.lbl_RobotPoint3.Size = new System.Drawing.Size(67, 36);
            this.lbl_RobotPoint3.TabIndex = 11;
            this.lbl_RobotPoint3.Text = "3号点";
            this.lbl_RobotPoint3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_RobotX3
            // 
            this.txt_RobotX3.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotX3.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotX3.Location = new System.Drawing.Point(77, 216);
            this.txt_RobotX3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotX3.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotX3.Name = "txt_RobotX3";
            this.txt_RobotX3.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotX3.ShowText = false;
            this.txt_RobotX3.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotX3.TabIndex = 12;
            this.txt_RobotX3.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotX3.Watermark = "";
            // 
            // txt_RobotY3
            // 
            this.txt_RobotY3.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotY3.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotY3.Location = new System.Drawing.Point(175, 216);
            this.txt_RobotY3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotY3.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotY3.Name = "txt_RobotY3";
            this.txt_RobotY3.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotY3.ShowText = false;
            this.txt_RobotY3.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotY3.TabIndex = 13;
            this.txt_RobotY3.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotY3.Watermark = "";
            // 
            // lbl_RobotPoint4
            // 
            this.lbl_RobotPoint4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_RobotPoint4.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_RobotPoint4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_RobotPoint4.Location = new System.Drawing.Point(5, 262);
            this.lbl_RobotPoint4.Name = "lbl_RobotPoint4";
            this.lbl_RobotPoint4.Size = new System.Drawing.Size(67, 36);
            this.lbl_RobotPoint4.TabIndex = 14;
            this.lbl_RobotPoint4.Text = "4号点";
            this.lbl_RobotPoint4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_RobotX4
            // 
            this.txt_RobotX4.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotX4.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotX4.Location = new System.Drawing.Point(77, 262);
            this.txt_RobotX4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotX4.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotX4.Name = "txt_RobotX4";
            this.txt_RobotX4.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotX4.ShowText = false;
            this.txt_RobotX4.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotX4.TabIndex = 15;
            this.txt_RobotX4.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotX4.Watermark = "";
            // 
            // txt_RobotY4
            // 
            this.txt_RobotY4.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotY4.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotY4.Location = new System.Drawing.Point(175, 262);
            this.txt_RobotY4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotY4.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotY4.Name = "txt_RobotY4";
            this.txt_RobotY4.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotY4.ShowText = false;
            this.txt_RobotY4.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotY4.TabIndex = 16;
            this.txt_RobotY4.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotY4.Watermark = "";
            // 
            // lbl_RobotPoint5
            // 
            this.lbl_RobotPoint5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_RobotPoint5.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_RobotPoint5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_RobotPoint5.Location = new System.Drawing.Point(5, 308);
            this.lbl_RobotPoint5.Name = "lbl_RobotPoint5";
            this.lbl_RobotPoint5.Size = new System.Drawing.Size(67, 36);
            this.lbl_RobotPoint5.TabIndex = 17;
            this.lbl_RobotPoint5.Text = "5号点";
            this.lbl_RobotPoint5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_RobotX5
            // 
            this.txt_RobotX5.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotX5.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotX5.Location = new System.Drawing.Point(77, 308);
            this.txt_RobotX5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotX5.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotX5.Name = "txt_RobotX5";
            this.txt_RobotX5.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotX5.ShowText = false;
            this.txt_RobotX5.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotX5.TabIndex = 18;
            this.txt_RobotX5.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotX5.Watermark = "";
            // 
            // txt_RobotY5
            // 
            this.txt_RobotY5.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotY5.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotY5.Location = new System.Drawing.Point(175, 308);
            this.txt_RobotY5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotY5.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotY5.Name = "txt_RobotY5";
            this.txt_RobotY5.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotY5.ShowText = false;
            this.txt_RobotY5.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotY5.TabIndex = 19;
            this.txt_RobotY5.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotY5.Watermark = "";
            // 
            // lbl_RobotPoint6
            // 
            this.lbl_RobotPoint6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_RobotPoint6.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_RobotPoint6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_RobotPoint6.Location = new System.Drawing.Point(5, 354);
            this.lbl_RobotPoint6.Name = "lbl_RobotPoint6";
            this.lbl_RobotPoint6.Size = new System.Drawing.Size(67, 36);
            this.lbl_RobotPoint6.TabIndex = 20;
            this.lbl_RobotPoint6.Text = "6号点";
            this.lbl_RobotPoint6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_RobotX6
            // 
            this.txt_RobotX6.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotX6.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotX6.Location = new System.Drawing.Point(77, 354);
            this.txt_RobotX6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotX6.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotX6.Name = "txt_RobotX6";
            this.txt_RobotX6.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotX6.ShowText = false;
            this.txt_RobotX6.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotX6.TabIndex = 21;
            this.txt_RobotX6.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotX6.Watermark = "";
            // 
            // txt_RobotY6
            // 
            this.txt_RobotY6.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotY6.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotY6.Location = new System.Drawing.Point(175, 354);
            this.txt_RobotY6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotY6.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotY6.Name = "txt_RobotY6";
            this.txt_RobotY6.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotY6.ShowText = false;
            this.txt_RobotY6.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotY6.TabIndex = 22;
            this.txt_RobotY6.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotY6.Watermark = "";
            // 
            // lbl_RobotPoint7
            // 
            this.lbl_RobotPoint7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_RobotPoint7.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_RobotPoint7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_RobotPoint7.Location = new System.Drawing.Point(5, 400);
            this.lbl_RobotPoint7.Name = "lbl_RobotPoint7";
            this.lbl_RobotPoint7.Size = new System.Drawing.Size(67, 36);
            this.lbl_RobotPoint7.TabIndex = 23;
            this.lbl_RobotPoint7.Text = "7号点";
            this.lbl_RobotPoint7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_RobotX7
            // 
            this.txt_RobotX7.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotX7.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotX7.Location = new System.Drawing.Point(77, 400);
            this.txt_RobotX7.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotX7.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotX7.Name = "txt_RobotX7";
            this.txt_RobotX7.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotX7.ShowText = false;
            this.txt_RobotX7.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotX7.TabIndex = 24;
            this.txt_RobotX7.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotX7.Watermark = "";
            // 
            // txt_RobotY7
            // 
            this.txt_RobotY7.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotY7.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotY7.Location = new System.Drawing.Point(175, 400);
            this.txt_RobotY7.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotY7.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotY7.Name = "txt_RobotY7";
            this.txt_RobotY7.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotY7.ShowText = false;
            this.txt_RobotY7.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotY7.TabIndex = 25;
            this.txt_RobotY7.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotY7.Watermark = "";
            // 
            // lbl_RobotPoint8
            // 
            this.lbl_RobotPoint8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_RobotPoint8.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_RobotPoint8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_RobotPoint8.Location = new System.Drawing.Point(5, 446);
            this.lbl_RobotPoint8.Name = "lbl_RobotPoint8";
            this.lbl_RobotPoint8.Size = new System.Drawing.Size(67, 36);
            this.lbl_RobotPoint8.TabIndex = 26;
            this.lbl_RobotPoint8.Text = "8号点";
            this.lbl_RobotPoint8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_RobotX8
            // 
            this.txt_RobotX8.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotX8.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotX8.Location = new System.Drawing.Point(77, 446);
            this.txt_RobotX8.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotX8.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotX8.Name = "txt_RobotX8";
            this.txt_RobotX8.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotX8.ShowText = false;
            this.txt_RobotX8.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotX8.TabIndex = 27;
            this.txt_RobotX8.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotX8.Watermark = "";
            // 
            // txt_RobotY8
            // 
            this.txt_RobotY8.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_RobotY8.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_RobotY8.Location = new System.Drawing.Point(175, 446);
            this.txt_RobotY8.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RobotY8.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_RobotY8.Name = "txt_RobotY8";
            this.txt_RobotY8.Padding = new System.Windows.Forms.Padding(5);
            this.txt_RobotY8.ShowText = false;
            this.txt_RobotY8.Size = new System.Drawing.Size(90, 36);
            this.txt_RobotY8.TabIndex = 28;
            this.txt_RobotY8.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_RobotY8.Watermark = "";
            // 
            // btn_SaveRobotPoints
            // 
            this.btn_SaveRobotPoints.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_SaveRobotPoints.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_SaveRobotPoints.Location = new System.Drawing.Point(9, 526);
            this.btn_SaveRobotPoints.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_SaveRobotPoints.Name = "btn_SaveRobotPoints";
            this.btn_SaveRobotPoints.Size = new System.Drawing.Size(123, 50);
            this.btn_SaveRobotPoints.TabIndex = 29;
            this.btn_SaveRobotPoints.Text = "保存位置";
            this.btn_SaveRobotPoints.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SaveRobotPoints.Click += new System.EventHandler(this.btn_SaveRobotPoints_Click);
            // 
            // btn_ReadRobotPoints
            // 
            this.btn_ReadRobotPoints.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ReadRobotPoints.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_ReadRobotPoints.Location = new System.Drawing.Point(142, 526);
            this.btn_ReadRobotPoints.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_ReadRobotPoints.Name = "btn_ReadRobotPoints";
            this.btn_ReadRobotPoints.Size = new System.Drawing.Size(123, 50);
            this.btn_ReadRobotPoints.TabIndex = 30;
            this.btn_ReadRobotPoints.Text = "读取位置";
            this.btn_ReadRobotPoints.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_ReadRobotPoints.Click += new System.EventHandler(this.btn_ReadRobotPoints_Click);
            // 
            // tp_ProductPicking
            // 
            this.tp_ProductPicking.Controls.Add(this.pnl_ProductPicking);
            this.tp_ProductPicking.Location = new System.Drawing.Point(0, 40);
            this.tp_ProductPicking.Name = "tp_ProductPicking";
            this.tp_ProductPicking.Size = new System.Drawing.Size(200, 60);
            this.tp_ProductPicking.TabIndex = 2;
            this.tp_ProductPicking.Text = "多产品定位抓取";
            this.tp_ProductPicking.UseVisualStyleBackColor = true;
            // 
            // pnl_ProductPicking
            // 
            this.pnl_ProductPicking.Controls.Add(this.grp_LocationMode);
            this.pnl_ProductPicking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_ProductPicking.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_ProductPicking.Location = new System.Drawing.Point(0, 0);
            this.pnl_ProductPicking.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_ProductPicking.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_ProductPicking.Name = "pnl_ProductPicking";
            this.pnl_ProductPicking.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.pnl_ProductPicking.Size = new System.Drawing.Size(200, 60);
            this.pnl_ProductPicking.StyleCustomMode = true;
            this.pnl_ProductPicking.TabIndex = 1;
            this.pnl_ProductPicking.Text = null;
            this.pnl_ProductPicking.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grp_LocationMode
            // 
            this.grp_LocationMode.Controls.Add(this.rad_Blob);
            this.grp_LocationMode.Controls.Add(this.rad_Template);
            this.grp_LocationMode.Controls.Add(this.pnl_Blob);
            this.grp_LocationMode.Controls.Add(this.pnl_Template);
            this.grp_LocationMode.Controls.Add(this.btn_ReferencePosition);
            this.grp_LocationMode.Controls.Add(this.pic_PickStep1);
            this.grp_LocationMode.Controls.Add(this.btn_ProductCapture);
            this.grp_LocationMode.Controls.Add(this.pic_PickStep2);
            this.grp_LocationMode.Controls.Add(this.btn_Recognize);
            this.grp_LocationMode.Controls.Add(this.pic_PickStep3);
            this.grp_LocationMode.Controls.Add(this.btn_PickPlace);
            this.grp_LocationMode.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_LocationMode.Location = new System.Drawing.Point(0, 0);
            this.grp_LocationMode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_LocationMode.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_LocationMode.Name = "grp_LocationMode";
            this.grp_LocationMode.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_LocationMode.Size = new System.Drawing.Size(1015, 646);
            this.grp_LocationMode.TabIndex = 0;
            this.grp_LocationMode.Text = "定位模式";
            this.grp_LocationMode.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rad_Blob
            // 
            this.rad_Blob.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.rad_Blob.Checked = true;
            this.rad_Blob.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rad_Blob.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.rad_Blob.Location = new System.Drawing.Point(315, 29);
            this.rad_Blob.MinimumSize = new System.Drawing.Size(1, 1);
            this.rad_Blob.Name = "rad_Blob";
            this.rad_Blob.Size = new System.Drawing.Size(147, 34);
            this.rad_Blob.TabIndex = 0;
            this.rad_Blob.Text = "Blob分析";
            this.rad_Blob.CheckedChanged += new System.EventHandler(this.rad_Blob_CheckedChanged);
            // 
            // rad_Template
            // 
            this.rad_Template.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.rad_Template.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rad_Template.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.rad_Template.Location = new System.Drawing.Point(523, 29);
            this.rad_Template.MinimumSize = new System.Drawing.Size(1, 1);
            this.rad_Template.Name = "rad_Template";
            this.rad_Template.Size = new System.Drawing.Size(156, 34);
            this.rad_Template.TabIndex = 1;
            this.rad_Template.Text = "模板匹配";
            this.rad_Template.CheckedChanged += new System.EventHandler(this.rad_Blob_CheckedChanged);
            // 
            // pnl_Blob
            // 
            this.pnl_Blob.Controls.Add(this.trk_BlobBlur);
            this.pnl_Blob.Controls.Add(this.txt_BlobBlur);
            this.pnl_Blob.Controls.Add(this.trk_BlobThreshold);
            this.pnl_Blob.Controls.Add(this.txt_BlobThreshold);
            this.pnl_Blob.Controls.Add(this.trk_BlobMaxArea);
            this.pnl_Blob.Controls.Add(this.txt_BlobMaxArea);
            this.pnl_Blob.Controls.Add(this.trk_BlobMinArea);
            this.pnl_Blob.Controls.Add(this.txt_BlobMinArea);
            this.pnl_Blob.Controls.Add(this.rad_Black);
            this.pnl_Blob.Controls.Add(this.rad_White);
            this.pnl_Blob.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_Blob.Location = new System.Drawing.Point(10, 77);
            this.pnl_Blob.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_Blob.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_Blob.Name = "pnl_Blob";
            this.pnl_Blob.Size = new System.Drawing.Size(995, 161);
            this.pnl_Blob.TabIndex = 2;
            this.pnl_Blob.Text = null;
            this.pnl_Blob.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trk_BlobBlur
            // 
            this.trk_BlobBlur.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_BlobBlur.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_BlobBlur.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_BlobBlur.LabelWidth = 94;
            this.trk_BlobBlur.Location = new System.Drawing.Point(14, 24);
            this.trk_BlobBlur.Maximum = 1000;
            this.trk_BlobBlur.Name = "trk_BlobBlur";
            this.trk_BlobBlur.Size = new System.Drawing.Size(278, 38);
            this.trk_BlobBlur.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_BlobBlur.TabIndex = 1;
            this.trk_BlobBlur.Text = "均值滤波";
            this.trk_BlobBlur.Value = 300;
            this.trk_BlobBlur.ValueChanged += new System.EventHandler(this.trk_BlobBlur_ValueChanged);
            // 
            // txt_BlobBlur
            // 
            this.txt_BlobBlur.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_BlobBlur.DoubleValue = 300D;
            this.txt_BlobBlur.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_BlobBlur.IntValue = 300;
            this.txt_BlobBlur.Location = new System.Drawing.Point(302, 24);
            this.txt_BlobBlur.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_BlobBlur.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_BlobBlur.Name = "txt_BlobBlur";
            this.txt_BlobBlur.Padding = new System.Windows.Forms.Padding(5);
            this.txt_BlobBlur.ShowText = false;
            this.txt_BlobBlur.Size = new System.Drawing.Size(112, 38);
            this.txt_BlobBlur.TabIndex = 2;
            this.txt_BlobBlur.Text = "300";
            this.txt_BlobBlur.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_BlobBlur.Watermark = "";
            // 
            // trk_BlobThreshold
            // 
            this.trk_BlobThreshold.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_BlobThreshold.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_BlobThreshold.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_BlobThreshold.LabelWidth = 94;
            this.trk_BlobThreshold.Location = new System.Drawing.Point(14, 99);
            this.trk_BlobThreshold.Maximum = 255;
            this.trk_BlobThreshold.Name = "trk_BlobThreshold";
            this.trk_BlobThreshold.Size = new System.Drawing.Size(278, 38);
            this.trk_BlobThreshold.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_BlobThreshold.TabIndex = 4;
            this.trk_BlobThreshold.Text = "动态阈值";
            this.trk_BlobThreshold.Value = 50;
            this.trk_BlobThreshold.ValueChanged += new System.EventHandler(this.trk_BlobBlur_ValueChanged);
            // 
            // txt_BlobThreshold
            // 
            this.txt_BlobThreshold.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_BlobThreshold.DoubleValue = 50D;
            this.txt_BlobThreshold.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_BlobThreshold.IntValue = 50;
            this.txt_BlobThreshold.Location = new System.Drawing.Point(302, 99);
            this.txt_BlobThreshold.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_BlobThreshold.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_BlobThreshold.Name = "txt_BlobThreshold";
            this.txt_BlobThreshold.Padding = new System.Windows.Forms.Padding(5);
            this.txt_BlobThreshold.ShowText = false;
            this.txt_BlobThreshold.Size = new System.Drawing.Size(112, 38);
            this.txt_BlobThreshold.TabIndex = 5;
            this.txt_BlobThreshold.Text = "50";
            this.txt_BlobThreshold.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_BlobThreshold.Watermark = "";
            // 
            // trk_BlobMaxArea
            // 
            this.trk_BlobMaxArea.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_BlobMaxArea.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_BlobMaxArea.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_BlobMaxArea.LabelWidth = 94;
            this.trk_BlobMaxArea.Location = new System.Drawing.Point(431, 24);
            this.trk_BlobMaxArea.Maximum = 9999999;
            this.trk_BlobMaxArea.Name = "trk_BlobMaxArea";
            this.trk_BlobMaxArea.Size = new System.Drawing.Size(278, 38);
            this.trk_BlobMaxArea.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_BlobMaxArea.TabIndex = 7;
            this.trk_BlobMaxArea.Text = "面积上限";
            this.trk_BlobMaxArea.Value = 9999999;
            this.trk_BlobMaxArea.ValueChanged += new System.EventHandler(this.trk_BlobBlur_ValueChanged);
            // 
            // txt_BlobMaxArea
            // 
            this.txt_BlobMaxArea.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_BlobMaxArea.DoubleValue = 9999999D;
            this.txt_BlobMaxArea.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_BlobMaxArea.IntValue = 9999999;
            this.txt_BlobMaxArea.Location = new System.Drawing.Point(719, 24);
            this.txt_BlobMaxArea.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_BlobMaxArea.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_BlobMaxArea.Name = "txt_BlobMaxArea";
            this.txt_BlobMaxArea.Padding = new System.Windows.Forms.Padding(5);
            this.txt_BlobMaxArea.ShowText = false;
            this.txt_BlobMaxArea.Size = new System.Drawing.Size(112, 38);
            this.txt_BlobMaxArea.TabIndex = 8;
            this.txt_BlobMaxArea.Text = "9999999";
            this.txt_BlobMaxArea.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_BlobMaxArea.Watermark = "";
            // 
            // trk_BlobMinArea
            // 
            this.trk_BlobMinArea.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_BlobMinArea.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_BlobMinArea.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_BlobMinArea.LabelWidth = 94;
            this.trk_BlobMinArea.Location = new System.Drawing.Point(431, 99);
            this.trk_BlobMinArea.Maximum = 9999999;
            this.trk_BlobMinArea.Name = "trk_BlobMinArea";
            this.trk_BlobMinArea.Size = new System.Drawing.Size(278, 38);
            this.trk_BlobMinArea.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_BlobMinArea.TabIndex = 10;
            this.trk_BlobMinArea.Text = "面积下限";
            this.trk_BlobMinArea.Value = 500;
            this.trk_BlobMinArea.ValueChanged += new System.EventHandler(this.trk_BlobBlur_ValueChanged);
            // 
            // txt_BlobMinArea
            // 
            this.txt_BlobMinArea.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_BlobMinArea.DoubleValue = 500D;
            this.txt_BlobMinArea.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_BlobMinArea.IntValue = 500;
            this.txt_BlobMinArea.Location = new System.Drawing.Point(719, 99);
            this.txt_BlobMinArea.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_BlobMinArea.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_BlobMinArea.Name = "txt_BlobMinArea";
            this.txt_BlobMinArea.Padding = new System.Windows.Forms.Padding(5);
            this.txt_BlobMinArea.ShowText = false;
            this.txt_BlobMinArea.Size = new System.Drawing.Size(112, 38);
            this.txt_BlobMinArea.TabIndex = 11;
            this.txt_BlobMinArea.Text = "500";
            this.txt_BlobMinArea.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_BlobMinArea.Watermark = "";
            // 
            // rad_Black
            // 
            this.rad_Black.BackColor = System.Drawing.Color.SkyBlue;
            this.rad_Black.Checked = true;
            this.rad_Black.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rad_Black.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.rad_Black.Location = new System.Drawing.Point(863, 24);
            this.rad_Black.MinimumSize = new System.Drawing.Size(1, 1);
            this.rad_Black.Name = "rad_Black";
            this.rad_Black.Size = new System.Drawing.Size(108, 38);
            this.rad_Black.TabIndex = 12;
            this.rad_Black.Text = "黑";
            this.rad_Black.ValueChanged += new Sunny.UI.UIRadioButton.OnValueChanged(this.rad_Black_ValueChanged);
            // 
            // rad_White
            // 
            this.rad_White.BackColor = System.Drawing.Color.SkyBlue;
            this.rad_White.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rad_White.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.rad_White.Location = new System.Drawing.Point(863, 99);
            this.rad_White.MinimumSize = new System.Drawing.Size(1, 1);
            this.rad_White.Name = "rad_White";
            this.rad_White.Size = new System.Drawing.Size(108, 38);
            this.rad_White.TabIndex = 13;
            this.rad_White.Text = "白";
            this.rad_White.ValueChanged += new Sunny.UI.UIRadioButton.OnValueChanged(this.rad_Black_ValueChanged);
            // 
            // pnl_Template
            // 
            this.pnl_Template.Controls.Add(this.trk_TemplateContrast);
            this.pnl_Template.Controls.Add(this.lbl_TemplateContrastValue);
            this.pnl_Template.Controls.Add(this.trk_MinScore);
            this.pnl_Template.Controls.Add(this.lbl_MinScoreValue);
            this.pnl_Template.Controls.Add(this.trk_Greediness);
            this.pnl_Template.Controls.Add(this.lbl_GreedinessValue);
            this.pnl_Template.Controls.Add(this.trk_ProductContrast);
            this.pnl_Template.Controls.Add(this.lbl_ProductContrastValue);
            this.pnl_Template.Controls.Add(this.trk_Overlap);
            this.pnl_Template.Controls.Add(this.lbl_OverlapValue);
            this.pnl_Template.Controls.Add(this.chk_Auto);
            this.pnl_Template.Controls.Add(this.lbl_MaterialCount);
            this.pnl_Template.Controls.Add(this.txt_MaterialCount);
            this.pnl_Template.Controls.Add(this.btn_CreateTemplate);
            this.pnl_Template.Controls.Add(this.btn_FindTemplate);
            this.pnl_Template.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_Template.Location = new System.Drawing.Point(10, 260);
            this.pnl_Template.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_Template.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_Template.Name = "pnl_Template";
            this.pnl_Template.Size = new System.Drawing.Size(995, 211);
            this.pnl_Template.TabIndex = 3;
            this.pnl_Template.Text = null;
            this.pnl_Template.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trk_TemplateContrast
            // 
            this.trk_TemplateContrast.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_TemplateContrast.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_TemplateContrast.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_TemplateContrast.LabelWidth = 110;
            this.trk_TemplateContrast.Location = new System.Drawing.Point(14, 24);
            this.trk_TemplateContrast.Minimum = 2;
            this.trk_TemplateContrast.Name = "trk_TemplateContrast";
            this.trk_TemplateContrast.Size = new System.Drawing.Size(291, 38);
            this.trk_TemplateContrast.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_TemplateContrast.TabIndex = 1;
            this.trk_TemplateContrast.Text = "模板对比度";
            this.trk_TemplateContrast.Value = 40;
            // 
            // lbl_TemplateContrastValue
            // 
            this.lbl_TemplateContrastValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_TemplateContrastValue.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_TemplateContrastValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_TemplateContrastValue.Location = new System.Drawing.Point(309, 24);
            this.lbl_TemplateContrastValue.Name = "lbl_TemplateContrastValue";
            this.lbl_TemplateContrastValue.Size = new System.Drawing.Size(105, 38);
            this.lbl_TemplateContrastValue.TabIndex = 2;
            this.lbl_TemplateContrastValue.Text = "40";
            this.lbl_TemplateContrastValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trk_MinScore
            // 
            this.trk_MinScore.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_MinScore.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_MinScore.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_MinScore.LabelWidth = 110;
            this.trk_MinScore.Location = new System.Drawing.Point(14, 86);
            this.trk_MinScore.Name = "trk_MinScore";
            this.trk_MinScore.Size = new System.Drawing.Size(291, 38);
            this.trk_MinScore.Step = 10;
            this.trk_MinScore.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_MinScore.TabIndex = 4;
            this.trk_MinScore.Text = "最小分数";
            this.trk_MinScore.Value = 50;
            // 
            // lbl_MinScoreValue
            // 
            this.lbl_MinScoreValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_MinScoreValue.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_MinScoreValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_MinScoreValue.Location = new System.Drawing.Point(309, 86);
            this.lbl_MinScoreValue.Name = "lbl_MinScoreValue";
            this.lbl_MinScoreValue.Size = new System.Drawing.Size(105, 38);
            this.lbl_MinScoreValue.TabIndex = 5;
            this.lbl_MinScoreValue.Text = "0.5 ";
            this.lbl_MinScoreValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trk_Greediness
            // 
            this.trk_Greediness.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_Greediness.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_Greediness.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_Greediness.LabelWidth = 110;
            this.trk_Greediness.Location = new System.Drawing.Point(14, 148);
            this.trk_Greediness.Name = "trk_Greediness";
            this.trk_Greediness.Size = new System.Drawing.Size(291, 38);
            this.trk_Greediness.Step = 10;
            this.trk_Greediness.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_Greediness.TabIndex = 7;
            this.trk_Greediness.Text = "贪婪度";
            this.trk_Greediness.Value = 50;
            // 
            // lbl_GreedinessValue
            // 
            this.lbl_GreedinessValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_GreedinessValue.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_GreedinessValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_GreedinessValue.Location = new System.Drawing.Point(309, 148);
            this.lbl_GreedinessValue.Name = "lbl_GreedinessValue";
            this.lbl_GreedinessValue.Size = new System.Drawing.Size(105, 38);
            this.lbl_GreedinessValue.TabIndex = 8;
            this.lbl_GreedinessValue.Text = "0.5 ";
            this.lbl_GreedinessValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trk_ProductContrast
            // 
            this.trk_ProductContrast.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_ProductContrast.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_ProductContrast.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_ProductContrast.LabelWidth = 110;
            this.trk_ProductContrast.Location = new System.Drawing.Point(431, 24);
            this.trk_ProductContrast.Minimum = 1;
            this.trk_ProductContrast.Name = "trk_ProductContrast";
            this.trk_ProductContrast.Size = new System.Drawing.Size(291, 38);
            this.trk_ProductContrast.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_ProductContrast.TabIndex = 10;
            this.trk_ProductContrast.Text = "产品对比度";
            this.trk_ProductContrast.Value = 20;
            // 
            // lbl_ProductContrastValue
            // 
            this.lbl_ProductContrastValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_ProductContrastValue.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_ProductContrastValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_ProductContrastValue.Location = new System.Drawing.Point(726, 24);
            this.lbl_ProductContrastValue.Name = "lbl_ProductContrastValue";
            this.lbl_ProductContrastValue.Size = new System.Drawing.Size(105, 38);
            this.lbl_ProductContrastValue.TabIndex = 11;
            this.lbl_ProductContrastValue.Text = "20";
            this.lbl_ProductContrastValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trk_Overlap
            // 
            this.trk_Overlap.BackColor = System.Drawing.Color.SkyBlue;
            // 
            // 
            // 
            this.trk_Overlap.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.trk_Overlap.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.trk_Overlap.LabelWidth = 110;
            this.trk_Overlap.Location = new System.Drawing.Point(431, 148);
            this.trk_Overlap.Name = "trk_Overlap";
            this.trk_Overlap.Size = new System.Drawing.Size(291, 38);
            this.trk_Overlap.Step = 10;
            this.trk_Overlap.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.trk_Overlap.TabIndex = 13;
            this.trk_Overlap.Text = "遮盖度";
            this.trk_Overlap.Value = 60;
            // 
            // lbl_OverlapValue
            // 
            this.lbl_OverlapValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_OverlapValue.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_OverlapValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_OverlapValue.Location = new System.Drawing.Point(726, 148);
            this.lbl_OverlapValue.Name = "lbl_OverlapValue";
            this.lbl_OverlapValue.Size = new System.Drawing.Size(105, 38);
            this.lbl_OverlapValue.TabIndex = 14;
            this.lbl_OverlapValue.Text = "0.6";
            this.lbl_OverlapValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chk_Auto
            // 
            this.chk_Auto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.chk_Auto.Checked = true;
            this.chk_Auto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chk_Auto.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.chk_Auto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.chk_Auto.Location = new System.Drawing.Point(431, 86);
            this.chk_Auto.MinimumSize = new System.Drawing.Size(1, 1);
            this.chk_Auto.Name = "chk_Auto";
            this.chk_Auto.Size = new System.Drawing.Size(105, 38);
            this.chk_Auto.TabIndex = 15;
            this.chk_Auto.Text = "Auto";
            // 
            // lbl_MaterialCount
            // 
            this.lbl_MaterialCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_MaterialCount.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_MaterialCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_MaterialCount.Location = new System.Drawing.Point(572, 86);
            this.lbl_MaterialCount.Name = "lbl_MaterialCount";
            this.lbl_MaterialCount.Size = new System.Drawing.Size(145, 38);
            this.lbl_MaterialCount.TabIndex = 16;
            this.lbl_MaterialCount.Text = "共有几种物料：";
            this.lbl_MaterialCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_MaterialCount
            // 
            this.txt_MaterialCount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_MaterialCount.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.txt_MaterialCount.Location = new System.Drawing.Point(719, 86);
            this.txt_MaterialCount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_MaterialCount.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_MaterialCount.Name = "txt_MaterialCount";
            this.txt_MaterialCount.Padding = new System.Windows.Forms.Padding(5);
            this.txt_MaterialCount.ShowText = false;
            this.txt_MaterialCount.Size = new System.Drawing.Size(112, 38);
            this.txt_MaterialCount.TabIndex = 17;
            this.txt_MaterialCount.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_MaterialCount.Watermark = "";
            this.txt_MaterialCount.TextChanged += new System.EventHandler(this.txt_MaterialCount_TextChanged);
            // 
            // btn_CreateTemplate
            // 
            this.btn_CreateTemplate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_CreateTemplate.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_CreateTemplate.Location = new System.Drawing.Point(851, 24);
            this.btn_CreateTemplate.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_CreateTemplate.Name = "btn_CreateTemplate";
            this.btn_CreateTemplate.Size = new System.Drawing.Size(130, 66);
            this.btn_CreateTemplate.TabIndex = 18;
            this.btn_CreateTemplate.Text = "创建模板";
            this.btn_CreateTemplate.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_CreateTemplate.Click += new System.EventHandler(this.btn_CreateTemplate_Click);
            // 
            // btn_FindTemplate
            // 
            this.btn_FindTemplate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_FindTemplate.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_FindTemplate.Location = new System.Drawing.Point(851, 120);
            this.btn_FindTemplate.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_FindTemplate.Name = "btn_FindTemplate";
            this.btn_FindTemplate.Size = new System.Drawing.Size(130, 66);
            this.btn_FindTemplate.TabIndex = 19;
            this.btn_FindTemplate.Text = "查找模板";
            this.btn_FindTemplate.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_FindTemplate.Click += new System.EventHandler(this.btn_FindTemplate_Click);
            // 
            // btn_ReferencePosition
            // 
            this.btn_ReferencePosition.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ReferencePosition.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_ReferencePosition.Location = new System.Drawing.Point(18, 508);
            this.btn_ReferencePosition.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_ReferencePosition.Name = "btn_ReferencePosition";
            this.btn_ReferencePosition.Size = new System.Drawing.Size(181, 102);
            this.btn_ReferencePosition.TabIndex = 4;
            this.btn_ReferencePosition.Text = "运动到基准位置";
            this.btn_ReferencePosition.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_ReferencePosition.Click += new System.EventHandler(this.btn_ReferencePosition_Click);
            // 
            // pic_PickStep1
            // 
            this.pic_PickStep1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.pic_PickStep1.Image = global::VisionMotionPlatform.Properties.Resources.NextStep;
            this.pic_PickStep1.Location = new System.Drawing.Point(205, 540);
            this.pic_PickStep1.Name = "pic_PickStep1";
            this.pic_PickStep1.Size = new System.Drawing.Size(73, 38);
            this.pic_PickStep1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_PickStep1.TabIndex = 5;
            this.pic_PickStep1.TabStop = false;
            // 
            // btn_ProductCapture
            // 
            this.btn_ProductCapture.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ProductCapture.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_ProductCapture.Location = new System.Drawing.Point(284, 508);
            this.btn_ProductCapture.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_ProductCapture.Name = "btn_ProductCapture";
            this.btn_ProductCapture.Size = new System.Drawing.Size(181, 102);
            this.btn_ProductCapture.TabIndex = 6;
            this.btn_ProductCapture.Text = "拍照抓图";
            this.btn_ProductCapture.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_ProductCapture.Click += new System.EventHandler(this.btn_ProductCapture_Click);
            // 
            // pic_PickStep2
            // 
            this.pic_PickStep2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.pic_PickStep2.Image = global::VisionMotionPlatform.Properties.Resources.NextStep;
            this.pic_PickStep2.Location = new System.Drawing.Point(471, 540);
            this.pic_PickStep2.Name = "pic_PickStep2";
            this.pic_PickStep2.Size = new System.Drawing.Size(73, 38);
            this.pic_PickStep2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_PickStep2.TabIndex = 7;
            this.pic_PickStep2.TabStop = false;
            // 
            // btn_Recognize
            // 
            this.btn_Recognize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Recognize.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_Recognize.Location = new System.Drawing.Point(550, 508);
            this.btn_Recognize.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Recognize.Name = "btn_Recognize";
            this.btn_Recognize.Size = new System.Drawing.Size(181, 102);
            this.btn_Recognize.TabIndex = 8;
            this.btn_Recognize.Text = "识别目标";
            this.btn_Recognize.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Recognize.Click += new System.EventHandler(this.btn_Recognize_Click);
            // 
            // pic_PickStep3
            // 
            this.pic_PickStep3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.pic_PickStep3.Image = global::VisionMotionPlatform.Properties.Resources.NextStep;
            this.pic_PickStep3.Location = new System.Drawing.Point(737, 540);
            this.pic_PickStep3.Name = "pic_PickStep3";
            this.pic_PickStep3.Size = new System.Drawing.Size(73, 38);
            this.pic_PickStep3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_PickStep3.TabIndex = 9;
            this.pic_PickStep3.TabStop = false;
            // 
            // btn_PickPlace
            // 
            this.btn_PickPlace.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_PickPlace.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_PickPlace.Location = new System.Drawing.Point(816, 508);
            this.btn_PickPlace.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_PickPlace.Name = "btn_PickPlace";
            this.btn_PickPlace.Size = new System.Drawing.Size(181, 102);
            this.btn_PickPlace.TabIndex = 10;
            this.btn_PickPlace.Text = "任意抓取摆放";
            this.btn_PickPlace.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_PickPlace.Click += new System.EventHandler(this.btn_PickPlace_Click);
            // 
            // tp_ContourTracking
            // 
            this.tp_ContourTracking.Controls.Add(this.pnl_ContourTracking);
            this.tp_ContourTracking.Location = new System.Drawing.Point(0, 40);
            this.tp_ContourTracking.Name = "tp_ContourTracking";
            this.tp_ContourTracking.Size = new System.Drawing.Size(200, 60);
            this.tp_ContourTracking.TabIndex = 3;
            this.tp_ContourTracking.Text = "循迹行走";
            this.tp_ContourTracking.UseVisualStyleBackColor = true;
            // 
            // pnl_ContourTracking
            // 
            this.pnl_ContourTracking.Controls.Add(this.rad_CaptureContour);
            this.pnl_ContourTracking.Controls.Add(this.btn_LoadImage);
            this.pnl_ContourTracking.Controls.Add(this.btn_ExtractContour);
            this.pnl_ContourTracking.Controls.Add(this.btn_AutoDraw);
            this.pnl_ContourTracking.Controls.Add(this.pic_ContourStep0);
            this.pnl_ContourTracking.Controls.Add(this.pic_ContourStep1);
            this.pnl_ContourTracking.Controls.Add(this.pnl_ContourBackground);
            this.pnl_ContourTracking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_ContourTracking.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.pnl_ContourTracking.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_ContourTracking.Location = new System.Drawing.Point(0, 0);
            this.pnl_ContourTracking.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_ContourTracking.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_ContourTracking.Name = "pnl_ContourTracking";
            this.pnl_ContourTracking.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.pnl_ContourTracking.Size = new System.Drawing.Size(200, 60);
            this.pnl_ContourTracking.StyleCustomMode = true;
            this.pnl_ContourTracking.TabIndex = 1;
            this.pnl_ContourTracking.Text = null;
            this.pnl_ContourTracking.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rad_CaptureContour
            // 
            this.rad_CaptureContour.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.rad_CaptureContour.Checked = true;
            this.rad_CaptureContour.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rad_CaptureContour.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.rad_CaptureContour.Location = new System.Drawing.Point(56, 79);
            this.rad_CaptureContour.MinimumSize = new System.Drawing.Size(1, 1);
            this.rad_CaptureContour.Name = "rad_CaptureContour";
            this.rad_CaptureContour.Size = new System.Drawing.Size(165, 39);
            this.rad_CaptureContour.TabIndex = 0;
            this.rad_CaptureContour.Text = "采集轮廓";
            // 
            // btn_LoadImage
            // 
            this.btn_LoadImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_LoadImage.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_LoadImage.Location = new System.Drawing.Point(388, 30);
            this.btn_LoadImage.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_LoadImage.Name = "btn_LoadImage";
            this.btn_LoadImage.Size = new System.Drawing.Size(239, 103);
            this.btn_LoadImage.TabIndex = 1;
            this.btn_LoadImage.Text = "加载图像";
            this.btn_LoadImage.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_LoadImage.Click += new System.EventHandler(this.btn_LoadImage_Click);
            // 
            // btn_ExtractContour
            // 
            this.btn_ExtractContour.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ExtractContour.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_ExtractContour.Location = new System.Drawing.Point(388, 271);
            this.btn_ExtractContour.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_ExtractContour.Name = "btn_ExtractContour";
            this.btn_ExtractContour.Size = new System.Drawing.Size(239, 103);
            this.btn_ExtractContour.TabIndex = 2;
            this.btn_ExtractContour.Text = "提取轮廓";
            this.btn_ExtractContour.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_ExtractContour.Click += new System.EventHandler(this.btn_ExtractContour_Click);
            // 
            // btn_AutoDraw
            // 
            this.btn_AutoDraw.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AutoDraw.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.btn_AutoDraw.Location = new System.Drawing.Point(388, 512);
            this.btn_AutoDraw.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_AutoDraw.Name = "btn_AutoDraw";
            this.btn_AutoDraw.Size = new System.Drawing.Size(239, 103);
            this.btn_AutoDraw.TabIndex = 3;
            this.btn_AutoDraw.Text = "自动绘制";
            this.btn_AutoDraw.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_AutoDraw.Click += new System.EventHandler(this.btn_AutoDraw_Click);
            // 
            // pic_ContourStep0
            // 
            this.pic_ContourStep0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.pic_ContourStep0.Image = global::VisionMotionPlatform.Properties.Resources.ContourStep;
            this.pic_ContourStep0.Location = new System.Drawing.Point(437, 167);
            this.pic_ContourStep0.Name = "pic_ContourStep0";
            this.pic_ContourStep0.Size = new System.Drawing.Size(141, 68);
            this.pic_ContourStep0.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_ContourStep0.TabIndex = 4;
            this.pic_ContourStep0.TabStop = false;
            // 
            // pic_ContourStep1
            // 
            this.pic_ContourStep1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.pic_ContourStep1.Image = global::VisionMotionPlatform.Properties.Resources.ContourStep;
            this.pic_ContourStep1.Location = new System.Drawing.Point(437, 408);
            this.pic_ContourStep1.Name = "pic_ContourStep1";
            this.pic_ContourStep1.Size = new System.Drawing.Size(141, 68);
            this.pic_ContourStep1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_ContourStep1.TabIndex = 5;
            this.pic_ContourStep1.TabStop = false;
            // 
            // pnl_ContourBackground
            // 
            this.pnl_ContourBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_ContourBackground.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_ContourBackground.Location = new System.Drawing.Point(0, 0);
            this.pnl_ContourBackground.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_ContourBackground.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_ContourBackground.Name = "pnl_ContourBackground";
            this.pnl_ContourBackground.Size = new System.Drawing.Size(200, 60);
            this.pnl_ContourBackground.TabIndex = 6;
            this.pnl_ContourBackground.Text = null;
            this.pnl_ContourBackground.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tp_IOMonitor
            // 
            this.tp_IOMonitor.Controls.Add(this.pnl_IOMonitor);
            this.tp_IOMonitor.Location = new System.Drawing.Point(0, 40);
            this.tp_IOMonitor.Name = "tp_IOMonitor";
            this.tp_IOMonitor.Size = new System.Drawing.Size(1019, 649);
            this.tp_IOMonitor.TabIndex = 4;
            this.tp_IOMonitor.Text = "IO监控";
            this.tp_IOMonitor.UseVisualStyleBackColor = true;
            // 
            // pnl_IOMonitor
            // 
            this.pnl_IOMonitor.Controls.Add(this.grp_AxisSignals);
            this.pnl_IOMonitor.Controls.Add(this.grp_InputSignals);
            this.pnl_IOMonitor.Controls.Add(this.grp_OutputSignals);
            this.pnl_IOMonitor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_IOMonitor.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_IOMonitor.Location = new System.Drawing.Point(0, 0);
            this.pnl_IOMonitor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_IOMonitor.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_IOMonitor.Name = "pnl_IOMonitor";
            this.pnl_IOMonitor.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.pnl_IOMonitor.Size = new System.Drawing.Size(1019, 649);
            this.pnl_IOMonitor.StyleCustomMode = true;
            this.pnl_IOMonitor.TabIndex = 1;
            this.pnl_IOMonitor.Text = null;
            this.pnl_IOMonitor.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grp_AxisSignals
            // 
            this.grp_AxisSignals.Controls.Add(this.lbl_Axis0);
            this.grp_AxisSignals.Controls.Add(this.lbl_Axis1);
            this.grp_AxisSignals.Controls.Add(this.lbl_Axis2);
            this.grp_AxisSignals.Controls.Add(this.lbl_Axis3);
            this.grp_AxisSignals.Controls.Add(this.lbl_SignalElPlus);
            this.grp_AxisSignals.Controls.Add(this.pic_EL0p);
            this.grp_AxisSignals.Controls.Add(this.pic_EL1p);
            this.grp_AxisSignals.Controls.Add(this.pic_EL2p);
            this.grp_AxisSignals.Controls.Add(this.pic_EL3p);
            this.grp_AxisSignals.Controls.Add(this.lbl_SignalElMinus);
            this.grp_AxisSignals.Controls.Add(this.pic_EL0n);
            this.grp_AxisSignals.Controls.Add(this.pic_EL1n);
            this.grp_AxisSignals.Controls.Add(this.pic_EL2n);
            this.grp_AxisSignals.Controls.Add(this.pic_EL3n);
            this.grp_AxisSignals.Controls.Add(this.lbl_SignalOrg);
            this.grp_AxisSignals.Controls.Add(this.pic_ORG0);
            this.grp_AxisSignals.Controls.Add(this.pic_ORG1);
            this.grp_AxisSignals.Controls.Add(this.pic_ORG2);
            this.grp_AxisSignals.Controls.Add(this.pic_ORG3);
            this.grp_AxisSignals.Controls.Add(this.lbl_SignalAlm);
            this.grp_AxisSignals.Controls.Add(this.pic_ALM0);
            this.grp_AxisSignals.Controls.Add(this.pic_ALM1);
            this.grp_AxisSignals.Controls.Add(this.pic_ALM2);
            this.grp_AxisSignals.Controls.Add(this.pic_ALM3);
            this.grp_AxisSignals.Controls.Add(this.lbl_SignalRdy);
            this.grp_AxisSignals.Controls.Add(this.pic_RDY0);
            this.grp_AxisSignals.Controls.Add(this.pic_RDY1);
            this.grp_AxisSignals.Controls.Add(this.pic_RDY2);
            this.grp_AxisSignals.Controls.Add(this.pic_RDY3);
            this.grp_AxisSignals.Controls.Add(this.lbl_SignalInp);
            this.grp_AxisSignals.Controls.Add(this.pic_INP0);
            this.grp_AxisSignals.Controls.Add(this.pic_INP1);
            this.grp_AxisSignals.Controls.Add(this.pic_INP2);
            this.grp_AxisSignals.Controls.Add(this.pic_INP3);
            this.grp_AxisSignals.Controls.Add(this.lbl_SignalSevon);
            this.grp_AxisSignals.Controls.Add(this.SEVON0);
            this.grp_AxisSignals.Controls.Add(this.SEVON1);
            this.grp_AxisSignals.Controls.Add(this.SEVON2);
            this.grp_AxisSignals.Controls.Add(this.SEVON3);
            this.grp_AxisSignals.Controls.Add(this.lbl_SignalErc);
            this.grp_AxisSignals.Controls.Add(this.ERC0);
            this.grp_AxisSignals.Controls.Add(this.ERC1);
            this.grp_AxisSignals.Controls.Add(this.ERC2);
            this.grp_AxisSignals.Controls.Add(this.ERC3);
            this.grp_AxisSignals.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_AxisSignals.Location = new System.Drawing.Point(10, 3);
            this.grp_AxisSignals.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_AxisSignals.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_AxisSignals.Name = "grp_AxisSignals";
            this.grp_AxisSignals.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_AxisSignals.Size = new System.Drawing.Size(995, 220);
            this.grp_AxisSignals.TabIndex = 0;
            this.grp_AxisSignals.Text = "专用信号状态";
            this.grp_AxisSignals.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Axis0
            // 
            this.lbl_Axis0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Axis0.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Axis0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Axis0.Location = new System.Drawing.Point(10, 58);
            this.lbl_Axis0.Name = "lbl_Axis0";
            this.lbl_Axis0.Size = new System.Drawing.Size(129, 32);
            this.lbl_Axis0.TabIndex = 0;
            this.lbl_Axis0.Text = "X轴（0）";
            this.lbl_Axis0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Axis1
            // 
            this.lbl_Axis1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Axis1.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Axis1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Axis1.Location = new System.Drawing.Point(10, 98);
            this.lbl_Axis1.Name = "lbl_Axis1";
            this.lbl_Axis1.Size = new System.Drawing.Size(129, 32);
            this.lbl_Axis1.TabIndex = 1;
            this.lbl_Axis1.Text = "Y轴（1）";
            this.lbl_Axis1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Axis2
            // 
            this.lbl_Axis2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Axis2.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Axis2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Axis2.Location = new System.Drawing.Point(10, 138);
            this.lbl_Axis2.Name = "lbl_Axis2";
            this.lbl_Axis2.Size = new System.Drawing.Size(129, 32);
            this.lbl_Axis2.TabIndex = 2;
            this.lbl_Axis2.Text = "Z轴（2）";
            this.lbl_Axis2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Axis3
            // 
            this.lbl_Axis3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Axis3.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Axis3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Axis3.Location = new System.Drawing.Point(10, 178);
            this.lbl_Axis3.Name = "lbl_Axis3";
            this.lbl_Axis3.Size = new System.Drawing.Size(129, 32);
            this.lbl_Axis3.TabIndex = 3;
            this.lbl_Axis3.Text = "旋转轴（3）";
            this.lbl_Axis3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_SignalElPlus
            // 
            this.lbl_SignalElPlus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_SignalElPlus.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_SignalElPlus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_SignalElPlus.Location = new System.Drawing.Point(139, 22);
            this.lbl_SignalElPlus.Name = "lbl_SignalElPlus";
            this.lbl_SignalElPlus.Size = new System.Drawing.Size(84, 30);
            this.lbl_SignalElPlus.TabIndex = 4;
            this.lbl_SignalElPlus.Text = "EL+";
            this.lbl_SignalElPlus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_EL0p
            // 
            this.pic_EL0p.AccessibleName = "X轴（0） EL+";
            this.pic_EL0p.BackColor = System.Drawing.Color.Gray;
            this.pic_EL0p.Location = new System.Drawing.Point(153, 58);
            this.pic_EL0p.Name = "pic_EL0p";
            this.pic_EL0p.Size = new System.Drawing.Size(56, 32);
            this.pic_EL0p.TabIndex = 5;
            this.pic_EL0p.TabStop = false;
            // 
            // pic_EL1p
            // 
            this.pic_EL1p.AccessibleName = "Y轴（1） EL+";
            this.pic_EL1p.BackColor = System.Drawing.Color.Gray;
            this.pic_EL1p.Location = new System.Drawing.Point(153, 98);
            this.pic_EL1p.Name = "pic_EL1p";
            this.pic_EL1p.Size = new System.Drawing.Size(56, 32);
            this.pic_EL1p.TabIndex = 6;
            this.pic_EL1p.TabStop = false;
            // 
            // pic_EL2p
            // 
            this.pic_EL2p.AccessibleName = "Z轴（2） EL+";
            this.pic_EL2p.BackColor = System.Drawing.Color.Gray;
            this.pic_EL2p.Location = new System.Drawing.Point(153, 138);
            this.pic_EL2p.Name = "pic_EL2p";
            this.pic_EL2p.Size = new System.Drawing.Size(56, 32);
            this.pic_EL2p.TabIndex = 7;
            this.pic_EL2p.TabStop = false;
            // 
            // pic_EL3p
            // 
            this.pic_EL3p.AccessibleName = "旋转轴（3） EL+";
            this.pic_EL3p.BackColor = System.Drawing.Color.Gray;
            this.pic_EL3p.Location = new System.Drawing.Point(153, 178);
            this.pic_EL3p.Name = "pic_EL3p";
            this.pic_EL3p.Size = new System.Drawing.Size(56, 32);
            this.pic_EL3p.TabIndex = 8;
            this.pic_EL3p.TabStop = false;
            // 
            // lbl_SignalElMinus
            // 
            this.lbl_SignalElMinus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_SignalElMinus.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_SignalElMinus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_SignalElMinus.Location = new System.Drawing.Point(237, 22);
            this.lbl_SignalElMinus.Name = "lbl_SignalElMinus";
            this.lbl_SignalElMinus.Size = new System.Drawing.Size(84, 30);
            this.lbl_SignalElMinus.TabIndex = 9;
            this.lbl_SignalElMinus.Text = "EL-";
            this.lbl_SignalElMinus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_EL0n
            // 
            this.pic_EL0n.AccessibleName = "X轴（0） EL-";
            this.pic_EL0n.BackColor = System.Drawing.Color.Gray;
            this.pic_EL0n.Location = new System.Drawing.Point(251, 58);
            this.pic_EL0n.Name = "pic_EL0n";
            this.pic_EL0n.Size = new System.Drawing.Size(56, 32);
            this.pic_EL0n.TabIndex = 10;
            this.pic_EL0n.TabStop = false;
            // 
            // pic_EL1n
            // 
            this.pic_EL1n.AccessibleName = "Y轴（1） EL-";
            this.pic_EL1n.BackColor = System.Drawing.Color.Gray;
            this.pic_EL1n.Location = new System.Drawing.Point(251, 98);
            this.pic_EL1n.Name = "pic_EL1n";
            this.pic_EL1n.Size = new System.Drawing.Size(56, 32);
            this.pic_EL1n.TabIndex = 11;
            this.pic_EL1n.TabStop = false;
            // 
            // pic_EL2n
            // 
            this.pic_EL2n.AccessibleName = "Z轴（2） EL-";
            this.pic_EL2n.BackColor = System.Drawing.Color.Gray;
            this.pic_EL2n.Location = new System.Drawing.Point(251, 138);
            this.pic_EL2n.Name = "pic_EL2n";
            this.pic_EL2n.Size = new System.Drawing.Size(56, 32);
            this.pic_EL2n.TabIndex = 12;
            this.pic_EL2n.TabStop = false;
            // 
            // pic_EL3n
            // 
            this.pic_EL3n.AccessibleName = "旋转轴（3） EL-";
            this.pic_EL3n.BackColor = System.Drawing.Color.Gray;
            this.pic_EL3n.Location = new System.Drawing.Point(251, 178);
            this.pic_EL3n.Name = "pic_EL3n";
            this.pic_EL3n.Size = new System.Drawing.Size(56, 32);
            this.pic_EL3n.TabIndex = 13;
            this.pic_EL3n.TabStop = false;
            // 
            // lbl_SignalOrg
            // 
            this.lbl_SignalOrg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_SignalOrg.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_SignalOrg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_SignalOrg.Location = new System.Drawing.Point(335, 22);
            this.lbl_SignalOrg.Name = "lbl_SignalOrg";
            this.lbl_SignalOrg.Size = new System.Drawing.Size(84, 30);
            this.lbl_SignalOrg.TabIndex = 14;
            this.lbl_SignalOrg.Text = "ORG";
            this.lbl_SignalOrg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_ORG0
            // 
            this.pic_ORG0.AccessibleName = "X轴（0） ORG";
            this.pic_ORG0.BackColor = System.Drawing.Color.Gray;
            this.pic_ORG0.Location = new System.Drawing.Point(349, 58);
            this.pic_ORG0.Name = "pic_ORG0";
            this.pic_ORG0.Size = new System.Drawing.Size(56, 32);
            this.pic_ORG0.TabIndex = 15;
            this.pic_ORG0.TabStop = false;
            // 
            // pic_ORG1
            // 
            this.pic_ORG1.AccessibleName = "Y轴（1） ORG";
            this.pic_ORG1.BackColor = System.Drawing.Color.Gray;
            this.pic_ORG1.Location = new System.Drawing.Point(349, 98);
            this.pic_ORG1.Name = "pic_ORG1";
            this.pic_ORG1.Size = new System.Drawing.Size(56, 32);
            this.pic_ORG1.TabIndex = 16;
            this.pic_ORG1.TabStop = false;
            // 
            // pic_ORG2
            // 
            this.pic_ORG2.AccessibleName = "Z轴（2） ORG";
            this.pic_ORG2.BackColor = System.Drawing.Color.Gray;
            this.pic_ORG2.Location = new System.Drawing.Point(349, 138);
            this.pic_ORG2.Name = "pic_ORG2";
            this.pic_ORG2.Size = new System.Drawing.Size(56, 32);
            this.pic_ORG2.TabIndex = 17;
            this.pic_ORG2.TabStop = false;
            // 
            // pic_ORG3
            // 
            this.pic_ORG3.AccessibleName = "旋转轴（3） ORG";
            this.pic_ORG3.BackColor = System.Drawing.Color.Gray;
            this.pic_ORG3.Location = new System.Drawing.Point(349, 178);
            this.pic_ORG3.Name = "pic_ORG3";
            this.pic_ORG3.Size = new System.Drawing.Size(56, 32);
            this.pic_ORG3.TabIndex = 18;
            this.pic_ORG3.TabStop = false;
            // 
            // lbl_SignalAlm
            // 
            this.lbl_SignalAlm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_SignalAlm.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_SignalAlm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_SignalAlm.Location = new System.Drawing.Point(433, 22);
            this.lbl_SignalAlm.Name = "lbl_SignalAlm";
            this.lbl_SignalAlm.Size = new System.Drawing.Size(84, 30);
            this.lbl_SignalAlm.TabIndex = 19;
            this.lbl_SignalAlm.Text = "ALM";
            this.lbl_SignalAlm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_ALM0
            // 
            this.pic_ALM0.AccessibleName = "X轴（0） ALM";
            this.pic_ALM0.BackColor = System.Drawing.Color.Gray;
            this.pic_ALM0.Location = new System.Drawing.Point(447, 58);
            this.pic_ALM0.Name = "pic_ALM0";
            this.pic_ALM0.Size = new System.Drawing.Size(56, 32);
            this.pic_ALM0.TabIndex = 20;
            this.pic_ALM0.TabStop = false;
            // 
            // pic_ALM1
            // 
            this.pic_ALM1.AccessibleName = "Y轴（1） ALM";
            this.pic_ALM1.BackColor = System.Drawing.Color.Gray;
            this.pic_ALM1.Location = new System.Drawing.Point(447, 98);
            this.pic_ALM1.Name = "pic_ALM1";
            this.pic_ALM1.Size = new System.Drawing.Size(56, 32);
            this.pic_ALM1.TabIndex = 21;
            this.pic_ALM1.TabStop = false;
            // 
            // pic_ALM2
            // 
            this.pic_ALM2.AccessibleName = "Z轴（2） ALM";
            this.pic_ALM2.BackColor = System.Drawing.Color.Gray;
            this.pic_ALM2.Location = new System.Drawing.Point(447, 138);
            this.pic_ALM2.Name = "pic_ALM2";
            this.pic_ALM2.Size = new System.Drawing.Size(56, 32);
            this.pic_ALM2.TabIndex = 22;
            this.pic_ALM2.TabStop = false;
            // 
            // pic_ALM3
            // 
            this.pic_ALM3.AccessibleName = "旋转轴（3） ALM";
            this.pic_ALM3.BackColor = System.Drawing.Color.Gray;
            this.pic_ALM3.Location = new System.Drawing.Point(447, 178);
            this.pic_ALM3.Name = "pic_ALM3";
            this.pic_ALM3.Size = new System.Drawing.Size(56, 32);
            this.pic_ALM3.TabIndex = 23;
            this.pic_ALM3.TabStop = false;
            // 
            // lbl_SignalRdy
            // 
            this.lbl_SignalRdy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_SignalRdy.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_SignalRdy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_SignalRdy.Location = new System.Drawing.Point(531, 22);
            this.lbl_SignalRdy.Name = "lbl_SignalRdy";
            this.lbl_SignalRdy.Size = new System.Drawing.Size(84, 30);
            this.lbl_SignalRdy.TabIndex = 24;
            this.lbl_SignalRdy.Text = "RDY";
            this.lbl_SignalRdy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_RDY0
            // 
            this.pic_RDY0.AccessibleName = "X轴（0） RDY";
            this.pic_RDY0.BackColor = System.Drawing.Color.Gray;
            this.pic_RDY0.Location = new System.Drawing.Point(545, 58);
            this.pic_RDY0.Name = "pic_RDY0";
            this.pic_RDY0.Size = new System.Drawing.Size(56, 32);
            this.pic_RDY0.TabIndex = 25;
            this.pic_RDY0.TabStop = false;
            // 
            // pic_RDY1
            // 
            this.pic_RDY1.AccessibleName = "Y轴（1） RDY";
            this.pic_RDY1.BackColor = System.Drawing.Color.Gray;
            this.pic_RDY1.Location = new System.Drawing.Point(545, 98);
            this.pic_RDY1.Name = "pic_RDY1";
            this.pic_RDY1.Size = new System.Drawing.Size(56, 32);
            this.pic_RDY1.TabIndex = 26;
            this.pic_RDY1.TabStop = false;
            // 
            // pic_RDY2
            // 
            this.pic_RDY2.AccessibleName = "Z轴（2） RDY";
            this.pic_RDY2.BackColor = System.Drawing.Color.Gray;
            this.pic_RDY2.Location = new System.Drawing.Point(545, 138);
            this.pic_RDY2.Name = "pic_RDY2";
            this.pic_RDY2.Size = new System.Drawing.Size(56, 32);
            this.pic_RDY2.TabIndex = 27;
            this.pic_RDY2.TabStop = false;
            // 
            // pic_RDY3
            // 
            this.pic_RDY3.AccessibleName = "旋转轴（3） RDY";
            this.pic_RDY3.BackColor = System.Drawing.Color.Gray;
            this.pic_RDY3.Location = new System.Drawing.Point(545, 178);
            this.pic_RDY3.Name = "pic_RDY3";
            this.pic_RDY3.Size = new System.Drawing.Size(56, 32);
            this.pic_RDY3.TabIndex = 28;
            this.pic_RDY3.TabStop = false;
            // 
            // lbl_SignalInp
            // 
            this.lbl_SignalInp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_SignalInp.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_SignalInp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_SignalInp.Location = new System.Drawing.Point(629, 22);
            this.lbl_SignalInp.Name = "lbl_SignalInp";
            this.lbl_SignalInp.Size = new System.Drawing.Size(84, 30);
            this.lbl_SignalInp.TabIndex = 29;
            this.lbl_SignalInp.Text = "INP";
            this.lbl_SignalInp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_INP0
            // 
            this.pic_INP0.AccessibleName = "X轴（0） INP";
            this.pic_INP0.BackColor = System.Drawing.Color.Gray;
            this.pic_INP0.Location = new System.Drawing.Point(643, 58);
            this.pic_INP0.Name = "pic_INP0";
            this.pic_INP0.Size = new System.Drawing.Size(56, 32);
            this.pic_INP0.TabIndex = 30;
            this.pic_INP0.TabStop = false;
            // 
            // pic_INP1
            // 
            this.pic_INP1.AccessibleName = "Y轴（1） INP";
            this.pic_INP1.BackColor = System.Drawing.Color.Gray;
            this.pic_INP1.Location = new System.Drawing.Point(643, 98);
            this.pic_INP1.Name = "pic_INP1";
            this.pic_INP1.Size = new System.Drawing.Size(56, 32);
            this.pic_INP1.TabIndex = 31;
            this.pic_INP1.TabStop = false;
            // 
            // pic_INP2
            // 
            this.pic_INP2.AccessibleName = "Z轴（2） INP";
            this.pic_INP2.BackColor = System.Drawing.Color.Gray;
            this.pic_INP2.Location = new System.Drawing.Point(643, 138);
            this.pic_INP2.Name = "pic_INP2";
            this.pic_INP2.Size = new System.Drawing.Size(56, 32);
            this.pic_INP2.TabIndex = 32;
            this.pic_INP2.TabStop = false;
            // 
            // pic_INP3
            // 
            this.pic_INP3.AccessibleName = "旋转轴（3） INP";
            this.pic_INP3.BackColor = System.Drawing.Color.Gray;
            this.pic_INP3.Location = new System.Drawing.Point(643, 178);
            this.pic_INP3.Name = "pic_INP3";
            this.pic_INP3.Size = new System.Drawing.Size(56, 32);
            this.pic_INP3.TabIndex = 33;
            this.pic_INP3.TabStop = false;
            // 
            // lbl_SignalSevon
            // 
            this.lbl_SignalSevon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_SignalSevon.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_SignalSevon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_SignalSevon.Location = new System.Drawing.Point(722, 22);
            this.lbl_SignalSevon.Name = "lbl_SignalSevon";
            this.lbl_SignalSevon.Size = new System.Drawing.Size(140, 30);
            this.lbl_SignalSevon.TabIndex = 34;
            this.lbl_SignalSevon.Text = "SEVON(交互)";
            this.lbl_SignalSevon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SEVON0
            // 
            this.SEVON0.AccessibleName = "X轴（0） SEVON(交互)";
            this.SEVON0.BackColor = System.Drawing.Color.Gray;
            this.SEVON0.Location = new System.Drawing.Point(764, 58);
            this.SEVON0.Name = "SEVON0";
            this.SEVON0.Size = new System.Drawing.Size(56, 32);
            this.SEVON0.TabIndex = 35;
            this.SEVON0.TabStop = false;
            // 
            // SEVON1
            // 
            this.SEVON1.AccessibleName = "Y轴（1） SEVON(交互)";
            this.SEVON1.BackColor = System.Drawing.Color.Gray;
            this.SEVON1.Location = new System.Drawing.Point(764, 98);
            this.SEVON1.Name = "SEVON1";
            this.SEVON1.Size = new System.Drawing.Size(56, 32);
            this.SEVON1.TabIndex = 36;
            this.SEVON1.TabStop = false;
            // 
            // SEVON2
            // 
            this.SEVON2.AccessibleName = "Z轴（2） SEVON(交互)";
            this.SEVON2.BackColor = System.Drawing.Color.Gray;
            this.SEVON2.Location = new System.Drawing.Point(764, 138);
            this.SEVON2.Name = "SEVON2";
            this.SEVON2.Size = new System.Drawing.Size(56, 32);
            this.SEVON2.TabIndex = 37;
            this.SEVON2.TabStop = false;
            // 
            // SEVON3
            // 
            this.SEVON3.AccessibleName = "旋转轴（3） SEVON(交互)";
            this.SEVON3.BackColor = System.Drawing.Color.Gray;
            this.SEVON3.Location = new System.Drawing.Point(764, 178);
            this.SEVON3.Name = "SEVON3";
            this.SEVON3.Size = new System.Drawing.Size(56, 32);
            this.SEVON3.TabIndex = 38;
            this.SEVON3.TabStop = false;
            // 
            // lbl_SignalErc
            // 
            this.lbl_SignalErc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_SignalErc.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_SignalErc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_SignalErc.Location = new System.Drawing.Point(891, 22);
            this.lbl_SignalErc.Name = "lbl_SignalErc";
            this.lbl_SignalErc.Size = new System.Drawing.Size(84, 30);
            this.lbl_SignalErc.TabIndex = 39;
            this.lbl_SignalErc.Text = "ERC";
            this.lbl_SignalErc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ERC0
            // 
            this.ERC0.AccessibleName = "X轴（0） ERC";
            this.ERC0.BackColor = System.Drawing.Color.Gray;
            this.ERC0.Location = new System.Drawing.Point(905, 58);
            this.ERC0.Name = "ERC0";
            this.ERC0.Size = new System.Drawing.Size(56, 32);
            this.ERC0.TabIndex = 40;
            this.ERC0.TabStop = false;
            // 
            // ERC1
            // 
            this.ERC1.AccessibleName = "Y轴（1） ERC";
            this.ERC1.BackColor = System.Drawing.Color.Gray;
            this.ERC1.Location = new System.Drawing.Point(905, 98);
            this.ERC1.Name = "ERC1";
            this.ERC1.Size = new System.Drawing.Size(56, 32);
            this.ERC1.TabIndex = 41;
            this.ERC1.TabStop = false;
            // 
            // ERC2
            // 
            this.ERC2.AccessibleName = "Z轴（2） ERC";
            this.ERC2.BackColor = System.Drawing.Color.Gray;
            this.ERC2.Location = new System.Drawing.Point(905, 138);
            this.ERC2.Name = "ERC2";
            this.ERC2.Size = new System.Drawing.Size(56, 32);
            this.ERC2.TabIndex = 42;
            this.ERC2.TabStop = false;
            // 
            // ERC3
            // 
            this.ERC3.AccessibleName = "旋转轴（3） ERC";
            this.ERC3.BackColor = System.Drawing.Color.Gray;
            this.ERC3.Location = new System.Drawing.Point(905, 178);
            this.ERC3.Name = "ERC3";
            this.ERC3.Size = new System.Drawing.Size(56, 32);
            this.ERC3.TabIndex = 43;
            this.ERC3.TabStop = false;
            // 
            // grp_InputSignals
            // 
            this.grp_InputSignals.Controls.Add(this.pnl_Input0);
            this.grp_InputSignals.Controls.Add(this.pnl_Input1);
            this.grp_InputSignals.Controls.Add(this.pnl_Input2);
            this.grp_InputSignals.Controls.Add(this.pnl_Input3);
            this.grp_InputSignals.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_InputSignals.Location = new System.Drawing.Point(10, 229);
            this.grp_InputSignals.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_InputSignals.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_InputSignals.Name = "grp_InputSignals";
            this.grp_InputSignals.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_InputSignals.Size = new System.Drawing.Size(995, 203);
            this.grp_InputSignals.TabIndex = 1;
            this.grp_InputSignals.Text = "通用输入信号电平（蓝色-高电平；红色-低电平）";
            this.grp_InputSignals.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_Input0
            // 
            this.pnl_Input0.Controls.Add(this.lbl_Input0);
            this.pnl_Input0.Controls.Add(this.IN0);
            this.pnl_Input0.Controls.Add(this.lbl_Input1);
            this.pnl_Input0.Controls.Add(this.IN1);
            this.pnl_Input0.Controls.Add(this.lbl_Input2);
            this.pnl_Input0.Controls.Add(this.IN2);
            this.pnl_Input0.Controls.Add(this.lbl_Input3);
            this.pnl_Input0.Controls.Add(this.IN3);
            this.pnl_Input0.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_Input0.Location = new System.Drawing.Point(9, 33);
            this.pnl_Input0.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_Input0.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_Input0.Name = "pnl_Input0";
            this.pnl_Input0.Size = new System.Drawing.Size(238, 162);
            this.pnl_Input0.TabIndex = 0;
            this.pnl_Input0.Text = null;
            this.pnl_Input0.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Input0
            // 
            this.lbl_Input0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input0.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input0.Location = new System.Drawing.Point(10, 8);
            this.lbl_Input0.Name = "lbl_Input0";
            this.lbl_Input0.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input0.TabIndex = 0;
            this.lbl_Input0.Text = "0";
            this.lbl_Input0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN0
            // 
            this.IN0.AccessibleName = "通用输入 0";
            this.IN0.BackColor = System.Drawing.Color.Gray;
            this.IN0.Location = new System.Drawing.Point(116, 8);
            this.IN0.Name = "IN0";
            this.IN0.Size = new System.Drawing.Size(103, 29);
            this.IN0.TabIndex = 1;
            this.IN0.TabStop = false;
            // 
            // lbl_Input1
            // 
            this.lbl_Input1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input1.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input1.Location = new System.Drawing.Point(10, 47);
            this.lbl_Input1.Name = "lbl_Input1";
            this.lbl_Input1.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input1.TabIndex = 2;
            this.lbl_Input1.Text = "1";
            this.lbl_Input1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN1
            // 
            this.IN1.AccessibleName = "通用输入 1";
            this.IN1.BackColor = System.Drawing.Color.Gray;
            this.IN1.Location = new System.Drawing.Point(116, 47);
            this.IN1.Name = "IN1";
            this.IN1.Size = new System.Drawing.Size(103, 29);
            this.IN1.TabIndex = 3;
            this.IN1.TabStop = false;
            // 
            // lbl_Input2
            // 
            this.lbl_Input2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input2.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input2.Location = new System.Drawing.Point(10, 86);
            this.lbl_Input2.Name = "lbl_Input2";
            this.lbl_Input2.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input2.TabIndex = 4;
            this.lbl_Input2.Text = "2";
            this.lbl_Input2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN2
            // 
            this.IN2.AccessibleName = "通用输入 2";
            this.IN2.BackColor = System.Drawing.Color.Gray;
            this.IN2.Location = new System.Drawing.Point(116, 86);
            this.IN2.Name = "IN2";
            this.IN2.Size = new System.Drawing.Size(103, 29);
            this.IN2.TabIndex = 5;
            this.IN2.TabStop = false;
            // 
            // lbl_Input3
            // 
            this.lbl_Input3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input3.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input3.Location = new System.Drawing.Point(10, 125);
            this.lbl_Input3.Name = "lbl_Input3";
            this.lbl_Input3.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input3.TabIndex = 6;
            this.lbl_Input3.Text = "3";
            this.lbl_Input3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN3
            // 
            this.IN3.AccessibleName = "通用输入 3";
            this.IN3.BackColor = System.Drawing.Color.Gray;
            this.IN3.Location = new System.Drawing.Point(116, 125);
            this.IN3.Name = "IN3";
            this.IN3.Size = new System.Drawing.Size(103, 29);
            this.IN3.TabIndex = 7;
            this.IN3.TabStop = false;
            // 
            // pnl_Input1
            // 
            this.pnl_Input1.Controls.Add(this.lbl_Input4);
            this.pnl_Input1.Controls.Add(this.IN4);
            this.pnl_Input1.Controls.Add(this.lbl_Input5);
            this.pnl_Input1.Controls.Add(this.IN5);
            this.pnl_Input1.Controls.Add(this.lbl_Input6);
            this.pnl_Input1.Controls.Add(this.IN6);
            this.pnl_Input1.Controls.Add(this.lbl_Input7);
            this.pnl_Input1.Controls.Add(this.IN7);
            this.pnl_Input1.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_Input1.Location = new System.Drawing.Point(255, 33);
            this.pnl_Input1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_Input1.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_Input1.Name = "pnl_Input1";
            this.pnl_Input1.Size = new System.Drawing.Size(238, 162);
            this.pnl_Input1.TabIndex = 1;
            this.pnl_Input1.Text = null;
            this.pnl_Input1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Input4
            // 
            this.lbl_Input4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input4.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input4.Location = new System.Drawing.Point(10, 8);
            this.lbl_Input4.Name = "lbl_Input4";
            this.lbl_Input4.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input4.TabIndex = 0;
            this.lbl_Input4.Text = "4";
            this.lbl_Input4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN4
            // 
            this.IN4.AccessibleName = "通用输入 4";
            this.IN4.BackColor = System.Drawing.Color.Gray;
            this.IN4.Location = new System.Drawing.Point(116, 8);
            this.IN4.Name = "IN4";
            this.IN4.Size = new System.Drawing.Size(103, 29);
            this.IN4.TabIndex = 1;
            this.IN4.TabStop = false;
            // 
            // lbl_Input5
            // 
            this.lbl_Input5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input5.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input5.Location = new System.Drawing.Point(10, 47);
            this.lbl_Input5.Name = "lbl_Input5";
            this.lbl_Input5.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input5.TabIndex = 2;
            this.lbl_Input5.Text = "5";
            this.lbl_Input5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN5
            // 
            this.IN5.AccessibleName = "通用输入 5";
            this.IN5.BackColor = System.Drawing.Color.Gray;
            this.IN5.Location = new System.Drawing.Point(116, 47);
            this.IN5.Name = "IN5";
            this.IN5.Size = new System.Drawing.Size(103, 29);
            this.IN5.TabIndex = 3;
            this.IN5.TabStop = false;
            // 
            // lbl_Input6
            // 
            this.lbl_Input6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input6.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input6.Location = new System.Drawing.Point(10, 86);
            this.lbl_Input6.Name = "lbl_Input6";
            this.lbl_Input6.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input6.TabIndex = 4;
            this.lbl_Input6.Text = "6";
            this.lbl_Input6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN6
            // 
            this.IN6.AccessibleName = "通用输入 6";
            this.IN6.BackColor = System.Drawing.Color.Gray;
            this.IN6.Location = new System.Drawing.Point(116, 86);
            this.IN6.Name = "IN6";
            this.IN6.Size = new System.Drawing.Size(103, 29);
            this.IN6.TabIndex = 5;
            this.IN6.TabStop = false;
            // 
            // lbl_Input7
            // 
            this.lbl_Input7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input7.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input7.Location = new System.Drawing.Point(10, 125);
            this.lbl_Input7.Name = "lbl_Input7";
            this.lbl_Input7.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input7.TabIndex = 6;
            this.lbl_Input7.Text = "7";
            this.lbl_Input7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN7
            // 
            this.IN7.AccessibleName = "通用输入 7";
            this.IN7.BackColor = System.Drawing.Color.Gray;
            this.IN7.Location = new System.Drawing.Point(116, 125);
            this.IN7.Name = "IN7";
            this.IN7.Size = new System.Drawing.Size(103, 29);
            this.IN7.TabIndex = 7;
            this.IN7.TabStop = false;
            // 
            // pnl_Input2
            // 
            this.pnl_Input2.Controls.Add(this.lbl_Input8);
            this.pnl_Input2.Controls.Add(this.IN8);
            this.pnl_Input2.Controls.Add(this.lbl_Input9);
            this.pnl_Input2.Controls.Add(this.IN9);
            this.pnl_Input2.Controls.Add(this.lbl_Input10);
            this.pnl_Input2.Controls.Add(this.IN10);
            this.pnl_Input2.Controls.Add(this.lbl_Input11);
            this.pnl_Input2.Controls.Add(this.IN11);
            this.pnl_Input2.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_Input2.Location = new System.Drawing.Point(501, 33);
            this.pnl_Input2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_Input2.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_Input2.Name = "pnl_Input2";
            this.pnl_Input2.Size = new System.Drawing.Size(238, 162);
            this.pnl_Input2.TabIndex = 2;
            this.pnl_Input2.Text = null;
            this.pnl_Input2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Input8
            // 
            this.lbl_Input8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input8.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input8.Location = new System.Drawing.Point(10, 8);
            this.lbl_Input8.Name = "lbl_Input8";
            this.lbl_Input8.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input8.TabIndex = 0;
            this.lbl_Input8.Text = "8";
            this.lbl_Input8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN8
            // 
            this.IN8.AccessibleName = "通用输入 8";
            this.IN8.BackColor = System.Drawing.Color.Gray;
            this.IN8.Location = new System.Drawing.Point(116, 8);
            this.IN8.Name = "IN8";
            this.IN8.Size = new System.Drawing.Size(103, 29);
            this.IN8.TabIndex = 1;
            this.IN8.TabStop = false;
            // 
            // lbl_Input9
            // 
            this.lbl_Input9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input9.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input9.Location = new System.Drawing.Point(10, 47);
            this.lbl_Input9.Name = "lbl_Input9";
            this.lbl_Input9.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input9.TabIndex = 2;
            this.lbl_Input9.Text = "9";
            this.lbl_Input9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN9
            // 
            this.IN9.AccessibleName = "通用输入 9";
            this.IN9.BackColor = System.Drawing.Color.Gray;
            this.IN9.Location = new System.Drawing.Point(116, 47);
            this.IN9.Name = "IN9";
            this.IN9.Size = new System.Drawing.Size(103, 29);
            this.IN9.TabIndex = 3;
            this.IN9.TabStop = false;
            // 
            // lbl_Input10
            // 
            this.lbl_Input10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input10.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input10.Location = new System.Drawing.Point(10, 86);
            this.lbl_Input10.Name = "lbl_Input10";
            this.lbl_Input10.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input10.TabIndex = 4;
            this.lbl_Input10.Text = "10";
            this.lbl_Input10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN10
            // 
            this.IN10.AccessibleName = "通用输入 10";
            this.IN10.BackColor = System.Drawing.Color.Gray;
            this.IN10.Location = new System.Drawing.Point(116, 86);
            this.IN10.Name = "IN10";
            this.IN10.Size = new System.Drawing.Size(103, 29);
            this.IN10.TabIndex = 5;
            this.IN10.TabStop = false;
            // 
            // lbl_Input11
            // 
            this.lbl_Input11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input11.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input11.Location = new System.Drawing.Point(10, 125);
            this.lbl_Input11.Name = "lbl_Input11";
            this.lbl_Input11.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input11.TabIndex = 6;
            this.lbl_Input11.Text = "11";
            this.lbl_Input11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN11
            // 
            this.IN11.AccessibleName = "通用输入 11";
            this.IN11.BackColor = System.Drawing.Color.Gray;
            this.IN11.Location = new System.Drawing.Point(116, 125);
            this.IN11.Name = "IN11";
            this.IN11.Size = new System.Drawing.Size(103, 29);
            this.IN11.TabIndex = 7;
            this.IN11.TabStop = false;
            // 
            // pnl_Input3
            // 
            this.pnl_Input3.Controls.Add(this.lbl_Input12);
            this.pnl_Input3.Controls.Add(this.IN12);
            this.pnl_Input3.Controls.Add(this.lbl_Input13);
            this.pnl_Input3.Controls.Add(this.IN13);
            this.pnl_Input3.Controls.Add(this.lbl_Input14);
            this.pnl_Input3.Controls.Add(this.IN14);
            this.pnl_Input3.Controls.Add(this.lbl_Input15);
            this.pnl_Input3.Controls.Add(this.IN15);
            this.pnl_Input3.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_Input3.Location = new System.Drawing.Point(747, 33);
            this.pnl_Input3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_Input3.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_Input3.Name = "pnl_Input3";
            this.pnl_Input3.Size = new System.Drawing.Size(238, 162);
            this.pnl_Input3.TabIndex = 3;
            this.pnl_Input3.Text = null;
            this.pnl_Input3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Input12
            // 
            this.lbl_Input12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input12.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input12.Location = new System.Drawing.Point(10, 8);
            this.lbl_Input12.Name = "lbl_Input12";
            this.lbl_Input12.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input12.TabIndex = 0;
            this.lbl_Input12.Text = "12";
            this.lbl_Input12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN12
            // 
            this.IN12.AccessibleName = "通用输入 12";
            this.IN12.BackColor = System.Drawing.Color.Gray;
            this.IN12.Location = new System.Drawing.Point(116, 8);
            this.IN12.Name = "IN12";
            this.IN12.Size = new System.Drawing.Size(103, 29);
            this.IN12.TabIndex = 1;
            this.IN12.TabStop = false;
            // 
            // lbl_Input13
            // 
            this.lbl_Input13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input13.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input13.Location = new System.Drawing.Point(10, 47);
            this.lbl_Input13.Name = "lbl_Input13";
            this.lbl_Input13.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input13.TabIndex = 2;
            this.lbl_Input13.Text = "13";
            this.lbl_Input13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN13
            // 
            this.IN13.AccessibleName = "通用输入 13";
            this.IN13.BackColor = System.Drawing.Color.Gray;
            this.IN13.Location = new System.Drawing.Point(116, 47);
            this.IN13.Name = "IN13";
            this.IN13.Size = new System.Drawing.Size(103, 29);
            this.IN13.TabIndex = 3;
            this.IN13.TabStop = false;
            // 
            // lbl_Input14
            // 
            this.lbl_Input14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input14.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input14.Location = new System.Drawing.Point(10, 86);
            this.lbl_Input14.Name = "lbl_Input14";
            this.lbl_Input14.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input14.TabIndex = 4;
            this.lbl_Input14.Text = "14/LTC0";
            this.lbl_Input14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN14
            // 
            this.IN14.AccessibleName = "通用输入 14/LTC0";
            this.IN14.BackColor = System.Drawing.Color.Gray;
            this.IN14.Location = new System.Drawing.Point(116, 86);
            this.IN14.Name = "IN14";
            this.IN14.Size = new System.Drawing.Size(103, 29);
            this.IN14.TabIndex = 5;
            this.IN14.TabStop = false;
            // 
            // lbl_Input15
            // 
            this.lbl_Input15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Input15.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Input15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Input15.Location = new System.Drawing.Point(10, 125);
            this.lbl_Input15.Name = "lbl_Input15";
            this.lbl_Input15.Size = new System.Drawing.Size(100, 29);
            this.lbl_Input15.TabIndex = 6;
            this.lbl_Input15.Text = "15/LTC1";
            this.lbl_Input15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IN15
            // 
            this.IN15.AccessibleName = "通用输入 15/LTC1";
            this.IN15.BackColor = System.Drawing.Color.Gray;
            this.IN15.Location = new System.Drawing.Point(116, 125);
            this.IN15.Name = "IN15";
            this.IN15.Size = new System.Drawing.Size(103, 29);
            this.IN15.TabIndex = 7;
            this.IN15.TabStop = false;
            // 
            // grp_OutputSignals
            // 
            this.grp_OutputSignals.Controls.Add(this.pnl_Output0);
            this.grp_OutputSignals.Controls.Add(this.pnl_Output1);
            this.grp_OutputSignals.Controls.Add(this.pnl_Output2);
            this.grp_OutputSignals.Controls.Add(this.pnl_Output3);
            this.grp_OutputSignals.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.grp_OutputSignals.Location = new System.Drawing.Point(10, 438);
            this.grp_OutputSignals.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grp_OutputSignals.MinimumSize = new System.Drawing.Size(1, 1);
            this.grp_OutputSignals.Name = "grp_OutputSignals";
            this.grp_OutputSignals.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.grp_OutputSignals.Size = new System.Drawing.Size(995, 203);
            this.grp_OutputSignals.TabIndex = 2;
            this.grp_OutputSignals.Text = "通用输出信号电平（蓝色-高电平；红色-低电平）";
            this.grp_OutputSignals.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_Output0
            // 
            this.pnl_Output0.Controls.Add(this.lbl_Output0);
            this.pnl_Output0.Controls.Add(this.OUT0);
            this.pnl_Output0.Controls.Add(this.lbl_Output1);
            this.pnl_Output0.Controls.Add(this.OUT1);
            this.pnl_Output0.Controls.Add(this.lbl_Output2);
            this.pnl_Output0.Controls.Add(this.OUT2);
            this.pnl_Output0.Controls.Add(this.lbl_Output3);
            this.pnl_Output0.Controls.Add(this.OUT3);
            this.pnl_Output0.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_Output0.Location = new System.Drawing.Point(9, 33);
            this.pnl_Output0.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_Output0.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_Output0.Name = "pnl_Output0";
            this.pnl_Output0.Size = new System.Drawing.Size(238, 162);
            this.pnl_Output0.TabIndex = 0;
            this.pnl_Output0.Text = null;
            this.pnl_Output0.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Output0
            // 
            this.lbl_Output0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output0.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output0.Location = new System.Drawing.Point(10, 8);
            this.lbl_Output0.Name = "lbl_Output0";
            this.lbl_Output0.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output0.TabIndex = 0;
            this.lbl_Output0.Text = "0";
            this.lbl_Output0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT0
            // 
            this.OUT0.AccessibleName = "通用输出 0";
            this.OUT0.BackColor = System.Drawing.Color.Gray;
            this.OUT0.Location = new System.Drawing.Point(116, 8);
            this.OUT0.Name = "OUT0";
            this.OUT0.Size = new System.Drawing.Size(103, 29);
            this.OUT0.TabIndex = 1;
            this.OUT0.TabStop = false;
            // 
            // lbl_Output1
            // 
            this.lbl_Output1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output1.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output1.Location = new System.Drawing.Point(10, 47);
            this.lbl_Output1.Name = "lbl_Output1";
            this.lbl_Output1.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output1.TabIndex = 2;
            this.lbl_Output1.Text = "1";
            this.lbl_Output1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT1
            // 
            this.OUT1.AccessibleName = "通用输出 1";
            this.OUT1.BackColor = System.Drawing.Color.Gray;
            this.OUT1.Location = new System.Drawing.Point(116, 47);
            this.OUT1.Name = "OUT1";
            this.OUT1.Size = new System.Drawing.Size(103, 29);
            this.OUT1.TabIndex = 3;
            this.OUT1.TabStop = false;
            // 
            // lbl_Output2
            // 
            this.lbl_Output2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output2.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output2.Location = new System.Drawing.Point(10, 86);
            this.lbl_Output2.Name = "lbl_Output2";
            this.lbl_Output2.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output2.TabIndex = 4;
            this.lbl_Output2.Text = "2";
            this.lbl_Output2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT2
            // 
            this.OUT2.AccessibleName = "通用输出 2";
            this.OUT2.BackColor = System.Drawing.Color.Gray;
            this.OUT2.Location = new System.Drawing.Point(116, 86);
            this.OUT2.Name = "OUT2";
            this.OUT2.Size = new System.Drawing.Size(103, 29);
            this.OUT2.TabIndex = 5;
            this.OUT2.TabStop = false;
            // 
            // lbl_Output3
            // 
            this.lbl_Output3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output3.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output3.Location = new System.Drawing.Point(10, 125);
            this.lbl_Output3.Name = "lbl_Output3";
            this.lbl_Output3.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output3.TabIndex = 6;
            this.lbl_Output3.Text = "3";
            this.lbl_Output3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT3
            // 
            this.OUT3.AccessibleName = "通用输出 3";
            this.OUT3.BackColor = System.Drawing.Color.Gray;
            this.OUT3.Location = new System.Drawing.Point(116, 125);
            this.OUT3.Name = "OUT3";
            this.OUT3.Size = new System.Drawing.Size(103, 29);
            this.OUT3.TabIndex = 7;
            this.OUT3.TabStop = false;
            // 
            // pnl_Output1
            // 
            this.pnl_Output1.Controls.Add(this.lbl_Output4);
            this.pnl_Output1.Controls.Add(this.OUT4);
            this.pnl_Output1.Controls.Add(this.lbl_Output5);
            this.pnl_Output1.Controls.Add(this.OUT5);
            this.pnl_Output1.Controls.Add(this.lbl_Output6);
            this.pnl_Output1.Controls.Add(this.OUT6);
            this.pnl_Output1.Controls.Add(this.lbl_Output7);
            this.pnl_Output1.Controls.Add(this.OUT7);
            this.pnl_Output1.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_Output1.Location = new System.Drawing.Point(255, 33);
            this.pnl_Output1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_Output1.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_Output1.Name = "pnl_Output1";
            this.pnl_Output1.Size = new System.Drawing.Size(238, 162);
            this.pnl_Output1.TabIndex = 1;
            this.pnl_Output1.Text = null;
            this.pnl_Output1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Output4
            // 
            this.lbl_Output4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output4.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output4.Location = new System.Drawing.Point(10, 8);
            this.lbl_Output4.Name = "lbl_Output4";
            this.lbl_Output4.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output4.TabIndex = 0;
            this.lbl_Output4.Text = "4";
            this.lbl_Output4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT4
            // 
            this.OUT4.AccessibleName = "通用输出 4";
            this.OUT4.BackColor = System.Drawing.Color.Gray;
            this.OUT4.Location = new System.Drawing.Point(116, 8);
            this.OUT4.Name = "OUT4";
            this.OUT4.Size = new System.Drawing.Size(103, 29);
            this.OUT4.TabIndex = 1;
            this.OUT4.TabStop = false;
            // 
            // lbl_Output5
            // 
            this.lbl_Output5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output5.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output5.Location = new System.Drawing.Point(10, 47);
            this.lbl_Output5.Name = "lbl_Output5";
            this.lbl_Output5.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output5.TabIndex = 2;
            this.lbl_Output5.Text = "5";
            this.lbl_Output5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT5
            // 
            this.OUT5.AccessibleName = "通用输出 5";
            this.OUT5.BackColor = System.Drawing.Color.Gray;
            this.OUT5.Location = new System.Drawing.Point(116, 47);
            this.OUT5.Name = "OUT5";
            this.OUT5.Size = new System.Drawing.Size(103, 29);
            this.OUT5.TabIndex = 3;
            this.OUT5.TabStop = false;
            // 
            // lbl_Output6
            // 
            this.lbl_Output6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output6.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output6.Location = new System.Drawing.Point(10, 86);
            this.lbl_Output6.Name = "lbl_Output6";
            this.lbl_Output6.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output6.TabIndex = 4;
            this.lbl_Output6.Text = "6";
            this.lbl_Output6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT6
            // 
            this.OUT6.AccessibleName = "通用输出 6";
            this.OUT6.BackColor = System.Drawing.Color.Gray;
            this.OUT6.Location = new System.Drawing.Point(116, 86);
            this.OUT6.Name = "OUT6";
            this.OUT6.Size = new System.Drawing.Size(103, 29);
            this.OUT6.TabIndex = 5;
            this.OUT6.TabStop = false;
            // 
            // lbl_Output7
            // 
            this.lbl_Output7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output7.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output7.Location = new System.Drawing.Point(10, 125);
            this.lbl_Output7.Name = "lbl_Output7";
            this.lbl_Output7.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output7.TabIndex = 6;
            this.lbl_Output7.Text = "7";
            this.lbl_Output7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT7
            // 
            this.OUT7.AccessibleName = "通用输出 7";
            this.OUT7.BackColor = System.Drawing.Color.Gray;
            this.OUT7.Location = new System.Drawing.Point(116, 125);
            this.OUT7.Name = "OUT7";
            this.OUT7.Size = new System.Drawing.Size(103, 29);
            this.OUT7.TabIndex = 7;
            this.OUT7.TabStop = false;
            // 
            // pnl_Output2
            // 
            this.pnl_Output2.Controls.Add(this.lbl_Output8);
            this.pnl_Output2.Controls.Add(this.OUT8);
            this.pnl_Output2.Controls.Add(this.lbl_Output9);
            this.pnl_Output2.Controls.Add(this.OUT9);
            this.pnl_Output2.Controls.Add(this.lbl_Output10);
            this.pnl_Output2.Controls.Add(this.OUT10);
            this.pnl_Output2.Controls.Add(this.lbl_Output11);
            this.pnl_Output2.Controls.Add(this.OUT11);
            this.pnl_Output2.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_Output2.Location = new System.Drawing.Point(501, 33);
            this.pnl_Output2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_Output2.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_Output2.Name = "pnl_Output2";
            this.pnl_Output2.Size = new System.Drawing.Size(238, 162);
            this.pnl_Output2.TabIndex = 2;
            this.pnl_Output2.Text = null;
            this.pnl_Output2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Output8
            // 
            this.lbl_Output8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output8.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output8.Location = new System.Drawing.Point(10, 8);
            this.lbl_Output8.Name = "lbl_Output8";
            this.lbl_Output8.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output8.TabIndex = 0;
            this.lbl_Output8.Text = "8";
            this.lbl_Output8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT8
            // 
            this.OUT8.AccessibleName = "通用输出 8";
            this.OUT8.BackColor = System.Drawing.Color.Gray;
            this.OUT8.Location = new System.Drawing.Point(116, 8);
            this.OUT8.Name = "OUT8";
            this.OUT8.Size = new System.Drawing.Size(103, 29);
            this.OUT8.TabIndex = 1;
            this.OUT8.TabStop = false;
            // 
            // lbl_Output9
            // 
            this.lbl_Output9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output9.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output9.Location = new System.Drawing.Point(10, 47);
            this.lbl_Output9.Name = "lbl_Output9";
            this.lbl_Output9.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output9.TabIndex = 2;
            this.lbl_Output9.Text = "9";
            this.lbl_Output9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT9
            // 
            this.OUT9.AccessibleName = "通用输出 9";
            this.OUT9.BackColor = System.Drawing.Color.Gray;
            this.OUT9.Location = new System.Drawing.Point(116, 47);
            this.OUT9.Name = "OUT9";
            this.OUT9.Size = new System.Drawing.Size(103, 29);
            this.OUT9.TabIndex = 3;
            this.OUT9.TabStop = false;
            // 
            // lbl_Output10
            // 
            this.lbl_Output10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output10.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output10.Location = new System.Drawing.Point(10, 86);
            this.lbl_Output10.Name = "lbl_Output10";
            this.lbl_Output10.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output10.TabIndex = 4;
            this.lbl_Output10.Text = "10";
            this.lbl_Output10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT10
            // 
            this.OUT10.AccessibleName = "通用输出 10";
            this.OUT10.BackColor = System.Drawing.Color.Gray;
            this.OUT10.Location = new System.Drawing.Point(116, 86);
            this.OUT10.Name = "OUT10";
            this.OUT10.Size = new System.Drawing.Size(103, 29);
            this.OUT10.TabIndex = 5;
            this.OUT10.TabStop = false;
            // 
            // lbl_Output11
            // 
            this.lbl_Output11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output11.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output11.Location = new System.Drawing.Point(10, 125);
            this.lbl_Output11.Name = "lbl_Output11";
            this.lbl_Output11.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output11.TabIndex = 6;
            this.lbl_Output11.Text = "11";
            this.lbl_Output11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT11
            // 
            this.OUT11.AccessibleName = "通用输出 11";
            this.OUT11.BackColor = System.Drawing.Color.Gray;
            this.OUT11.Location = new System.Drawing.Point(116, 125);
            this.OUT11.Name = "OUT11";
            this.OUT11.Size = new System.Drawing.Size(103, 29);
            this.OUT11.TabIndex = 7;
            this.OUT11.TabStop = false;
            // 
            // pnl_Output3
            // 
            this.pnl_Output3.Controls.Add(this.lbl_Output12);
            this.pnl_Output3.Controls.Add(this.OUT12);
            this.pnl_Output3.Controls.Add(this.lbl_Output13);
            this.pnl_Output3.Controls.Add(this.OUT13);
            this.pnl_Output3.Controls.Add(this.lbl_Output14);
            this.pnl_Output3.Controls.Add(this.OUT14);
            this.pnl_Output3.Controls.Add(this.lbl_Output15);
            this.pnl_Output3.Controls.Add(this.OUT15);
            this.pnl_Output3.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.pnl_Output3.Location = new System.Drawing.Point(747, 33);
            this.pnl_Output3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnl_Output3.MinimumSize = new System.Drawing.Size(1, 1);
            this.pnl_Output3.Name = "pnl_Output3";
            this.pnl_Output3.Size = new System.Drawing.Size(238, 162);
            this.pnl_Output3.TabIndex = 3;
            this.pnl_Output3.Text = null;
            this.pnl_Output3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Output12
            // 
            this.lbl_Output12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output12.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output12.Location = new System.Drawing.Point(10, 8);
            this.lbl_Output12.Name = "lbl_Output12";
            this.lbl_Output12.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output12.TabIndex = 0;
            this.lbl_Output12.Text = "12";
            this.lbl_Output12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT12
            // 
            this.OUT12.AccessibleName = "通用输出 12";
            this.OUT12.BackColor = System.Drawing.Color.Gray;
            this.OUT12.Location = new System.Drawing.Point(116, 8);
            this.OUT12.Name = "OUT12";
            this.OUT12.Size = new System.Drawing.Size(103, 29);
            this.OUT12.TabIndex = 1;
            this.OUT12.TabStop = false;
            // 
            // lbl_Output13
            // 
            this.lbl_Output13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output13.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output13.Location = new System.Drawing.Point(10, 47);
            this.lbl_Output13.Name = "lbl_Output13";
            this.lbl_Output13.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output13.TabIndex = 2;
            this.lbl_Output13.Text = "13";
            this.lbl_Output13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT13
            // 
            this.OUT13.AccessibleName = "通用输出 13";
            this.OUT13.BackColor = System.Drawing.Color.Gray;
            this.OUT13.Location = new System.Drawing.Point(116, 47);
            this.OUT13.Name = "OUT13";
            this.OUT13.Size = new System.Drawing.Size(103, 29);
            this.OUT13.TabIndex = 3;
            this.OUT13.TabStop = false;
            // 
            // lbl_Output14
            // 
            this.lbl_Output14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output14.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output14.Location = new System.Drawing.Point(10, 86);
            this.lbl_Output14.Name = "lbl_Output14";
            this.lbl_Output14.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output14.TabIndex = 4;
            this.lbl_Output14.Text = "14/LTC0";
            this.lbl_Output14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT14
            // 
            this.OUT14.AccessibleName = "通用输出 14/LTC0";
            this.OUT14.BackColor = System.Drawing.Color.Gray;
            this.OUT14.Location = new System.Drawing.Point(116, 86);
            this.OUT14.Name = "OUT14";
            this.OUT14.Size = new System.Drawing.Size(103, 29);
            this.OUT14.TabIndex = 5;
            this.OUT14.TabStop = false;
            // 
            // lbl_Output15
            // 
            this.lbl_Output15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.lbl_Output15.Font = new System.Drawing.Font("宋体", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(134)));
            this.lbl_Output15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.lbl_Output15.Location = new System.Drawing.Point(10, 125);
            this.lbl_Output15.Name = "lbl_Output15";
            this.lbl_Output15.Size = new System.Drawing.Size(100, 29);
            this.lbl_Output15.TabIndex = 6;
            this.lbl_Output15.Text = "15/LTC1";
            this.lbl_Output15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OUT15
            // 
            this.OUT15.AccessibleName = "通用输出 15/LTC1";
            this.OUT15.BackColor = System.Drawing.Color.Gray;
            this.OUT15.Location = new System.Drawing.Point(116, 125);
            this.OUT15.Name = "OUT15";
            this.OUT15.Size = new System.Drawing.Size(103, 29);
            this.OUT15.TabIndex = 7;
            this.OUT15.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1480, 750);
            this.Controls.Add(this.tab_Main);
            this.Controls.Add(this.grp_ImageDisplay);
            this.Controls.Add(this.sts_Motion);
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.ShowRect = false;
            this.Text = "多轴视觉引导平台";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 1480, 750);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.sts_Motion.ResumeLayout(false);
            this.sts_Motion.PerformLayout();
            this.grp_ImageDisplay.ResumeLayout(false);
            this.grp_WorkImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_WorkImage)).EndInit();
            this.grp_LiveImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_LiveImage)).EndInit();
            this.tab_Main.ResumeLayout(false);
            this.tp_MotionControl.ResumeLayout(false);
            this.pnl_MotionControl.ResumeLayout(false);
            this.grp_InitialParameters.ResumeLayout(false);
            this.grp_SpeedProfile.ResumeLayout(false);
            this.grp_Interpolation.ResumeLayout(false);
            this.grp_Manual.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btn_JogYPlus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_JogZPlus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_JogXMinus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_Stop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_JogXPlus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_EmergencyStop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_JogYMinus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_JogZMinus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_RotateLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_RotateRight)).EndInit();
            this.grp_RecordedPositions.ResumeLayout(false);
            this.grp_ControlSettings.ResumeLayout(false);
            this.grp_HomeSpeed.ResumeLayout(false);
            this.grp_HomeDirection.ResumeLayout(false);
            this.grp_OnlineMotion.ResumeLayout(false);
            this.grp_Offsets.ResumeLayout(false);
            this.tp_HandEyeCalibration.ResumeLayout(false);
            this.pnl_HandEyeCalibration.ResumeLayout(false);
            this.grp_Calibration.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_CalibrationStep0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_CalibrationStep1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_CalibrationStep2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_CalibrationStep3)).EndInit();
            this.pnl_CalibrationBlur.ResumeLayout(false);
            this.pnl_CalibrationThreshold.ResumeLayout(false);
            this.pnl_CalibrationMaxArea.ResumeLayout(false);
            this.pnl_CalibrationMinArea.ResumeLayout(false);
            this.pnl_PixelPoints.ResumeLayout(false);
            this.grp_RobotPoints.ResumeLayout(false);
            this.tp_ProductPicking.ResumeLayout(false);
            this.pnl_ProductPicking.ResumeLayout(false);
            this.grp_LocationMode.ResumeLayout(false);
            this.pnl_Blob.ResumeLayout(false);
            this.pnl_Template.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_PickStep1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_PickStep2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_PickStep3)).EndInit();
            this.tp_ContourTracking.ResumeLayout(false);
            this.pnl_ContourTracking.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_ContourStep0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ContourStep1)).EndInit();
            this.tp_IOMonitor.ResumeLayout(false);
            this.pnl_IOMonitor.ResumeLayout(false);
            this.grp_AxisSignals.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL0p)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL1p)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL2p)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL3p)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL0n)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL1n)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL2n)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_EL3n)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ORG0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ORG1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ORG2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ORG3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ALM0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ALM1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ALM2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_ALM3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_RDY0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_RDY1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_RDY2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_RDY3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_INP0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_INP1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_INP2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_INP3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SEVON0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SEVON1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SEVON2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SEVON3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ERC0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ERC1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ERC2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ERC3)).EndInit();
            this.grp_InputSignals.ResumeLayout(false);
            this.pnl_Input0.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.IN0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN3)).EndInit();
            this.pnl_Input1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.IN4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN7)).EndInit();
            this.pnl_Input2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.IN8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN11)).EndInit();
            this.pnl_Input3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.IN12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IN15)).EndInit();
            this.grp_OutputSignals.ResumeLayout(false);
            this.pnl_Output0.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.OUT0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT3)).EndInit();
            this.pnl_Output1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.OUT4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT7)).EndInit();
            this.pnl_Output2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.OUT8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT11)).EndInit();
            this.pnl_Output3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.OUT12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OUT15)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.StatusStrip sts_Motion;
        private System.Windows.Forms.ToolStripStatusLabel tsl_CardConnectionLabel;
        private System.Windows.Forms.ToolStripStatusLabel tsl_CardConnectionState;
        private System.Windows.Forms.ToolStripStatusLabel tsl_XLabel;
        private System.Windows.Forms.ToolStripStatusLabel tsl_XPosition;
        private System.Windows.Forms.ToolStripStatusLabel tsl_YLabel;
        private System.Windows.Forms.ToolStripStatusLabel tsl_YPosition;
        private System.Windows.Forms.ToolStripStatusLabel tsl_ZLabel;
        private System.Windows.Forms.ToolStripStatusLabel tsl_ZPosition;
        private Sunny.UI.UIGroupBox grp_ImageDisplay;
        private Sunny.UI.UIGroupBox grp_WorkImage;
        private System.Windows.Forms.PictureBox pic_WorkImage;
        private Sunny.UI.UIGroupBox grp_LiveImage;
        private System.Windows.Forms.PictureBox pic_LiveImage;
        private Sunny.UI.UITabControl tab_Main;
        private System.Windows.Forms.TabPage tp_MotionControl;
        private System.Windows.Forms.TabPage tp_HandEyeCalibration;
        private System.Windows.Forms.TabPage tp_ProductPicking;
        private System.Windows.Forms.TabPage tp_ContourTracking;
        private System.Windows.Forms.TabPage tp_IOMonitor;
        private Sunny.UI.UIPanel pnl_MotionControl;
        private Sunny.UI.UIPanel pnl_HandEyeCalibration;
        private Sunny.UI.UIPanel pnl_ProductPicking;
        private Sunny.UI.UIPanel pnl_ContourTracking;
        private Sunny.UI.UIPanel pnl_IOMonitor;
        private Sunny.UI.UIGroupBox grp_Calibration;
        private Sunny.UI.UIButton btn_CameraPosition;
        private System.Windows.Forms.PictureBox pic_CalibrationStep0;
        private Sunny.UI.UIButton btn_Capture;
        private System.Windows.Forms.PictureBox pic_CalibrationStep1;
        private Sunny.UI.UIButton btn_ExtractPoints;
        private System.Windows.Forms.PictureBox pic_CalibrationStep2;
        private Sunny.UI.UIButton btn_Calibrate;
        private System.Windows.Forms.PictureBox pic_CalibrationStep3;
        private Sunny.UI.UIButton btn_SaveCalibration;
        private Sunny.UI.UIPanel pnl_CalibrationBlur;
        private DevComponents.DotNetBar.Controls.Slider trk_MeanValue;
        private Sunny.UI.UILabel lbl_MeanValue;
        private Sunny.UI.UITextBox txt_MeanValue;
        private Sunny.UI.UIPanel pnl_CalibrationThreshold;
        private DevComponents.DotNetBar.Controls.Slider trk_DynValue;
        private Sunny.UI.UILabel lbl_DynValue;
        private Sunny.UI.UITextBox txt_DynValue;
        private Sunny.UI.UIPanel pnl_CalibrationMaxArea;
        private DevComponents.DotNetBar.Controls.Slider trk_AreaMax;
        private Sunny.UI.UILabel lbl_AreaMax;
        private Sunny.UI.UITextBox txt_AreaMax;
        private Sunny.UI.UIPanel pnl_CalibrationMinArea;
        private DevComponents.DotNetBar.Controls.Slider trk_AreaMin;
        private Sunny.UI.UILabel lbl_AreaMin;
        private Sunny.UI.UITextBox txt_AreaMin;
        private Sunny.UI.UIPanel pnl_PixelPoints;
        private Sunny.UI.UILabel lbl_PixelX;
        private Sunny.UI.UILabel lbl_PixelY;
        private Sunny.UI.UILabel lbl_PixelPoint0;
        private Sunny.UI.UITextBox txt_Col0;
        private Sunny.UI.UITextBox txt_Row0;
        private Sunny.UI.UILabel lbl_PixelPoint1;
        private Sunny.UI.UITextBox txt_Col1;
        private Sunny.UI.UITextBox txt_Row1;
        private Sunny.UI.UILabel lbl_PixelPoint2;
        private Sunny.UI.UITextBox txt_Col2;
        private Sunny.UI.UITextBox txt_Row2;
        private Sunny.UI.UILabel lbl_PixelPoint3;
        private Sunny.UI.UITextBox txt_Col3;
        private Sunny.UI.UITextBox txt_Row3;
        private Sunny.UI.UILabel lbl_PixelPoint4;
        private Sunny.UI.UITextBox txt_Col4;
        private Sunny.UI.UITextBox txt_Row4;
        private Sunny.UI.UILabel lbl_PixelPoint5;
        private Sunny.UI.UITextBox txt_Col5;
        private Sunny.UI.UITextBox txt_Row5;
        private Sunny.UI.UILabel lbl_PixelPoint6;
        private Sunny.UI.UITextBox txt_Col6;
        private Sunny.UI.UITextBox txt_Row6;
        private Sunny.UI.UILabel lbl_PixelPoint7;
        private Sunny.UI.UITextBox txt_Col7;
        private Sunny.UI.UITextBox txt_Row7;
        private Sunny.UI.UILabel lbl_PixelPoint8;
        private Sunny.UI.UITextBox txt_Col8;
        private Sunny.UI.UITextBox txt_Row8;
        private Sunny.UI.UIButton btn_SavePixelPoints;
        private Sunny.UI.UIButton btn_ReadPixelPoints;
        private Sunny.UI.UIGroupBox grp_RobotPoints;
        private Sunny.UI.UILabel lbl_RobotX;
        private Sunny.UI.UILabel lbl_RobotY;
        private Sunny.UI.UILabel lbl_RobotPoint0;
        private Sunny.UI.UITextBox txt_RobotX0;
        private Sunny.UI.UITextBox txt_RobotY0;
        private Sunny.UI.UILabel lbl_RobotPoint1;
        private Sunny.UI.UITextBox txt_RobotX1;
        private Sunny.UI.UITextBox txt_RobotY1;
        private Sunny.UI.UILabel lbl_RobotPoint2;
        private Sunny.UI.UITextBox txt_RobotX2;
        private Sunny.UI.UITextBox txt_RobotY2;
        private Sunny.UI.UILabel lbl_RobotPoint3;
        private Sunny.UI.UITextBox txt_RobotX3;
        private Sunny.UI.UITextBox txt_RobotY3;
        private Sunny.UI.UILabel lbl_RobotPoint4;
        private Sunny.UI.UITextBox txt_RobotX4;
        private Sunny.UI.UITextBox txt_RobotY4;
        private Sunny.UI.UILabel lbl_RobotPoint5;
        private Sunny.UI.UITextBox txt_RobotX5;
        private Sunny.UI.UITextBox txt_RobotY5;
        private Sunny.UI.UILabel lbl_RobotPoint6;
        private Sunny.UI.UITextBox txt_RobotX6;
        private Sunny.UI.UITextBox txt_RobotY6;
        private Sunny.UI.UILabel lbl_RobotPoint7;
        private Sunny.UI.UITextBox txt_RobotX7;
        private Sunny.UI.UITextBox txt_RobotY7;
        private Sunny.UI.UILabel lbl_RobotPoint8;
        private Sunny.UI.UITextBox txt_RobotX8;
        private Sunny.UI.UITextBox txt_RobotY8;
        private Sunny.UI.UIButton btn_SaveRobotPoints;
        private Sunny.UI.UIButton btn_ReadRobotPoints;
        private Sunny.UI.UIGroupBox grp_LocationMode;
        private Sunny.UI.UIRadioButton rad_Blob;
        private Sunny.UI.UIRadioButton rad_Template;
        private Sunny.UI.UIPanel pnl_Blob;
        private DevComponents.DotNetBar.Controls.Slider trk_BlobBlur;
        private Sunny.UI.UITextBox txt_BlobBlur;
        private DevComponents.DotNetBar.Controls.Slider trk_BlobThreshold;
        private Sunny.UI.UITextBox txt_BlobThreshold;
        private DevComponents.DotNetBar.Controls.Slider trk_BlobMaxArea;
        private Sunny.UI.UITextBox txt_BlobMaxArea;
        private DevComponents.DotNetBar.Controls.Slider trk_BlobMinArea;
        private Sunny.UI.UITextBox txt_BlobMinArea;
        private Sunny.UI.UIRadioButton rad_Black;
        private Sunny.UI.UIRadioButton rad_White;
        private Sunny.UI.UIPanel pnl_Template;
        private DevComponents.DotNetBar.Controls.Slider trk_TemplateContrast;
        private Sunny.UI.UILabel lbl_TemplateContrastValue;
        private DevComponents.DotNetBar.Controls.Slider trk_MinScore;
        private Sunny.UI.UILabel lbl_MinScoreValue;
        private DevComponents.DotNetBar.Controls.Slider trk_Greediness;
        private Sunny.UI.UILabel lbl_GreedinessValue;
        private DevComponents.DotNetBar.Controls.Slider trk_ProductContrast;
        private Sunny.UI.UILabel lbl_ProductContrastValue;
        private DevComponents.DotNetBar.Controls.Slider trk_Overlap;
        private Sunny.UI.UILabel lbl_OverlapValue;
        private Sunny.UI.UICheckBox chk_Auto;
        private Sunny.UI.UILabel lbl_MaterialCount;
        private Sunny.UI.UITextBox txt_MaterialCount;
        private Sunny.UI.UIButton btn_CreateTemplate;
        private Sunny.UI.UIButton btn_FindTemplate;
        private Sunny.UI.UIButton btn_ReferencePosition;
        private System.Windows.Forms.PictureBox pic_PickStep1;
        private Sunny.UI.UIButton btn_ProductCapture;
        private System.Windows.Forms.PictureBox pic_PickStep2;
        private Sunny.UI.UIButton btn_Recognize;
        private System.Windows.Forms.PictureBox pic_PickStep3;
        private Sunny.UI.UIButton btn_PickPlace;
        private Sunny.UI.UIRadioButton rad_CaptureContour;
        private Sunny.UI.UIButton btn_LoadImage;
        private Sunny.UI.UIButton btn_ExtractContour;
        private Sunny.UI.UIButton btn_AutoDraw;
        private System.Windows.Forms.PictureBox pic_ContourStep0;
        private System.Windows.Forms.PictureBox pic_ContourStep1;
        private Sunny.UI.UIGroupBox grp_AxisSignals;
        private Sunny.UI.UILabel lbl_Axis0;
        private Sunny.UI.UILabel lbl_Axis1;
        private Sunny.UI.UILabel lbl_Axis2;
        private Sunny.UI.UILabel lbl_Axis3;
        private Sunny.UI.UILabel lbl_SignalElPlus;
        private System.Windows.Forms.PictureBox pic_EL0p;
        private System.Windows.Forms.PictureBox pic_EL1p;
        private System.Windows.Forms.PictureBox pic_EL2p;
        private System.Windows.Forms.PictureBox pic_EL3p;
        private Sunny.UI.UILabel lbl_SignalElMinus;
        private System.Windows.Forms.PictureBox pic_EL0n;
        private System.Windows.Forms.PictureBox pic_EL1n;
        private System.Windows.Forms.PictureBox pic_EL2n;
        private System.Windows.Forms.PictureBox pic_EL3n;
        private Sunny.UI.UILabel lbl_SignalOrg;
        private System.Windows.Forms.PictureBox pic_ORG0;
        private System.Windows.Forms.PictureBox pic_ORG1;
        private System.Windows.Forms.PictureBox pic_ORG2;
        private System.Windows.Forms.PictureBox pic_ORG3;
        private Sunny.UI.UILabel lbl_SignalAlm;
        private System.Windows.Forms.PictureBox pic_ALM0;
        private System.Windows.Forms.PictureBox pic_ALM1;
        private System.Windows.Forms.PictureBox pic_ALM2;
        private System.Windows.Forms.PictureBox pic_ALM3;
        private Sunny.UI.UILabel lbl_SignalRdy;
        private System.Windows.Forms.PictureBox pic_RDY0;
        private System.Windows.Forms.PictureBox pic_RDY1;
        private System.Windows.Forms.PictureBox pic_RDY2;
        private System.Windows.Forms.PictureBox pic_RDY3;
        private Sunny.UI.UILabel lbl_SignalInp;
        private System.Windows.Forms.PictureBox pic_INP0;
        private System.Windows.Forms.PictureBox pic_INP1;
        private System.Windows.Forms.PictureBox pic_INP2;
        private System.Windows.Forms.PictureBox pic_INP3;
        private Sunny.UI.UILabel lbl_SignalSevon;
        private System.Windows.Forms.PictureBox SEVON0;
        private System.Windows.Forms.PictureBox SEVON1;
        private System.Windows.Forms.PictureBox SEVON2;
        private System.Windows.Forms.PictureBox SEVON3;
        private Sunny.UI.UILabel lbl_SignalErc;
        private System.Windows.Forms.PictureBox ERC0;
        private System.Windows.Forms.PictureBox ERC1;
        private System.Windows.Forms.PictureBox ERC2;
        private System.Windows.Forms.PictureBox ERC3;
        private Sunny.UI.UIGroupBox grp_InputSignals;
        private Sunny.UI.UIPanel pnl_Input0;
        private Sunny.UI.UILabel lbl_Input0;
        private System.Windows.Forms.PictureBox IN0;
        private Sunny.UI.UILabel lbl_Input1;
        private System.Windows.Forms.PictureBox IN1;
        private Sunny.UI.UILabel lbl_Input2;
        private System.Windows.Forms.PictureBox IN2;
        private Sunny.UI.UILabel lbl_Input3;
        private System.Windows.Forms.PictureBox IN3;
        private Sunny.UI.UIPanel pnl_Input1;
        private Sunny.UI.UILabel lbl_Input4;
        private System.Windows.Forms.PictureBox IN4;
        private Sunny.UI.UILabel lbl_Input5;
        private System.Windows.Forms.PictureBox IN5;
        private Sunny.UI.UILabel lbl_Input6;
        private System.Windows.Forms.PictureBox IN6;
        private Sunny.UI.UILabel lbl_Input7;
        private System.Windows.Forms.PictureBox IN7;
        private Sunny.UI.UIPanel pnl_Input2;
        private Sunny.UI.UILabel lbl_Input8;
        private System.Windows.Forms.PictureBox IN8;
        private Sunny.UI.UILabel lbl_Input9;
        private System.Windows.Forms.PictureBox IN9;
        private Sunny.UI.UILabel lbl_Input10;
        private System.Windows.Forms.PictureBox IN10;
        private Sunny.UI.UILabel lbl_Input11;
        private System.Windows.Forms.PictureBox IN11;
        private Sunny.UI.UIPanel pnl_Input3;
        private Sunny.UI.UILabel lbl_Input12;
        private System.Windows.Forms.PictureBox IN12;
        private Sunny.UI.UILabel lbl_Input13;
        private System.Windows.Forms.PictureBox IN13;
        private Sunny.UI.UILabel lbl_Input14;
        private System.Windows.Forms.PictureBox IN14;
        private Sunny.UI.UILabel lbl_Input15;
        private System.Windows.Forms.PictureBox IN15;
        private Sunny.UI.UIGroupBox grp_OutputSignals;
        private Sunny.UI.UIPanel pnl_Output0;
        private Sunny.UI.UILabel lbl_Output0;
        private System.Windows.Forms.PictureBox OUT0;
        private Sunny.UI.UILabel lbl_Output1;
        private System.Windows.Forms.PictureBox OUT1;
        private Sunny.UI.UILabel lbl_Output2;
        private System.Windows.Forms.PictureBox OUT2;
        private Sunny.UI.UILabel lbl_Output3;
        private System.Windows.Forms.PictureBox OUT3;
        private Sunny.UI.UIPanel pnl_Output1;
        private Sunny.UI.UILabel lbl_Output4;
        private System.Windows.Forms.PictureBox OUT4;
        private Sunny.UI.UILabel lbl_Output5;
        private System.Windows.Forms.PictureBox OUT5;
        private Sunny.UI.UILabel lbl_Output6;
        private System.Windows.Forms.PictureBox OUT6;
        private Sunny.UI.UILabel lbl_Output7;
        private System.Windows.Forms.PictureBox OUT7;
        private Sunny.UI.UIPanel pnl_Output2;
        private Sunny.UI.UILabel lbl_Output8;
        private System.Windows.Forms.PictureBox OUT8;
        private Sunny.UI.UILabel lbl_Output9;
        private System.Windows.Forms.PictureBox OUT9;
        private Sunny.UI.UILabel lbl_Output10;
        private System.Windows.Forms.PictureBox OUT10;
        private Sunny.UI.UILabel lbl_Output11;
        private System.Windows.Forms.PictureBox OUT11;
        private Sunny.UI.UIPanel pnl_Output3;
        private Sunny.UI.UILabel lbl_Output12;
        private System.Windows.Forms.PictureBox OUT12;
        private Sunny.UI.UILabel lbl_Output13;
        private System.Windows.Forms.PictureBox OUT13;
        private Sunny.UI.UILabel lbl_Output14;
        private System.Windows.Forms.PictureBox OUT14;
        private Sunny.UI.UILabel lbl_Output15;
        private System.Windows.Forms.PictureBox OUT15;
        private Sunny.UI.UIGroupBox grp_InitialParameters;
        private Sunny.UI.UILabel lbl_StartSpeed;
        private Sunny.UI.UITextBox txt_StartSpeed;
        private Sunny.UI.UILabel lbl_MaxSpeed;
        private Sunny.UI.UITextBox txt_MaxSpeed;
        private Sunny.UI.UILabel lbl_AccelTime;
        private Sunny.UI.UITextBox txt_AccelTime;
        private Sunny.UI.UILabel lbl_DecelTime;
        private Sunny.UI.UITextBox txt_DecelTime;
        private Sunny.UI.UILabel lbl_SCurveTime;
        private Sunny.UI.UITextBox txt_SCurveTime;
        private Sunny.UI.UILabel lbl_StopSpeed;
        private Sunny.UI.UITextBox txt_StopSpeed;
        private Sunny.UI.UIGroupBox grp_SpeedProfile;
        private Sunny.UI.UIRadioButton rad_SCurve;
        private Sunny.UI.UIRadioButton rad_TCurve;
        private Sunny.UI.UIGroupBox grp_Interpolation;
        private Sunny.UI.UILabel lbl_InterpolateX;
        private Sunny.UI.UITextBox txt_InterpolateX;
        private Sunny.UI.UILabel lbl_InterpolateY;
        private Sunny.UI.UITextBox txt_InterpolateY;
        private Sunny.UI.UILabel lbl_InterpolateZ;
        private Sunny.UI.UITextBox txt_InterpolateZ;
        private Sunny.UI.UIButton btn_Linear;
        private Sunny.UI.UIGroupBox grp_Manual;
        private Sunny.UI.UIImageButton btn_JogYPlus;
        private Sunny.UI.UIImageButton btn_JogZPlus;
        private Sunny.UI.UIImageButton btn_JogXMinus;
        private Sunny.UI.UIImageButton btn_Stop;
        private Sunny.UI.UIImageButton btn_JogXPlus;
        private Sunny.UI.UIImageButton btn_EmergencyStop;
        private Sunny.UI.UIImageButton btn_JogYMinus;
        private Sunny.UI.UIImageButton btn_JogZMinus;
        private Sunny.UI.UIImageButton btn_RotateLeft;
        private Sunny.UI.UIImageButton btn_RotateRight;
        private Sunny.UI.UIGroupBox grp_RecordedPositions;
        private Sunny.UI.UIButton btn_RecordPosition0;
        private Sunny.UI.UIButton btn_RecordPosition1;
        private Sunny.UI.UIButton btn_RecordPosition2;
        private Sunny.UI.UIButton btn_RecordPosition3;
        private Sunny.UI.UIButton btn_RecordPosition4;
        private Sunny.UI.UIButton btn_RecordPosition5;
        private Sunny.UI.UIButton btn_RecordPosition6;
        private Sunny.UI.UIButton btn_RecordPosition7;
        private Sunny.UI.UIButton btn_RecordPosition8;
        private Sunny.UI.UIGroupBox grp_ControlSettings;
        private Sunny.UI.UICheckBox chk_HomeX;
        private Sunny.UI.UICheckBox chk_HomeY;
        private Sunny.UI.UICheckBox chk_HomeZ;
        private Sunny.UI.UIGroupBox grp_HomeSpeed;
        private Sunny.UI.UIRadioButton rad_HomeSlow;
        private Sunny.UI.UIRadioButton rad_HomeFast;
        private Sunny.UI.UIGroupBox grp_HomeDirection;
        private Sunny.UI.UIRadioButton rad_HomePositive;
        private Sunny.UI.UIRadioButton rad_HomeNegative;
        private Sunny.UI.UILabel lbl_HomeMode;
        private Sunny.UI.UIComboBox cmb_HomeMode;
        private Sunny.UI.UIButton btn_Home;
        private Sunny.UI.UIGroupBox grp_OnlineMotion;
        private Sunny.UI.UIButton btn_AbsoluteX;
        private Sunny.UI.UITextBox txt_AbsoluteX;
        private Sunny.UI.UIButton btn_ChangeSpeedX;
        private Sunny.UI.UITextBox txt_ChangeSpeedX;
        private Sunny.UI.UIButton btn_ChangePositionX;
        private Sunny.UI.UITextBox txt_ChangePositionX;
        private Sunny.UI.UIGroupBox grp_Offsets;
        private Sunny.UI.UILabel lbl_OffsetX;
        private Sunny.UI.UITextBox txt_OffsetX;
        private Sunny.UI.UILabel lbl_OffsetY;
        private Sunny.UI.UITextBox txt_OffsetY;
        private Sunny.UI.UIPanel pnl_MotionBackground;
        private Sunny.UI.UIPanel pnl_ContourBackground;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
    }
}
