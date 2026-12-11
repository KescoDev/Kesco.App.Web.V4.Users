using System.Data;
using System.Text;
using Kesco.Lib.BaseExtention;
using Kesco.Lib.Web.Controls.V4.TreeView;
using SQLQueries = Kesco.Lib.Entities.SQLQueries;

namespace Kesco.App.Web.V4.Locations
{
    /// <summary>
    /// Сводное описание для LocationData
    /// </summary>
    public sealed class LocationData : TreeViewDataHandler
    {
        protected override string GetTreeData_Sql(string orderByField = "L", string orderByDirection = "ASC",
            string searchText = "", string searchParam = "", string openList = "", string where = "", string addField = "", string addTable = "")
        {
            var sql = string.Empty;

            if (orderByField != "L")
                orderByField = dbSource.NameField;

            var orderBy = orderByField + " " + orderByDirection;

            if (string.IsNullOrEmpty(searchText) && string.IsNullOrEmpty(searchParam))
            {
                if (openList.IsNullEmptyOrZero())
                {
                    sql = string.Format(SQLQueries.SELECT_СотрудникиДанныеДляДерева, string.IsNullOrEmpty(RootIds) ? "-1" : RootIds)
                        .Replace("@ADDWHERE", where);
                }
                else
                {
                    sql = string.Format(SQLQueries.SELECT_СотрудникиДанныеДляДерева_State, openList)
                        .Replace("@ADDWHERE", where);
                }
            }
            //else
            //{
            //    sql = string
            //        .Format(SQLQueries.SELECT_РасположенияДанныеДляДерева_ФильтрExt, string.IsNullOrEmpty(RootIds) ? "-1" : RootIds)
            //        .Replace("@WHERE", where).Replace("@ADDFIELD", addField).Replace("@ADDTABLE", addTable);
            //}

            return sql;
        }


        /// <summary>
        /// Вывод иконок до названия
        /// </summary>
        /// <param name="dt">DataRow</param>
        /// <returns>возвращаямая строка, содержащая готовую разметку</returns>  
        protected override string GetPrefixIcon(DataRow dt)
        {
            var iconsString = new StringBuilder();

            switch (dt["ParentId"].ToString())
            {
                case "":
                case "0":
                    iconsString.Append("<img class='treeIcon' src='/styles/House.gif' style='width:16px;height:16px;'>");
                    break;
                default:
                    iconsString.Append("<img class='treeIcon' src='/styles/Users.gif' style='width:16px;height:16px;'>");
                    break;
            }

            return iconsString.ToString();
        }

        /// <summary>
        /// Вывод иконок до названия
        /// </summary>
        /// <param name="dt">DataRowView</param>
        /// <returns>возвращаямая строка, содержащая готовую разметку</returns>  
        protected override string GetPrefixIcon(DataRowView dt)
        {
            return GetPrefixIcon(dt.Row);
        }

    }
}