using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Script.Serialization;
using Kesco.Lib.DALC;
using Kesco.Lib.Entities;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Settings;

namespace Kesco.App.Web.V4.Users
{
	/// <summary>
	/// Универсальный обработчик для загрузки фотографий
	/// </summary>
	public class PhotoUploader : IHttpHandler
	{
		class PhotoParams
		{
			public string Date
			{
				get; set;
			}

			public string PixelFormat
			{
				get; set;
			}

			public string Size
			{
				get; set;
			}

			public string Resolution
			{
				get; set;
			}

			public string Format
			{
				get; set;
			}

			public string AdditionalInfo
			{
				get; set;
			}
		}
		public void ProcessRequest(HttpContext context)
		{
			var idp = context.Request.QueryString["idp"];
			var uid = context.Request.QueryString["uid"];
			var date = context.Request.QueryString["date"];
			var check = context.Request.QueryString["check"] == "1";

			var photoParams = new PhotoParams { Date = date };
			byte[] photo = null;

			photo = PreparePhoto(context.Request, photoParams);

			var rs = context.Response;

			if (photo != null && !check)
			{
				try
				{
					SavePhoto(photo, uid, date);
				}
				catch (Exception ex)
				{
					//rs.StatusCode = 403;
					//rs.ContentType = "text/plain";
					//context.Response.Write(ex.Message);
					//SetEndResponse(context, rs);
					//return;

					throw new DetailedException(ex.Message, null);
				}
			}

			rs.StatusCode = 200;
			rs.ContentType = "application/json";

			var jsonSerialiser = new JavaScriptSerializer();
			var json = jsonSerialiser.Serialize(photoParams);
			rs.Write(json);


			SetEndResponse(context, rs);

		}

		private void SetEndResponse(HttpContext context, HttpResponse rs)
		{
			rs.Flush();
			rs.SuppressContent = true;
			context.ApplicationInstance.CompleteRequest();
		}

		private void SavePhoto(byte[] photo, string uid, string date)
		{
			var sqlParams = new Dictionary<string, object>
		{
		    {"@КодСотрудника", uid},
		    {"@ДатаФотографирования", date},
		    {"@Фотография", photo}
		};

			DBManager.ExecuteScalar(SQLQueries.SP_ФотографииСотрудников_Ins, CommandType.StoredProcedure, Config.DS_user, sqlParams);
		}
		private byte[] PreparePhoto(HttpRequest rq, PhotoParams photoParams)
		{
			byte[] photo = null;

			HttpPostedFile file = rq.Files["photo"];

			//var stream = new CryptoStream(content, new FromBase64Transform(), CryptoStreamMode.Read);
			var img = Image.FromStream(file.InputStream);


			var exitError = false;

			if (!string.IsNullOrEmpty(photoParams.Date))
			{
				var _date = Kesco.Lib.ConvertExtention.Convert.Str2DateTime(photoParams.Date);
				if (DateTime.Now < _date)
				{
					photoParams.Date = _date.ToShortDateString();
					exitError = true;
				}
				else
					photoParams.Date = null;
			}
			else
				photoParams.Date = null;

			if (img.PixelFormat != PixelFormat.Format24bppRgb)
			{
				photoParams.PixelFormat = img.PixelFormat.ToString();
				exitError = true;
			}
			photoParams.Resolution = null;

			if (img.HorizontalResolution == 300.0 && img.VerticalResolution == 300.0 &&
			    Math.Round((double)img.Size.Width / (double)img.Size.Height, 2) == 0.75)
				photoParams.Resolution = null;
			else
			{
				photoParams.Resolution = img.Size.Width + "x" + img.Size.Height + "x" + img.VerticalResolution;
				exitError = true;
			}

			if (file.ContentLength > 65536)
			{
				photoParams.Size = file.ContentLength + " Bytes";
				exitError = true;
			}

			if (img.RawFormat.Guid != ImageFormat.Jpeg.Guid)
			{
				photoParams.Format = "Формат не JPEG!";
				exitError = true;
			}

			if (exitError)
				return null;

			if (img.RawFormat.Guid != System.Drawing.Imaging.ImageFormat.Jpeg.Guid)
			{
				MemoryStream ms = new MemoryStream();
				img.Save(ms, ImageFormat.Jpeg);

				if (ms.Length > 65536)
				{
					photoParams.AdditionalInfo = "При переконвертации фотографии размер стал более 64K!";
					return null;
				}

				photo = new byte[ms.Length];
				ms.Position = 0;
				ms.Read(photo, 0, (int)ms.Length);
			}
			else
			{
				photo = new byte[file.ContentLength];
				file.InputStream.Position = 0;
				file.InputStream.Read(photo, 0, Convert.ToInt32(file.ContentLength));
			}

			return photo;
		}


		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}