using HalconDotNet;

namespace MyHalcon
{
	public class HalconHelper
	{
		private static HalconHelper instance;

		private HalconHelper()
		{
		}

		public static HalconHelper GetInstance()
		{
			if (instance == null)
			{
				instance = new HalconHelper();
			}
			return instance;
		}

		/// <summary>
		/// 筛选标定区域，供红色预览和九点提取共用
		/// </summary>
		/// <param name="ho_Image">点击抓图时保存的原图</param>
		/// <param name="hv_MeanImageValue">均值滤波窗口的宽度和高度</param>
		/// <param name="hv_DynValue">动态阈值</param>
		/// <param name="hv_AreaMin">面积下限</param>
		/// <param name="hv_AreaMax">面积上限</param>
		/// <param name="ho_SelectedRegions">筛选出的区域，由调用方法用完后释放</param>
		public void GetSelectedRegions(HObject ho_Image, HTuple hv_MeanImageValue,
			HTuple hv_DynValue, HTuple hv_AreaMin, HTuple hv_AreaMax,
			out HObject ho_SelectedRegions)
		{
			HObject ho_GrayImage = null;
			HObject ho_MeanImage = null;
			HObject ho_Region = null;
			HObject ho_ConnectedRegions = null;

			try
			{
				// 彩色图转灰度，灰度图复制一份，保留原图供下次调参
				HOperatorSet.CountChannels(ho_Image, out HTuple hv_Channels);
				if (hv_Channels.I == 3)
				{
					HOperatorSet.Rgb1ToGray(ho_Image, out ho_GrayImage);
				}
				else
				{
					HOperatorSet.CopyImage(ho_Image, out ho_GrayImage);
				}

				// 均值滤波，得到每个像素周围的平均灰度
				HOperatorSet.MeanImage(ho_GrayImage, out ho_MeanImage,
					hv_MeanImageValue, hv_MeanImageValue);

				// 动态阈值分割，找出比周围暗的区域
				HOperatorSet.DynThreshold(ho_GrayImage, ho_MeanImage,
					out ho_Region, hv_DynValue, "dark");

				// 将互不相连的区域分开，方便逐个筛选
				HOperatorSet.Connection(ho_Region, out ho_ConnectedRegions);

				// 第一组条件是面积，第二组是圆度，两个条件都要满足
				HTuple hv_Features = new HTuple("area", "circularity");
				HTuple hv_Min = hv_AreaMin.TupleConcat(0.7);
				HTuple hv_Max = hv_AreaMax.TupleConcat(1.0);
				HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions,
					hv_Features, "and", hv_Min, hv_Max);
			}
			finally
			{
				// 这里只释放中间结果，ho_SelectedRegions 通过 out 交给调用方法
				if (ho_ConnectedRegions != null)
				{
					ho_ConnectedRegions.Dispose();
				}
				if (ho_Region != null)
				{
					ho_Region.Dispose();
				}
				if (ho_MeanImage != null)
				{
					ho_MeanImage.Dispose();
				}
				if (ho_GrayImage != null)
				{
					ho_GrayImage.Dispose();
				}
			}
		}

		/// <summary>
		/// 提取九个标定点，按顺序返回行坐标、列坐标和错误信息
		/// </summary>
		public void ToolBox_NinePointCalibration(HObject ho_Image, HTuple hv_WindowHandle,
			HTuple hv_MeanImageValue, HTuple hv_DynValue, HTuple hv_AreaMin, HTuple hv_AreaMax,
			out HTuple hv_Row, out HTuple hv_Column, out HTuple hv_Flag)
		{
			HObject ho_SelectedRegions = null;
			HObject ho_Convex = null;
			HObject ho_SortedRegions = null;
			HObject ho_Cross = null;
			HTuple hv_Area = null;

			HOperatorSet.CountObj(ho_Image, out HTuple hv_Number);
			if (hv_Number.I == 0)
			{
				hv_Row = new HTuple();
				hv_Column = new HTuple();
				hv_Flag = new HTuple("输入图片为空");
				return;
			}

			try
			{
				// 和滑块预览共用同一套筛选条件
				GetSelectedRegions(ho_Image, hv_MeanImageValue, hv_DynValue,
					hv_AreaMin, hv_AreaMax, out ho_SelectedRegions);

				// 取凸包，再按行排列标定点
				HOperatorSet.ShapeTrans(ho_SelectedRegions, out ho_Convex, "convex");
				HOperatorSet.SortRegion(ho_Convex, out ho_SortedRegions, "character", "true", "row");

				// 每个区域对应一组中心坐标，Row 是行，Column 是列
				HOperatorSet.AreaCenter(ho_SortedRegions, out hv_Area, out hv_Row, out hv_Column);
				if (hv_Area.Length != 9)
				{
					// 点数不对时显示已筛选的区域，方便继续调参
					HOperatorSet.DispObj(ho_Image, hv_WindowHandle);
					HOperatorSet.SetColor(hv_WindowHandle, "red");
					HOperatorSet.SetDraw(hv_WindowHandle, "fill");
					HOperatorSet.DispObj(ho_SelectedRegions, hv_WindowHandle);
					hv_Flag = new HTuple("找到中心点数量为" + hv_Area.Length + "个，需要9个。");
					return;
				}

				// 在作业图上画出区域轮廓和中心十字
				HOperatorSet.GenCrossContourXld(out ho_Cross, hv_Row, hv_Column, 60, new HTuple(45).TupleRad());
				HOperatorSet.SetLineWidth(hv_WindowHandle, 3);
				HOperatorSet.SetDraw(hv_WindowHandle, "margin");
				HOperatorSet.SetColored(hv_WindowHandle, 12);
				HOperatorSet.DispObj(ho_Image, hv_WindowHandle);
				HOperatorSet.DispObj(ho_SortedRegions, hv_WindowHandle);
				HOperatorSet.DispObj(ho_Cross, hv_WindowHandle);

				// 编号显示在中心下方 40 个像素，实际返回的坐标保持不变
				disp_message(hv_WindowHandle, HTuple.TupleGenSequence(1, 9, 1),
					"image", hv_Row + 40, hv_Column, "black", "true");
				hv_Flag = new HTuple();
			}
			finally
			{
				// 坐标要返回给窗体，只释放本次提取用到的临时对象
				if (ho_Cross != null)
				{
					ho_Cross.Dispose();
				}
				if (ho_SortedRegions != null)
				{
					ho_SortedRegions.Dispose();
				}
				if (ho_Convex != null)
				{
					ho_Convex.Dispose();
				}
				if (ho_SelectedRegions != null)
				{
					ho_SelectedRegions.Dispose();
				}
				if (hv_Area != null)
				{
					hv_Area.Dispose();
				}
			}
		}

