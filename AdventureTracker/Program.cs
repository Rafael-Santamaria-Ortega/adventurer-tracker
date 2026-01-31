using Newtonsoft.Json;
using Npgsql;
using System.Text;

// TODO: DECOUPLING, ENSURING CONNECTION STRING IS CORRECTLY STORED
class Program
{
    static async Task Main()
    {
        string conString = connString;

        using var conn = new NpgsqlConnection(conString);
        conn.Open();

        Console.WriteLine("Connected!");

        string testQuery = @"
            SELECT quest.title, adventurer.name, adventurer.class, quest_assignment.role
            FROM quest 
            JOIN quest_assignment ON quest.id = quest_assignment.quest_id 
            JOIN adventurer ON adventurer.id = quest_assignment.adventurer_id;";

        using var cmd = new NpgsqlCommand(testQuery, conn);
        using var reader = cmd.ExecuteReader();
        
        var cList = new List<Character>();

        while (reader.Read())
        {
            cList.Add(new Character(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3)
            ));
        }

        var dictus = cList.GroupBy(c => c.Quest).ToDictionary(
            g => g.Key,
            g => g.Select(c => new DTO(c.Name, c.CharacterClass, c.Role))
        );

        string json = JsonConvert.SerializeObject(dictus, Formatting.Indented);

        using var client = new HttpClient();
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await client.PostAsync(host, content);
            string responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Response: {responseBody}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        File.WriteAllText("../../../report.json", json);

        Console.WriteLine(json);
    }
}