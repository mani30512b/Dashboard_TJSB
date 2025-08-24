public class UpdateRequest
{
    public string TableName { get; set; }   // which table to update
    public int Id { get; set; }             // primary key
    public Dictionary<string, object> Columns { get; set; } // key = column name, value = new value
}
