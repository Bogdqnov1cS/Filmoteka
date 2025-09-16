using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly String ConnectionString= "Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=Filmoteka; Integrated Security=True; TrustServerCertificate=True";
       public IActionResult Index()
       {
            List<Filmovi>_filmovi = new List<Filmovi>();
            String _querry = "SELECT * FROM Filmovi";


            using(SqlConnection con = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(_querry, con);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Filmovi filmovi = new Filmovi()
                    {
                        Id = (int)reader["Id"],
                        NazivFilma = (string)reader["NazivFilma"],
                        Zanr = (string)reader["Zanr"],
                        DuzinaTrajanja = (decimal)reader["DuzinaTrajanja"],
                        Autor = (string)reader["Autor"]
                    };

                    _filmovi.Add(filmovi);
                }
            }


            return View(_filmovi);
       }
    }
}
