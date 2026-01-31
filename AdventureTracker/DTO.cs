public class DTO
    //TODO: IMPROVE DATA MODELLING
{
    public string Name { get; set; }
    public string CharacterClass { get; set; }
    public string Role { get; set; }

	public DTO(string name, string characterClass, string Role)
	{
        this.Name = name;
        this.CharacterClass = characterClass;
        this.Role = Role;
	}
}
