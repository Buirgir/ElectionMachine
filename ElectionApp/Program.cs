List<string> SSN = [];
bool endElection = false;
bool cheating = false;


//Establishing parties;
Parties MittenPartiet = new Parties() {name = "MittenPartiet", votes = 0};
Parties Högerpartiet = new Parties() {name = "Högerpartiet", votes = 0};
Parties VänsterPartiet = new Parties() {name = "VänsterPartiet", votes = 0};
List<Parties> partiesList = new List<Parties>();
partiesList.Add(MittenPartiet);
partiesList.Add(Högerpartiet);
partiesList.Add(VänsterPartiet);
Console.WriteLine("how many people are going to vote");
int voterCount = int.Parse(Console.ReadLine());
Console.WriteLine(voterCount);
int votesPlaced = 0;
while(voterCount > votesPlaced)
{
    cheating = false;
    votesPlaced++;
    int voteInt;
    Console.WriteLine("Welcome to the election");
    Console.WriteLine("What is your social security number");
    string UserSSN = Console.ReadLine();
    for (int i = 0; i < SSN.Count; i++)
    {
        if(SSN[i] == UserSSN)
        {
            Console.WriteLine("You already voted, let the next person through");
            cheating = true;
        }
    }
    if(cheating == false)
    {
        SSN.Add(UserSSN);
        Console.WriteLine("What party do you wish to vote for");
        for (int i = 0; i < partiesList.Count; i++)
        {
            Console.WriteLine($"{i}. {partiesList[i].name}");
        }
        Console.WriteLine($"{partiesList.Count + 1}. Other party");
        Console.WriteLine("Enter the number corresponsing to the party you wish to vote for");
        string vote = Console.ReadLine();
        int maxNumber = partiesList.Count + 2;
        while(!int.TryParse(vote, out voteInt) && voteInt !<= maxNumber && voteInt !>= 0)
        {
            Console.WriteLine("Invalid option, Please try again");
            vote = Console.ReadLine();
        }
        if(voteInt <= partiesList.Count)
            partiesList[voteInt].votes += 1;


        if(voteInt == partiesList.Count +1)
        {
            Console.WriteLine("Write the name of the party you wish to vote for:");
            string newPartyName = Console.ReadLine();
            bool addParty = true;
            for (int i = 0; i < partiesList.Count; i++)
            {
                if(newPartyName == partiesList[i].name)
                {
                    partiesList[i].votes += 1;
                    addParty = false;
                }
            }
            if(addParty == true)
            {
                Parties addedParty = new Parties() {name = newPartyName, votes = 1};
                partiesList.Add(addedParty);
            }
        }
    }
    if(cheating == true)
    {
        Console.WriteLine("You cannot vote twice");
        Console.ReadLine();
    }
    Console.Clear();
}
for (int i = 0; i < partiesList.Count; i++)
{
    Console.WriteLine($"{partiesList[i].name} : {partiesList[i].votes}");
}

for (int i = 0; i < SSN.Count; i++)
{
    SSN[i] = "";
}

int previousmax = 0;
List<int> currentWinningParty = [];
for (int i = 0; i < partiesList.Count; i++)
{
    if(partiesList[i].votes > previousmax)
        currentWinningParty = [i];
        previousmax = partiesList[i].votes;
    if(partiesList[i].votes == previousmax)
        currentWinningParty.Add(i);
}
for (int i = 0; i < currentWinningParty.Count; i++)
{
    Console.WriteLine($"The winner of this ellection is {partiesList[i].name}");
}
Console.ReadLine();





public class Parties
{
    public string name;
    public int votes;
}