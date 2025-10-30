using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class AdminDB : PersonDB
    {
        public AdminList SelectAll()
        {
            command.CommandText = $" SELECT AdminTBL.AccessLevel, AdminTBL.roleId, PersonTBL.id, PersonTBL.username, " +
                                  $" PersonTBL.passCode, PersonTBL.languageId " +
                                  $" FROM (AdminTBL INNER JOIN PersonTBL ON AdminTBL.id = PersonTBL.id)";
            AdminList groupList = new AdminList(base.Select());
            return groupList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Admin ad = entity as Admin;
            ad.AccessLevel = Convert.ToInt32(reader["AccessLevel"]);
            ad.RoleId = RolesDB.SelectById((int)reader["roleId"]);

            base.CreateModel(entity);
            return ad;
        }
        public override BaseEntity NewEntity()
        {
            return new Admin();
        }
        static private AdminList list = new AdminList();

        public static Admin SelectById(int id)
        {
            AdminDB db = new AdminDB();
            list = db.SelectAll();

            Admin g = list.Find(item => item.Id == id);
            return g;
        }

        //שלב ב
        //protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    City c = entity as City;
        //    if (c != null)
        //    {
        //        string sqlStr = $"DELETE FROM CityTbl where id=@pid";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@pid", c.Id));
        //    }
        //}
        //protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    City c = entity as City;
        //    if (c != null)
        //    {
        //        string sqlStr = $"Insert INTO  CityTbl (CityName) VALUES (@cName)";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@cName", c.CityName));
        //    }
        //}

        //protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    City c = entity as City;
        //    if (c != null)
        //    {
        //        string sqlStr = $"UPDATE CityTbl  SET CityName=@cName WHERE ID=@id";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@cName", c.CityName));
        //        command.Parameters.Add(new OleDbParameter("@id", c.Id));
        //    }
        //}
    }
}
