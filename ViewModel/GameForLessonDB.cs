using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class GameForLessonDB : BaseDB
    {
        public GameForLessonList SelectAll()
        {
            command.CommandText = $"SELECT * FROM GameForLessonTBL";
            GameForLessonList pList = new GameForLessonList(base.Select());
            return pList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            GameForLesson gfl = entity as GameForLesson;
            gfl.LessonId = LessonDB.SelectById((int)reader["lessonId"]);
            gfl.GameId = GameDB.SelectById((int)reader["gameId"]);
            base.CreateModel(entity);
            return gfl;
        }
        public override BaseEntity NewEntity()
        {
            return new GameForLesson();
        }
        static private GameForLessonList list = new GameForLessonList();
        public static GameForLesson SelectById(int id)
        {
            GameForLessonDB db = new GameForLessonDB();
            list = db.SelectAll();

            GameForLesson g = list.Find(item => item.Id == id);
            return g;
        }

        //שלב ב
        //protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    Person c = entity as Person;
        //    if (c != null)
        //    {
        //        string sqlStr = $"DELETE FROM PersonTbl where id=@pid";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@pid", c.Id));
        //    }
        //}
        //protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    Person c = entity as Person;
        //    if (c != null)
        //    {
        //        string sqlStr = $"Insert INTO  PersonTbl (PersonName) VALUES (@cName)";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@cName", c.PersonName));
        //    }
        //}

        //protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    Person c = entity as Person;
        //    if (c != null)
        //    {
        //        string sqlStr = $"UPDATE PersonTbl  SET PersonName=@cName WHERE ID=@id";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@cName", c.PersonName));
        //        command.Parameters.Add(new OleDbParameter("@id", c.Id));
        //    }
        //}
    }
}
