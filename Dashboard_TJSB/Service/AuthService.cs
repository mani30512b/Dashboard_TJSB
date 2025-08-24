using Microsoft.Data.SqlClient;
using System.Data;

namespace Dashboard_TJSB.Service
{
    public class AuthService : IAuthService
    {
        public readonly IConfiguration _configuration;
        public readonly string cs;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
            cs = _configuration.GetConnectionString("dbcs") ?? throw new InvalidOperationException("Connection string 'dbcs' not found in configuration");

        }
        public Dictionary<string, object> ReadMessageNULL(string TableName, int? id)
        {
            Console.WriteLine($"TableName: {TableName}, id: {id}");
            if (id != null && id > 0)
            {
                SqlConnection con = new SqlConnection(cs);
                con.Open();
                string query = $"Select * from {TableName} where UserId=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                DataTable dataTable = new DataTable();

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dataTable);

                var result = new List<Dictionary<string, object>>();
                var headers = new Dictionary<string, object>();
                foreach (DataColumn col in dataTable.Columns)
                {
                    headers[col.ColumnName] = col.ColumnName;
                }

                //foreach (DataColumn col in dataTable.Columns)
                //{
                //    headers[col.ColumnName] = new
                //    {
                //        ColumnName = col.ColumnName,
                //        DataType = col.DataType.Name,
                //        MaxLength = col.MaxLength,
                //        AllowDBNull = col.AllowDBNull
                //    };
                //}

                foreach (DataRow row in dataTable.Rows)
                {
                    var value = new Dictionary<string, object>();

                    foreach (DataColumn col in dataTable.Columns)
                    {
                        value[col.ColumnName] = row[col];
                    }
                    result.Add(value);
                }

                con.Close();

                return new Dictionary<string, object>
                {
                    { "headers", headers },
                    { "rows", result }
                };

            }
            else
            {
                SqlConnection con = new SqlConnection(cs);
                con.Open();
                string query = $"Select * from {TableName} ";
                SqlCommand cmd = new SqlCommand(query, con);
                //cmd.Parameters.AddWithValue("@id", id);
                DataTable dataTable = new DataTable();

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dataTable);

                var result = new List<Dictionary<string, object>>();
                var headers = new Dictionary<string, object>();
                foreach (DataColumn col in dataTable.Columns)
                {
                    headers[col.ColumnName] = col.ColumnName;
                }

                //foreach (DataColumn col in dataTable.Columns)
                //{
                //    headers[col.ColumnName] = new
                //    {
                //        ColumnName = col.ColumnName,
                //        //DataType = col.DataType.Name,
                //        //MaxLength = col.MaxLength,
                //        //AllowDBNull = col.AllowDBNull
                //    };
                //}
                foreach (DataRow row in dataTable.Rows)
                {
                    var value = new Dictionary<string, object>();

                    foreach (DataColumn col in dataTable.Columns)
                    {
                        value[col.ColumnName] = row[col];
                    }
                    result.Add(value);
                }

                con.Close();


