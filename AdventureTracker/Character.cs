public class Character
{
    public string Quest { get; private set; }
    public string Name { get; private set; }
	public string CharacterClass { get; private set; }
	public string Role { get; private set; }

	public Character(string quest, string name, string characterClass, string role)
	{
		this.Quest = quest;
		this.Name = name;
		this.CharacterClass = characterClass;
		this.Role = role;
	}
}
