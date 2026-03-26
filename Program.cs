using System.Text.Json;

// deserialize mario json from file into List<Mario>
List<Character> dks = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText("dk.json"))!;
// deserialize mario json from file into List<Mario>
List<Character> marios = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText("mario.json"))!;
// combine all characters into 1 list
List<Character> characters = [];
characters.AddRange(dks);
characters.AddRange(marios);

// display all characters
// foreach(Character character in characters)
// {
//   Console.WriteLine(character.Display());
// }
Console.Clear();

// display first character
// Console.WriteLine(characters.First().Display());

// display the first 5 characters
// foreach(Character character in characters.Take(5))
// {
//   Console.WriteLine(character.Display());
// }

// display every character except the first 5
// foreach(Character character in characters.Skip(5))
// {
//   Console.WriteLine(character.Display());
// }

// display characters 6-10
// foreach(Character character in characters.Skip(5).Take(5))
// {
//   Console.WriteLine(character.Display());
// }

// display last character
// Console.WriteLine(characters.Last().Display());

// first year character created
// Console.WriteLine(characters.Min(c => c.YearCreated));

// oldest character
// Console.WriteLine(characters.First(c => c.YearCreated == characters.Min(c => c.YearCreated)).Display());

// are there any characters created in 1995?
// bool Character1995 = characters.Any(c => c.YearCreated == 1995);
// Console.WriteLine($"Are there characters created in 1995: {Character1995}");
// how many characters were created in 1995
// Console.WriteLine($"How many? {characters.Count(c => c.YearCreated == 1995)}");
// which characters were created in 1995
// foreach(CharacterDTO characterDTO in characters.Where(c => c.YearCreated == 1995).Select(c => new CharacterDTO{ Id = c.Id, Name = c.Name, Series = c.Series }).OrderBy(c => c.Name))
// {
//   Console.WriteLine(characterDTO.Display());
// }

// how many characters in total (all series)?
// int CharacterCount = characters.Count();
// Console.WriteLine($"There are {CharacterCount} characters in all series");
// how many characters appear in the Mario series?
// int MarioCount = characters.Where(c => c.Series.Contains("Mario")).Count();
// Console.WriteLine($"There are {MarioCount} characters in the Mario series");
// how many characters appear in the Donkey Kong series?
// int DkCount = characters.Where(c => c.Series.Contains("Donkey Kong")).Count();
// Console.WriteLine($"There are {DkCount} characters in the Donkey Kong series");
// how many characters appear in the Mario & Donkey Kong series?
// int DkMarioCount = characters.Where(c => c.Series.Contains("Donkey Kong") && c.Series.Contains("Mario")).Count();
// Console.WriteLine($"There are {DkMarioCount} characters that appear in Mario and Donkey Kong series");
// which characters (name only) appear in Mario and Donkey Kong?
// foreach(String? name in characters.Where(c => c.Series.Contains("Donkey Kong") && c.Series.Contains("Mario")).Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }
// how many characters appear in Donkey Kong and not in Mario?
// int DkNotMarioCount = characters.Where(c => c.Series.Contains("Donkey Kong") && !c.Series.Contains("Mario")).Count();
// Console.WriteLine($"There are {DkNotMarioCount} characters that appear in Donkey Kong and Not in Mario series");

// which character(s) has/have the most alias's?
// foreach(var obj in characters.Where(c => c.Alias.Count() == characters.Max(c => c.Alias.Count())).Select(c => new {c.Name, c.Alias})){
//   Console.WriteLine($"{obj.Name} has {obj.Alias.Count()} alias(s):\n\t{String.Join(", ", obj.Alias)}");
// }

// how many letters make up the longest character name(s)
// int LengthOfName = characters.Max(c => c.Name!.Length);
// Console.WriteLine($"There are {characters.Max(c => c.Name!.Length)} letters in the longest character's name");
// which characters have the longest name?
// foreach(string? name in characters.Where(c => c.Name!.Length == LengthOfName).Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }

// all characters grouped by year created
// var CharactersByYearCreated = characters.GroupBy(c => c.YearCreated);
// foreach(var characterByYearCreated in CharactersByYearCreated)
// {
//   Console.WriteLine(characterByYearCreated.Key);
//   foreach(var character in characterByYearCreated) {
//     Console.WriteLine($"\t{character.Name}");
//   }
// }
// Demo Code End -----------------------------------------------------------------------------------------------------------
// Assignment code start.

