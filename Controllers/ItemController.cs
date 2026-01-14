
using ADO.NET_demo1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ADO.NET_demo1.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ItemController : ControllerBase
    {

        private readonly IConfiguration _configuration;
        public ItemController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [HttpGet]
      
      public IActionResult getitem()
        {
            List<ItemModel> items = new List<ItemModel>();

            string connectioString = _configuration.GetConnectionString("DefaultConnection");
            //create  connection  using SqlConnection and  con is the object of SqlConnection
            using (SqlConnection con=new SqlConnection(connectioString))
            {

                //it is the sql  query to fetch data from products table from created database from sql server
                string query = "select Id,Name ,Description from products";
                using (SqlCommand cmd=new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) 
                        {
                           
                            items.Add(new ItemModel
                            {
                                Id = Convert.ToInt32( reader["Id"]),
                                Name = reader["Name"].ToString(),
                                Description = reader["Description"].ToString()
                            });
                        }
                        reader.Close();
                    }
                }
            }
            return Ok(items);
        }

        [HttpPost]
        public IActionResult Additem(ItemModel item)
        {
            string connectionstring = _configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection con=new SqlConnection(connectionstring))
            {
                string insertQuery = "insert into products values(@Id,@Name,@Description)";
                using (SqlCommand cmd =new SqlCommand(insertQuery,con))
                {
                    cmd.Parameters.AddWithValue("@id", item.Id);
                    cmd.Parameters.AddWithValue("@Name", item.Name);
                    cmd.Parameters.AddWithValue("@Description", item.Description);
                    con.Open();

                    // at the time of calling the executenonquery commnd send to db and return an interger values how many rows are affected 
                    int noRows = cmd.ExecuteNonQuery();
                }
            }
            return Ok("Item Added Successfully");
        }

        [HttpPut("{id}")]

        public IActionResult Updateitem(int id,ItemModel itemmodel)
        {
            string connectionstring = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionstring))
            {


                    string UpdatingQuery = "update products set Name=@Name,Description=@Description where Id=@Id";
                using (SqlCommand cmd = new SqlCommand(UpdatingQuery,con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Name", itemmodel.Name);
                    cmd.Parameters.AddWithValue("@Description", itemmodel.Description);
                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return Ok("Item updated successfully");   

        }

        [HttpDelete("{id}")]
        public IActionResult  Deleteitem(int id)
        {
            string connection = _configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection con=new SqlConnection(connection))
            {
                string deleteQuery = "delete from products where id=@Id";
                using (SqlCommand cmd=new SqlCommand(deleteQuery,con))
                {
                    cmd.Parameters.AddWithValue("@Id",id);
                    con.Open();
                    int rowAffected = cmd.ExecuteNonQuery();
                }
            }
            return Ok("item Deletd Successfully");
        }
    }


}