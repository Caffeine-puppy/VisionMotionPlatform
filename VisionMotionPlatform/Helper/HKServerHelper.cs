using HalconDotNet;
using MvCameraControl;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionMotionPlatform.Helper
{
    public class HKServerHelper
    {
        private HKServerHelper()
        {
            //初始化SDK 申请资源
            SDKSystem.Initialize();

        }

        //默认使用海康的SDK
        public bool isSDK = true;

        public static HKServerHelper Instance { get; private set; } = new HKServerHelper();

        //涵盖了目前hk 所支持的所有相机类型
        readonly DeviceTLayerType enumTLayerType = DeviceTLayerType.MvGigEDevice | DeviceTLayerType.MvUsbDevice
           | DeviceTLayerType.MvGenTLGigEDevice | DeviceTLayerType.MvGenTLCXPDevice | DeviceTLayerType.MvGenTLCameraLinkDevice | DeviceTLayerType.MvGenTLXoFDevice;
        //基本信息列表
        private List<IDeviceInfo> deviceInfoList;
        /// <summary>
        /// 相机操作类
        /// </summary>
        public IDevice device;
        public bool isOpen = false;
        //开始采集标志位
        public bool isGrabbing = false;
        //采集线程
        private Thread receiveThread;
        //保存图片锁
        private static readonly object saveImageLock = new object();
        //要保存的图像帧
        public IFrameOut frameForSave;
        //显示图像回调
        public Action<IDevice, IFrameOut> showImageCallBack;

        /// <summary>
        /// 获取设备列表
        /// </summary>
        /// <returns></returns>
        public ApiResult<List<string>> GetDevice()
        {
            List<string> list = new List<string>();

            int nRet = DeviceEnumerator.EnumDevices(enumTLayerType, out deviceInfoList);
            if (nRet != MvError.MV_OK)
            {
                return ApiResult<List<string>>.CreateError("枚举设备失败，错误码：" + nRet + "，SDK版本：" + SDKSystem.GetSDKVersion());
            }

            for (int i = 0; i < deviceInfoList.Count; i++)
            {
                list.Add(deviceInfoList[i].SerialNumber);
            }

            if (list.Count == 0)
            {
                return ApiResult<List<string>>.CreateError("未找到相机设备，请检查网线和IP设置！");
            }

            return ApiResult<List<string>>.CreateSuccess(list);
        }

        /// <summary>
        /// 打开设备
        /// </summary>
        /// <param name="serialNum">序列号</param>
        /// <returns></returns>
        public ApiResult<bool> OpenDevice(string serialNum)
        {
            // 已打开则直接返回，避免重复打开导致 MV_E_ACCESS_DENIED
            if (device != null && device.IsConnected)
            {
                return ApiResult<bool>.CreateSuccess(true);
            }

            if (string.IsNullOrEmpty(serialNum))
            {
                return ApiResult<bool>.CreateError("序列号为空！");
            }

            if (deviceInfoList == null || deviceInfoList.Count <= 0)
            {
                return ApiResult<bool>.CreateError("设备列表为空！");
            }

            IDeviceInfo deviceInfo = deviceInfoList.Find(x => x.SerialNumber == serialNum);

            if (deviceInfo == null)
            {
                return ApiResult<bool>.CreateError("未找到该设备！");
            }

            try
            {
                // ch:打开设备 | en:Open device
                device = DeviceFactory.CreateDevice(deviceInfo);
            }
            catch (Exception ex)
            {
                return ApiResult<bool>.CreateError("创建设备失败！！" + ex.Message);
            }

            int result = device.Open();
            if (result != MvError.MV_OK)
            {
                return ApiResult<bool>.CreateError("打开设备失败！！" + result);
            }

            //ch: 判断是否为gige设备 | en: Determine whether it is a GigE device
            if (device is IGigEDevice)
            {
                //ch: 转换为gigE设备 | en: Convert to Gige device
                IGigEDevice gigEDevice = device as IGigEDevice;

                // ch:探测网络最佳包大小(只对GigE相机有效) | en:Detection network optimal package size(It only works for the GigE camera)
                int optionPacketSize;
                result = gigEDevice.GetOptimalPacketSize(out optionPacketSize);
                if (result != MvError.MV_OK)
                {
                    return ApiResult<bool>.CreateError("警告：获取网络包数据大小失败！！！" + result);
                }
                else
                {
                    result = device.Parameters.SetIntValue("GevSCPSPacketSize", (long)optionPacketSize);
                    if (result != MvError.MV_OK)
                    {
                        return ApiResult<bool>.CreateError("警告：获取网络包数据大小失败！！！" + result);
                    }
                }
            }

            // ch:设置采集连续模式 | en:Set Continues Aquisition Mode
            device.Parameters.SetEnumValueByString("AcquisitionMode", "Continuous");
            device.Parameters.SetEnumValueByString("TriggerMode", "Off");
            //是否打开设备
            isOpen = true;
            //打开采集
            device.StreamGrabber.StartGrabbing();
            //开始采集标志位
            isGrabbing = true;

            return ApiResult<bool>.CreateSuccess(true);
        }

        /// <summary>
        /// 开始采集
        /// </summary>
        /// <returns></returns>
        /*public ApiResult<bool> StartGrab()
        {
            if (isGrabbing)
            {
                return ApiResult<bool>.CreateSuccess(true);
            }

            if (device == null || !device.IsConnected)
            {
                return ApiResult<bool>.CreateError("设备未连接");
            }

            try
            {
                // ch:标志位置位true | en:Set position bit true
                isGrabbing = true;

                receiveThread = new Thread(ReceiveThreadProcess);
                receiveThread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Start thread failed!, " + ex.Message);
                throw;
            }

            // ch:开始采集 | en:Start Grabbing
            int result = device.StreamGrabber.StartGrabbing();
            if (result != MvError.MV_OK)
            {
                isGrabbing = false;
                receiveThread.Join();
                return ApiResult<bool>.CreateError("采集失败:" + result);
            }
            return ApiResult<bool>.CreateSuccess();
        }*/

        int nRet;
        //实时采集线程
        private void ReceiveThreadProcess(out HObject ho_Image)
        {
            ho_Image = null;
            IFrameOut frameOut;
            nRet = device.StreamGrabber.GetImageBuffer(1000, out frameOut);
            if (MvError.MV_OK == nRet)
            {
                if (frameOut != null && !TryCreateHalconImage(frameOut.Image,out ho_Image))
                {
                    //日志
                    Debug.WriteLine("转换Halcon图像失败");   
                    return;
                }
                device.StreamGrabber.FreeImageBuffer(frameOut);
            }
            else
            {
                Debug.WriteLine("获取图像失败:"+nRet);
                Thread.Sleep(100);
            }
        }

        public bool TryCreateHalconImage(IImage image, out HObject halconImage)
        {
            // 初始化输出的 Halcon 图像为 null
            halconImage = null;

            // 校验：图像对象为空 或 像素数据指针为空 → 无法转换，直接返回失败
            if (image == null || image.PixelDataPtr == IntPtr.Zero)
            {
                return false;
            }

            // 获取图像的宽和高（强制转换为 int 类型）
            int width = (int)image.Width;
            int height = (int)image.Height;

            switch (image.PixelType)
            {
                case MvGvspPixelType.PixelType_Gvsp_Mono8:
                case MvGvspPixelType.PixelType_Gvsp_BayerGR8:
                case MvGvspPixelType.PixelType_Gvsp_BayerRG8:
                case MvGvspPixelType.PixelType_Gvsp_BayerGB8:
                case MvGvspPixelType.PixelType_Gvsp_BayerBG8:
                case MvGvspPixelType.PixelType_Gvsp_BayerRBGG8:

                    HOperatorSet.GenImage1(
                        out halconImage,    // 输出：创建好的 Halcon 图像
                        "byte",             // 图像类型（每个像素占 8 位）
                        width,              // 图像宽度
                        height,             // 图像高度
                        image.PixelDataPtr  // 像素数据的内存指针
                    );
                    //HOperatorSet.GenImage1(out halconImage, "byte", width, height, image.PixelDataPtr);
                    return true;

                case MvGvspPixelType.PixelType_Gvsp_Mono10:
                case MvGvspPixelType.PixelType_Gvsp_Mono12:
                case MvGvspPixelType.PixelType_Gvsp_Mono14:
                case MvGvspPixelType.PixelType_Gvsp_Mono16:
                case MvGvspPixelType.PixelType_Gvsp_BayerGR10:
                case MvGvspPixelType.PixelType_Gvsp_BayerRG10:
                case MvGvspPixelType.PixelType_Gvsp_BayerGB10:
                case MvGvspPixelType.PixelType_Gvsp_BayerBG10:
                case MvGvspPixelType.PixelType_Gvsp_BayerGR12:
                case MvGvspPixelType.PixelType_Gvsp_BayerRG12:
                case MvGvspPixelType.PixelType_Gvsp_BayerGB12:
                case MvGvspPixelType.PixelType_Gvsp_BayerBG12:
                case MvGvspPixelType.PixelType_Gvsp_BayerGR16:
                case MvGvspPixelType.PixelType_Gvsp_BayerRG16:
                case MvGvspPixelType.PixelType_Gvsp_BayerGB16:
                case MvGvspPixelType.PixelType_Gvsp_BayerBG16:
                    HOperatorSet.GenImage1(out halconImage, "uint2", width, height, image.PixelDataPtr);
                    return true;
                case MvGvspPixelType.PixelType_Gvsp_RGB8_Packed:
                    //GenImageInterleaved = 专门用来创建【RGB/BGR 连续打包】的彩色图像
                    //RGB8 打包格式（最常见）
                    HOperatorSet.GenImageInterleaved(
                        out halconImage,     // 输出：创建好的Halcon彩色图像
                        image.PixelDataPtr,  // 像素数据内存指针
                        "rgb",               // ✅ 颜色排列顺序：R → G → B
                        width,               // 图像宽度
                        height,              // 图像高度
                        0,                   // 行对齐：0 = 每行开头无额外填充
                        "byte",              // 每个通道是8位（0~255）
                        width,               // 输入图像每行宽度（和宽度一致）
                        height,              // 输入图像高度
                        0,                   // 起始偏移：从第0个像素开始
                        0,                   // 无额外填充
                        -1,                  // 自动计算通道数
                        0                    // 保留参数，固定0
                    );
                    return true;

                //BGR8 打包格式（OpenCV 常用）
                case MvGvspPixelType.PixelType_Gvsp_BGR8_Packed:
                    HOperatorSet.GenImageInterleaved(
                        out halconImage,
                        image.PixelDataPtr,
                        "bgr",               // ✅ 颜色排列顺序：B → G → R
                        width,
                        height,
                        0,
                        "byte",
                        width,
                        height,
                        0,
                        0,
                        -1,
                        0
                    );
                    return true;

                default:
                    return false;


            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public ApiResult<bool> CloseDevice()
        {
            if (isSDK)
            {
                if (isGrabbing)
                {
                    // ch:标志位设为false | en:Set flag bit false
                    isGrabbing = false;
                    if (receiveThread != null && receiveThread.IsAlive) receiveThread.Join();

                    // ch:停止采集 | en:Stop Grabbing
                    int result = device.StreamGrabber.StopGrabbing();
                    if (result != MvError.MV_OK)
                    {
                        return ApiResult<bool>.CreateSuccess();
                    }
                }

                if (device != null && isSDK)
                {
                    device.Close();
                    device.Dispose();
                }
                SDKSystem.Finalize();
            }
            else 
            {
                if (hv_AcqHandle != null && hv_AcqHandle.Length > 0)
                {
                    HOperatorSet.CloseFramegrabber(hv_AcqHandle);
                    hv_AcqHandle.Dispose();
                    hv_AcqHandle = null;
                }

                isOpen = false;
                isGrabbing = false;

            }



            return ApiResult<bool>.CreateSuccess();
        }

        public ApiResult<bool> OpenHalconAndHK(ApiResult<List<string>> result)
        {
            if (isOpen)
            {
                return ApiResult<bool>.CreateError("设备已连接");
            }

            //HK
            if (isSDK)
            {
                if (!result.IsSuccess)
                {
                    return ApiResult<bool>.CreateError("未找到设备");
                }
                return OpenDevice(result.Data[0]);
            }
            //Halcon
            else
            {


                return OpenHalcon();
            }

        }
        //采集句柄
        private HTuple hv_AcqHandle;
        private ApiResult<bool> OpenHalcon()
        {
            try
            {
                HOperatorSet.OpenFramegrabber("GigEVision2", 0, 0, 0, 0, 0, 0, "progressive",
                    -1, "default", "default",
                    "false", "default", "Up_Cam", 0, -1, out hv_AcqHandle);

                isOpen = true;
                isGrabbing = true;
            }
            catch (Exception ex)
            {

                return ApiResult<bool>.CreateError(ex.Message);
            }
            return ApiResult<bool>.CreateSuccess();
        }

        //互斥锁
        private Mutex mutex = new Mutex();


        public ApiResult<bool> ConSecutiveCollection(out HObject ho_Image)
        {
            ho_Image = null;

            if (!isOpen)
            {
                return ApiResult<bool>.CreateError("请先打开设备");
            }

            try
            {
                mutex.WaitOne();

                if (isSDK)
                {
                    //Hk 采集
                    ReceiveThreadProcess(out ho_Image);
                }
                else
                {
                    //Halcon 采集
                    ApiResult<bool> api = HalconCollection(out ho_Image);

                    if (!api.IsSuccess)
                    {
                        return api;
                    }

                }
            }
            catch (Exception ex)
            {

                return ApiResult<bool>.CreateError("采集失败:"+ex.Message);
            }
            finally
            {
                //释放锁
                mutex.ReleaseMutex();
            }

            if(ho_Image == null)
            {
                return ApiResult<bool>.CreateError("采集失败");
            }
            return ApiResult<bool>.CreateSuccess();
        }

        private ApiResult<bool> HalconCollection(out HObject ho_Image)
        {
            ho_Image = null;
            try
            {
                if (hv_AcqHandle ==null)
                {
                    return ApiResult<bool>.CreateError("Halcon句柄为空！！");
                }
                HOperatorSet.GrabImageAsync(out ho_Image, hv_AcqHandle, -1);
                return ApiResult<bool>.CreateSuccess();
            }
            catch (Exception ex)
            {

                return ApiResult<bool>.CreateError("异常信息："+ex.Message);
            }

        }
    }
}
