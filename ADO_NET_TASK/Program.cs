
//Authors
//Books
//Categories

//Ilk olaraq Kategoriyalar gelir.
//Istifadeci her hansi kategoriyani secdikden sonra bu kategoriyada olan Authors-lari ekrana cixartmaq lazimdir.
//Istifadeci Authors-uda secdikden sonra Books acilmalidir. Ancaq Fikir verilmeli hisse odurki kitablar Ilkin olaraq Secilen Kategoriya ya uygun gelmelidir.
//Isitfadeci Sonluqda Kitabi secerek sile biler, hemcinin her hansi 1 deyisiklik ede biler. Edilen deyisiklikler DB-de de eks edilmelidir.



using System.Data.Common;
using System.Data.SqlClient;

namespace ADO_NET_TASK
{
    class Program
    {
        static void Main(string[] args)
        {
            DataAccess db = new DataAccess();


            db.SelectCategories();
            Console.Write("Select Category Id: ");
            int categoryId = int.Parse(Console.ReadLine());

            db.ShowAuthors(categoryId);
            Console.Write("Select Author Id: ");
            int authorId = int.Parse(Console.ReadLine());


            db.ShowBooks(categoryId, authorId);
            Console.Write("Enter the book ID: ");
            int bookId = int.Parse(Console.ReadLine());

            Console.WriteLine("Choose (1 - Delete, 2 - Update): ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                db.DeleteBook(bookId);
            }
            else if (choice == "2")
            {
                Console.Write("Enter new book name: ");
                string newName = Console.ReadLine();
                db.UpdateBook(bookId, newName);
            }

            Console.WriteLine("-------------------------------");
            Console.WriteLine("Done");
            Console.ReadKey();
        }

    }
}

    class DataAccess
    {
        DbConnection? conn = null;

        public DataAccess()
        {
            conn = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Library;Integrated Security=True;Connect Timeout=30");
        }

        public void SelectCategories()
        {
            SqlDataReader? reader = null;

            try
            {
                conn?.Open();

                using SqlCommand cmd = new SqlCommand("SELECT Id, Name from Categories", (SqlConnection)conn);
                reader = cmd.ExecuteReader();
                Console.WriteLine("Categories: ");
                Console.WriteLine("--------------------------------");
                while (reader.Read())
                {
                    Console.WriteLine(reader[0] + "  " + reader[1] + "  ");
                }

                Console.WriteLine("------------------------");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                conn?.Close();
                reader?.Close();
            }
        }




        public void ShowAuthors(int categoryId)
        {
            SqlDataReader? reader = null;
            try
            {
                conn?.Open();

                using SqlCommand cmd = new SqlCommand(@"
                    SELECT DISTINCT h.Id, h.FirstName, h.LastName
                    FROM Authors h
                    JOIN Books b ON h.Id = b.Id_Author
                    WHERE b.Id_Category = @p1", (SqlConnection)conn);
                cmd.Parameters.AddWithValue("@p1", categoryId);

                reader = cmd.ExecuteReader();
                Console.WriteLine("Authors: ");
                Console.WriteLine("------------------------------");
                while (reader.Read())
                {
                    Console.WriteLine(reader[0] + "  " + reader[1]);
                }

                Console.WriteLine("------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                conn?.Close();
                reader?.Close();

            }
        }


        public void ShowBooks(int categoryId, int authorId)
        {
            SqlDataReader? reader = null;

            try
            {
                conn?.Open();

                using SqlCommand cmd = new SqlCommand(@"
            SELECT Id, Name FROM Books
            WHERE Id_Category = @p2 AND Id_Author = @p3", (SqlConnection)conn);

                cmd.Parameters.AddWithValue("@p2", categoryId);
                cmd.Parameters.AddWithValue("@p3", authorId);

                reader = cmd.ExecuteReader();

                Console.WriteLine("Books: ");
                Console.WriteLine("-----------------------");
                while (reader.Read())
                {
                    Console.WriteLine(reader[0] + "  " + reader[1]);
                }

                Console.WriteLine("-----------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                conn?.Close();
                reader?.Close();
            }
        }


        public void DeleteBook(int bookId)
        {
            try
            {
                conn?.Open();

                using SqlCommand cmd = new SqlCommand("DELETE FROM Books WHERE Id = @p1", (SqlConnection)conn);
                cmd.Parameters.AddWithValue("@p1", bookId);
                cmd.ExecuteNonQuery();

                Console.WriteLine("----------------------------");
                Console.WriteLine("It was deleted");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                conn?.Close();
            }
        }

        public void UpdateBook(int bookId, string newName)
        {
            try
            {
                conn?.Open();

                using SqlCommand cmd = new SqlCommand("UPDATE Books SET Name = @newName WHERE Id = @p2", (SqlConnection)conn);
                cmd.Parameters.AddWithValue("@newName", newName);
                cmd.Parameters.AddWithValue("@p2", bookId);
                cmd.ExecuteNonQuery();


                Console.WriteLine("---------------------------------");
                Console.WriteLine("The book title changed");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                conn?.Close();
            }
        }
    }