		public void ToolBox_BlobCourse(HObject ho_Image, out HObject ho_RegionNinePoint, HTuple hv_IsDark, HTuple hv_MeanValue, HTuple hv_DynValue, HTuple hv_AreaMin, HTuple hv_AreaMax, HTuple hv_HomMat2D, HTuple hv_WindowHandle, out HTuple hv_CenterRow, out HTuple hv_CenterColumn, out HTuple hv_CenterPhi, out HTuple hv_WorldX, out HTuple hv_WorldY, out HTuple hv_Flag)
		{
			HObject emptyObject = null;
			HObject emptyObject2 = null;
			HObject emptyObject3 = null;
			HObject emptyObject4 = null;
			HObject emptyObject5 = null;
			HObject emptyObject6 = null;
			HTuple number = new HTuple();
			HTuple hTuple = new HTuple();
			HTuple channels = new HTuple();
			HTuple length = new HTuple();
			HTuple length2 = new HTuple();
			HTuple exception = new HTuple();
			HOperatorSet.GenEmptyObj(out ho_RegionNinePoint);
			HOperatorSet.GenEmptyObj(out emptyObject);
			HOperatorSet.GenEmptyObj(out emptyObject2);
			HOperatorSet.GenEmptyObj(out emptyObject3);
			HOperatorSet.GenEmptyObj(out emptyObject4);
			HOperatorSet.GenEmptyObj(out emptyObject5);
			HOperatorSet.GenEmptyObj(out emptyObject6);
			HOperatorSet.SetColor(hv_WindowHandle, "red");
			HOperatorSet.SetDraw(hv_WindowHandle, "fill");
			hv_CenterRow = new HTuple();
			hv_CenterColumn = new HTuple();
			hv_CenterPhi = new HTuple();
			hv_WorldX = new HTuple();
			hv_WorldY = new HTuple();
			hv_Flag = new HTuple();
			try
			{
				hv_Flag.Dispose();
				hv_Flag = new HTuple();
				ho_RegionNinePoint.Dispose();
				HOperatorSet.GenEmptyObj(out ho_RegionNinePoint);
				hv_CenterRow.Dispose();
				hv_CenterRow = new HTuple();
				hv_CenterColumn.Dispose();
				hv_CenterColumn = new HTuple();
				hv_CenterPhi.Dispose();
				hv_CenterPhi = new HTuple();
				hv_WorldY.Dispose();
				hv_WorldY = new HTuple();
				hv_WorldX.Dispose();
				hv_WorldX = new HTuple();
				try
				{
					number.Dispose();
					HOperatorSet.CountObj(ho_Image, out number);
					if ((int)new HTuple(number.TupleLessEqual(0)) != 0)
					{
						using (new HDevDisposeHelper())
						{
							HTuple hTuple2 = hv_Flag.TupleConcat("输入图片为空");
							hv_Flag.Dispose();
							hv_Flag = hTuple2;
						}
						emptyObject.Dispose();
						emptyObject2.Dispose();
						emptyObject3.Dispose();
						emptyObject4.Dispose();
						emptyObject5.Dispose();
						emptyObject6.Dispose();
						number.Dispose();
						hTuple.Dispose();
						channels.Dispose();
						length.Dispose();
						length2.Dispose();
						exception.Dispose();
						return;
					}
					if (hv_HomMat2D != null && hv_HomMat2D.Length != 6)
					{
						using (new HDevDisposeHelper())
						{
							HTuple hTuple3 = hv_Flag.TupleConcat("输入仿射矩阵有误");
							hv_Flag.Dispose();
							hv_Flag = hTuple3;
						}
						emptyObject.Dispose();
						emptyObject2.Dispose();
						emptyObject3.Dispose();
						emptyObject4.Dispose();
						emptyObject5.Dispose();
						emptyObject6.Dispose();
						number.Dispose();
						hTuple.Dispose();
						channels.Dispose();
						length.Dispose();
						length2.Dispose();
						exception.Dispose();
						return;
					}
					hTuple.Dispose();
					hTuple = "dark";
					if ((int)new HTuple(hv_IsDark.TupleEqual(1)) != 0)
					{
						hTuple.Dispose();
						hTuple = "dark";
					}
					else
					{
						hTuple.Dispose();
						hTuple = "light";
					}
					channels.Dispose();
					HOperatorSet.CountChannels(ho_Image, out channels);
					if ((int)new HTuple(channels.TupleEqual(3)) != 0)
					{
						emptyObject.Dispose();
						HOperatorSet.Rgb1ToGray(ho_Image, out emptyObject);
					}
					else
					{
						emptyObject.Dispose();
						HOperatorSet.CopyImage(ho_Image, out emptyObject);
					}
					emptyObject2.Dispose();
					HOperatorSet.MeanImage(emptyObject, out emptyObject2, hv_MeanValue, hv_MeanValue);
					emptyObject3.Dispose();
					HOperatorSet.DynThreshold(emptyObject, emptyObject2, out emptyObject3, hv_DynValue, hTuple);
					emptyObject4.Dispose();
					HOperatorSet.Connection(emptyObject3, out emptyObject4);
					emptyObject5.Dispose();
					HOperatorSet.SelectShape(emptyObject4, out emptyObject5, "area", "and", hv_AreaMin, hv_AreaMax);
					emptyObject6.Dispose();
					HOperatorSet.ShapeTrans(emptyObject5, out emptyObject6, "convex");
					ho_RegionNinePoint.Dispose();
					HOperatorSet.SortRegion(emptyObject6, out ho_RegionNinePoint, "character", "true", "row");
					hv_CenterRow.Dispose();
					hv_CenterColumn.Dispose();
					hv_CenterPhi.Dispose();
					length.Dispose();
					length2.Dispose();
					HOperatorSet.SmallestRectangle2(ho_RegionNinePoint, out hv_CenterRow, out hv_CenterColumn, out hv_CenterPhi, out length, out length2);
					// 仅预览时不做坐标转换，正式识别统一使用九点标定矩阵。
					if (hv_HomMat2D != null)
					{
						hv_WorldY.Dispose();
						hv_WorldX.Dispose();
						HOperatorSet.AffineTransPoint2d(hv_HomMat2D, hv_CenterRow, hv_CenterColumn, out hv_WorldX, out hv_WorldY);
					}
					HOperatorSet.SetColor(hv_WindowHandle, "blue");
					HOperatorSet.SetDraw(hv_WindowHandle, "fill");
					HOperatorSet.GetImageSize(ho_Image, out var width, out var height);
					HOperatorSet.SetPart(hv_WindowHandle, 0, 0, height - 1, width - 1);
					HOperatorSet.ClearWindow(hv_WindowHandle);
					HOperatorSet.DispObj(ho_Image, hv_WindowHandle);
					HOperatorSet.DispObj(ho_RegionNinePoint, hv_WindowHandle);

					emptyObject.Dispose();
					emptyObject2.Dispose();
					emptyObject3.Dispose();
					emptyObject4.Dispose();
					emptyObject5.Dispose();
					emptyObject6.Dispose();
					number.Dispose();
					hTuple.Dispose();
					channels.Dispose();
					length.Dispose();
					length2.Dispose();
					exception.Dispose();
				}
				catch (HalconException ex)
				{
					ex.ToHTuple(out exception);
					using (new HDevDisposeHelper())
					{
						HTuple hTuple4 = hv_Flag.TupleConcat(exception);
						hv_Flag.Dispose();
						hv_Flag = hTuple4;
					}
				}
			}
			catch (HalconException ex2)
			{
				emptyObject.Dispose();
				emptyObject2.Dispose();
				emptyObject3.Dispose();
				emptyObject4.Dispose();
				emptyObject5.Dispose();
				emptyObject6.Dispose();
				number.Dispose();
				hTuple.Dispose();
				channels.Dispose();
				length.Dispose();
				length2.Dispose();
				exception.Dispose();
				throw ex2;
			}
		}