// How many character(s) were created in 1981 (all series)?
// Example from demo code: // how many characters were created in 1995
// Console.WriteLine($"How many? {characters.Count(c => c.YearCreated == 1995)}");
// Answer: Console.WriteLine($"How many? {characters.Count(c => c.YearCreated == 1981)}");

//  List the character(s) created in that 1981 (all series) - return character name and series only.
// foreach (var c in characters.Where(c => c.YearCreated == 1981))
// {
//     Console.WriteLine($"{c.Name} ({string.Join(", ", c.Series)})");
// }

// How many character(s) were created in 1981 (Mario series)?
// Answer: int count1981Mario = characters
// .Count(c => c.YearCreated == 1981 && c.Series.Contains("Mario"));
// Console.WriteLine($"How many character(s) were created in 1981 (Mario series)? {count1981Mario}");

// List the character(s) created in that 1981 (Mario series) - return character name only.
// Answer: foreach (var name in characters
// .Where(c => c.YearCreated == 1981 && c.Series.Contains("Mario"))
// .Select(c => c.Name))
// {
//   Console.WriteLine(name);
// }

// How many character(s) were created in 1981 (Donkey Kong series)?
// Answer: int count1981DK = characters
//  .Count(c => c.YearCreated == 1981 && c.Series.Contains("Donkey Kong"));
//  Console.WriteLine($"How many character(s) were created in 1981 (Donkey Kong series)? {count1981DK}");

// List the character(s) created in that 1981 (Donkey Kong series) - return character name only.
// Answer: foreach (var name in characters
//  .Where(c => c.YearCreated == 1981 && c.Series.Contains("Donkey Kong"))
//  .Select(c => c.Name))
//   {
//    Console.WriteLine(name);
//   }

// How many character(s) made their first appearance in Donkey Kong 64?
// Answer: int countDK64 = characters
// .Count(c => c.FirstAppearance == "Donkey Kong 64");
// Console.WriteLine($"Characters first appearing in Donkey Kong 64: {countDK64}");

// List the character(s) that made their first appearance in Donkey Kong 64 - return character name only
// Answer: foreach (var name in characters
  // .Where(c => c.FirstAppearance == "Donkey Kong 64")
  // .Select(c => c.Name))
  //  {
  //   Console.WriteLine(name);
  //  }

  //  Are there any character(s) with no alias (all series)?
  // Answer: bool anyNoAlias = characters.Any(c => c.Alias.Count == 0);
  // Console.WriteLine($"Are there any characters with no alias's: {anyNoAlias}");

  // How many character(s) with no alias (all series)?
  // Answer: int countNoAlias = characters.Count(c => c.Alias.Count == 0);
  // Console.WriteLine($"How many characters don't have a alias: {countNoAlias}");

  // List the character(s) with no alias (all series) - return character name, alias and series only
//   Answer: foreach(var c in characters
//   .Where(c => c.Alias.Count == 0)
//   .Select(c => new { c.Name, c.Alias, c.Series }))
// {
//    Console.WriteLine($"{c.Name} | Alias: {string.Join(", ", c.Alias)} | Series: {string.Join(", ", c.Series)}");
// }

// Are there any character(s) with no alias (Mario series)?
// Answer: bool anyMarioNoAlias = characters.Any(c => c.Series.Contains("Mario") && c.Alias.Count == 0);
// Console.WriteLine($"Are there any Mario characters with no alias: {anyMarioNoAlias}");

// How many character(s) with no alias (Mario series)?
// Answer: int countNoMarioAlias = characters.Count(c => c.Series.Contains("Mario") && c.Alias.Count == 0);
// Console.WriteLine($"How many Mario characters don't have a alias: {countNoMarioAlias}");

// List the character(s) with no alias (Mario series) - return character name and alias only.
// Answer: foreach(var c in characters
//    .Where(c => c.Series.Contains("Mario") && c.Alias.Count == 0)
//    .Select(c => new { c.Name, c.Alias}))
//  {
//     Console.WriteLine($"{c.Name} | Alias: {string.Join(", ", c.Alias)}");
//  }

// Are there any character(s) with no alias (Donkey Kong series)?
// Answer: bool anyDKNoAlias = characters.Any(c => c.Series.Contains("Donkey Kong") && c.Alias.Count == 0);
//  Console.WriteLine($"Are there any Donkey Kong characters with no alias: {anyDKNoAlias}");

// How many character(s) with no alias (Donkey Kong series)?
// Answer: int countNoDKAlias = characters.Count(c => c.Series.Contains("Donkey Kong") && c.Alias.Count == 0);
//  Console.WriteLine($"How many Donkey Kong characters don't have a alias: {countNoDKAlias}");