                return new Dictionary<string, object>
                {
                    { "headers", headers },
                    { "rows", result }
                };
            }

        }


        public Dictionary<string, object> ReadMessage(string TableName, int? id)
        {
            Console.WriteLine($"TableName: {TableName}, id: {id}");

            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = id != null && id > 0
                ? $"Select * from {TableName} where UserId=@id"
                : $"Select * from {TableName}";

            SqlCommand cmd = new SqlCommand(query, con);

            if (id != null && id > 0)
            {
                cmd.Parameters.AddWithValue("@id", id);
            }

            DataTable dataTable = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dataTable);

            var result = new List<Dictionary<string, object>>();
            var headers = new Dictionary<string, object>();

            // Build headers
            foreach (DataColumn col in dataTable.Columns)
            {
                headers[col.ColumnName] = col.ColumnName;
            }

            // Filter rows that contain null or empty values
            foreach (DataRow row in dataTable.Rows)
            {
                bool hasNullOrEmpty = false;
                var value = new Dictionary<string, object>();

                foreach (DataColumn col in dataTable.Columns)
                {
                    object cellValue = row[col];
                    value[col.ColumnName] = cellValue;

                    // Check if the cell contains null or empty value
                    if (IsNullOrEmpty(cellValue))
                    {
                        hasNullOrEmpty = true;
                    }
                }

                // Only add rows that have at least one null or empty value
                if (hasNullOrEmpty)
                {
                    result.Add(value);
                }
            }

            con.Close();

            return new Dictionary<string, object>
    {
        { "headers", headers },
        { "rows", result }
    };
        }

        // Helper method to check if a value is null or empty
        private bool IsNullOrEmpty(object value)
        {
            if (value == null || value == DBNull.Value)
                return true;

            if (value is string stringValue)
                return string.IsNullOrWhiteSpace(stringValue);

            // For other data types, only check for null/DBNull
            return false;
        }

        public bool UpdateMessage(UpdateRequest request)
        {
            if (string.IsNullOrEmpty(request.TableName))
                throw new ArgumentException("TableName is required");

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                var setClauses = new List<string>();
                using (var cmd = new SqlCommand())
                {
                    cmd.Connection = con;

                    foreach (var col in request.Columns)
                    {
                        if (col.Key.Equals("UserId", StringComparison.OrdinalIgnoreCase))
                            continue;

                        object value = col.Value;

                        if (value is System.Text.Json.JsonElement jsonElement)
                        {
                            switch (jsonElement.ValueKind)
                            {
                                case System.Text.Json.JsonValueKind.String:
                                    value = jsonElement.GetString();
                                    break;
                                case System.Text.Json.JsonValueKind.Number:
                                    if (jsonElement.TryGetInt32(out int intVal))
                                        value = intVal;
                                    else if (jsonElement.TryGetDecimal(out decimal decVal))
                                        value = decVal;
                                    else
                                        value = jsonElement.ToString();
                                    break;
                                case System.Text.Json.JsonValueKind.True:
                                case System.Text.Json.JsonValueKind.False:
                                    value = jsonElement.GetBoolean();
                                    break;
                                case System.Text.Json.JsonValueKind.Null:
                                    value = DBNull.Value;
                                    break;
                                default:
                                    value = jsonElement.ToString();
                                    break;
                            }
                        }

                        setClauses.Add($"{col.Key} = @{col.Key}");
                        cmd.Parameters.AddWithValue($"@{col.Key}", value ?? DBNull.Value);
                    }

                    string setClause = string.Join(", ", setClauses);
                    string query = $"UPDATE {request.TableName} SET {setClause} WHERE UserId = @Id";
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@Id", request.Id);

                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }


    }
}





//using Microsoft.Data.SqlClient;
//using System.Data;

//namespace Dashboard_TJSB.Service
//{
//    public class AuthService : IAuthService
//    {
//        public readonly IConfiguration _configuration;
//        public readonly string cs;

//        public AuthService(IConfiguration configuration)
//        {
//            _configuration = configuration;
//            cs = _configuration.GetConnectionString("dbcs") ??
//                 throw new InvalidOperationException("Connection string 'dbcs' not found in configuration");
//        }

//        public Dictionary<string, object> ReadMessage(string TableName, int? id)
//        {
//            if (id != null)
//            {
//                SqlConnection con = new SqlConnection(cs);
//                con.Open();
//                string query = $"Select * from {TableName} where id=@id";
//                SqlCommand cmd = new SqlCommand(query, con);
//                cmd.Parameters.AddWithValue("@id", id);
//                DataTable dataTable = new DataTable();
//                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
//                adapter.Fill(dataTable);
//                var result = new List<Dictionary<string, object>>();
//                var headers = new Dictionary<string, object>();
//                foreach (DataColumn col in dataTable.Columns)
//                {
//                    headers[col.ColumnName] = col;
//                }
//                foreach (DataRow row in dataTable.Rows)
//                {
//                    var value = new Dictionary<string, object>();
//                    foreach (DataColumn col in dataTable.Columns)
//                    {
//                        value[col.ColumnName] = row[col];
//                    }
//                    result.Add(value);
//                }
//                con.Close();
//                return new Dictionary<string, object>
//                {
//                    { "headers", headers },
//                    { "rows", result }
//                };
//            }
//            else
//            {
//                SqlConnection con = new SqlConnection(cs);
//                con.Open();
//                string query = $"Select * from {TableName} ";
//                SqlCommand cmd = new SqlCommand(query, con);
//                //cmd.Parameters.AddWithValue("@id", id);
//                DataTable dataTable = new DataTable();
//                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
//                adapter.Fill(dataTable);
//                var result = new List<Dictionary<string, object>>();
//                var headers = new Dictionary<string, object>();
//                foreach (DataColumn col in dataTable.Columns)
//                {
//                    headers[col.ColumnName] = col;
//                }
//                foreach (DataRow row in dataTable.Rows)
//                {
//                    var value = new Dictionary<string, object>();
//                    foreach (DataColumn col in dataTable.Columns)
//                    {
//                        value[col.ColumnName] = row[col];
//                    }
//                    result.Add(value);
//                }
//                con.Close();
//                return new Dictionary<string, object>
//                {
//                    { "headers", headers },
//                    { "rows", result }
//                };
//            }
//        }
//    }
//}