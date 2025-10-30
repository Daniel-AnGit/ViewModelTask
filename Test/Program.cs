using Model;
using ViewModel;

namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {

            AdminDB adb = new();
            AdminList aList = adb.SelectAll();
            foreach (Admin c in aList)
            {
                Console.WriteLine(c.AccessLevel);
                Console.WriteLine(c.RoleId.Desc);
            }

            DifficultyDB ddb = new();
            DifficultyList dList = ddb.SelectAll();
            foreach (Difficulty c in dList)
                Console.WriteLine(c.Status);

            GameDB gdb = new();
            GameList gList = gdb.SelectAll();
            foreach (Game c in gList)
            {
                Console.WriteLine(c.Desc);
            }

            GameForLessonDB gfldb = new();
            GameForLessonList gflList = gfldb.SelectAll();
            foreach (GameForLesson c in gflList)
            {
                Console.WriteLine(c.LessonId.WordFamId.Desc);
                Console.WriteLine(c.GameId.Desc);
            }

            LanguageDB lngdb = new();
            LanguageList lngList = lngdb.SelectAll();
            foreach (Language c in lngList)
                Console.WriteLine(c.Name);

            LessonDB ldb = new();
            LessonList lList = ldb.SelectAll();
            foreach (Lesson c in lList)
                Console.WriteLine(c.WordFamId.Desc);

            PointsDB ptdb = new();
            PointsList ptList = ptdb.SelectAll();
            foreach (Points c in ptList)
            {
                Console.WriteLine(c.GameId.Desc);
                Console.WriteLine(c.UserId.Username);

            }

            PersonDB pdb = new();
            PersonList pList = pdb.SelectAll();
            foreach (Person c in pList)
            {
                Console.WriteLine(c.Username);
                Console.WriteLine(c.PassCode);
                Console.WriteLine(c.LanguageId.Name);
            }

            RolesDB rdb = new();
            RolesList rList = rdb.SelectAll();
            foreach (Roles c in rList)
                Console.WriteLine(c.Desc);

            UserDB udb = new();
            UserList uList = udb.SelectAll();
            foreach (User c in uList)
                Console.WriteLine(c.JoinDate);

            UserStatusDB usdb = new();
            UserStatusList usList = usdb.SelectAll();
            foreach (UserStatus c in usList)
            {
                Console.WriteLine(c.UserId.Username);
                Console.WriteLine(c.LessonId.WordFamId.Desc);
                Console.WriteLine(c.LastAccessDate);
                Console.WriteLine(c.Progress);
                Console.WriteLine(c.LastStep);
            }

            WordCompDB wcdb = new();
            WordCompList wcList = wcdb.SelectAll();
            foreach (WordComp c in wcList)
            {
                Console.WriteLine(c.UserId.Username);
                Console.WriteLine(c.WordId.WordTxt);
            }

            WordDB wdb = new();
            WordList wList = wdb.SelectAll();
            foreach (Word c in wList)
            {
                Console.WriteLine(c.WordTxt);
                Console.WriteLine(c.EnglishTrl);
                Console.WriteLine(c.WordType);
                Console.WriteLine(c.DifficultyId.Status);
                Console.WriteLine(c.WordFamId.Desc);

            }

            WordFamDB wfdb = new();
            WordFamList wfList = wfdb.SelectAll();
            foreach (WordFam c in wfList)
                Console.WriteLine(c.Desc);
        }
    }
}
