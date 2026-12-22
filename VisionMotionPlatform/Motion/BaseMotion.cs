using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisionMotionPlatform.Config;
using VisionMotionPlatform.Helper;

namespace VisionMotionPlatform.Motion
{
    public abstract class BaseMotion
    {
        /// <summary>
        /// IO点位
        /// </summary>
        public Dictionary<string,ushort> dicIO {  get; set; }

        /// <summary>
        /// 轴卡配置
        /// </summary>
        public MotionConfig config { get; set;}

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enable { get; set;}=false;

        /// <summary>
        /// 初始化轴卡
        /// </summary>
        public abstract ApiResult<bool> InitCard();

        /// <summary>
        /// 轴卡连续运动
        /// </summary>
        /// <param name="axis">轴号</param>
        /// <param name="dir">方向</param>
        /// <returns></returns>
        public abstract ApiResult<bool> ContinuousMovement(ushort axis,ushort dir);

        /// <summary>
        /// 轴卡停止运动
        /// </summary>
        /// <param name="axis">轴号</param>
        /// <returns></returns>
        public abstract ApiResult<bool> StopMovement(ushort axis);

        /// <summary>
        /// 轴卡紧急停止
        /// </summary>
        public abstract ApiResult<bool> EmergencyStop();

        /// <summary>
        /// 直线插补
        /// </summary>
        /// <param name="axisList">轴号</param>
        /// <param name="distance">距离</param>
        /// <returns></returns>
        public abstract ApiResult<bool> LineInterpolation(ushort[] axisList,double[] distance);

        /// <summary>
        /// 回原点
        /// </summary>
        /// <param name="axisList">轴号</param>
        /// <returns></returns>
        public abstract ApiResult<bool> BackHome(ushort[] axisList);

        /// <summary>
        /// 轴卡位置清零
        /// </summary>
        /// <returns></returns>
        public abstract ApiResult<bool> AxisZERO(ushort[] axisList = null);

        /// <summary>
        /// 定长运动
        /// </summary>
        /// <param name="axis">轴号</param>
        /// <param name="pos_tag">位置</param>
        /// <returns></returns>
        public abstract ApiResult<bool> MoveByPoint(ushort axis,int pos_tag);

        /// <summary>
        /// 等待轴停止
        /// </summary>
        /// <param name="axisList">轴号</param>
        /// <returns></returns>
        public abstract ApiResult<bool> WaitAxisStop(ushort[] axisList);

        /// <summary>
        /// 等待插补停止
        /// </summary>
        /// <param name="crd"></param>
        /// <returns></returns>
        public abstract ApiResult<bool> WaitLineStop(ushort crd);

        /// <summary>
        /// 获取输入
        /// </summary>
        /// <param name="indexIo">IO点位</param>
        /// <param name="value">读取输入点的值,0 true on  1 false off</param>
        /// <returns></returns>
        public abstract ApiResult<bool> GetInput(ushort indexIo, out bool value);

        /// <summary>
        /// 获取输出
        /// </summary>
        /// <param name="indexIo"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public abstract ApiResult<bool> GetOut(ushort indexIo, out bool value);

        /// <summary>
        /// 设置输出
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public abstract ApiResult<bool> SetOut(ushort indexIo,  bool value);

        /// <summary>
        /// 获取Sevon
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public abstract ApiResult<bool> GetSevon(out bool[] value);

        /// <summary>
        /// 获取Erc 是获取伺服驱动器给伺服发送信号
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public abstract ApiResult<bool> GetErc( out bool[] value);


        /// <summary>
        /// 获取运动状态，任意轴或插补正在运行时返回 true
        /// </summary>
        public abstract ApiResult<bool> GetMotionState();

        /// <summary>
        /// 获取当前轴位置
        /// </summary>
        /// <param name="axisLIst"></param>
        /// <param name="distanceLIst"></param>
        /// <returns></returns>
        public abstract ApiResult<bool> GetCurrentPosition(ushort[] axisLIst,out double[] distanceLIst);

        /// <summary>
        /// 在线变速
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="speed"></param>
        /// <returns></returns>
        public abstract ApiResult<bool> ChangeSpeed(ushort axis, double speed);

        /// <summary>
        /// 在线变位
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public abstract ApiResult<bool> ChangePosition(ushort axis, double position);




    }
}
