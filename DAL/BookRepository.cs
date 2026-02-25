using Core;
using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL
{
    public class BookRepository : IBookRepository
    {
        public bool Add(Book item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(ConnString.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "INSERT INTO book(Title, Description, NumberOfPages) VALUES(@Title,@Desc,@numb)";

                cmd.Parameters.AddWithValue("@Title", item.Name);
                cmd.Parameters.AddWithValue("@Desc", item.Description);
                cmd.Parameters.AddWithValue("@numb", item.NumberOfPages);
                return cmd.ExecuteNonQuery() > 0;

            }
        }


        public List<Book> GetAll()
        {
            List<Book> list = new List<Book>();
            using (SqlConnection sqlConnection = new SqlConnection(ConnString.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM book";

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Book order = new Book();
                    order.Id = reader.GetInt32(0);
                    order.Name = reader.GetString(1);
                    order.Description = reader.GetString(2);
                    order.NumberOfPages = reader.GetInt32(3);
                    list.Add(order);
                }
                return list;
            }
        }
    }
}
