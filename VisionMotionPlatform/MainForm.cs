using HalconDotNet;
using MyHalcon;
using Sunny.UI;
using Slider = DevComponents.DotNetBar.Controls.Slider;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using VisionMotionPlatform.Config;
using VisionMotionPlatform.Helper;
using VisionMotionPlatform.Motion;

namespace VisionMotionPlatform
{
    public partial class MainForm : UIForm
    {

        private HTuple hv_WindowHandle;

        public List<ushort> axisList = new List<ushort>() { 0, 1, 2 };

        public MainForm()
        {
            InitializeComponent();
        }

        BaseMotion motion;

        /// <summary>
        /// 轴运动 前进+-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_JogYPlus_MouseDown(object sender, MouseEventArgs e)
        {
            ApiResult<bool> api = GetCurrentMotionCard();
            if (!api.IsSuccess)
            {
                this.ShowWarningTip(api.Message);
                return;
            }

            Control btn = sender as Control;
            string[] axisList = btn.Tag.ToString().Trim().Split(',');
            ApiResult<bool> result = motion.ContinuousMovement(ushort.Parse(axisList[0]), ushort.Parse(axisList[1]));
            if (!result.IsSuccess)
            {
                this.ShowWarningTip(result.Message);
                return;
            }
        }

        private ApiResult<bool> GetCurrentMotionCard()
        {
            try
            {
                motion.config.StartSpeed = double.Parse(txt_StartSpeed.Text);    // 初始速度
                motion.config.MaxSpeed = double.Parse(txt_MaxSpeed.Text);        // 最大速度
                motion.config.AccTime = double.Parse(txt_AccelTime.Text);        // 加速时间
                motion.config.DecTime = double.Parse(txt_DecelTime.Text);        // 减速时间
                motion.config.StopSpeed = double.Parse(txt_StopSpeed.Text);      // 停止速度
                motion.config.SType = rad_SCurve.Checked;       // S型 T型
                motion.config.STime = motion.config.SType ? double.Parse(txt_SCurveTime.Text) : 0;// S型读取S段时间，T型设置为0
                motion.config.HomeDirection = ushort.Parse(rad_HomePositive.Checked ? "1" : "0");     //获取回原模式 1正 0负
                motion.config.HomeSpeedMode = ushort.Parse(rad_HomeSlow.Checked ? "0" : "1");         //回原模式 0慢 1快
                motion.config.HomeBackMode = (MotionHomeModeEnum)cmb_HomeMode.SelectedIndex;          //回原模式

                return ApiResult<bool>.CreateSuccess();


            }
            catch (Exception ex)
            {

                return ApiResult<bool>.CreateError(ex.Message);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            BindParameters();

            motion = new DMC5400Motion();
            ApiResult<bool> api = motion.InitCard();
            if (!api.IsSuccess)
            {
                //连接失败显示红色
                tsl_CardConnectionState.BackColor = Color.Red;
                UpdateMotionState();
                this.ShowWarningTip(api.Message);
                return;
            }
            //连接成功显示绿色
            tsl_CardConnectionState.BackColor = Color.Green;

            timer1.Start();

            //初始化回零模式
            InitMotionHomeMode();

            //输出点默认绑定事件
            InitMotionOutClick();


            BandHalconHander();
            HOperatorSet.SetWindowParam(hv_WindowHandle2, "flush", "false");
            InitCamera();

            //绑定文本框内容改变事件
            txt_MeanValue.TextChanged += Txt_ValueChanged;
            txt_DynValue.TextChanged += Txt_ValueChanged;
            txt_AreaMax.TextChanged += Txt_ValueChanged;
            txt_AreaMin.TextChanged += Txt_ValueChanged;

            //绑定滑块实时修改
            trk_MeanValue.ValueChanged += NinePoint_ValueChanged;
            trk_DynValue.ValueChanged += NinePoint_ValueChanged;
            trk_AreaMax.ValueChanged += NinePoint_ValueChanged;
            trk_AreaMin.ValueChanged += NinePoint_ValueChanged;

            // 初始化多产品定位页
            InitProductPicking();

        }

        private void NinePoint_ValueChanged(object sender, EventArgs e)
        {
            // 没有抓图时只同步参数，不处理实时画面。
            if (newImage != null && newImage.IsInitialized())
            {
                ShowRedRegion();
            }
        }

        /// <summary>
        /// 文本框改变，滑块跟着改变
        /// </summary>
        private void Txt_ValueChanged(object sender, EventArgs e)
        {
            UITextBox txt = sender as UITextBox;

            // 判断输入的是否为整数
            if (!int.TryParse(txt.Text, out int value))
            {
                return;
            }

            // 根据文本框名称找到对应滑块
            switch (txt.Name)
            {
                case "txt_MeanValue":
                    if (value >= trk_MeanValue.Minimum && value <= trk_MeanValue.Maximum)
                        trk_MeanValue.Value = value;
                    break;

                case "txt_DynValue":
                    if (value >= trk_DynValue.Minimum && value <= trk_DynValue.Maximum)
                        trk_DynValue.Value = value;
                    break;

                case "txt_AreaMax":
                    if (value >= trk_AreaMax.Minimum && value <= trk_AreaMax.Maximum)
                        trk_AreaMax.Value = value;
                    break;

                case "txt_AreaMin":
                    if (value >= trk_AreaMin.Minimum && value <= trk_AreaMin.Maximum)
                        trk_AreaMin.Value = value;
                    break;
            }
        }

        private void BandHalconHander()
        {
            // 绑定实时图像窗口
            HOperatorSet.OpenWindow(0, 0, pic_LiveImage.Width - 1, pic_LiveImage.Height - 1, pic_LiveImage.Handle, "visible", "", out hv_WindowHandle);
            HDevWindowStack.Push(hv_WindowHandle);
            // 绑制作业图像窗口
            HOperatorSet.OpenWindow(0, 0, pic_WorkImage.Width - 1, pic_WorkImage.Height - 1, pic_WorkImage.Handle, "visible", "", out hv_WindowHandle2);
            HDevWindowStack.Push(hv_WindowHandle2);
        }

        ApiResult<List<string>> result { get; set; }
        private void InitCamera()
        {

            //使用HK相机采图
            HKServerHelper.Instance.isSDK = true;
            if (HKServerHelper.Instance.isSDK)
            {
                result = HKServerHelper.Instance.GetDevice();
            }
            //打开设备
            ApiResult<bool> api = HKServerHelper.Instance.OpenHalconAndHK(result);
            if (!api.IsSuccess)
            {
                this.ShowWarningTip("相机打开失败：" + api.Message);
                return;
            }
            //实时采集
            Task.Run(readImageCollection);
        }

        // 只保留最近显示成功的一帧。抓图时在锁内复制，避免采集线程同时释放。
        private readonly object liveImageLock = new object();
        private HObject liveImage;
        private volatile bool closingCamera;

        private void ClearLiveImage()
        {
            lock (liveImageLock)
            {
                liveImage?.Dispose();
                liveImage = null;
            }
        }

        /// <summary>
        /// 实时采集图像
        /// </summary>
        private void readImageCollection()
        {
            while (!closingCamera && HKServerHelper.Instance.isOpen)
            {
                HObject ho_Image = null;
                try
                {
                    ApiResult<bool> result = HKServerHelper.Instance.ConSecutiveCollection(out ho_Image);
                    if (closingCamera) return;
                    if (!result.IsSuccess)
                    {
                        ClearLiveImage();
                        Debug.WriteLine("相机采集失败：" + result.Message);
                        Thread.Sleep(100);
                        continue;
                    }

                    // 实时窗口只显示原图
                    HOperatorSet.GetImageSize(ho_Image, out HTuple width, out HTuple height);
                    HOperatorSet.SetPart(hv_WindowHandle, 0, 0, height.I - 1, width.I - 1);
                    HOperatorSet.DispObj(ho_Image, hv_WindowHandle);
                    lock (liveImageLock)
                    {
                        if (closingCamera) return;
                        liveImage?.Dispose();
                        liveImage = ho_Image;
                        ho_Image = null; // 当前帧留到下一帧到来时再释放
                    }
                }
                catch (HalconException ex)
                {
                    ClearLiveImage();
                    Debug.WriteLine(ex.Message);
                    Thread.Sleep(100);
                }
                finally
                {
                    ho_Image?.Dispose();
                }
            }
        }


        private void InitMotionOutClick()
        {
            // 输出指示灯在各个面板里面，逐个绑定单击事件
            foreach (UIPanel panel in grp_OutputSignals.Controls.OfType<UIPanel>())
            {
                foreach (PictureBox item in panel.Controls.OfType<PictureBox>())
                {
                    item.MouseClick -= OUT0_Click;
                    item.MouseClick += OUT0_Click;
                }
            }
        }

        private void InitMotionHomeMode()
        {
            //回零下拉框统一清除
            cmb_HomeMode.Clear();
            cmb_HomeMode.Items.Add("0:一次回零");
            cmb_HomeMode.Items.Add("1:一次回零加回找");
            cmb_HomeMode.Items.Add("2:二次回零");
            cmb_HomeMode.Items.Add("3:原点加同向EZ");
            cmb_HomeMode.Items.Add("4:单独记一个EZ");
            cmb_HomeMode.Items.Add("5:原点加反向EZ");
            cmb_HomeMode.Items.Add("6:原点锁存");
            cmb_HomeMode.Items.Add("7:原点锁存加同向EZ锁存");
            cmb_HomeMode.Items.Add("8:单独记一个 EZ 锁存");
            cmb_HomeMode.Items.Add("9:原点锁存加反向EZ锁存");
            //设置默认一次回零加回找
            cmb_HomeMode.SelectedIndex = 1;

        }

        private void btn_JogYPlus_MouseUp(object sender, MouseEventArgs e)
        {
            Control btn = sender as Control;
            string[] axisList = btn.Tag.ToString().Split(',');
            ApiResult<bool> result = motion.StopMovement(ushort.Parse(axisList[0]));
            if (!result.IsSuccess)
            {
                this.ShowWarningTip(result.Message);
                return;
            }
        }

        /// <summary>
        /// 紧急停止
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_EmergencyStop_Click(object sender, EventArgs e)
        {
            ApiResult<bool> result = motion.EmergencyStop();
            if (!result.IsSuccess)
            {
                this.ShowWarningTip(result.Message);
                return;
            }
        }



        private void btn_Home_Click(object sender, EventArgs e)
        {
            ApiResult<bool> api = GetCurrentMotionCard();
            if (!api.IsSuccess)
            {
                this.ShowWarningTip(api.Message);
                return;
            }

            // 获取选中的轴
            List<ushort> homeList = new List<ushort>();

            if (chk_HomeX.Checked) homeList.Add(0);
            if (chk_HomeY.Checked) homeList.Add(1);
            if (chk_HomeZ.Checked) homeList.Add(2);

            if (homeList.Count == 0)
            {
                this.ShowWarningTip("请选择回原轴！");
                return;
            }

            //启动回原
            ApiResult<bool> result = motion.BackHome(homeList.ToArray());

            if (!result.IsSuccess)
            {
                this.ShowWarningTip(result.Message);
                return;
            }

            motion.WaitAxisStop(homeList.ToArray());

            //当前位置清零
            result = motion.AxisZERO(homeList.ToArray());
            if (!result.IsSuccess)
            {
                this.ShowWarningTip(result.Message);
                return;
            }
        }

        private void btn_Linear_Click(object sender, EventArgs e)
        {
            ApiResult<bool> api = GetCurrentMotionCard();
            if (!api.IsSuccess)
            {
                this.ShowWarningTip(api.Message);
                return;
            }

            api = motion.LineInterpolation(new ushort[] { 0, 1 }, new double[] { double.Parse(txt_InterpolateX.Text), double.Parse(txt_InterpolateY.Text) });
            if (!api.IsSuccess)
            {
                this.ShowWarningTip(api.Message);
                return;
            }
        }



        // 运动中绿色，全部停止红色，状态未知灰色
        private void UpdateMotionState()
        {
            Color color = Color.Gray;
            if (motion != null && motion.Enable)
            {
                ApiResult<bool> state = motion.GetMotionState();
                if (state.IsSuccess)
                    color = state.Data ? Color.Green : Color.Red;
            }

            if (toolStripStatusLabel2.BackColor != color)
            {
                toolStripStatusLabel2.BackColor = color;
                sts_Motion.Refresh();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateMotionState();

            //判断轴卡是否连接成功
            if (motion != null && motion.Enable)
            {
                #region 获取当前轴卡位置
                ApiResult<bool> api = motion.GetCurrentPosition(axisList.ToArray(), out double[] potion);
                if (!api.IsSuccess)
                {
                    this.ShowWarningTip(api.Message);
                    return;
                }
                tsl_XPosition.Text = potion[0].ToString();
                tsl_YPosition.Text = potion[1].ToString();
                tsl_ZPosition.Text = potion[2].ToString();
                #endregion

                #region 读取专有信号
                foreach (PictureBox item in grp_AxisSignals.Controls.OfType<PictureBox>())
                {
                    if (item.Name.Contains("pic_"))
                    {
                        // 获取专有信号
                        ApiResult<bool> result = motion.GetInput(
                            motion.dicIO[item.Name.Replace("pic_", "")], out bool value);

                        if (!result.IsSuccess)
                        {
                            item.BackColor = Color.Gray;
                            continue;
                        }

                        // 限位和报警触发时显示红色，其他专用输入触发时显示绿色
                        if (!value)
                        {
                            item.BackColor = Color.LightGray;
                        }
                        else if (item.Name.StartsWith("pic_EL") || item.Name.StartsWith("pic_ALM"))
                        {
                            item.BackColor = Color.Red;
                        }
                        else
                        {
                            item.BackColor = Color.Green;
                        }
                    }
                    else if (item.Name.Contains("ERC0"))
                    {
                        // 获取ERC信号
                        ApiResult<bool> result = motion.GetErc(out bool[] value);

                        if (!result.IsSuccess)
                        {
                            ERC0.BackColor = Color.Gray;
                            ERC1.BackColor = Color.Gray;
                            ERC2.BackColor = Color.Gray;
                            ERC3.BackColor = Color.Gray;
                            continue;
                        }

                        ERC0.BackColor = value[0] ? Color.Green : Color.LightGray;
                        ERC1.BackColor = value[1] ? Color.Green : Color.LightGray;
                        ERC2.BackColor = value[2] ? Color.Green : Color.LightGray;
                        ERC3.BackColor = value[3] ? Color.Green : Color.LightGray;
                    }
                    else if (item.Name.Contains("SEVON0"))
                    {
                        // 获取伺服使能信号
                        ApiResult<bool> result = motion.GetSevon(out bool[] value);

                        if (!result.IsSuccess)
                        {
                            SEVON0.BackColor = Color.Gray;
                            SEVON1.BackColor = Color.Gray;
                            SEVON2.BackColor = Color.Gray;
                            SEVON3.BackColor = Color.Gray;
                            continue;
                        }

                        SEVON0.BackColor = value[0] ? Color.Green : Color.LightGray;
                        SEVON1.BackColor = value[1] ? Color.Green : Color.LightGray;
                        SEVON2.BackColor = value[2] ? Color.Green : Color.LightGray;
                        SEVON3.BackColor = value[3] ? Color.Green : Color.LightGray;
                    }
                }

                #endregion


                #region 通用输入信号
                foreach (UIPanel panel in grp_InputSignals.Controls.OfType<UIPanel>())
                {
                    foreach (PictureBox item in panel.Controls.OfType<PictureBox>())
                    {
                        // 获取输入信号
                        ApiResult<bool> result = motion.GetInput(
                            motion.dicIO[item.Name], out bool value);

                        if (!result.IsSuccess)
                        {
                            item.BackColor = Color.Gray;
                            continue;
                        }

                        // 低电平红色，高电平蓝色
                        item.BackColor = value ? Color.Red : Color.Blue;
                    }
                }
                #endregion

                #region 通用输出信号
                foreach (UIPanel panel in grp_OutputSignals.Controls.OfType<UIPanel>())
                {
                    foreach (PictureBox item in panel.Controls.OfType<PictureBox>())
                    {
                        // 获取输出点位
                        ushort index = ushort.Parse(item.Name.Replace("OUT", ""));

                        // 获取输出信号
                        ApiResult<bool> result = motion.GetOut(index, out bool value);

                        if (!result.IsSuccess)
                        {
                            item.BackColor = Color.Gray;
                            continue;
                        }

                        // 低电平红色，高电平蓝色
                        item.BackColor = value ? Color.Red : Color.Blue;
                    }
                }
                #endregion


            }
        }

        /// <summary>
        /// 通用输出信号点击
        /// </summary>
        private void OUT0_Click(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            PictureBox pic = sender as PictureBox;
            if (pic == null || !pic.Name.StartsWith("OUT") ||
                !ushort.TryParse(pic.Name.Substring(3), out ushort index) || index > 15)
                return;

            // 自动抓取时由程序控制真空吸盘
            if (index == 4 && !grp_LocationMode.Enabled)
            {
                this.ShowWarningTip("自动抓取期间不能手动切换OUT4");
                return;
            }

            // 读取成功后再取反，灯色由定时器按实际电平刷新
            ApiResult<bool> result = motion.GetOut(index, out bool value);
            if (!result.IsSuccess)
            {
                this.ShowWarningTip(result.Message);
                return;
            }

            result = motion.SetOut(index, !value);
            if (!result.IsSuccess)
            {
                this.ShowWarningTip(result.Message);
            }
        }

        /// <summary>
        /// 关闭相机
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            closingCamera = true;
            ClearLiveImage();
            ClearProductPoints();
            productImage?.Dispose();
            productImage = null;
            hv_ModelIDs?.Dispose();
            if (newImage != null)
            {
                newImage.Dispose();
                newImage = null;
            }
            HKServerHelper.Instance.CloseDevice();
        }


        /// <summary>
        /// 运动到拍照位置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_CameraPosition_Click(object sender, EventArgs e)
        {
            ApiResult<bool> result = motion.LineInterpolation(new ushort[] { 0, 1, 2 }, new double[] { 0, 0, 0 });
            if (!result.IsSuccess)
            {
                this.ShowWarningTip(result.Message);
                return;
            }
        }


        // 抓图后保留原始图像，预览标记只画在作业窗口。
        private HObject newImage;
        private HTuple hv_WindowHandle2;
        private HTuple hv_HomMat2DNinePoint;

        // 复制实时窗口的当前帧，抓图成功后再替换本页的旧图。
        private bool CaptureImage(ref HObject image)
        {
            HObject photo = null;
            try
            {
                lock (liveImageLock)
                {
                    if (liveImage != null && liveImage.IsInitialized())
                        HOperatorSet.CopyImage(liveImage, out photo);
                }
            }
            catch (HalconException ex)
            {
                photo?.Dispose();
                this.ShowWarningTip("抓图失败：" + ex.Message);
                return false;
            }

            if (photo == null)
            {
                this.ShowWarningTip("未获取到实时图像，请检查相机");
                return false;
            }

            image?.Dispose();
            image = photo;
            pic_WorkImage.Visible = true;
            return true;
        }

        // 只在画完图后刷新。刷新失败时显示 HALCON 的错误信息。
        private void FlushWorkImage()
        {
            try
            {
                HOperatorSet.FlushBuffer(hv_WindowHandle2);
            }
            catch (HalconException ex)
            {
                this.ShowWarningTip("作业图像刷新失败：" + ex.Message);
            }
        }

        // 手眼标定抓图，预览标定点。
        private void btn_Capture_Click(object sender, EventArgs e)
        {
            if (CaptureImage(ref newImage))
                ShowRedRegion();
        }

        /// <summary>
        /// 根据图像短边限制均值滤波窗口大小
        /// </summary>
        private int GetWorkMeanSize(int width, int height)
        {
            int shortSide = Math.Min(width, height);
            int maxSize = shortSide * 2 - 1;
            int size = trk_MeanValue.Value;

            if (size > maxSize)
            {
                size = maxSize;
            }
            return size;
        }

        /// <summary>
        /// 在作业图像上用红色显示筛选出的区域
        /// </summary>
        private void ShowRedRegion()
        {
            HObject ho_SelectedRegions = null;    // 筛选后的区域

            try
            {
                // 重新显示抓取的原图，清除上一次的标记
                HOperatorSet.GetImageSize(newImage, out HTuple hv_Width, out HTuple hv_Height);
                HOperatorSet.SetPart(hv_WindowHandle2, 0, 0, hv_Height - 1, hv_Width - 1);
                HOperatorSet.DispObj(newImage, hv_WindowHandle2);

                // 读取滑块参数
                int hv_MeanImageValue = GetWorkMeanSize(hv_Width.I, hv_Height.I);
                int hv_DynValue = trk_DynValue.Value;
                double hv_AreaMin = trk_AreaMin.Value;
                double hv_AreaMax = trk_AreaMax.Value;

                if (hv_AreaMin > hv_AreaMax)
                {
                    HOperatorSet.DispText(hv_WindowHandle2, "面积下限不能大于面积上限",
                        "window", 10, 10, "red", new HTuple(), new HTuple());
                    return;
                }

                // 调用公共筛选方法，out 接收符合面积和圆度要求的区域
                HalconHelper.GetInstance().GetSelectedRegions(
                    newImage, hv_MeanImageValue, hv_DynValue,
                    hv_AreaMin, hv_AreaMax, out ho_SelectedRegions);

                // 在作业窗口填充红色
                HOperatorSet.SetColor(hv_WindowHandle2, "red");
                HOperatorSet.SetDraw(hv_WindowHandle2, "fill");
                HOperatorSet.DispObj(ho_SelectedRegions, hv_WindowHandle2);
            }
            catch (HalconException ex)
            {
                HOperatorSet.DispText(hv_WindowHandle2, ex.Message, "window", 10, 10,
                    "red", new HTuple(), new HTuple());
            }
            finally
            {
                // 预览完成后释放筛选区域，保留 newImage 供下次调参
                if (ho_SelectedRegions != null)
                {
                    ho_SelectedRegions.Dispose();
                }

                FlushWorkImage();
            }
        }

        private void btn_ExtractPoints_Click(object sender, EventArgs e)
        {
            GetNinePoint();
        }

        /// <summary>
        /// 提取九点标定
        /// </summary>
        private void GetNinePoint()
        {
            if (newImage == null || !newImage.IsInitialized())
            {
                this.ShowWarningTip("请先抓图");
                return;
            }

            if (trk_AreaMin.Value > trk_AreaMax.Value)
            {
                this.ShowWarningTip("面积下限不能大于面积上限");
                return;
            }

            try
            {
                HOperatorSet.GetImageSize(newImage, out HTuple hv_Width, out HTuple hv_Height);
                int hv_MeanImageValue = GetWorkMeanSize(hv_Width.I, hv_Height.I);

                HalconHelper.GetInstance().ToolBox_NinePointCalibration(
                    newImage, hv_WindowHandle2, hv_MeanImageValue, trk_DynValue.Value,
                    trk_AreaMin.Value, trk_AreaMax.Value,
                    out HTuple hv_Row, out HTuple hv_Column, out HTuple hv_Flag);

                if (hv_Flag.Length != 0)
                {
                    // 帮助类已画出筛选结果，这里只显示错误信息
                    HalconHelper.GetInstance().disp_message(
                        hv_WindowHandle2, hv_Flag.ToString(), "window", 10, 10, "red", "true");
                    return;
                }

                if (hv_Row.Length == 9 && hv_Column.Length == 9)
                {
                    for (int i = 0; i < hv_Row.Length; i++)
                    {
                        this.pnl_PixelPoints.Controls["txt_Col" + i].Text = Math.Round((double)hv_Column[i], 4).ToString();
                        this.pnl_PixelPoints.Controls["txt_Row" + i].Text = Math.Round((double)hv_Row[i], 4).ToString();
                    }
                }
            }
            catch (HalconException ex)
            {
                this.ShowWarningTip("九点提取失败：" + ex.Message);
            }
            finally
            {
                FlushWorkImage();
            }
        }

        private void btn_RecordPosition0_Click(object sender, EventArgs e)
        {
            UIButton btn = sender as UIButton;
            if (!int.TryParse(btn.Tag.ToString(), out int index))
            {
                this.ShowWarningTip("请选择一个点");
                return;
            }

            ApiResult<bool> result = motion.GetCurrentPosition(new ushort[] { 0, 1 }, out double[] postion);
            if (!result.IsSuccess)
            {
                this.ShowWarningTip(result.Message);
                return;
            }

            if (postion.Length == 2)
            {
                grp_RobotPoints.Controls["txt_RobotX" + index].Text = postion[0].ToString();
                grp_RobotPoints.Controls["txt_RobotY" + index].Text = postion[1].ToString();
            }
        }

        private void btn_Calibrate_Click(object sender, EventArgs e)
        {
            //检查像素坐标
            foreach (UITextBox item in pnl_PixelPoints.Controls.OfType<UITextBox>())
            {
                if (string.IsNullOrEmpty(item.Text))
                {
                    this.ShowWarningTip($"{item.Name}为空，请检查像素坐标，不能为空");

                    //获取焦点 填写数据
                    item.Focus();
                    return;

                }
            }


            //检查机械坐标
            foreach (UITextBox item in grp_RobotPoints.Controls.OfType<UITextBox>())
            {
                if (string.IsNullOrEmpty(item.Text))
                {
                    this.ShowWarningTip($"{item.Name}为空，请检查机械坐标，不能为空");

                    //获取焦点 填写数据
                    item.Focus();
                    return;

                }
            }

            //像素坐标
            HTuple col = new HTuple(), row = new HTuple();
            for (int i = 0; i < 9; i++)
            {
                col[i] = Convert.ToDouble(this.pnl_PixelPoints.Controls["txt_Col" + i].Text);
                row[i] = Convert.ToDouble(this.pnl_PixelPoints.Controls["txt_Row" + i].Text);
            }

            //机械坐标
            HTuple x = new HTuple(), y = new HTuple();
            for (int i = 0; i < 9; i++)
            {
                x[i] = Convert.ToDouble(this.grp_RobotPoints.Controls["txt_RobotX" + i].Text);
                y[i] = Convert.ToDouble(this.grp_RobotPoints.Controls["txt_RobotY" + i].Text);
            }


            //建立矩阵信息
            HOperatorSet.VectorToHomMat2d(row, col, x, y, out hv_HomMat2DNinePoint);

            UIMessageBox.ShowInfo("标定成功");
        }


        public string path = Application.StartupPath + "\\NinePintResult.tup";
        private string pathModel = Application.StartupPath + "\\ShapeModel\\";

        private void btn_SaveCalibration_Click(object sender, EventArgs e)
        {
            if (hv_HomMat2DNinePoint == null || hv_HomMat2DNinePoint.Length == 0)
            {
                UIMessageBox.ShowWarning("请先标定");
                return;
            }

            try
            {
                HOperatorSet.WriteTuple(hv_HomMat2DNinePoint, path);
                UIMessageBox.ShowInfo("保存成功");
            }
            catch (Exception ex)
            {
                UIMessageBox.ShowError("保存失败:" + ex.Message);
                return;

            }

        }

        /// <summary>
        /// 保存机械坐标
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_SaveRobotPoints_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog save = new SaveFileDialog())
            {
                save.InitialDirectory = Application.StartupPath;
                save.Filter = "INI文件|*.ini";
                save.Title = "保存机械坐标文件";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    for (int i = 0; i < 9; i++)
                    {
                        IniFile ini = new IniFile(save.FileName);
                        ini.Write("RobotPoints", this.grp_RobotPoints.Controls["txt_RobotX" + i].Name, this.grp_RobotPoints.Controls["txt_RobotX" + i].Text);
                        ini.Write("RobotPoints", this.grp_RobotPoints.Controls["txt_RobotY" + i].Name, this.grp_RobotPoints.Controls["txt_RobotY" + i].Text);
                    }
                    UIMessageBox.ShowInfo("保存成功");
                }
            }
        }

        /// <summary>
        /// 读取机械坐标
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_ReadRobotPoints_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.InitialDirectory = Application.StartupPath;
                ofd.Filter = "INI文件|*.ini";
                ofd.Title = "请选择机械坐标文件";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    for (int i = 0; i < 9; i++)
                    {
                        IniFile ini = new IniFile(ofd.FileName);
                        this.grp_RobotPoints.Controls["txt_RobotX" + i].Text = ini.Read("RobotPoints", this.grp_RobotPoints.Controls["txt_RobotX" + i].Name, string.Empty);
                        this.grp_RobotPoints.Controls["txt_RobotY" + i].Text = ini.Read("RobotPoints", this.grp_RobotPoints.Controls["txt_RobotY" + i].Name, string.Empty);
                    }
                }

                UIMessageBox.ShowInfo("读取成功");
            }
        }

        /// <summary>
        /// 保存标定点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_SavePixelPoints_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog save = new SaveFileDialog())
            {
                save.InitialDirectory = Application.StartupPath;
                save.Filter = "INI文件|*.ini";
                save.Title = "保存标定文件";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    for (int i = 0; i < 9; i++)
                    {
                        IniFile ini = new IniFile(save.FileName);
                        ini.Write("PixelPoints", this.pnl_PixelPoints.Controls["txt_Col" + i].Name, this.pnl_PixelPoints.Controls["txt_Col" + i].Text);
                        ini.Write("PixelPoints", this.pnl_PixelPoints.Controls["txt_Row" + i].Name, this.pnl_PixelPoints.Controls["txt_Row" + i].Text);
                    }
                    UIMessageBox.ShowInfo("保存成功");
                }
            }
        }

        /// <summary>
        /// 读取标定点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_ReadPixelPoints_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.InitialDirectory = Application.StartupPath;
                ofd.Filter = "INI文件|*.ini";
                ofd.Title = "请选择标定文件";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    for (int i = 0; i < 9; i++)
                    {
                        IniFile ini = new IniFile(ofd.FileName);
                        this.pnl_PixelPoints.Controls["txt_Col" + i].Text = ini.Read("PixelPoints", this.pnl_PixelPoints.Controls["txt_Col" + i].Name, string.Empty);
                        this.pnl_PixelPoints.Controls["txt_Row" + i].Text = ini.Read("PixelPoints", this.pnl_PixelPoints.Controls["txt_Row" + i].Name, string.Empty);
                    }
                }

                UIMessageBox.ShowInfo("读取成功");
            }
        }

        // 多产品定位只使用拍照时保存的原图，手眼标定仍使用 newImage。
        private HObject productImage;
        private readonly List<double> productX = new List<double>();
        private readonly List<double> productY = new List<double>();
        public HTuple hv_ModelIDs;

        // 保存手动查找得到的像素坐标，点击“识别目标”时再转成机械坐标。
        private HTuple templateRows;
        private HTuple templateColumns;
        private System.Windows.Forms.Timer previewTimer;

        private void InitProductPicking()
        {
            // 定时器只用于 Blob 滑块预览。
            previewTimer = new System.Windows.Forms.Timer(components);
            previewTimer.Interval = 120;
            previewTimer.Tick += PreviewTimer_Tick;
            chk_Auto.CheckedChanged += ModelParameterChanged;
            tab_Main.SelectedIndexChanged += ProductPageChanged;
            BlobAndNodel();
        }

        private void ClearProductPoints()
        {
            productX.Clear();
            productY.Clear();
            previewTimer?.Stop();
            templateRows?.Dispose();
            templateColumns?.Dispose();
            templateRows = null;
            templateColumns = null;
        }

        private void ProductPageChanged(object sender, EventArgs e)
        {
            previewTimer.Stop();
            if (tab_Main.SelectedTab == tp_HandEyeCalibration)
            {
                // 切到标定页后，不能再使用之前的识别坐标。
                if (grp_LocationMode.Enabled) ClearProductPoints();
                // 没抓图时隐藏作业图，避免显示另一个页面的照片。
                pic_WorkImage.Visible = newImage != null;
                if (newImage != null) ShowRedRegion();
            }
            else if (tab_Main.SelectedTab == tp_ProductPicking)
            {
                pic_WorkImage.Visible = productImage != null;
                if (grp_LocationMode.Enabled)
                {
                    ClearProductPoints();
                    ShowProductPhoto();
                }
            }
        }

        private void btn_ReferencePosition_Click(object sender, EventArgs e)
        {
            ClearProductPoints();
            productImage?.Dispose();
            productImage = null;
            pic_WorkImage.Visible = false;

            ApiResult<bool> api = motion.LineInterpolation(new ushort[] { 0, 1, 2 }, new double[] { 0, 0, 0 });
            if (!api.IsSuccess) this.ShowWarningTip(api.Message);
        }

        // 拍照后只显示原图，不自动识别。
        private void btn_ProductCapture_Click(object sender, EventArgs e)
        {
            // 重新抓图前清除上次的识别坐标。
            ClearProductPoints();
            if (CaptureImage(ref productImage))
                ShowProductPhoto();
        }

        private void ShowProductPhoto()
        {
            if (productImage == null || tab_Main.SelectedTab != tp_ProductPicking) return;
            try
            {
                ShowProductImage(productImage);
                FlushWorkImage();
            }
            catch (HalconException ex)
            {
                this.ShowWarningTip("作业图像显示失败：" + ex.Message);
            }
        }

        private void ShowProductImage(HObject image)
        {
            HOperatorSet.GetImageSize(image, out HTuple width, out HTuple height);
            HOperatorSet.SetPart(hv_WindowHandle2, 0, 0, height.I - 1, width.I - 1);
            // 先清除上次匹配的轮廓、十字和编号，再显示抓拍原图。
            HOperatorSet.ClearWindow(hv_WindowHandle2);
            HOperatorSet.DispImage(image, hv_WindowHandle2);
        }

        private void rad_Blob_CheckedChanged(object sender, EventArgs e)
        {
            if (!((UIRadioButton)sender).Checked) return;
            ClearProductPoints();
            BlobAndNodel();
            ShowProductPhoto();
        }

        private void BlobAndNodel()
        {
            // 面板保持启用，只切换里面的操作控件。
            foreach (Control item in pnl_Blob.Controls)
            {
                if (item is UITextBox || item is UIRadioButton || item is DevComponents.DotNetBar.Controls.Slider)
                    item.Enabled = rad_Blob.Checked;
            }

            txt_MaterialCount.Enabled = rad_Template.Checked;

            // 选中模板匹配后，先让用户输入物料数量，其他控件有值才启用。
            bool enabled = rad_Template.Checked && !string.IsNullOrWhiteSpace(txt_MaterialCount.Text);
            chk_Auto.Enabled = enabled;
            trk_TemplateContrast.Enabled = enabled && !chk_Auto.Checked;
            trk_ProductContrast.Enabled = enabled && !chk_Auto.Checked;
            trk_MinScore.Enabled = enabled;
            trk_Greediness.Enabled = enabled;
            trk_Overlap.Enabled = enabled;
            btn_CreateTemplate.Enabled = enabled;
            btn_FindTemplate.Enabled = enabled;
            btn_Recognize.Enabled = rad_Blob.Checked || enabled;
        }

        private void txt_MaterialCount_TextChanged(object sender, EventArgs e)
        {
            if (rad_Template.Checked)
            {
                ClearProductPoints();
                BlobAndNodel();
            }
        }

        private void BindParameters()
        {
            BindInput(trk_MeanValue, txt_MeanValue);
            BindInput(trk_DynValue, txt_DynValue);
            BindInput(trk_AreaMax, txt_AreaMax);
            BindInput(trk_AreaMin, txt_AreaMin);

            BindInput(trk_BlobBlur, txt_BlobBlur);
            BindInput(trk_BlobThreshold, txt_BlobThreshold);
            BindInput(trk_BlobMaxArea, txt_BlobMaxArea);
            BindInput(trk_BlobMinArea, txt_BlobMinArea);

            trk_MinScore.ValueChanged += ModelParameterChanged;
            trk_Greediness.ValueChanged += ModelParameterChanged;
            trk_Overlap.ValueChanged += ModelParameterChanged;
            trk_TemplateContrast.ValueChanged += ModelParameterChanged;
            trk_ProductContrast.ValueChanged += ModelParameterChanged;
        }

        private static void BindInput(Slider slider, UITextBox input)
        {
            slider.ValueChanged += (s, e) => input.Text = slider.Value.ToString();
            input.Leave += (s, e) =>
            {
                if (int.TryParse(input.Text, out int value))
                    slider.Value = Math.Max(slider.Minimum, Math.Min(slider.Maximum, value));
                input.Text = slider.Value.ToString();
            };
        }

        private void ModelParameterChanged(object sender, EventArgs e)
        {
            if (sender == chk_Auto)
            {
                ClearProductPoints();
                BlobAndNodel();
                return;
            }

            if (sender == trk_TemplateContrast)
                lbl_TemplateContrastValue.Text = trk_TemplateContrast.Value.ToString();
            else if (sender == trk_ProductContrast)
                lbl_ProductContrastValue.Text = trk_ProductContrast.Value.ToString();
            else if (sender == trk_MinScore)
                lbl_MinScoreValue.Text = $"{trk_MinScore.Value / 100.0:0.##} ";
            else if (sender == trk_Greediness)
                lbl_GreedinessValue.Text = $"{trk_Greediness.Value / 100.0:0.##} ";
            else if (sender == trk_Overlap)
                lbl_OverlapValue.Text = $"{trk_Overlap.Value / 100.0:0.##} ";
        }

        private void trk_BlobBlur_ValueChanged(object sender, EventArgs e)
        {
            // 上下限不能交叉，只修正正在调整的那个值。
            if (trk_BlobMinArea.Value > trk_BlobMaxArea.Value)
            {
                if (sender == trk_BlobMinArea)
                    trk_BlobMinArea.Value = trk_BlobMaxArea.Value;
                else if (sender == trk_BlobMaxArea)
                    trk_BlobMaxArea.Value = trk_BlobMinArea.Value;
                return;
            }

            PreviewBlob();
        }

        private void rad_Black_ValueChanged(object sender, bool value)
        {
            if (value) PreviewBlob();
        }

        private void PreviewBlob()
        {
            if (previewTimer == null || !grp_LocationMode.Enabled || !rad_Blob.Checked) return;
            productX.Clear();
            productY.Clear();
            if (productImage != null && tab_Main.SelectedTab == tp_ProductPicking)
                previewTimer.Start();
        }

        private void PreviewTimer_Tick(object sender, EventArgs e)
        {

        }

        // 滤波窗口不能为 0，也不能超过图像短边允许的范围。
        private int GetBlobMeanSize()
        {
            HOperatorSet.GetImageSize(productImage, out HTuple width, out HTuple height);
            int maxSize = Math.Min(width.I, height.I) * 2 - 1;
            int size = Math.Max(1, Math.Min(trk_BlobBlur.Value, maxSize));
            return size % 2 == 0 ? size + 1 : size;
        }

        private void Blob(out HTuple rows, out HTuple columns, out HTuple flag)
        {
            HObject regions = null;
            try
            {
                // 不传标定矩阵，预览只需要像素坐标和筛选区域。
                HalconHelper.GetInstance().ToolBox_BlobCourse(productImage, out regions,
                    rad_Black.Checked ? 1 : 0, GetBlobMeanSize(), trk_BlobThreshold.Value,
                    trk_BlobMinArea.Value, trk_BlobMaxArea.Value, null, hv_WindowHandle2,
                    out rows, out columns, out HTuple angles, out HTuple worldX, out HTuple worldY, out flag);
                angles.Dispose();
                worldX.Dispose();
                worldY.Dispose();
            }
            finally
            {
                regions?.Dispose();
            }
        }

        /// <summary>
        /// 在固定的作业图像上圈选物料，创建模板。
        /// </summary>
        private void btn_CreateTemplate_Click(object sender, EventArgs e)
        {
            ClearProductPoints();
            if (productImage == null)
            {
                this.ShowWarningTip("请先拍照抓图");
                return;
            }
            if (!int.TryParse(txt_MaterialCount.Text, out int count) || count <= 0)
            {
                this.ShowWarningTip("请输入正确的物料数量");
                return;
            }
            if (trk_BlobMinArea.Value > trk_BlobMaxArea.Value)
            {
                this.ShowWarningTip("面积下限不能大于面积上限");
                return;
            }

            HTuple models = null;
            HTuple flag = null;
            try
            {
                ShowProductImage(productImage);
                int contrast = chk_Auto.Checked ? -1 : trk_TemplateContrast.Value;
                int minContrast = chk_Auto.Checked ? -1 : trk_ProductContrast.Value;
                HalconHelper.GetInstance().ToolBox_CreateModel_Course(productImage, count,
                    GetBlobMeanSize(), trk_BlobThreshold.Value, trk_BlobMinArea.Value,
                    trk_BlobMaxArea.Value, contrast, minContrast, hv_WindowHandle2,
                    out models, out flag, rad_Black.Checked ? "dark" : "light");

                if (flag.Length > 0 || models.Length != count)
                {
                    this.ShowWarningTip("创建模板失败：" + flag);
                    return;
                }

                Directory.CreateDirectory(pathModel);
                for (int i = 0; i < models.Length; i++)
                {
                    HOperatorSet.WriteShapeModel(models[i], Path.Combine(pathModel, models[i] + ".shm"));
                }

                hv_ModelIDs?.Dispose();
                hv_ModelIDs = models;
                models = null;
                this.ShowSuccessTip("模板创建成功");
            }
            catch (Exception ex)
            {
                this.ShowWarningTip("创建模板失败：" + ex.Message);
            }
            finally
            {
                models?.Dispose();
                flag?.Dispose();
                FlushWorkImage();
            }
        }

        private bool LoadProductModels()
        {
            if (hv_ModelIDs != null && hv_ModelIDs.Length > 0) return true;
            if (!Directory.Exists(pathModel)) return false;
            string[] files = Directory.GetFiles(pathModel, "*.shm");
            if (files.Length == 0) return false;

            HTuple models = new HTuple();
            try
            {
                foreach (string file in files)
                {
                    HOperatorSet.ReadShapeModel(file, out HTuple model);
                    HTuple next = models.TupleConcat(model);
                    models.Dispose();
                    model.Dispose();
                    models = next;
                }
                // 全部加载成功才使用，避免只匹配部分物料。
                hv_ModelIDs?.Dispose();
                hv_ModelIDs = models;
                models = null;
                return true;
            }
            finally
            {
                models?.Dispose();
            }
        }

        private void FindModel(out HTuple rows, out HTuple columns, out HTuple flag)
        {
            double minScore = trk_MinScore.Value / 100.0;
            double maxOverlap = trk_Overlap.Value / 100.0;
            double greediness = trk_Greediness.Value / 100.0;

            HalconHelper.GetInstance().ToolBox_FindShapeModels_Course(productImage,
                hv_WindowHandle2, hv_ModelIDs, minScore, maxOverlap, greediness,
                out rows, out columns, out HTuple angles, out HTuple modelIds, out flag);
            angles.Dispose();
            modelIds.Dispose();
        }

        private void btn_FindTemplate_Click(object sender, EventArgs e)
        {
            ClearProductPoints();
            if (!rad_Template.Checked || !int.TryParse(txt_MaterialCount.Text, out int count) || count <= 0)
            {
                this.ShowWarningTip("请先输入正确的物料数量");
                return;
            }
            if (productImage == null)
            {
                this.ShowWarningTip("请先拍照抓图");
                return;
            }

            HTuple rows = null, columns = null, flag = null;
            try
            {
                ShowProductImage(productImage);
                if (!LoadProductModels())
                {
                    ShowProductMessage("请先创建模板");
                    return;
                }

                FindModel(out rows, out columns, out flag);
                if (flag.Length > 0 || rows.Length == 0 || rows.Length != columns.Length)
                {
                    ShowProductMessage(flag.Length > 0 ? flag.ToString() : "未找到有效目标");
                    return;
                }

                // 由 ClearProductPoints 释放本次查找结果。
                templateRows = rows;
                templateColumns = columns;
                rows = columns = null;
            }
            catch (Exception ex)
            {
                this.ShowWarningTip("查找模板失败：" + ex.Message);
            }
            finally
            {
                rows?.Dispose();
                columns?.Dispose();
                flag?.Dispose();
                FlushWorkImage();
            }
        }

        private void btn_Recognize_Click(object sender, EventArgs e)
        {
            if (rad_Blob.Checked)
            {
                ProcessBlobImage(true);
                return;
            }

            if (templateRows == null || templateColumns == null)
            {
                this.ShowWarningTip("请先点击查找模板");
                return;
            }

            // 重复点击识别时，不重复添加抓取坐标。
            productX.Clear();
            productY.Clear();
            try
            {
                if (GetProductPoints(templateRows, templateColumns))
                    this.ShowSuccessTip($"识别成功，共识别到 {templateRows.Length} 个目标");
            }
            catch (Exception ex)
            {
                this.ShowWarningTip("识别目标失败：" + ex.Message);
            }
        }

        // Blob 滑块实时预览，点击识别目标才生成抓取坐标。
        private void ProcessBlobImage(bool recognize)
        {
            ClearProductPoints();
            if (productImage == null || !productImage.IsInitialized())
            {
                this.ShowWarningTip("请先拍照抓图");
                return;
            }

            HTuple rows = null, columns = null, flag = null;
            try
            {
                // 每次先重画原图，清掉上一次的区域和轮廓。
                ShowProductImage(productImage);
                if (trk_BlobMinArea.Value > trk_BlobMaxArea.Value)
                {
                    ShowProductMessage("面积下限不能大于面积上限");
                    return;
                }
                Blob(out rows, out columns, out flag);

                if (flag.Length > 0)
                {
                    ShowProductMessage(flag.ToString());
                    return;
                }
                if (rows.Length == 0 || rows.Length != columns.Length)
                {
                    ShowProductMessage("未找到有效目标");
                    return;
                }
                if (!recognize) return;

                if (GetProductPoints(rows, columns))
                    this.ShowSuccessTip($"识别成功，共识别到 {rows.Length} 个目标");
            }
            catch (Exception ex)
            {
                this.ShowWarningTip("产品图像处理失败：" + ex.Message);
            }
            finally
            {
                rows?.Dispose();
                columns?.Dispose();
                flag?.Dispose();
                FlushWorkImage();
            }
        }

        private void ShowProductMessage(string text)
        {
            HOperatorSet.DispText(hv_WindowHandle2, text, "window", 10, 10,
                "red", new HTuple(), new HTuple());
        }

        /// <summary>
        /// 复用手眼标定矩阵，按标定时的行、列顺序转换机械坐标。
        /// </summary>
        private bool GetProductPoints(HTuple rows, HTuple columns)
        {
            // 获取X轴和Y轴的抓取偏移量
            if (!double.TryParse(txt_OffsetX.Text, out double offsetX) ||
                !double.TryParse(txt_OffsetY.Text, out double offsetY))
            {
                this.ShowWarningTip("请输入正确的偏移量！");
                return false;
            }

            if (hv_HomMat2DNinePoint == null || hv_HomMat2DNinePoint.Length == 0)
            {
                if (!File.Exists(path))
                {
                    this.ShowWarningTip("未找到九点标定矩阵，请检查 NinePintResult.tup");
                    return false;
                }
                HOperatorSet.ReadTuple(path, out hv_HomMat2DNinePoint);
            }
            if (hv_HomMat2DNinePoint.Length != 6)
            {
                this.ShowWarningTip("标定矩阵数据异常");
                return false;
            }

            HOperatorSet.AffineTransPoint2d(hv_HomMat2DNinePoint, rows, columns,
                out HTuple resultX, out HTuple resultY);
            using (resultX)
            using (resultY)
            {
                // 先检查整批坐标，避免失败时只留下前几个物料。
                List<double> xList = new List<double>();
                List<double> yList = new List<double>();
                for (int i = 0; i < rows.Length; i++)
                {
                    // 将偏移量加到标定后的机械坐标上
                    double x = resultX[i].D + offsetX;
                    double y = resultY[i].D + offsetY;
                    if (double.IsNaN(x) || double.IsInfinity(x) || double.IsNaN(y) || double.IsInfinity(y))
                    {
                        this.ShowWarningTip("标定后的坐标无效");
                        return false;
                    }
                    xList.Add(x);
                    yList.Add(y);
                }
                productX.AddRange(xList);
                productY.AddRange(yList);
                return true;
            }
        }

        //Z轴安全位置
        private int grabSafeZ = 0;
        //放料高度
        private int grabDownZ = -10000;

        //摆料位置
        private double placeX = 26794;
        private double placeY = 10419;

        /// <summary>
        /// 抓取放置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_PickPlace_Click(object sender, EventArgs e)
        {
            if (productX.Count == 0 || productY.Count == 0 || productX.Count != productY.Count)
            {
                UIMessageBox.ShowWarning("请先识别产品,得到有效的坐标位置！");
                return;
            }
            // 抓取期间不能切换模式、重新拍照或用滑块改掉当前坐标。
            if (!grp_LocationMode.Enabled) return;
            grp_LocationMode.Enabled = false;
            try
            {
                PickProducts();
            }
            finally
            {
                ClearProductPoints();
                productImage?.Dispose();
                productImage = null;
                grp_LocationMode.Enabled = true;
            }
        }

        private void PickProducts()
        {
            //Z轴
            ushort[] ZAxisList = { 2 };
            //XY轴
            ushort[] XYAxisList = { 0, 1 };
            //Z轴
            ushort zAxis = 2;

            //获取运动轴卡参数
            if (!CheckMotionResult(GetCurrentMotionCard())) return;

            //Z轴移动到安全位置，避免平移发生撞击
            if (!CheckMotionResult(motion.MoveByPoint(zAxis, grabSafeZ))) return;

            //等待Z轴停止
            if (!CheckMotionResult(motion.WaitAxisStop(ZAxisList))) return;

            while (true)
            {
                if (productX.Count == 0)
                {
                    break;
                }

                double x = productX[0], y = productY[0];
                //xy轴移动到产品正上方
                if (!CheckMotionResult(motion.LineInterpolation(XYAxisList, new double[] { x, y }))) return;
                if (!WaitLineStop()) return;//等待xy轴移动到产品的正上方

                //Z轴移动到产品上
                if (!CheckMotionResult(motion.MoveByPoint(zAxis, grabDownZ))) return;
                if (!CheckMotionResult(motion.WaitAxisStop(ZAxisList))) return; //等待Z轴移动到产品的上

                //打开真空吸
                if (!CheckMotionResult(motion.SetOut(4, true))) return;
                Thread.Sleep(100);

                //Z轴吸取产品后，运动到安全位置
                if (!CheckMotionResult(motion.MoveByPoint(zAxis, grabSafeZ))) return;
                if (!CheckMotionResult(motion.WaitAxisStop(ZAxisList))) return; //等待Z轴移动

                //xy轴移动到摆料位置正上方
                if (!CheckMotionResult(motion.LineInterpolation(XYAxisList, new double[] { placeX, placeY }))) return;
                if (!WaitLineStop()) return;//等待xy停止

                //Z轴移动到摆料位置正上方
                if (!CheckMotionResult(motion.MoveByPoint(zAxis, grabDownZ))) return;
                if (!CheckMotionResult(motion.WaitAxisStop(ZAxisList))) return; //等待Z轴移动到产品的上

                //打开破真空
                if (!CheckMotionResult(motion.SetOut(4, false))) return;
                Thread.Sleep(100);

                //Z轴放下产品后，运动到安全位置
                if (!CheckMotionResult(motion.MoveByPoint(zAxis, grabSafeZ))) return;
                if (!CheckMotionResult(motion.WaitAxisStop(ZAxisList))) return; //等待Z轴移动


                productX.RemoveAt(0);
                productY.RemoveAt(0);

                //刷新页面
                Application.DoEvents();
            }

            //回零
            motion.BackHome(axisList.ToArray());
            motion.WaitAxisStop(axisList.ToArray());
            motion.AxisZERO();
        }

        // 等待插补时定时器不能刷新，在等待前后更新运动状态灯
        private bool WaitLineStop()
        {
            UpdateMotionState();
            bool success = CheckMotionResult(motion.WaitLineStop(0));
            UpdateMotionState();
            return success;
        }

        private bool CheckMotionResult(ApiResult<bool> apiResult)
        {
            if (apiResult.IsSuccess)
            {
                return true;
            }

            //失败
            motion.EmergencyStop();
            UIMessageBox.ShowWarning(apiResult.Message);
            return false;
        }

        //画圆的图像
        private HObject followImage;

        //当前图像是否已成功提取圆
        private bool circleReady = false;


        /// <summary>
        /// 加载图像
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void btn_LoadImage_Click(object sender, EventArgs e)
        {
            circleReady = false;
            ClearProductPoints();
            if (CaptureImage(ref followImage))
            {
                ShowProductImage(followImage);
                FlushWorkImage();
            }
        }

        private void btn_ExtractContour_Click(object sender, EventArgs e)
        {
            circleReady = false;
            GetCircleContour();
        }

        private double circleCenterX; // 圆心X
        private double circleCenterY; // 圆心Y
        private double circleRadius; // 半径

        private void GetCircleContour()
        {
            if (followImage == null || !followImage.IsInitialized())
            {
                UIMessageBox.ShowWarning("请先加载图像！");
                return;
            }

            // Local iconic variables 

            HObject ho_GrayImage = null, ho_Region;
            HObject ho_ImageReduced, ho_ImageMean, ho_RegionDynThresh;
            HObject ho_ConnectedRegions, ho_SelectedRegions, ho_RegionTrans;
            HObject ho_Contours, ho_ObjectSelected = null, ho_Circle = null;
            HObject ho_CenterCross = null;

            // Local control variables 

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_Channels = new HTuple();
            HTuple hv_rowPoint = new HTuple(), hv_colPoint = new HTuple();
            HTuple hv_numPoint = new HTuple(), hv_Number = new HTuple();
            HTuple hv_i = new HTuple(), hv_Row = new HTuple(), hv_Col = new HTuple();
            HTuple hv_CircleRow = new HTuple(), hv_CircleColumn = new HTuple();
            HTuple hv_CircleRadius = new HTuple(), hv_StartPhi = new HTuple();
            HTuple hv_EndPhi = new HTuple(), hv_PointOrder = new HTuple();

            // Initialize local and output iconic variables 

            HOperatorSet.GenEmptyObj(out ho_GrayImage);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_ImageMean);
            HOperatorSet.GenEmptyObj(out ho_RegionDynThresh);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionTrans);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out ho_ObjectSelected);
            HOperatorSet.GenEmptyObj(out ho_Circle);
            HOperatorSet.GenEmptyObj(out ho_CenterCross);

            try
            {
                //矩阵文件是否存在
                if (hv_HomMat2DNinePoint == null || hv_HomMat2DNinePoint.Length == 0)
                {
                    if (!File.Exists(path))
                    {
                        this.ShowWarningTip("请先标定");
                        return;
                    }
                    //读取矩阵
                    HOperatorSet.ReadTuple(path, out hv_HomMat2DNinePoint);
                }

                if (hv_HomMat2DNinePoint.Length != 6)
                {
                    UIMessageBox.ShowWarning("九点标定矩阵数据异常！");
                    return;
                }

                hv_Channels.Dispose();
                HOperatorSet.CountChannels(followImage, out hv_Channels);
                if ((int)(new HTuple(hv_Channels.TupleEqual(3))) != 0)
                {
                    ho_GrayImage.Dispose();
                    HOperatorSet.Rgb1ToGray(followImage, out ho_GrayImage);
                }
                else
                {
                    ho_GrayImage.Dispose();
                    HOperatorSet.CopyImage(followImage, out ho_GrayImage);
                }
                //*附着背景到窗口
                HOperatorSet.AttachBackgroundToWindow(followImage, hv_WindowHandle2);
                //画区域
                HalconHelper.GetInstance().disp_message(hv_WindowHandle2, "请画出要走轨迹的区域：", "image", 12,
                    12, "black", "true");
                FlushWorkImage();
                HOperatorSet.SetColor(hv_WindowHandle2, "green");
                ho_Region.Dispose();
                HOperatorSet.DrawRegion(out ho_Region, hv_WindowHandle2);
                HOperatorSet.SetDraw(hv_WindowHandle2, "margin");
                HOperatorSet.DispObj(ho_Region, hv_WindowHandle2);

                //获得xld
                ho_ImageReduced.Dispose();
                HOperatorSet.ReduceDomain(ho_GrayImage, ho_Region, out ho_ImageReduced);
                ho_ImageMean.Dispose();
                HOperatorSet.MeanImage(ho_ImageReduced, out ho_ImageMean, 200, 200);
                ho_RegionDynThresh.Dispose();
                HOperatorSet.DynThreshold(ho_ImageReduced, ho_ImageMean, out ho_RegionDynThresh,
                    20, "dark");
                ho_ConnectedRegions.Dispose();
                HOperatorSet.Connection(ho_RegionDynThresh, out ho_ConnectedRegions);
                ho_SelectedRegions.Dispose();
                HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_SelectedRegions, "max_area",
                    70);
                ho_RegionTrans.Dispose();
                HOperatorSet.ShapeTrans(ho_SelectedRegions, out ho_RegionTrans, "convex");
                ho_Contours.Dispose();
                HOperatorSet.GenContourRegionXld(ho_RegionTrans, out ho_Contours, "border");

                // 当前一次只绘制一个圆
                hv_Number.Dispose();
                HOperatorSet.CountObj(ho_Contours, out hv_Number);
                if (hv_Number.I != 1)
                {
                    UIMessageBox.ShowWarning($"提取到 {hv_Number.I} 条轮廓，请重新框选一个圆！");
                    return;
                }
                HOperatorSet.DispObj(ho_Contours, hv_WindowHandle2);

                //圆拟合：圆心为CircleRow、CircleColumn，半径为CircleRadius，单位均为像素
                hv_CircleRow.Dispose(); hv_CircleColumn.Dispose(); hv_CircleRadius.Dispose(); hv_StartPhi.Dispose(); hv_EndPhi.Dispose(); hv_PointOrder.Dispose();
                HOperatorSet.FitCircleContourXld(ho_Contours, "atukey", -1, 2, 0, 3, 2, out hv_CircleRow,
                    out hv_CircleColumn, out hv_CircleRadius, out hv_StartPhi, out hv_EndPhi,
                    out hv_PointOrder);
                if (hv_CircleRow.Length != 1 || hv_CircleColumn.Length != 1 ||
                    hv_CircleRadius.Length != 1 || hv_CircleRadius.D <= 0)
                {
                    UIMessageBox.ShowWarning("未拟合出有效的圆，请重新框选！");
                    return;
                }

                //显示拟合圆（红色）
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_Circle.Dispose();
                    HOperatorSet.GenCircleContourXld(out ho_Circle, hv_CircleRow, hv_CircleColumn,
                        hv_CircleRadius, 0, (new HTuple(360)).TupleRad(), "positive", 1);
                }
                HOperatorSet.SetColor(hv_WindowHandle2, "red");
                HOperatorSet.DispObj(ho_Circle, hv_WindowHandle2);
                //显示圆心（黄色十字）
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    ho_CenterCross.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_CenterCross, hv_CircleRow, hv_CircleColumn,
                        20, (new HTuple(45)).TupleRad());
                }
                HOperatorSet.SetColor(hv_WindowHandle2, "yellow");
                HOperatorSet.DispObj(ho_CenterCross, hv_WindowHandle2);
                FlushWorkImage();

                //1.圆心转化机械坐标
                HOperatorSet.AffineTransPoint2d(hv_HomMat2DNinePoint, hv_CircleRow,hv_CircleColumn,out HTuple machineX, out HTuple machineY);

                //2.图像从圆心向右走一个像素半径，得到圆周点，再转换为机械坐标
                HOperatorSet.AffineTransPoint2d(hv_HomMat2DNinePoint, hv_CircleRow, hv_CircleColumn + hv_CircleRadius, out HTuple pointX, out HTuple pointY);

                if (machineX.Length != 1 || machineY.Length != 1 || pointX.Length != 1 || pointY.Length != 1)
                {
                    UIMessageBox.ShowWarning("圆心或起点坐标转换失败，请检查标定数据！");
                    return;
                }

                circleCenterX = machineX.D;
                circleCenterY = machineY.D;

                startX = pointX.D;
                startY = pointY.D;


                //判断圆心与起点是否重合
                if(startX == circleCenterX && startY == circleCenterY)
                {
                    UIMessageBox.ShowWarning("圆心与起点不能重合！");
                    return;
                }


                //本次圆参数已经准备好
                circleReady = true;

            }
            catch (Exception ex)
            {
                UIMessageBox.ShowError("画圆出现异常：" + ex.Message);
                return;
            }
            finally
            {
                ho_GrayImage.Dispose();
                ho_Region.Dispose();
                ho_ImageReduced.Dispose();
                ho_ImageMean.Dispose();
                ho_RegionDynThresh.Dispose();
                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_RegionTrans.Dispose();
                ho_Contours.Dispose();
                ho_ObjectSelected.Dispose();
                ho_Circle.Dispose();
                ho_CenterCross.Dispose();

                hv_Width.Dispose();
                hv_Height.Dispose();

                hv_Channels.Dispose();
                hv_rowPoint.Dispose();
                hv_colPoint.Dispose();
                hv_numPoint.Dispose();
                hv_Number.Dispose();
                hv_i.Dispose();
                hv_Row.Dispose();
                hv_Col.Dispose();
                hv_CircleRow.Dispose();
                hv_CircleColumn.Dispose();
                hv_CircleRadius.Dispose();
                hv_StartPhi.Dispose();
                hv_EndPhi.Dispose();
                hv_PointOrder.Dispose();
            }


        }

        private void btn_AutoDraw_Click(object sender, EventArgs e)
        {
            btn_AutoDraw.Enabled =false;
            try
            {
                //计算原来的圆起点，直线到起点和圆心插补
                DrawCircle();
            }
            catch (Exception ex)
            {

                UIMessageBox.ShowError("画圆或回零异常："+ex.Message);
                return;
            }
            finally
            {
                btn_AutoDraw.Enabled = true;
            }
        }

        double startX;
        double startY;

        /// <summary>
        /// 参数准备
        /// </summary>
        private void DrawCircle()
        {
            if (!circleReady)
            {
                UIMessageBox.ShowError("请先成功提取当前图像的圆");
                return;
            }


            //检查板卡，读取界面运动参数
            if (motion == null || !motion.Enable)
            {
                UIMessageBox.ShowWarning("请先初始化运动卡！");
                return;
            }

            if (!GetCurrentMotionCard().IsSuccess)
            {
                UIMessageBox.ShowWarning("请检查运动参数");
                return;
            }

            motion.config.StartSpeed = 0;
            motion.config.StopSpeed = 0;

            ushort[] xyAxes = { 0, 1 };

            //圆周起点
            double[] targetPosition = { startX, startY };

            //圆心坐标
            double[] centerPosition = { circleCenterX, circleCenterY };




            //1.XY直线移动到圆起点
            if (!CheckMotionResult(motion.LineInterpolation(xyAxes, targetPosition))) return;
            if (!WaitLineStop()) return;

            //让Z 轴运动到产品的上面
            if (!CheckMotionResult(motion.MoveByPoint(2, grabDownZ))) return;
            if (!CheckMotionResult(motion.WaitAxisStop(new ushort[] { 2 }))) return;//等待Z 轴运动到产品的上面

            //2.从起点触发，逆时针转一个圈
            short result = LTDMC.dmc_arc_move_center_unit(
            motion.config._CardID,
            0,                  // 0号插补坐标系
            2,                  // 两根轴
            xyAxes,           // X轴、Y轴
            targetPosition,     // 终点与起点相同
            centerPosition,     // 圆心
            1,                  // 逆时针
            1,                  // 一圈
            1);                 //绝对坐标

            if(result != 0)
            {
                UIMessageBox.ShowError($"圆弧插补失败，错误码：{result}");
                return;
            }

            if (!WaitLineStop()) return;

            //3.: 画圆完成后，按原来的轴列表回零
            ushort[] homeAxes = axisList.ToArray();
            if (!CheckMotionResult(motion.BackHome(homeAxes))) return;
            if (!CheckMotionResult(motion.WaitAxisStop(homeAxes))) return;
            CheckMotionResult(motion.AxisZERO());
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            // 停止所有轴
            for (ushort i = 0; i < axisList.Count; i++)
            {
                ApiResult<bool> result = motion.StopMovement(i);

                if (!result.IsSuccess)
                {
                    this.ShowWarningTip(result.Message);
                }
            }
        }

        private void btn_ChangeSpeedX_Click(object sender, EventArgs e)
        {
            // 获取选中的轴
            List<ushort> list = GetSelectedAxes();

            if (list.Count == 0)
            {
                this.ShowWarningTip("请选择运动轴！");
                return;
            }

            // 获取新的速度
            if (!double.TryParse(txt_ChangeSpeedX.Text, out double speed))
            {
                this.ShowWarningTip("请输入正确的速度！");
                return;
            }

            // 在线变速
            foreach (var item in list)
            {
                ApiResult<bool> api = motion.ChangeSpeed(item, speed);

                if (!api.IsSuccess)
                {
                    this.ShowWarningTip(api.Message);
                    return;
                }
            }

        }

        /// <summary>
        /// 获取选中的轴
        /// </summary>
        private List<ushort> GetSelectedAxes()
        {
            List<ushort> list = new List<ushort>();

            if (chk_HomeX.Checked) list.Add(0);
            if (chk_HomeY.Checked) list.Add(1);
            if (chk_HomeZ.Checked) list.Add(2);

            return list;
        }

        private void btn_AbsoluteX_Click(object sender, EventArgs e)
        {
            // 获取运动参数
            ApiResult<bool> api = GetCurrentMotionCard();

            if (!api.IsSuccess)
            {
                this.ShowWarningTip(api.Message);
                return;
            }

            // 获取选中的轴
            List<ushort> list = GetSelectedAxes();

            if (list.Count == 0)
            {
                this.ShowWarningTip("请选择运动轴！");
                return;
            }

            // 获取目标位置
            if (!int.TryParse(txt_AbsoluteX.Text, out int position))
            {
                this.ShowWarningTip("请输入正确的位置！");
                return;
            }

            // 执行绝对位置运动
            foreach (var item in list)
            {
                api = motion.MoveByPoint(item, position);

                if (!api.IsSuccess)
                {
                    this.ShowWarningTip(api.Message);
                    return;
                }
            }
        }

        private void btn_ChangePositionX_Click(object sender, EventArgs e)
        {
            // 获取选中的轴
            List<ushort> list = GetSelectedAxes();

            if (list.Count == 0)
            {
                this.ShowWarningTip("请选择运动轴！");
                return;
            }

            // 获取新的目标位置
            if (!double.TryParse(txt_ChangePositionX.Text, out double position))
            {
                this.ShowWarningTip("请输入正确的位置！");
                return;
            }

            // 在线变位
            foreach (var item in list)
            {
                ApiResult<bool> api = motion.ChangePosition(item, position);

                if (!api.IsSuccess)
                {
                    this.ShowWarningTip(api.Message);
                    return;
                }
            }
        }
    }
}
