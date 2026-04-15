using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Security.Cryptography.Xml;
using modul1.Models;
using modul1.Data;
using Npgsql;
using System.ComponentModel.DataAnnotations;

namespace modul1.Contexts
{
    public class PersonContext
    {

            private string __constr;
            private string __ErrorMsg;

            public PersonContext(string pConstr)
            {
                __constr = pConstr;
            }
        public List<Person> ListPerson()
        {
            List<Person> list1 = new List<Person>();
            string query = string.Format(@"Select id_person, nama, alamat, email
                    from users.person;");
            SqlDBHelper db = new SqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.GetNpgsqlCommand(query);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list1.Add(new Person()
                    {
                        id_person = int.Parse(reader["id_person"].ToString()),
                        nama = reader["nama"].ToString(),
                        alamat = reader["alamat"].ToString(),
                        email = reader["email"].ToString()
                    });
                }

                cmd.Dispose();
                db.CloseConnection();
            }

            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }

            return list1;
        }

            //Object[,] arrayPerson = new Object[,]{
            //    {1, "Gebby", "Lamongan", "Gebby@gmail.com" },
            //    {2, "Dina", "Banyuwangi", "Dina@gmail.com" },
            //    {3, "Tia", "Banyuwangi", "Tia@gmail.com" },
            //    {4, "Aden", "Jember", "Aden@gmail.com", },
            //    {5, "Najwa", "Jember", "Najwa@gmail.com" },
            //    {6, "Bintang", "Jember", "Bintang@gmail.com" },
            //    {7, "Iqbal", "Jember", "Iqbal@gmail.com" },
            //    {8, "Adrian", "Jember","Adrian@gmail.com" },
            //    {9, "Rossa", "Banyuwangi", "Rossa@gmail.com" }
            //                                            };
            //    for (int i = 0; i < arrayPerson.GetLength(0); i++)
            //    {
            //        list1.Add(new Person()
            //        {
            //            id_person = int.Parse(arrayPerson[i, 0].ToString()),
            //            nama = arrayPerson[i, 1].ToString(),
            //            alamat = arrayPerson[i, 2].ToString(),
            //            email = arrayPerson[i, 3].ToString()
            //        });
            //    }
            //    return list1;
            

        public void AddPerson(Person person)
        {
            string query = string.Format(@"INSERT INTO users.person (id_person, nama,alamat, email) 
VALUES ('{0}', '{1}', '{2}', '{3}')", person.id_person, person.nama, person.alamat, person.email);
            SqlDBHelper db = new SqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.GetNpgsqlCommand(query);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.CloseConnection();
            }
            catch(Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }


        public void UpdatePerson(int id, Person person)
        {
            string query = @"UPDATE users.person 
                 SET nama = @nama, alamat = @alamat, email = @email 
                 WHERE id_person = @id_person";

            SqlDBHelper db = new SqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.GetNpgsqlCommand(query);
                cmd.Parameters.AddWithValue(@"id_person", person.id_person);
                cmd.Parameters.AddWithValue("@nama", person.nama);
                cmd.Parameters.AddWithValue(@"alamat", person.alamat);
                cmd.Parameters.AddWithValue(@"email", person.email);

                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.CloseConnection();
            }
            catch(Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }

        public void DeletePerson(int id_person)
        {
            string query = string.Format(@"DELETE FROM users.person WHERE id_person={0};", id_person);
            SqlDBHelper db = new SqlDBHelper(this.__constr);
            try
            {
                NpgsqlCommand cmd = db.GetNpgsqlCommand(query);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                db.CloseConnection();
            }
            catch (Exception ex)
            {
                __ErrorMsg = ex.Message;
            }
        }


    }
}