// List the character(s) with no alias (Donkey Kong series) - return character name and alias only.
// Answer: foreach(var c in characters
//     .Where(c => c.Series.Contains("Donkey Kong") && c.Alias.Count == 0)
//     .Select(c => new { c.Name, c.Alias}))
//   {
//      Console.WriteLine($"{c.Name} | Alias: {string.Join(", ", c.Alias)}");
//   }

// Do any character(s) have an alias of Snowmad King (return type must be boolean)?
// Answer: bool hasSnowmadKing = characters.Any(c => c.Alias.Contains("Snowmad King"));
// Console.WriteLine($"Do any characters have an allias of Snowmad King: {hasSnowmadKing}");

// List the character(s) that have an alias of Snowmad King - return character name and alias only.
// Answer: foreach (var c in characters
//     .Where(c => c.Alias.Contains("Snowmad King"))
//     .Select(c => new { c.Name, c.Alias }))
// {
//     Console.WriteLine($"{c.Name} | Alias: {string.Join(", ", c.Alias)}");
// }

// Do any character(s) that have an alias of Winter Kong (return type must be boolean)?
// Answer: bool hasWinterKong = characters.Any(c => c.Alias.Contains("Winter Kong"));
//  Console.WriteLine($"Do any characters have an allias of Winter Kong: {hasWinterKong}");

// List the character(s) that have an alias of Winter Kong - return character name and alias only.
// Answer: foreach (var c in characters
//      .Where(c => c.Alias.Contains("Winter Kong"))
//      .Select(c => new { c.Name, c.Alias }))
//  {
//      Console.WriteLine($"{c.Name} | Alias: {string.Join(", ", c.Alias)}");
//  }

// How many character(s) have a species of Kremling?
// Answer: int specieOfKremling = characters.Count(c => c.Species.Contains("Kremling"));
// Console.WriteLine($"Number of characters with species of Kremling: {specieOfKremling}");

// List the character(s) that have a species of Kremling - return character name only.
// Answer: foreach (var c in characters
//       .Where(c => c.Species.Contains("Kremling"))
//       .Select(c => new { c.Name}))
//   {
//       Console.WriteLine($"{c.Name}");
//   }

// How many character(s) in the Mario series are Human species?
// Answer: int marioHumans = characters.Count(c => c.Series.Contains("Mario") && c.Species == "Human");
// Console.WriteLine($"Number of Human characters in the Mario series: {marioHumans}");

// List the character(s) in the Mario series that are Human species - return character name only.
// Answer: foreach (var c in characters
//        .Where(c => c.Series.Contains("Mario") && c.Species == "Human")
//        .Select(c => new { c.Name}))
//    {
//        Console.WriteLine($"{c.Name}");
//    }

// How many character(s) in the Mario series are Koopa species?
// Answer: int marioKoopas = characters.Count(c => c.Series.Contains("Mario") && c.Species == "Koopa");
//  Console.WriteLine($"Number of Koopa characters in the Mario series: {marioKoopas}");

// List the character(s) in the Mario series that are Koopa species - return character name only.
// Answer: foreach (var c in characters
//         .Where(c => c.Series.Contains("Mario") && c.Species == "Koopa")
//         .Select(c => new { c.Name}))
//     {
//         Console.WriteLine($"{c.Name}");
//     }

// How many character(s) in the Mario series are something other than Human or Koopa species?
// Answer int marioOtherSpecies = characters.Count(c =>
//     c.Series.Contains("Mario") &&
//     c.Species != "Human" &&
//     c.Species != "Koopa");

// Console.WriteLine($"Number of Mario characters that are NOT Human or Koopa: {marioOtherSpecies}");


 // List the character(s) in the Mario series that are something other than Human or Koopa species - return character name and species only.
//  Answer: foreach (var c in characters
//     .Where(c => c.Series.Contains("Mario") && c.Species != "Human" && c.Species != "Koopa")
//     .Select(c => new { c.Name, c.Species }))
// {
//     Console.WriteLine($"{c.Name} | Species: {c.Species}");
// }

// List the character(s) in the Donkey Kong series that are something other than Human or Kong species - return character name and species only?
foreach (var c in characters
    .Where(c => c.Series.Contains("Donkey Kong") && c.Species != "Human" && c.Species != "Kong")
    .Select(c => new { c.Name, c.Species }))
{
    Console.WriteLine($"{c.Name} | Species: {c.Species}");
}