		public void disp_message(HTuple hv_WindowHandle, HTuple hv_String, HTuple hv_CoordSystem, HTuple hv_Row, HTuple hv_Column, HTuple hv_Color, HTuple hv_Box)
		{
			HTuple hTuple = new HTuple();
			HTuple hTuple2 = new HTuple();
			HTuple hTuple3 = new HTuple(hv_Color);
			HTuple hTuple4 = new HTuple(hv_Column);
			HTuple hTuple5 = new HTuple(hv_CoordSystem);
			HTuple hTuple6 = new HTuple(hv_Row);
			if ((int)new HTuple(hTuple6.TupleEqual(new HTuple())).TupleOr(new HTuple(hTuple4.TupleEqual(new HTuple()))) != 0)
			{
				hTuple3.Dispose();
				hTuple4.Dispose();
				hTuple5.Dispose();
				hTuple6.Dispose();
				hTuple.Dispose();
				hTuple2.Dispose();
				return;
			}
			if ((int)new HTuple(hTuple6.TupleEqual(-1)) != 0)
			{
				hTuple6.Dispose();
				hTuple6 = 12;
			}
			if ((int)new HTuple(hTuple4.TupleEqual(-1)) != 0)
			{
				hTuple4.Dispose();
				hTuple4 = 12;
			}
			hTuple.Dispose();
			hTuple = new HTuple();
			hTuple2.Dispose();
			hTuple2 = new HTuple();
			if ((int)new HTuple(new HTuple(hv_Box.TupleLength()).TupleGreater(0)) != 0)
			{
				if ((int)new HTuple(hv_Box.TupleSelect(0).TupleEqual("false")) != 0)
				{
					using (new HDevDisposeHelper())
					{
						HTuple hTuple7 = hTuple.TupleConcat("box");
						hTuple.Dispose();
						hTuple = hTuple7;
					}
					using (new HDevDisposeHelper())
					{
						HTuple hTuple8 = hTuple2.TupleConcat("false");
						hTuple2.Dispose();
						hTuple2 = hTuple8;
					}
				}
				else if ((int)new HTuple(hv_Box.TupleSelect(0).TupleNotEqual("true")) != 0)
				{
					using (new HDevDisposeHelper())
					{
						HTuple hTuple9 = hTuple.TupleConcat("box_color");
						hTuple.Dispose();
						hTuple = hTuple9;
					}
					using (new HDevDisposeHelper())
					{
						HTuple hTuple10 = hTuple2.TupleConcat(hv_Box.TupleSelect(0));
						hTuple2.Dispose();
						hTuple2 = hTuple10;
					}
				}
			}
			if ((int)new HTuple(new HTuple(hv_Box.TupleLength()).TupleGreater(1)) != 0)
			{
				if ((int)new HTuple(hv_Box.TupleSelect(1).TupleEqual("false")) != 0)
				{
					using (new HDevDisposeHelper())
					{
						HTuple hTuple11 = hTuple.TupleConcat("shadow");
						hTuple.Dispose();
						hTuple = hTuple11;
					}
					using (new HDevDisposeHelper())
					{
						HTuple hTuple12 = hTuple2.TupleConcat("false");
						hTuple2.Dispose();
						hTuple2 = hTuple12;
					}
				}
				else if ((int)new HTuple(hv_Box.TupleSelect(1).TupleNotEqual("true")) != 0)
				{
					using (new HDevDisposeHelper())
					{
						HTuple hTuple13 = hTuple.TupleConcat("shadow_color");
						hTuple.Dispose();
						hTuple = hTuple13;
					}
					using (new HDevDisposeHelper())
					{
						HTuple hTuple14 = hTuple2.TupleConcat(hv_Box.TupleSelect(1));
						hTuple2.Dispose();
						hTuple2 = hTuple14;
					}
				}
			}
			if ((int)new HTuple(hTuple5.TupleNotEqual("window")) != 0)
			{
				hTuple5.Dispose();
				hTuple5 = "image";
			}
			if ((int)new HTuple(hTuple3.TupleEqual("")) != 0)
			{
				hTuple3.Dispose();
				hTuple3 = new HTuple();
			}
			HOperatorSet.DispText(hv_WindowHandle, hv_String, hTuple5, hTuple6, hTuple4, hTuple3, hTuple, hTuple2);
			hTuple3.Dispose();
			hTuple4.Dispose();
			hTuple5.Dispose();
			hTuple6.Dispose();
			hTuple.Dispose();
			hTuple2.Dispose();
		}

