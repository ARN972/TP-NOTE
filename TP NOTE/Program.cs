using MesQualifications;

Console.WriteLine("Paramètres du constructeur : (int code, string libelle)");

var q1 = new Qualification(1, "Informatique");
Console.WriteLine(q1.ToString());

Console.WriteLine("1 - " + q1.GetLibelle());
