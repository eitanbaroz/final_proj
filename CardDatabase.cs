static class CardDatabase
{
    private static Dictionary<int, Card> map = new();
    private static GameUnit unitA = new ArcherUnit(001,1, 1, 1,unitA.maxhealth, 1, 1, 1, null, null, "A");
    private static GameUnit unitB = new ArcherUnit(002,1, 1, 1,unitB.maxhealth, 1, 0.8, 1, null, null, "B");
    private static GameUnit unitC = new ArcherUnit(003,1, 1, 1,unitC.maxhealth, 1, 0.6, 1, null, null, "C");
    private static GameUnit unitD = new ArcherUnit(004,1, 1, 1,unitD.maxhealth, 1, 0.4, 1, null, null, "D");
    private static GameUnit unitE = new ArcherUnit(005,1, 1, 1,unitE.maxhealth, 1, 0.2, 1, null, null, "E");

    private static GameUnit warriorA = new WarriorUnit(006,1, 1, 1,warriorA.maxhealth, 1, 1, 1, 1, null, null, "W-A");
    private static GameUnit warriorB = new WarriorUnit(007,1, 1, 1,warriorB.maxhealth, 1, 1, 2, 1, null, null, "W-B");

    private static GameUnit MageA = new MageUnit(008, 1, 1, 1,MageA.maxhealth, 1, 1, 3, 1, null, null, "M-A");

    private static GameUnit MageB = new MageUnit(009, 1, 1, 1,MageB.maxhealth, 1, 1, 4, 1, null, null, "M-B");







    private static Card card1 = new(id: unitA.id, name: "A", description: "", cost: 1, unit: unitA);
    private static Card card2 = new(id: unitB.id, name: "B", description: "", cost: 2, unit: unitB);
    private static Card card3 = new(id: unitC.id, name: "C", description: "", cost: 3, unit: unitC);
    private static Card card4 = new(id: unitD.id, name: "D", description: "", cost: 4, unit: unitD);
    private static Card card5 = new(id: unitE.id, name: "E", description: "", cost: 5, unit: unitE);
    private static Card card6 = new(id: warriorA.id, name: "W-A", description: "", cost: 1, unit: warriorA);

    private static Card card7 = new(id: warriorB.id, name: "W-B", description: "", cost: 2, unit: warriorB);
    private static Card card8 = new(id: MageA.id, name: "M-A", description: "", cost: 3, unit: MageA);

    private static Card card9 = new(id: MageB.id, name: "M-B", description: "", cost: 2, unit: MageB);





    static CardDatabase()
    {
        // ADD CARDS HERE
        map.Add(card1.id, card1);
        map.Add(card2.id, card2);
        map.Add(card3.id, card3);
        map.Add(card4.id, card4);
        map.Add(card5.id, card5);
        map.Add(card6.id, card6);
        map.Add(card7.id, card7);
        map.Add(card8.id, card8);
        map.Add(card9.id, card9);



    }

    public static Card GetCard(int id)
    {
        return map[id].Clone();
    }
}