using PokeFinder.Service;

Console.WriteLine("--- PokeFinder ---\n");
Console.WriteLine("Vouler-vous récupérer La liste des pokémon de l'API PokeApi, un Pokemon spécifique ou la VF(get/getid/getfrid)\n");
string? GetChoi = Console.ReadLine();
Console.WriteLine("");

PokeApiService PokemonRecup = new PokeApiService();

if (GetChoi == "get")
{
    var result = await PokemonRecup.Get();
    Console.WriteLine(result);
}
else if (GetChoi == "getid")
{
    Console.WriteLine("Entrez l'ID du Pokemon que vous voulez récupérer :\n");
    string? id = Console.ReadLine();
    var result = await PokemonRecup.GetId(id);

    Console.WriteLine(result);
}
else if (GetChoi == "getfrid")
{
    Console.WriteLine("Entrez l'ID du Pokemon que vous voulez récupérer en français :\n");
    string? id = Console.ReadLine();
    Console.WriteLine("");
    var result = await PokemonRecup.GetFrId(id);
    Console.WriteLine(result);
}
else
{
    Console.WriteLine("Choix invalide.");
}


Console.WriteLine("\nAppuyez sur une touche pour quitter...");
Console.ReadKey();