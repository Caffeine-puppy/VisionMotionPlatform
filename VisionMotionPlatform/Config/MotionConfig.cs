using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionMotionPlatform.Config
{
    public class MotionConfig
    {
        /// <summary>
        /// 控制卡的数量，初始化时获得，调用时第一块索引为0，最后一块为cardNum-1
        /// </summary>
        public ushort _CardID { get; set; }


        //  public ushort CardNo { get; set; }

        /// <summary>
        /// 轴数量
        /// </summary>
        public ushort AxisCount { get; set; }

        /// <summary>
        /// 定义初始速度
        /// </summary>
        public double StartSpeed { get; set; }
        /// <summary>
        /// 最大速度
        /// </summary>
        public double MaxSpeed { get; set; }
        
        /// <summary>
        /// 加速时间
        /// </summary>
        public double AccTime { get; set; }
        
        /// <summary>
        /// 减速时间
        /// </summary>
        public double DecTime { get; set; }
        
        /// <summary>
        /// 停止速度
        /// </summary>
        public double StopSpeed { get; set; }
        
        /// <summary>
        /// 速度控制方式：true-S型；false-梯形
        /// </summary>
        public bool SType { get; set; }
        /// <summary>
        /// 原点有效电平，0低电平有效，1高电平有效
        /// </summary>
        public ushort HomeOriginLogic { get; set; }
        
        /// <summary>
        /// s段时间，仅在s型运动曲线模式有用
        /// </summary>
        public double STime { get; set; }

        /// <summary>
        /// 回原点速度（0低速/1高速）
        /// </summary>
        public ushort HomeSpeedMode { get; set; }

        /// <summary>
        /// 回原点方向，0：负向，1：正向
        /// </summary>
        public ushort HomeDirection { get; set; }

        /// <summary>
        /// 回原点模式
        /// </summary>
        public MotionHomeModeEnum HomeBackMode { get; set; }

        /// <summary>
        /// 回原低速
        /// </summary>
        public double HomeLowSpeed { get; set; }

        /// <summary>
        /// 回原高速
        /// </summary>
        public double HomeHighSpeed { get; set; }

        /// <summary>
        /// 脉冲当量，pulse/unit 当设置为1时，1pulse=1unit（如果习惯使用pulse单位，而插补时只能用unit单位，此时可设置脉冲当量为1）
        /// </summary>
        public int Equiv { get; set; }

        /// <summary>
        /// 脉冲输出模式，范围0-6 此处根据驱动器接收模式定
        /// </summary>
        public ushort PulseOutMode { get; set; }

        public MotionConfig()
        {
            this._CardID = 0;
            this.AxisCount = 4;
            this.StartSpeed = 2500;
            this.MaxSpeed = 2500;
            this.AccTime = 0.01;
            this.DecTime = 0.01;
            this.StopSpeed = 2500;
            this.SType = true;
            this.HomeOriginLogic = 0;//低电平有效
            this.STime = 0.01;
            this.HomeSpeedMode = 1;//高速回原点
            this.HomeDirection = 1;//正向
            this.HomeBackMode = MotionHomeModeEnum.OnceHomeThenBack;
            this.Equiv = 1;//脉冲当量
            this.PulseOutMode = 0;//脉冲模式
            this.HomeLowSpeed = 2500;   // 回原低速
            this.HomeHighSpeed = 5000; // 回原高速
        }
    }
}
