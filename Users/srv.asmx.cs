using System;
using System.Data.SqlClient;
using System.Web.Services;
using System.Xml;
using Kesco.Lib.Log;

namespace Kesco.App.Web.V4.Users
{
    /// <summary>
    /// Веб служба для поддержки старых приложений УДАЛИТЬ! когда таких приложений не останется
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Чтобы разрешить вызывать веб-службу из скрипта с помощью ASP.NET AJAX, раскомментируйте следующую строку. 
    [System.Web.Script.Services.ScriptService]
    public class srv : System.Web.Services.WebService
    {
        [WebMethod]
        public string transLit(string word)
        {
            return "";
        }

        [WebMethod]
        public string GetPhones(int id)
        {
            return "";
        }


        [WebMethod]
        public string GetPlace(int id)
        {
            return "";
        }

        [WebMethod]
        public string GetINFO(int id)
        {
            return "";
        }

        [WebMethod]
        public string GetFIO(int id)
        {
            return "";
        }

        [WebMethod]
        public string GetFullName(int id)
        {           
            return "";
        }

        [WebMethod]
        public string GetCaption(int id)
        {
            return GetFullName(id);
        }

        [WebMethod]
        public string Search(string searchText, string searchParams)
        {
            XmlElement el;
            XmlDocument doc = new XmlDocument();

            doc.AppendChild(doc.CreateElement("SearchResult")); //(1)	Корневой элемент должен называться SearchResult

            doc.DocumentElement.AppendChild(el = doc.CreateElement("Column"));
            el.SetAttribute("name", "Name"); //имя атрибута эл-та Row
            el.SetAttribute("caption", "Название");

            var cn = new SqlConnection(Kesco.Lib.Web.Settings.Config.DS_user);
            var cm = new SqlCommand("sp_Сотрудники_Поиск", cn);
            cm.CommandType = System.Data.CommandType.StoredProcedure;
            cm.Parameters.AddWithValue("@Search", searchText);

            try
            {
                cm.Connection.Open();

                SqlDataReader dr = cm.ExecuteReader();

                int i = 0;

                while (i < 12 && dr.Read())
                {
                    doc.DocumentElement.AppendChild(el = doc.CreateElement("Row"));
                    el.SetAttribute("ID", dr.GetValue(0).ToString());
                    el.SetAttribute("Name", dr.GetValue(1).ToString());
                    i++;
                }

                if (i == 12)
                    doc.DocumentElement.SetAttribute("showAdvancedSearchRow", "true"); //(2)	Если колонка одно лучше не указывать
            }          
            catch (Exception ex)
            {
                Kesco.Lib.Log.Logger.WriteEx(new DetailedException(ex.Message, ex));
            }
            finally
            {
                if (cm.Connection.State != System.Data.ConnectionState.Closed)
                    cm.Connection.Close();
            }


            return doc.OuterXml;
        }

        [WebMethod]
        public int SearchOLD(out int id, string searchText, string searchParams)
        {
            id = 0;
            return id;
        }

        [WebMethod]
        public string GetContacts(string id)
        {
            return "";
        }
    }
}