		public void ToolBox_CreateModel_Course(HObject ho_Image, HTuple hv_ModelCount, HTuple hv_MeanValue, HTuple hv_DynValue, HTuple hv_AreaMin, HTuple hv_AreaMax, HTuple hv_Contrast, HTuple hv_MinContrast, HTuple hv_WindowHandle, out HTuple hv_ModelIDs, out HTuple hv_Flag, string polarity = "dark")
		{
			_ = new HObject[20];
			HObject emptyObject = null;
			HObject emptyObject2 = null;
			HObject emptyObject3 = null;
			HObject emptyObject4 = null;
			HObject emptyObject5 = null;
			HObject emptyObject6 = null;
			HObject emptyObject7 = null;
			HObject emptyObject8 = null;
			HObject emptyObject9 = null;
			HObject emptyObject10 = null;
			HObject emptyObject11 = null;
			HObject emptyObject12 = null;
			HObject emptyObject13 = null;
			HObject emptyObject14 = null;
			HObject emptyObject15 = null;
			HObject emptyObject16 = null;
			HObject emptyObject17 = null;
			HObject emptyObject18 = null;
			HObject emptyObject19 = null;
			HTuple hTuple = new HTuple();
			HTuple area = new HTuple();
			HTuple row = new HTuple();
			HTuple column = new HTuple();
			HTuple circularity = new HTuple();
			HTuple rowBegin = new HTuple();
			HTuple colBegin = new HTuple();
			HTuple rowEnd = new HTuple();
			HTuple colEnd = new HTuple();
			HTuple nr = new HTuple();
			HTuple nc = new HTuple();
			HTuple dist = new HTuple();
			HTuple angle = new HTuple();
			HTuple homMat2D = new HTuple();
			HTuple modelID = new HTuple();
			HTuple row2 = new HTuple();
			HTuple column2 = new HTuple();
			HTuple angle2 = new HTuple();
			HTuple score = new HTuple();
			HTuple homMat2D2 = new HTuple();
			HTuple exception = new HTuple();
			HTuple hTuple2 = new HTuple(hv_Contrast);
			HTuple hTuple3 = new HTuple(hv_MinContrast);
			HOperatorSet.GenEmptyObj(out var emptyObject20);
			HOperatorSet.GenEmptyObj(out emptyObject);
			HOperatorSet.GenEmptyObj(out emptyObject2);
			HOperatorSet.GenEmptyObj(out emptyObject3);
			HOperatorSet.GenEmptyObj(out emptyObject4);
			HOperatorSet.GenEmptyObj(out emptyObject5);
			HOperatorSet.GenEmptyObj(out emptyObject6);
			HOperatorSet.GenEmptyObj(out emptyObject7);
			HOperatorSet.GenEmptyObj(out emptyObject8);
			HOperatorSet.GenEmptyObj(out emptyObject9);
			HOperatorSet.GenEmptyObj(out emptyObject10);
			HOperatorSet.GenEmptyObj(out emptyObject11);
			HOperatorSet.GenEmptyObj(out emptyObject12);
			HOperatorSet.GenEmptyObj(out emptyObject13);
			HOperatorSet.GenEmptyObj(out emptyObject14);
			HOperatorSet.GenEmptyObj(out emptyObject15);
			HOperatorSet.GenEmptyObj(out emptyObject16);
			HOperatorSet.GenEmptyObj(out emptyObject17);
			HOperatorSet.GenEmptyObj(out emptyObject18);
			HOperatorSet.GenEmptyObj(out emptyObject19);
			hv_ModelIDs = new HTuple();
			hv_Flag = new HTuple();
			try
			{
				hv_ModelIDs.Dispose();
				hv_ModelIDs = new HTuple();
				hv_Flag.Dispose();
				hv_Flag = new HTuple();
				if ((int)new HTuple(hTuple2.TupleLess(0)) != 0)
				{
					hTuple2.Dispose();
					hTuple2 = "auto";
				}
				if ((int)new HTuple(hTuple3.TupleLess(0)) != 0)
				{
					hTuple3.Dispose();
					hTuple3 = "auto";
				}
				emptyObject20.Dispose();
				HOperatorSet.GenEmptyObj(out emptyObject20);
				HOperatorSet.SetColor(hv_WindowHandle, "green");
				try
				{
					emptyObject.Dispose();
					HOperatorSet.CountChannels(ho_Image, out HTuple channels);
					if (channels.I == 3)
						HOperatorSet.Rgb1ToGray(ho_Image, out emptyObject);
					else
						HOperatorSet.CopyImage(ho_Image, out emptyObject);
					HOperatorSet.DispObj(ho_Image, hv_WindowHandle);
					HTuple hTuple4 = 1;
					hTuple = 1;
					while (hTuple.Continue(hv_ModelCount, hTuple4))
					{
						using (new HDevDisposeHelper())
						{
							disp_message(hv_WindowHandle, "请手动圈出第" + hTuple + "种物料（单个物料）：", "window", 12, 12, "black", "false");
						}
						emptyObject2.Dispose();
						HOperatorSet.FlushBuffer(hv_WindowHandle);
						HOperatorSet.DrawRegion(out emptyObject2, hv_WindowHandle);
						emptyObject3.Dispose();
						HOperatorSet.ReduceDomain(emptyObject, emptyObject2, out emptyObject3);
						emptyObject4.Dispose();
						HOperatorSet.MeanImage(emptyObject3, out emptyObject4, hv_MeanValue, hv_MeanValue);
						emptyObject5.Dispose();
						HOperatorSet.DynThreshold(emptyObject3, emptyObject4, out emptyObject5, hv_DynValue, polarity);
						emptyObject6.Dispose();
						HOperatorSet.Connection(emptyObject5, out emptyObject6);
						emptyObject7.Dispose();
						HOperatorSet.SelectShape(emptyObject6, out emptyObject7, "area", "and", hv_AreaMin, hv_AreaMax);
						emptyObject8.Dispose();
						HOperatorSet.SelectShapeStd(emptyObject7, out emptyObject8, "max_area", 70);
						emptyObject9.Dispose();
						HOperatorSet.FillUp(emptyObject8, out emptyObject9);
						emptyObject10.Dispose();
						HOperatorSet.ShapeTrans(emptyObject9, out emptyObject10, "convex");
						emptyObject11.Dispose();
						HOperatorSet.DilationCircle(emptyObject10, out emptyObject11, 2);
						area.Dispose();
						row.Dispose();
						column.Dispose();
						HOperatorSet.AreaCenter(emptyObject10, out area, out row, out column);
						if ((int)new HTuple(new HTuple(area.TupleLength()).TupleEqual(1)) != 0)
						{
							circularity.Dispose();
							HOperatorSet.Circularity(emptyObject10, out circularity);
							if ((int)new HTuple(circularity.TupleLess(0.85)) != 0)
							{
								emptyObject12.Dispose();
								HOperatorSet.ShapeTrans(emptyObject10, out emptyObject12, "rectangle2");
								emptyObject13.Dispose();
								HOperatorSet.GenContourRegionXld(emptyObject12, out emptyObject13, "border");
								emptyObject14.Dispose();
								HOperatorSet.SegmentContoursXld(emptyObject13, out emptyObject14, "lines_circles", 5, 4, 2);
								rowBegin.Dispose();
								colBegin.Dispose();
								rowEnd.Dispose();
								colEnd.Dispose();
								nr.Dispose();
								nc.Dispose();
								dist.Dispose();
								HOperatorSet.FitLineContourXld(emptyObject14, "tukey", -1, 0, 5, 2, out rowBegin, out colBegin, out rowEnd, out colEnd, out nr, out nc, out dist);
								using (new HDevDisposeHelper())
								{
									angle.Dispose();
									HOperatorSet.AngleLx(rowBegin.TupleSelect(0), colBegin.TupleSelect(0), rowEnd.TupleSelect(0), colEnd.TupleSelect(0), out angle);
								}
								using (new HDevDisposeHelper())
								{
									homMat2D.Dispose();
									HOperatorSet.VectorAngleToRigid(row, column, angle, row, column, new HTuple(0).TupleRad(), out homMat2D);
								}
								emptyObject15.Dispose();
								HOperatorSet.AffineTransImage(emptyObject, out emptyObject15, homMat2D, "constant", "false");
								emptyObject16.Dispose();
								HOperatorSet.AffineTransRegion(emptyObject11, out emptyObject16, homMat2D, "nearest_neighbor");
								emptyObject17.Dispose();
								HOperatorSet.ReduceDomain(emptyObject15, emptyObject16, out emptyObject17);
							}
							else
							{
								emptyObject17.Dispose();
								HOperatorSet.ReduceDomain(emptyObject, emptyObject11, out emptyObject17);
							}
							HOperatorSet.DispObj(emptyObject17, hv_WindowHandle);
							using (new HDevDisposeHelper())
							{
								modelID.Dispose();
								HOperatorSet.CreateShapeModel(emptyObject17, "auto", 0, new HTuple(360).TupleRad(), "auto", new HTuple("point_reduction_high").TupleConcat("no_pregeneration"), "ignore_local_polarity", hTuple2, hTuple3, out modelID);
							}
							emptyObject18.Dispose();
							HOperatorSet.GetShapeModelContours(out emptyObject18, modelID, 1);
							using (new HDevDisposeHelper())
							{
								HTuple hTuple5 = hv_ModelIDs.TupleConcat(modelID);
								hv_ModelIDs.Dispose();
								hv_ModelIDs = hTuple5;
							}
							using (new HDevDisposeHelper())
							{
								row2.Dispose();
								column2.Dispose();
								angle2.Dispose();
								score.Dispose();
								HOperatorSet.FindShapeModel(emptyObject17, modelID, 0, new HTuple(360).TupleRad(), 0.5, 1, 0.5, new HTuple("least_squares").TupleConcat("max_deformation 3"), 0, 0.5, out row2, out column2, out angle2, out score);
							}
							homMat2D2.Dispose();
							HOperatorSet.VectorAngleToRigid(0, 0, 0, row2, column2, angle2, out homMat2D2);
							emptyObject19.Dispose();
							HOperatorSet.AffineTransContourXld(emptyObject18, out emptyObject19, homMat2D2);
							HOperatorSet.ConcatObj(emptyObject20, emptyObject19, out var objectsConcat);
							emptyObject20.Dispose();
							emptyObject20 = objectsConcat;
							HOperatorSet.DispObj(emptyObject20, hv_WindowHandle);
						}
						else
						{
							using (new HDevDisposeHelper())
							{
								HTuple hTuple6 = hv_Flag.TupleConcat("创建模板失败");
								hv_Flag.Dispose();
								hv_Flag = hTuple6;
							}
						}
						hTuple = hTuple.TupleAdd(hTuple4);
					}
					HOperatorSet.ClearWindow(hv_WindowHandle);
					HOperatorSet.DispImage(ho_Image, hv_WindowHandle);
					HOperatorSet.DispObj(emptyObject20, hv_WindowHandle);
				}
				catch (HalconException ex)
				{
					ex.ToHTuple(out exception);
					using (new HDevDisposeHelper())
					{
						HTuple hTuple7 = hv_Flag.TupleConcat(exception);
						hv_Flag.Dispose();
						hv_Flag = hTuple7;
					}
				}
				emptyObject20.Dispose();
				emptyObject.Dispose();
				emptyObject2.Dispose();
				emptyObject3.Dispose();
				emptyObject4.Dispose();
				emptyObject5.Dispose();
				emptyObject6.Dispose();
				emptyObject7.Dispose();
				emptyObject8.Dispose();
				emptyObject9.Dispose();
				emptyObject10.Dispose();
				emptyObject11.Dispose();
				emptyObject12.Dispose();
				emptyObject13.Dispose();
				emptyObject14.Dispose();
				emptyObject15.Dispose();
				emptyObject16.Dispose();
				emptyObject17.Dispose();
				emptyObject18.Dispose();
				emptyObject19.Dispose();
				hTuple2.Dispose();
				hTuple3.Dispose();
				hTuple.Dispose();
				area.Dispose();
				row.Dispose();
				column.Dispose();
				circularity.Dispose();
				rowBegin.Dispose();
				colBegin.Dispose();
				rowEnd.Dispose();
				colEnd.Dispose();
				nr.Dispose();
				nc.Dispose();
				dist.Dispose();
				angle.Dispose();
				homMat2D.Dispose();
				modelID.Dispose();
				row2.Dispose();
				column2.Dispose();
				angle2.Dispose();
				score.Dispose();
				homMat2D2.Dispose();
				exception.Dispose();
			}
			catch (HalconException ex2)
			{
				emptyObject20.Dispose();
				emptyObject.Dispose();
				emptyObject2.Dispose();
				emptyObject3.Dispose();
				emptyObject4.Dispose();
				emptyObject5.Dispose();
				emptyObject6.Dispose();
				emptyObject7.Dispose();
				emptyObject8.Dispose();
				emptyObject9.Dispose();
				emptyObject10.Dispose();
				emptyObject11.Dispose();
				emptyObject12.Dispose();
				emptyObject13.Dispose();
				emptyObject14.Dispose();
				emptyObject15.Dispose();
				emptyObject16.Dispose();
				emptyObject17.Dispose();
				emptyObject18.Dispose();
				emptyObject19.Dispose();
				hTuple2.Dispose();
				hTuple3.Dispose();
				hTuple.Dispose();
				area.Dispose();
				row.Dispose();
				column.Dispose();
				circularity.Dispose();
				rowBegin.Dispose();
				colBegin.Dispose();
				rowEnd.Dispose();
				colEnd.Dispose();
				nr.Dispose();
				nc.Dispose();
				dist.Dispose();
				angle.Dispose();
				homMat2D.Dispose();
				modelID.Dispose();
				row2.Dispose();
				column2.Dispose();
				angle2.Dispose();
				score.Dispose();
				homMat2D2.Dispose();
				exception.Dispose();
				throw ex2;
			}
		}

