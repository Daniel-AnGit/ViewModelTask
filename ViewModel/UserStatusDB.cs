using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class UserStatusDB : BaseDB
    {
        public UserStatusList SelectAll()
        {
            command.CommandText = $"SELECT * FROM UserStatusTBL";
            UserStatusList groupList = new UserStatusList(base.Select());
            return groupList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            UserStatus ust = entity as UserStatus;
            ust.UserId = UserDB.SelectById((int)reader["userId"]);
            ust.LessonId = LessonDB.SelectById((int)reader["lessonId"]);
            ust.LastAccessDate = Convert.ToDateTime(reader["lastAccessDate"]);
            ust.Progress = Convert.ToInt32(reader["progress"]); ;
            ust.LastStep = Convert.ToInt32(reader["lastStep"]);
            base.CreateModel(entity);
            return ust;
        }
        public override BaseEntity NewEntity()
        {
            return new UserStatus();
        }
        static private UserStatusList list = new UserStatusList();

        public static UserStatus SelectById(int id)
        {
            UserStatusDB db = new UserStatusDB();
            list = db.SelectAll();

            UserStatus g = list.Find(item => item.Id == id);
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
