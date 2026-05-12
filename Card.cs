public class Card
{
    public int id;
    public string name;
    public string description;
    public int cost;

    public GameUnit unit;

    public Card(int id, string name, string description, int cost, GameUnit unit)
    {
        this.id = id;
        this.name = name;
        this.description = description;
        this.cost = cost;
        this.unit = unit;
    }

    public Card Clone()
    {
        Card clone = new Card(id, name, description, cost, unit.Clone());
        return clone;
    }
}