		public void ToolBox_FindShapeModels_Course(HObject ho_Image, HTuple hv_WindowHandle, HTuple hv_ModelIds, HTuple hv_MinScore, HTuple hv_MaxOverlap, HTuple hv_Greediness, out HTuple hv_RowsFind, out HTuple hv_ColumnsFind, out HTuple hv_AnglesFind, out HTuple hv_ModelsFind, out HTuple hv_Flag)
		{
			HObject emptyObject = null;
			HObject emptyObject2 = null;
			HObject emptyObject3 = null;
			HTuple score = new HTuple();
			HTuple colors = new HTuple();
			HTuple selected = new HTuple();
			HTuple hTuple = new HTuple();
			HTuple homMat2D = new HTuple();
			HTuple exception = new HTuple();
			HOperatorSet.GenEmptyObj(out emptyObject);
			HOperatorSet.GenEmptyObj(out emptyObject2);
			HOperatorSet.GenEmptyObj(out emptyObject3);
			hv_RowsFind = new HTuple();
			hv_ColumnsFind = new HTuple();
			hv_AnglesFind = new HTuple();
			hv_ModelsFind = new HTuple();
			hv_Flag = new HTuple();
			try
			{
				hv_RowsFind.Dispose();
				hv_RowsFind = new HTuple();
				hv_ColumnsFind.Dispose();
				hv_ColumnsFind = new HTuple();
				hv_AnglesFind.Dispose();
				hv_AnglesFind = new HTuple();
				score.Dispose();
				score = new HTuple();
				hv_ModelsFind.Dispose();
				hv_ModelsFind = new HTuple();
				hv_Flag.Dispose();
				hv_Flag = new HTuple();
				colors.Dispose();
				HOperatorSet.QueryColor(hv_WindowHandle, out colors);
				if ((int)new HTuple(new HTuple(colors.TupleLength()).TupleGreater(2)) != 0)
				{
					using (new HDevDisposeHelper())
					{
						selected.Dispose();
						HOperatorSet.TupleSelectRange(colors, 2, new HTuple(colors.TupleLength()) - 1, out selected);
					}
				}
				else
				{
					selected.Dispose();
					selected = new HTuple();
					selected[0] = "blue";
					selected[1] = "red";
					selected[2] = "green";
					selected[3] = "orange";
					selected[4] = "pink";
					selected[5] = "#003075";
					selected[6] = "#e53019";
					selected[7] = "#ffb529";
					selected[8] = "gray";
					selected[9] = "white";
					selected[10] = "black";
				}
				if ((int)new HTuple(new HTuple(hv_ModelIds.TupleLength()).TupleEqual(0)) != 0)
				{
					using (new HDevDisposeHelper())
					{
						HTuple hTuple2 = hv_Flag.TupleConcat("输入模板为空");
						hv_Flag.Dispose();
						hv_Flag = hTuple2;
					}
					emptyObject.Dispose();
					emptyObject2.Dispose();
					emptyObject3.Dispose();
					score.Dispose();
					colors.Dispose();
					selected.Dispose();
					hTuple.Dispose();
					homMat2D.Dispose();
					exception.Dispose();
					return;
				}
				try
				{
					using (new HDevDisposeHelper())
					{
						hv_RowsFind.Dispose();
						hv_ColumnsFind.Dispose();
						hv_AnglesFind.Dispose();
						score.Dispose();
						hv_ModelsFind.Dispose();
						HOperatorSet.FindShapeModels(ho_Image, hv_ModelIds, 0, new HTuple(360).TupleRad(), hv_MinScore, 0, hv_MaxOverlap, new HTuple("least_squares").TupleConcat("max_deformation 3"), 0, hv_Greediness, out hv_RowsFind, out hv_ColumnsFind, out hv_AnglesFind, out score, out hv_ModelsFind);
					}
					if ((int)new HTuple(new HTuple(score.TupleLength()).TupleEqual(0)) != 0)
					{
						emptyObject.Dispose();
						emptyObject2.Dispose();
						emptyObject3.Dispose();
						score.Dispose();
						colors.Dispose();
						selected.Dispose();
						hTuple.Dispose();
						homMat2D.Dispose();
						exception.Dispose();
						return;
					}
					HOperatorSet.DispImage(ho_Image, hv_WindowHandle);
					hTuple = 0;
					while ((int)hTuple <= (int)(new HTuple(score.TupleLength()) - 1))
					{
						using (new HDevDisposeHelper())
						{
							emptyObject.Dispose();
							HOperatorSet.GetShapeModelContours(out emptyObject, hv_ModelIds.TupleSelect(hv_ModelsFind.TupleSelect(hTuple)), 1);
						}
						using (new HDevDisposeHelper())
						{
							homMat2D.Dispose();
							HOperatorSet.VectorAngleToRigid(0, 0, 0, hv_RowsFind.TupleSelect(hTuple), hv_ColumnsFind.TupleSelect(hTuple), hv_AnglesFind.TupleSelect(hTuple), out homMat2D);
						}
						emptyObject2.Dispose();
						HOperatorSet.AffineTransContourXld(emptyObject, out emptyObject2, homMat2D);
						using (new HDevDisposeHelper())
						{
							emptyObject3.Dispose();
							HOperatorSet.GenCrossContourXld(out emptyObject3, hv_RowsFind.TupleSelect(hTuple), hv_ColumnsFind.TupleSelect(hTuple), 60, new HTuple(45).TupleRad());
						}
						using (new HDevDisposeHelper())
						{
							HOperatorSet.SetColor(hv_WindowHandle, selected.TupleSelect(hv_ModelsFind.TupleSelect(hTuple)));
						}
						HOperatorSet.DispObj(emptyObject2, hv_WindowHandle);
						HOperatorSet.DispObj(emptyObject3, hv_WindowHandle);
						using (new HDevDisposeHelper())
						{
							HOperatorSet.SetTposition(hv_WindowHandle, hv_RowsFind.TupleSelect(hTuple) + 10, hv_ColumnsFind.TupleSelect(hTuple));
						}
						using (new HDevDisposeHelper())
						{
							HOperatorSet.WriteString(hv_WindowHandle, hv_ModelsFind.TupleSelect(hTuple));
						}
						hTuple = (int)hTuple + 1;
					}
					emptyObject.Dispose();
					emptyObject2.Dispose();
					emptyObject3.Dispose();
					score.Dispose();
					colors.Dispose();
					selected.Dispose();
					hTuple.Dispose();
					homMat2D.Dispose();
					exception.Dispose();
				}
				catch (HalconException ex)
				{
					ex.ToHTuple(out exception);
					using (new HDevDisposeHelper())
					{
						HTuple hTuple3 = hv_Flag.TupleConcat(exception);
						hv_Flag.Dispose();
						hv_Flag = hTuple3;
					}
				}
			}
			catch (HalconException ex2)
			{
				emptyObject.Dispose();
				emptyObject2.Dispose();
				emptyObject3.Dispose();
				score.Dispose();
				colors.Dispose();
				selected.Dispose();
				hTuple.Dispose();
				homMat2D.Dispose();
				exception.Dispose();
				throw ex2;
			}
		}
	}
}
